using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using PrinudnaNaplata.Data;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace PrinudnaNaplata.Tests.Infrastructure;

[Collection("Api")]
public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected const string DefaultUser = "tester";
    protected const string DefaultPassword = "Test123";

    protected ApiFactory Factory { get; }

    protected IntegrationTestBase(ApiFactory factory) => Factory = factory;

    // Every test starts with empty tables
    public virtual async Task InitializeAsync()
    {
        await Factory.ResetDatabaseAsync();
        Factory.Emails.Clear();
    }

    public virtual Task DisposeAsync() => Task.CompletedTask;

    protected async Task WithDbAsync(Func<AppDbContext, Task> action)
    {
        using var scope = Factory.Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    protected async Task<T> WithDbAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        using var scope = Factory.Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    protected async Task<T> WithServiceAsync<T, TService>(Func<TService, Task<T>> action) where TService : notnull
    {
        using var scope = Factory.Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<TService>());
    }

    protected async Task<string> SeedUserAsync(
    string username = DefaultUser,
    string password = DefaultPassword,
    string? role = "Administratori",
    string? email = null)
    {
        using var scope = Factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        var user = new IdentityUser { UserName = username, Email = email ?? $"{username}@test.local" };

        var created = await userManager.CreateAsync(user, password);
        Assert.True(created.Succeeded, string.Join("; ", created.Errors.Select(e => e.Description)));

        if (role is not null)
        {
            var inRole = await userManager.AddToRoleAsync(user, role);
            Assert.True(inRole.Succeeded, string.Join("; ", inRole.Errors.Select(e => e.Description)));
        }

        return user.Id;
    }

    protected static Task<HttpResponseMessage> LoginAsync(
        HttpClient client, string username, string password, bool rememberMe = false)
        => client.PostAsJsonAsync("/api/auth/login", new { username, password, rememberMe });

    protected async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        await SeedUserAsync();

        var client = Factory.CreateClient();
        var response = await LoginAsync(client, DefaultUser, DefaultPassword);
        response.EnsureSuccessStatusCode();

        var json = await ReadJsonAsync(response);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", json.GetProperty("token").GetString());

        return client;
    }

    protected static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(text);
        return doc.RootElement.Clone();
    }
}