using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrinudnaNaplata.Models.Dto.Auth;
using PrinudnaNaplata.Models.Dtos.Auth;
using PrinudnaNaplata.Services.Interfaces;
using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly UserManager<IdentityUser> userManager;
        private readonly IConfiguration configuration;
        private readonly IEmailService emailService;
        private readonly ILogger<AuthController> logger;

        public AuthController(
            IAuthService authService,
            UserManager<IdentityUser> userManager,
            IConfiguration configuration,
            IEmailService emailService,
            ILogger<AuthController> logger)
        {
            this.authService = authService;
            this.userManager = userManager;
            this.configuration = configuration;
            this.emailService = emailService;
            this.logger = logger;
        }

        [HttpPost("forgotPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                // Email is intentionally not logged (personal data)
                logger.LogInformation("Forgot password requested for an email that has no account");
                return Ok(new { message = "Ako email postoji, link za reset je poslan." });
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var frontendUrl = configuration["Frontend:BaseUrl"];
            var resetLink = $"{frontendUrl}/reset-password.html?email={dto.Email}&token={encodedToken}";

            try
            {
                await emailService.SendAsync(dto.Email, "Resetovanje lozinke", $"<a href='{resetLink}'>Reset</a>");
                logger.LogInformation("Password reset email sent to user {UserId}", user.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send password reset email to user {UserId}", user.Id);
                return StatusCode(500, new { message = "Slanje emaila nije uspjelo. Pokušajte ponovo kasnije." });
            }

            return Ok(new { message = "Ako email postoji, link za reset je poslan." });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await authService.LoginAsync(request);

            if (!result.Success)
            {
                return Unauthorized(result.Message);
            }

            return Ok(result.Data);
        }

        [HttpPut("changePassword")]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] PasswordChangeRequestDto request)
        {
            var userId = userManager.GetUserId(User);

            if (userId == null)
            {
                logger.LogWarning("Change password called without a user id in the token");
                return Unauthorized();
            }

            var result = await authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);

            if (!result.Success)
            {
                return BadRequest(new { result.Message, result.Errors });
            }

            return Ok(result);
        }

        [HttpPut("resetPassword")]
        [Authorize(Roles = "Administratori")]
        public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordRequestDto request)
        {
            var result = await authService.ResetPasswordAsync(request.Id, request.NewPassword);

            if (!result.Success)
            {
                return BadRequest(new { result.Message, result.Errors });
            }

            return Ok(result);
        }

        [HttpPut("resetPasswordWithToken")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPasswordWithTokenAsync([FromBody] ResetPasswordWithTokenDto request)
        {
            var result = await authService.ResetPasswordWithTokenAsync(request.Email, request.Token, request.NewPassword);

            if (!result.Success)
                return BadRequest(new { result.Message, result.Errors });

            return Ok(result);
        }
    }
}