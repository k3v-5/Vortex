using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Vortex.Api.Endpoints;
using Vortex.Api.Extensions;
using Vortex.Api.Middlewares;
using Vortex.Api.Observability;
using Vortex.Api.Options;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Application.Features.Identity.Validators;
using Vortex.Application.Features.SystemCutover.Services;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure;
using Vortex.Infrastructure.Authorization;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Secrets;
using Vortex.Infrastructure.Tenancy;

if (!string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"), "Testing", StringComparison.OrdinalIgnoreCase))
{
    Vortex.Common.Security.DotEnvLoader.Load();
}

var builder = WebApplication.CreateBuilder(args);

var secretsProvider = builder.Configuration["Secrets:Provider"]
    ?? Environment.GetEnvironmentVariable("Secrets__Provider")
    ?? Environment.GetEnvironmentVariable("Secrets:Provider");

if (string.Equals(secretsProvider, "OpenBao", StringComparison.OrdinalIgnoreCase))
{
    builder.Configuration.AddOpenBao(opts =>
    {
        opts.Enabled = true;
        opts.IsProduction = builder.Environment.IsProduction();
        builder.Configuration.GetSection("Secrets:OpenBao").Bind(opts);
    });
}

bool isDevOrTesting = builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Testing");
bool requireExplicitSecrets = builder.Configuration.GetValue<bool?>("Security:RequireExplicitSecrets") ?? !isDevOrTesting;

builder.Services.Configure<JwtValidationOptions>(builder.Configuration.GetSection(JwtValidationOptions.SectionName));
builder.Services.Configure<AuthCookieOptions>(builder.Configuration.GetSection(AuthCookieOptions.SectionName));

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApiValidators();

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<ISecurityAuditLogger, SecurityAuditLogger>();
builder.Services.AddScoped<ICurrentUserContext, CurrentUserContext>();
builder.Services.AddScoped<IValidator<LoginRequestDto>, LoginRequestValidator>();
builder.Services.AddScoped<IValidator<RefreshTokenRequestDto>, RefreshTokenRequestValidator>();

var jwtSigningKey = builder.Configuration["Jwt:SigningKey"]
    ?? Environment.GetEnvironmentVariable("JWT_SIGNING_KEY")
    ?? Environment.GetEnvironmentVariable("Jwt__SigningKey");

if (string.IsNullOrWhiteSpace(jwtSigningKey))
{
    if (!requireExplicitSecrets && isDevOrTesting)
    {
        jwtSigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        builder.Configuration["Jwt:SigningKey"] = jwtSigningKey;
    }
    else
    {
        throw new InvalidOperationException("Jwt:SigningKey is required in configuration or environment.");
    }
}
else
{
    builder.Configuration["Jwt:SigningKey"] = jwtSigningKey;
}

if (Encoding.UTF8.GetByteCount(jwtSigningKey) < 32)
{
    throw new InvalidOperationException("Jwt:SigningKey must be at least 256 bits (32 bytes) long.");
}

var seedDefaultPassword = builder.Configuration["Seed:DefaultPassword"]
    ?? Environment.GetEnvironmentVariable("SEED_DEFAULT_PASSWORD")
    ?? Environment.GetEnvironmentVariable("Seed__DefaultPassword");

if (!string.IsNullOrWhiteSpace(seedDefaultPassword))
{
    builder.Configuration["Seed:DefaultPassword"] = seedDefaultPassword;
}

bool isDemoSeedingActive = builder.Configuration.GetValue<bool?>("Database:SeedDemoData")
    ?? builder.Configuration.GetValue<bool?>("Seed:DemoData")
    ?? builder.Environment.IsDevelopment();

if (isDemoSeedingActive &&
    !builder.Environment.IsEnvironment("Testing") &&
    (requireExplicitSecrets || !builder.Environment.IsDevelopment()) &&
    string.IsNullOrWhiteSpace(seedDefaultPassword))
{
    throw new InvalidOperationException("Seed:DefaultPassword is required when demo seeding is enabled in shared environments.");
}

var jwtOptions = new JwtValidationOptions();
builder.Configuration.GetSection(JwtValidationOptions.SectionName).Bind(jwtOptions);
if (builder.Environment.IsProduction() && !builder.Configuration.GetValue<bool>("Jwt:AllowInsecureInProduction"))
{
    if (!jwtOptions.RequireHttpsMetadata)
    {
        throw new InvalidOperationException("Jwt:RequireHttpsMetadata must be true in Production.");
    }
    if (!jwtOptions.ValidateIssuer)
    {
        throw new InvalidOperationException("Jwt:ValidateIssuer must be true in Production.");
    }
    if (!jwtOptions.ValidateAudience)
    {
        throw new InvalidOperationException("Jwt:ValidateAudience must be true in Production.");
    }
}
if (jwtOptions.ValidateIssuer && string.IsNullOrWhiteSpace(jwtOptions.ValidIssuer))
{
    throw new InvalidOperationException("Jwt:ValidIssuer is required when Jwt:ValidateIssuer is true.");
}
if (jwtOptions.ValidateAudience && string.IsNullOrWhiteSpace(jwtOptions.ValidAudience))
{
    throw new InvalidOperationException("Jwt:ValidAudience is required when Jwt:ValidateAudience is true.");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = jwtOptions.RequireHttpsMetadata;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSigningKey)),
        ValidateIssuer = jwtOptions.ValidateIssuer,
        ValidIssuer = string.IsNullOrWhiteSpace(jwtOptions.ValidIssuer) ? null : jwtOptions.ValidIssuer.Trim(),
        ValidateAudience = jwtOptions.ValidateAudience,
        ValidAudience = string.IsNullOrWhiteSpace(jwtOptions.ValidAudience) ? null : jwtOptions.ValidAudience.Trim(),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

