using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using PrinudnaNaplata.Tests.Infrastructure;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;

namespace PrinudnaNaplata.Tests.Integration;

public class AuthEndpointsTests : IntegrationTestBase
{
    public AuthEndpointsTests(ApiFactory factory) : base(factory) { }

    // ---------- login ----------

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokenAndUserInfo()
    {
        await SeedUserAsync(role: "Administratori");
        var client = Factory.CreateClient();

        var response = await LoginAsync(client, DefaultUser, DefaultPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await ReadJsonAsync(response);
        Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("token").GetString()));
        Assert.Equal(DefaultUser, json.GetProperty("username").GetString());
        Assert.Contains("Administratori", json.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        await SeedUserAsync();
        var client = Factory.CreateClient();

        var response = await LoginAsync(client, DefaultUser, "WrongPass1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithRememberMe_IssuesMuchLongerLivedToken()
    {
        await SeedUserAsync();
        var client = Factory.CreateClient();

        var normal = await ReadJsonAsync(await LoginAsync(client, DefaultUser, DefaultPassword, rememberMe: false));
        var remembered = await ReadJsonAsync(await LoginAsync(client, DefaultUser, DefaultPassword, rememberMe: true));

        var handler = new JwtSecurityTokenHandler();
        var normalLifetime = handler.ReadJwtToken(normal.GetProperty("token").GetString()).ValidTo - DateTime.UtcNow;
        var rememberedLifetime = handler.ReadJwtToken(remembered.GetProperty("token").GetString()).ValidTo - DateTime.UtcNow;

        Assert.True(normalLifetime < TimeSpan.FromHours(2), $"normal token lives {normalLifetime}");
        Assert.True(rememberedLifetime > TimeSpan.FromDays(7), $"remembered token lives {rememberedLifetime}");
    }

    // ---------- change password ----------

    [Fact]
    public async Task ChangePassword_WithCorrectCurrentPassword_Succeeds_AndReturnsUsername()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PutAsJsonAsync("/api/auth/changePassword",
            new { currentPassword = DefaultPassword, newPassword = "NewPass123" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await ReadJsonAsync(response)).GetProperty("data");
        // Guards the Mapperly UserName -> Username mapping (it used to be able to fail silently)
        Assert.Equal(DefaultUser, data.GetProperty("username").GetString());
        Assert.False(string.IsNullOrWhiteSpace(data.GetProperty("email").GetString()));

        var oldLogin = await LoginAsync(Factory.CreateClient(), DefaultUser, DefaultPassword);
        var newLogin = await LoginAsync(Factory.CreateClient(), DefaultUser, "NewPass123");
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_WithWrongCurrentPassword_Returns400()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.PutAsJsonAsync("/api/auth/changePassword",
            new { currentPassword = "NotMyPassword1", newPassword = "NewPass123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_WithoutToken_Returns401()
    {
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/auth/changePassword",
            new { currentPassword = DefaultPassword, newPassword = "NewPass123" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- reset password by id (admin) ----------

    [Fact]
    public async Task ResetPassword_ById_ChangesPassword_AndReturnsUsernameAndRoles()
    {
        var client = await CreateAuthenticatedClientAsync();
        var targetId = await SeedUserAsync(username: "other", password: "Other123", role: "Administratori");

        var response = await client.PutAsJsonAsync("/api/auth/resetPassword",
            new { id = targetId, newPassword = "Fresh1234" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await ReadJsonAsync(response)).GetProperty("data");
        Assert.Equal("other", data.GetProperty("username").GetString());
        Assert.Contains("Administratori", data.GetProperty("roles").EnumerateArray().Select(r => r.GetString()));

        var login = await LoginAsync(Factory.CreateClient(), "other", "Fresh1234");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_ByNonAdmin_Returns403()
    {
        await SeedUserAsync(role: null);
        var targetId = await SeedUserAsync(username: "other", password: "Other123", role: null);

        var client = Factory.CreateClient();
        var login = await ReadJsonAsync(await LoginAsync(client, DefaultUser, DefaultPassword));
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", login.GetProperty("token").GetString());

        var response = await client.PutAsJsonAsync("/api/auth/resetPassword",
            new { id = targetId, newPassword = "Hacked1234" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        // and the target's password really is unchanged
        var stillWorks = await LoginAsync(Factory.CreateClient(), "other", "Other123");
        Assert.Equal(HttpStatusCode.OK, stillWorks.StatusCode);
    }

    // ---------- forgot password ----------

    [Fact]
    public async Task ForgotPassword_ForExistingEmail_SendsOneEmailWithResetLink()
    {
        await SeedUserAsync(email: "real@test.local");
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/forgotPassword", new { email = "real@test.local" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var email = Assert.Single(Factory.Emails.Sent);
        Assert.Equal("real@test.local", email.To);
        Assert.Contains("reset-password.html", email.HtmlBody);
    }

    [Fact]
    public async Task ForgotPassword_ForUnknownEmail_SendsNothing_AndGivesSameAnswer()
    {
        await SeedUserAsync(email: "real@test.local");
        var client = Factory.CreateClient();

        var known = await client.PostAsJsonAsync("/api/auth/forgotPassword", new { email = "real@test.local" });
        Factory.Emails.Clear();
        var unknown = await client.PostAsJsonAsync("/api/auth/forgotPassword", new { email = "nobody@test.local" });

        Assert.Equal(HttpStatusCode.OK, unknown.StatusCode);
        Assert.Empty(Factory.Emails.Sent);
        // The caller must not be able to tell whether an email exists
        Assert.Equal(await known.Content.ReadAsStringAsync(), await unknown.Content.ReadAsStringAsync());
    }

    // ---------- reset password with token ----------

    [Fact]
    public async Task ResetPasswordWithToken_WithValidToken_ChangesPassword()
    {
        await SeedUserAsync(email: "real@test.local");
        var token = await GenerateResetTokenAsync("real@test.local");
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/auth/resetPasswordWithToken",
            new { email = "real@test.local", token, newPassword = "Brand1234" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await LoginAsync(Factory.CreateClient(), DefaultUser, "Brand1234");
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task ResetPasswordWithToken_WithInvalidToken_Returns400_AndKeepsOldPassword()
    {
        await SeedUserAsync(email: "real@test.local");
        var client = Factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/auth/resetPasswordWithToken",
            new { email = "real@test.local", token = "not-a-real-token", newPassword = "Brand1234" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var login = await LoginAsync(Factory.CreateClient(), DefaultUser, DefaultPassword);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    private async Task<string> GenerateResetTokenAsync(string email)
    {
        using var scope = Factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var user = await userManager.FindByEmailAsync(email);
        return await userManager.GeneratePasswordResetTokenAsync(user!);
    }
}