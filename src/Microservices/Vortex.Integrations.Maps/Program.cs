using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Maps.Models;
using Vortex.Integrations.Maps.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<IntegrationServiceOptions>(builder.Configuration.GetSection("IntegrationService"));
builder.Services.AddSingleton(_ => new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2) }));
builder.Services.AddSingleton<MapsProviderService>();

int? configuredRateLimit = builder.Configuration.GetValue<int?>("IntegrationService:RateLimitPerMinute");
int rateLimitPerMinute = configuredRateLimit is > 0 ? configuredRateLimit.Value : 600;

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            context.HttpContext.Response.Headers.RetryAfter = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);

        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            errorCode = "RATE_LIMIT_EXCEEDED",
            error = "Límite de solicitudes excedido. Intente nuevamente en un momento."
        }, cancellationToken: token);
    };

    options.AddPolicy("integrations", httpContext =>
    {
        var opts = httpContext.RequestServices.GetRequiredService<IOptionsMonitor<IntegrationServiceOptions>>().CurrentValue;
        string headerName = string.IsNullOrWhiteSpace(opts.ServiceKeyHeader) ? "X-Vortex-Service-Key" : opts.ServiceKeyHeader;
        string rawKey = httpContext.Request.Headers[headerName].FirstOrDefault() ?? string.Empty;
        string keyFingerprint = string.IsNullOrWhiteSpace(rawKey)
            ? "anon"
            : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawKey)))[..16];
        string ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter($"{keyFingerprint}:{ip}", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = rateLimitPerMinute,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });
});

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";

    var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(correlationId))
        correlationId = Guid.NewGuid().ToString("N");
    context.Response.Headers["X-Correlation-Id"] = correlationId;

    if (context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
    {
        var opts = context.RequestServices.GetRequiredService<IOptionsMonitor<IntegrationServiceOptions>>().CurrentValue;
        if (string.IsNullOrWhiteSpace(opts.ServiceKey))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new { errorCode = "SERVICE_KEY_NOT_CONFIGURED", error = "IntegrationService:ServiceKey no configurada; acceso denegado." });
            return;
        }

        string headerName = string.IsNullOrWhiteSpace(opts.ServiceKeyHeader) ? "X-Vortex-Service-Key" : opts.ServiceKeyHeader;
        string provided = context.Request.Headers[headerName].FirstOrDefault() ?? string.Empty;
        if (!FixedTimeEquals(provided, opts.ServiceKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { errorCode = "UNAUTHORIZED_SERVICE_KEY", error = "Service key inválida o ausente." });
            return;
        }
    }

    await next();
});

app.UseRateLimiter();

app.MapGet("/health", (IOptionsMonitor<IntegrationServiceOptions> opts) => Results.Ok(new
{
    status = "Healthy",
    service = opts.CurrentValue.ServiceName,
    mode = opts.CurrentValue.Mode,
    supportedProviders = MapsProviderService.SupportedProviders
}));

app.MapPost("/api/integrations/maps/route/calculate", async (HttpContext ctx, MapsRouteRequest request, MapsProviderService svc, CancellationToken ct) =>
{
    var tenantErr = ValidatePostTenant(ctx, request.CompanyId);
    if (tenantErr is not null)
        return tenantErr;

    var err = MapsProviderService.ValidateRoute(request);
    if (err is not null)
        return Results.BadRequest(new { errorCode = "VALIDATION_ERROR", error = err });

    var (code, body) = await svc.CalculateRouteAsync(request, ct);
    return Results.Json(body, statusCode: code);
}).RequireRateLimiting("integrations");

app.MapPost("/api/integrations/maps/geocode/reverse", async (HttpContext ctx, MapsReverseGeocodeRequest request, MapsProviderService svc, CancellationToken ct) =>
{
    var tenantErr = ValidatePostTenant(ctx, request.CompanyId);
    if (tenantErr is not null)
        return tenantErr;

    var err = MapsProviderService.ValidateReverseGeocode(request);
    if (err is not null)
        return Results.BadRequest(new { errorCode = "VALIDATION_ERROR", error = err });

    var (code, body) = await svc.ReverseGeocodeAsync(request, ct);
    return Results.Json(body, statusCode: code);
}).RequireRateLimiting("integrations");

app.MapPost("/api/integrations/maps/tolls/estimate", async (HttpContext ctx, MapsTollEstimateRequest request, MapsProviderService svc, CancellationToken ct) =>
{
    var tenantErr = ValidatePostTenant(ctx, request.CompanyId);
    if (tenantErr is not null)
        return tenantErr;

    var err = MapsProviderService.ValidateTolls(request);
    if (err is not null)
        return Results.BadRequest(new { errorCode = "VALIDATION_ERROR", error = err });

    var (code, body) = await svc.EstimateTollsAsync(request, ct);
    return Results.Json(body, statusCode: code);
}).RequireRateLimiting("integrations");

app.Run();

static IResult? ValidatePostTenant(HttpContext ctx, int requestCompanyId)
{
    if (requestCompanyId <= 0)
        return Results.BadRequest(new { errorCode = "VALIDATION_ERROR", error = "CompanyId debe ser mayor a cero." });

    if (ctx.Request.Headers.TryGetValue("X-Company-Id", out var headerValues))
    {
        if (headerValues.Count != 1
            || !int.TryParse(headerValues[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var headerCompanyId)
            || headerCompanyId <= 0
            || headerCompanyId != requestCompanyId)
        {
            return Results.Json(
                new { errorCode = "TENANT_MISMATCH", error = "CompanyId y X-Company-Id no coinciden." },
                statusCode: StatusCodes.Status403Forbidden);
        }
    }

    return null;
}

static bool FixedTimeEquals(string a, string b)
{
    var left = SHA256.HashData(Encoding.UTF8.GetBytes(a));
    var right = SHA256.HashData(Encoding.UTF8.GetBytes(b));
    return CryptographicOperations.FixedTimeEquals(left, right);
}

public partial class Program { }
