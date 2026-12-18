using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PrinudnaNaplata.Data;
using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Repositories.Implementations;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Services.Debtors;
using PrinudnaNaplata.Services.Implementations;
using PrinudnaNaplata.Services.Interfaces;
using PrinudnaNaplata.Services.Printing.Implementations;
using PrinudnaNaplata.Services.Printing.Interfaces;
using PrinudnaNaplata.Validators;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

// ── Logging ───────────────────────────────────────────────────────────────
builder.Host.UseSerilog((context, config) => config
    .ReadFrom.Configuration(context.Configuration)
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/prinudnanaplata-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 30));

// ── Database ──────────────────────────────────────────────────────────────
services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// ── Application services ──────────────────────────────────────────────────
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<IDebtorRepository, DebtorRepository>();
services.AddScoped<IDebtorService, DebtorService>();
services.AddScoped<ICaseRepository, CaseRepository>();
services.AddScoped<ICaseService, CaseService>();
services.AddScoped<ICourtRepository, CourtRepository>();
services.AddScoped<ICourtService, CourtService>();
services.AddScoped<IClientRepository, ClientRepository>();
services.AddScoped<IClientService, ClientService>();
services.AddScoped<IEmailService, EmailService>();
services.AddScoped<DebtorUniquenessChecker>();

services.AddScoped<IPrintTemplateProvider, PrintTemplateProvider>();
services.AddScoped<IDocumentGenerator, OpenXmlDocumentGenerator>();
services.AddScoped<ICasePrintService, CasePrintService>();

services.AddSingleton<AuthMapper>();
services.AddSingleton<CaseMapper>();
services.AddSingleton<ClientMapper>();
services.AddSingleton<DebtorMapper>();

services.AddValidatorsFromAssemblyContaining<DebtorFilterValidator>();

// ── Identity and authorization ────────────────────────────────────────────
services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Every endpoint requires a logged-in user unless it is marked [AllowAnonymous]
services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// ── JWT authentication ────────────────────────────────────────────────────
// Fail at startup with a clear message instead of a null reference later
var jwtKey = configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Configuration value 'Jwt:Key' is not set.");

services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// ── Controllers and Swagger ───────────────────────────────────────────────
services.AddControllers();
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token here"
    });

    // Apply the security scheme globally to all endpoints
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ── CORS ──────────────────────────────────────────────────────────────────
services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy => policy
        .WithOrigins(
            "http://127.0.0.1:5500",
            "http://localhost:5500",
            "http://127.0.0.1:5501",
            "http://localhost:5501",
            "http://localhost:5174",
            "http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .WithExposedHeaders("Content-Disposition"));
});

var app = builder.Build();

// ── Seed roles ────────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RoleSeeder");

    string[] roles = ["Administratori", "Korisnici"];

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
            logger.LogInformation("Role {Role} created", role);
        }
    }
}

// ── HTTP pipeline ─────────────────────────────────────────────────────────
// First, so it also catches errors from everything below
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
    var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("GlobalExceptionHandler");

    // The client only gets a generic message; the details stay in the log
    logger.LogError(exception, "Unhandled exception on {Method} {Path}",
        context.Request.Method, context.Request.Path);

    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "application/json";
    await context.Response.WriteAsJsonAsync(new { message = "Internal server error" });
}));

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }