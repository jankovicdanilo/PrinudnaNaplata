using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dto.Auth;
using PrinudnaNaplata.Models.Dtos.Auth;
using PrinudnaNaplata.Models.Dtos.OldAspNet;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static Dapper.SqlMapper;

namespace PrinudnaNaplata.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly IConfiguration configuration;
        private readonly AuthMapper authMapper;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<AuthService> logger;

        public AuthService(
            UserManager<IdentityUser> userManager,
            IConfiguration configuration,
            AuthMapper authMapper,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthService> logger)
        {
            this.userManager = userManager;
            this.configuration = configuration;
            this.authMapper = authMapper;
            this.roleManager = roleManager;
            this.logger = logger;
        }

        private const string InvalidCredentials = "INVALID_CREDENTIALS";
        private const string InvalidCredentialsMessage = "Pogrešno korisničko ime ili lozinka.";

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            //Step 1: Try new Identity system first
            var existingUser = await userManager.FindByNameAsync(request.Username);

            if (existingUser != null)
            {
                var passwordValid = await userManager.CheckPasswordAsync(existingUser, request.Password);
                if (!passwordValid)
                {
                    logger.LogWarning("Login failed for {Username}: wrong password", request.Username);
                    return Fail();
                }

                logger.LogInformation("User {Username} logged in", request.Username);
                return Result<LoginResponseDto>.Ok(await BuildResponseAsync(existingUser, request.RememberMe));
            }

            //Step 2: Check old aspnet_Membership
            logger.LogDebug("User {Username} not found in Identity, checking legacy membership", request.Username);

            var legacyUser = await GetLegacyUserAsync(request.Username);
            if (legacyUser == null)
            {
                logger.LogWarning("Login failed for {Username}: user not found", request.Username);
                return Fail();
            }

            if (legacyUser.IsLockedOut)
            {
                logger.LogWarning("Login failed for {Username}: legacy account locked out", request.Username);
                return Fail();
            }

            if (!legacyUser.IsApproved)
            {
                logger.LogWarning("Login failed for {Username}: legacy account not approved", request.Username);
                return Fail();
            }

            //Step 3: Validate password against old hash
            if (!ValidateLegacyPassword(request.Password, legacyUser))
            {
                logger.LogWarning("Login failed for {Username}: wrong legacy password", request.Username);
                return Fail();
            }

            //Step 4: Migrate user to new Identity
            var newUser = new IdentityUser
            {
                UserName = legacyUser.UserName,
                Email = legacyUser.Email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(newUser, request.Password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                logger.LogError("Migration of legacy user {Username} failed: {Errors}", request.Username, errors);
                return Fail();
            }

            //Step 5: Migrate roles
            var legacyRoles = await GetLegacyRolesAsync(legacyUser.UserId);
            foreach (var role in legacyRoles)
            {
                if (!await userManager.IsInRoleAsync(newUser, role))
                {
                    await userManager.AddToRoleAsync(newUser, role);
                }
            }

            logger.LogInformation("Legacy user {Username} migrated to Identity with {RoleCount} role(s)", request.Username, legacyRoles.Count);
            return Result<LoginResponseDto>.Ok(await BuildResponseAsync(newUser, request.RememberMe));
        }

        private static Result<LoginResponseDto> Fail() =>
            Result<LoginResponseDto>.Fail(InvalidCredentialsMessage, InvalidCredentials, ErrorType.Unauthorized);

        public async Task<Result<ChangePasswordResponseDto>> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                logger.LogWarning("Change password failed: user {UserId} not found", userId);
                return Result<ChangePasswordResponseDto>.Fail($"User with id {userId} not found", "USER_NOT_FOUND", ErrorType.NotFound);
            }

            var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (!result.Succeeded)
            {
                var errorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
                logger.LogWarning("Change password failed for user {UserId}: {Errors}", userId, errorMessage);
                return Result<ChangePasswordResponseDto>.Fail(errorMessage, "CHANGE_PASSWORD_FAILED", 
                    ErrorType.Validation, result.Errors.Select(e => e.Description));
            }

            await userManager.UpdateSecurityStampAsync(user);

            var response = authMapper.ToChangePasswordResponse(user);
            response.Roles = (await userManager.GetRolesAsync(user)).ToList();

            logger.LogInformation("Password changed for user {UserId}", userId);
            return Result<ChangePasswordResponseDto>.Ok(response);
        }

        public async Task<Result<ResetPasswordResponseDto>> ResetPasswordAsync(string userId, string newPassword)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                logger.LogWarning("Reset password failed: user {UserId} not found", userId);
                return Result<ResetPasswordResponseDto>.Fail($"User with id {userId} not found", "USER_NOT_FOUND", ErrorType.NotFound);
            }

            var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);

            var result = await userManager.ResetPasswordAsync(user, resetToken, newPassword);

            if (!result.Succeeded)
            {
                var errorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
                logger.LogWarning("Reset password failed for user {UserId}: {Errors}", userId, errorMessage);
                return Result<ResetPasswordResponseDto>.Fail(errorMessage, "RESET_PASSWORD_FAILED", 
                    ErrorType.Validation, result.Errors.Select(e => e.Description));
            }

            await userManager.UpdateSecurityStampAsync(user);

            var response = authMapper.ToResetPasswordResponse(user);
            response.Roles = (await userManager.GetRolesAsync(user)).ToList();

            logger.LogInformation("Password reset for user {UserId}", userId);
            return Result<ResetPasswordResponseDto>.Ok(response);
        }

        public async Task<Result<string>> ResetPasswordWithTokenAsync(string email, string token, string newPassword)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                // Email is intentionally not logged (personal data)
                logger.LogWarning("Reset password with token failed: no user found for the given email");
                return Result<string>.Fail("Nevažeći zahtjev.", "USER_NOT_FOUND", ErrorType.NotFound);
            }

            var result = await userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
            {
                var errorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
                logger.LogWarning("Reset password with token failed for user {UserId}: {Errors}", user.Id, errorMessage);
                return Result<string>.Fail(errorMessage, "RESET_PASSWORD_FAILED", ErrorType.Validation, result.Errors.Select(e => e.Description));
            }

            await userManager.UpdateSecurityStampAsync(user);

            logger.LogInformation("Password reset with token completed for user {UserId}", user.Id);
            return Result<string>.Ok("Lozinka uspješno promijenjena.");
        }


        // ── Private helpers ───────────────────────────────────────────────────────

        private async Task<LegacyUser?> GetLegacyUserAsync(string username)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<LegacyUser>
                (
                    @"SELECT u.UserName, u.UserId, m.Password, m.PasswordFormat,
                             m.PasswordSalt, m.Email, m.IsApproved, m.IsLockedOut
                      FROM aspnet_Users u
                      JOIN aspnet_Membership m ON u.UserId = m.UserId
                      WHERE u.LoweredUserName = @username",
                    new { username = username.ToLower() }
                );
        }

        private async Task<List<string>> GetLegacyRolesAsync(Guid userId)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            using var connection = new SqlConnection(connectionString);

            var roles = await connection.QueryAsync<string>
                (
                    @"SELECT r.RoleName
                      FROM aspnet_Roles r
                      JOIN aspnet_UsersInRoles ur on ur.RoleId = r.RoleId
                      WHERE ur.UserId = @userId",
                    new { userId }
                );

            return roles.ToList();
        }

        private static bool ValidateLegacyPassword(string plainPassword, LegacyUser user)
        {
            return user.PasswordFormat switch
            {
                //Plain text
                0 => plainPassword == user.Password,

                //SHA1 hashed with salt
                1 => ValidateSha1Password(plainPassword, user.Password, user.PasswordSalt),

                //SHA256 hashed with salt
                2 => ValidateSha256Password(plainPassword, user.Password, user.PasswordSalt),

                _ => false
            };
        }

        private static bool ValidateSha1Password(string plainPassword, string storedHash, string salt)
        {
            try
            {
                var saltBytes = Convert.FromBase64String(salt);
                var passwordBytes = Encoding.Unicode.GetBytes(plainPassword);

                var combined = new byte[saltBytes.Length + passwordBytes.Length];
                Buffer.BlockCopy(saltBytes, 0, combined, 0, saltBytes.Length);
                Buffer.BlockCopy(passwordBytes, 0, combined, saltBytes.Length, passwordBytes.Length);

                var hashBytes = SHA1.HashData(combined);
                var computedHash = Convert.ToBase64String(hashBytes);

                return computedHash == storedHash;
            }
            catch
            {
                return false;
            }
        }

        private static bool ValidateSha256Password(string plainPassword, string storedHash, string salt)
        {
            try
            {
                var saltBytes = Convert.FromBase64String(salt);
                var passwordBytes = Encoding.Unicode.GetBytes(plainPassword);

                var combined = new byte[saltBytes.Length + passwordBytes.Length];
                Buffer.BlockCopy(saltBytes, 0, combined, 0, saltBytes.Length);
                Buffer.BlockCopy(passwordBytes, 0, combined, saltBytes.Length, passwordBytes.Length);

                var hashBytes = SHA256.HashData(combined);
                var computedHash = Convert.ToBase64String(hashBytes);

                return computedHash == storedHash;
            }
            catch
            {
                return false;
            }

        }

        private async Task<LoginResponseDto> BuildResponseAsync(IdentityUser user, bool rememberMe = false)
        {
            var roles = await userManager.GetRolesAsync(user);
            var token = GenerateJwt(user, roles, rememberMe);

            return new LoginResponseDto
            {
                Id = user.Id,
                Username = user.UserName,
                Email = user.Email ?? string.Empty,
                Token = token,
                Roles = roles.ToList()
            };
        }

        private string GenerateJwt(IdentityUser user, IList<string> roles, bool rememberMe = false)
        {
            var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
            var expiryMinutes = int.Parse(configuration["Jwt:ExpiryMinutes"] ?? "60");

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName!)
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var expires = rememberMe
                ? DateTime.UtcNow.AddDays(30)
                : DateTime.UtcNow.AddMinutes(expiryMinutes);

            var token = new JwtSecurityToken
                (
                    issuer: configuration["Jwt:Issuer"],
                    audience: configuration["Jwt:Audience"],
                    claims: claims,
                    expires: expires,
                    signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}