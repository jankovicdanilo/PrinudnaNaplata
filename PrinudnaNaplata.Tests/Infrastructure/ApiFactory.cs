using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PrinudnaNaplata.Data;
using PrinudnaNaplata.Services.Interfaces;
using Respawn;
using Respawn.Graph;
using Testcontainers.MsSql;

namespace PrinudnaNaplata.Tests.Infrastructure;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer container = new MsSqlBuilder().Build();
    private Respawner? respawner;
    private string connectionString = string.Empty;

    public FakeEmailService Emails { get; } = new();

    public async Task InitializeAsync()
    {
        await container.StartAsync();

        connectionString = new SqlConnectionStringBuilder(container.GetConnectionString())
        {
            InitialCatalog = "PrinudnaNaplataTests"
        }.ConnectionString;

        // Migrate before the API host starts: Program.cs seeds roles at startup and needs the tables
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString).Options;
        await using (var db = new AppDbContext(options))
        {
            await db.Database.MigrateAsync();
        }

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.SqlServer,
            // Roles are seeded once at host startup, so they must survive resets
            TablesToIgnore = new Table[] { "__EFMigrationsHistory", "AspNetRoles" }
        });
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Not "Development", so user secrets (your real dev DB and mail settings) are never loaded
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
        builder.UseSetting("Jwt:Key", "test-signing-key-test-signing-key-1234567890");
        builder.UseSetting("Jwt:Issuer", "PrinudnaNaplata.Tests");
        builder.UseSetting("Jwt:Audience", "PrinudnaNaplata.Tests");
        builder.UseSetting("Jwt:ExpiryMinutes", "60");
        builder.UseSetting("Frontend:BaseUrl", "http://localhost:5500");

        // No real emails in tests
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailService>();
            services.AddSingleton<IEmailService>(Emails);
        });
    }

    public async Task ResetDatabaseAsync()
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await respawner!.ResetAsync(connection);
    }

    // Explicit, because WebApplicationFactory already has its own DisposeAsync
    async Task IAsyncLifetime.DisposeAsync()
    {
        await container.DisposeAsync();
    }
}