var configuredOrigins = (builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>())
    .Where(o => !string.IsNullOrWhiteSpace(o))
    .Select(o => o.Trim().TrimEnd('/'))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();

if ((requireExplicitSecrets || !isDevOrTesting) &&
    (configuredOrigins.Length == 0 || configuredOrigins.Any(o => o == "*")))
{
    throw new InvalidOperationException(
        "Cors:AllowedOrigins must configure explicit origins without wildcard '*' in shared environments.");
}

var allowedOrigins = configuredOrigins.Length > 0
    ? configuredOrigins
    : new[] { "http://localhost:5173", "http://localhost:3000", "http://127.0.0.1:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultCors", policy =>
    {
        if (!requireExplicitSecrets && isDevOrTesting)
        {
            policy.SetIsOriginAllowed(_ => true)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials()
                  .WithExposedHeaders("X-Correlation-Id", "X-Screen-Key", "Content-Disposition");
        }
        else
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials()
                  .WithExposedHeaders("X-Correlation-Id", "X-Screen-Key", "Content-Disposition");
        }
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/problem+json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            type = "https://tools.ietf.org/html/rfc6585#section-4",
            title = "Too Many Requests",
            status = StatusCodes.Status429TooManyRequests,
            detail = "Rate limit exceeded. Please retry after some time.",
            instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}"
        }, cancellationToken: token);
    };

    static RateLimitPartition<string> CreateIpFixedWindowPartition(HttpContext httpContext, int permitLimit)
    {
        var clientIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(clientIp, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitLimit,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
    }

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
        httpContext => CreateIpFixedWindowPartition(httpContext, 300));

    options.AddPolicy("AuthLimit", httpContext => CreateIpFixedWindowPartition(httpContext, 15));
    options.AddPolicy("telemetry", httpContext => CreateIpFixedWindowPartition(httpContext, 60));
    options.AddPolicy("fixed", httpContext => CreateIpFixedWindowPartition(httpContext, 300));
    options.AddPolicy("fixed-by-ip", httpContext => CreateIpFixedWindowPartition(httpContext, 300));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHostedService<Vortex.Api.HostedServices.DbModelWarmupHostedService>();

builder.AddVortexObservability();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Instance = $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
        var traceId = Activity.Current?.TraceId.ToString() ?? ctx.HttpContext.TraceIdentifier;
        ctx.ProblemDetails.Extensions["traceId"] = traceId;
    };
});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseExceptionHandler();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapVortexOpenApiDocument();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Vortex Cloud ERP API")
               .WithTheme(ScalarTheme.Mars)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    }).AllowAnonymous();
}

app.UseCors("DefaultCors");

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<PermissionEnforcementMiddleware>();
app.UseMiddleware<IdempotencyMiddleware>();

// Map all modular endpoints
app.MapVortexModularEndpoints();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/legacy"))
    {
        var cutoverService = context.RequestServices.GetRequiredService<ICutoverService>();
        if (await cutoverService.ShouldInterceptLegacyRouteAsync(context.RequestAborted))
        {
            context.Response.StatusCode = StatusCodes.Status410Gone;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                status = "LEGACY_DECOMMISSIONED",
                statusCode = 410,
                message = "El monolito ASP.NET Web Forms legacy ha sido retirado de producción de forma definitiva. Toda la operación se sirve 100% desde la arquitectura moderna .NET 8 y React 18 SPA.",
                modernSpaUrl = "/",
                decommissionedAtUtc = DateTime.UtcNow,
                activeArchitecture = "Clean Architecture .NET 8 + React 18 SPA",
                certifiedModules = new[] { "Flota y Despacho", "Talleres y Mantenimiento", "Almacenes y Compras", "Facturación y Carta Porte 3.1", "Capital Humano y Nómina" }
            });
            return;
        }
    }
    await next(context);
});

app.MapStorageEndpoints();
app.MapTelemetryEndpoints();
app.MapReverseProxy();

await app.InitializeDatabaseAsync();

app.Run();

public partial class Program { }
