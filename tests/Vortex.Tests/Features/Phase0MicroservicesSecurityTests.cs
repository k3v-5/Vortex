extern alias TelemetryMs;
extern alias TollsMs;
extern alias BankingMs;
extern alias FuelMs;
extern alias EdiMs;
extern alias MapsMs;
extern alias MessagingMs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BankingMs::Vortex.Integrations.Banking.Models;
using FluentAssertions;
using MapsMs::Vortex.Integrations.Maps.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using TelemetryMs::Vortex.Integrations.Telemetry.Models;
using Xunit;

namespace Vortex.Tests.Features;

public class Phase0MicroservicesSecurityTests
{
    private const string ConfiguredServiceKey = "VortexPhase0MicroserviceKey_2026!";

    private static WebApplicationFactory<TEntryPoint> CreateMicroserviceFactory<TEntryPoint>(string? serviceKey)
        where TEntryPoint : class
    {
        return new WebApplicationFactory<TEntryPoint>().WithWebHostBuilder(builder =>
        {
            builder.UseContentRoot(AppContext.BaseDirectory);
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["IntegrationService:ServiceKey"] = serviceKey ?? string.Empty
                });
            });
        });
    }

    private static async Task AssertFailClosedServiceKeyAndHeadersAsync<TEntryPoint>(
        HttpMethod method,
        string apiPath,
        string? tenantConflictPath = null)
        where TEntryPoint : class
    {
        await using var unconfiguredFactory = CreateMicroserviceFactory<TEntryPoint>(serviceKey: "");
        using var unconfiguredClient = unconfiguredFactory.CreateClient();
        using var unconfiguredReq = new HttpRequestMessage(method, apiPath);
        if (method == HttpMethod.Post)
            unconfiguredReq.Content = JsonContent.Create(new { });

        var unconfiguredResp = await unconfiguredClient.SendAsync(unconfiguredReq);
        unconfiguredResp.StatusCode.Should().Be(HttpStatusCode.ServiceUnavailable);
        unconfiguredResp.Headers.TryGetValues("X-Content-Type-Options", out var noSniff).Should().BeTrue();
        noSniff!.First().Should().Be("nosniff");
        unconfiguredResp.Headers.TryGetValues("X-Frame-Options", out var frameOpts).Should().BeTrue();
        frameOpts!.First().Should().Be("DENY");
        (await unconfiguredResp.Content.ReadAsStringAsync()).Should().Contain("SERVICE_KEY_NOT_CONFIGURED");

        await using var configuredFactory = CreateMicroserviceFactory<TEntryPoint>(ConfiguredServiceKey);
        using var client = configuredFactory.CreateClient();

        using var missingKeyReq = new HttpRequestMessage(method, apiPath);
        if (method == HttpMethod.Post)
            missingKeyReq.Content = JsonContent.Create(new { });
        var missingKeyResp = await client.SendAsync(missingKeyReq);
        missingKeyResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await missingKeyResp.Content.ReadAsStringAsync()).Should().Contain("UNAUTHORIZED_SERVICE_KEY");

        using var wrongKeyReq = new HttpRequestMessage(method, apiPath);
        wrongKeyReq.Headers.Add("X-Vortex-Service-Key", "wrong-service-key");
        if (method == HttpMethod.Post)
            wrongKeyReq.Content = JsonContent.Create(new { });
        var wrongKeyResp = await client.SendAsync(wrongKeyReq);
        wrongKeyResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        if (!string.IsNullOrWhiteSpace(tenantConflictPath))
        {
            using var mismatchReq = new HttpRequestMessage(HttpMethod.Get, tenantConflictPath);
            mismatchReq.Headers.Add("X-Vortex-Service-Key", ConfiguredServiceKey);
            mismatchReq.Headers.Add("X-Company-Id", "2");
            var mismatchResp = await client.SendAsync(mismatchReq);
            mismatchResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
            (await mismatchResp.Content.ReadAsStringAsync()).Should().Contain("TENANT_MISMATCH");
        }
    }

    [Fact]
    public Task Telemetry_EnforcesFailClosedServiceKeyAndTenantMatch() =>
        AssertFailClosedServiceKeyAndHeadersAsync<TelemetryMs::Program>(
            HttpMethod.Get,
            "/api/integrations/telemetry/positions/TRK-01?companyId=1",
            "/api/integrations/telemetry/positions/TRK-01?companyId=1");

    [Fact]
    public Task Tolls_EnforcesFailClosedServiceKeyAndTenantMatch() =>
        AssertFailClosedServiceKeyAndHeadersAsync<TollsMs::Program>(
            HttpMethod.Get,
            "/api/integrations/tolls/tags/TAG-01/balance?companyId=1",
            "/api/integrations/tolls/tags/TAG-01/balance?companyId=1");

    [Fact]
    public Task Fuel_EnforcesFailClosedServiceKeyAndTenantMatch() =>
        AssertFailClosedServiceKeyAndHeadersAsync<FuelMs::Program>(
            HttpMethod.Get,
            "/api/integrations/fuel/cards/CARD-01/balance?companyId=1",
            "/api/integrations/fuel/cards/CARD-01/balance?companyId=1");

    [Fact]
    public Task Edi_EnforcesFailClosedServiceKeyAndTenantMatch() =>
        AssertFailClosedServiceKeyAndHeadersAsync<EdiMs::Program>(
            HttpMethod.Get,
            "/api/integrations/edi/batches/BATCH-01/status?companyId=1",
            "/api/integrations/edi/batches/BATCH-01/status?companyId=1");

    [Fact]
    public Task Messaging_EnforcesFailClosedServiceKeyAndTenantMatch() =>
        AssertFailClosedServiceKeyAndHeadersAsync<MessagingMs::Program>(
            HttpMethod.Get,
            "/api/integrations/messaging/status/MSG-01?companyId=1",
            "/api/integrations/messaging/status/MSG-01?companyId=1");

    [Fact]
    public Task Banking_EnforcesFailClosedServiceKeyAndSecurityHeaders() =>
        AssertFailClosedServiceKeyAndHeadersAsync<BankingMs::Program>(
            HttpMethod.Post,
            "/api/integrations/banking/statements/parse");

    private static async Task AssertPostTenantMismatchAsync<TEntryPoint>(string apiPath, object body)
        where TEntryPoint : class
    {
        await using var factory = CreateMicroserviceFactory<TEntryPoint>(ConfiguredServiceKey);
        using var client = factory.CreateClient();
        using var req = new HttpRequestMessage(HttpMethod.Post, apiPath)
        {
            Content = JsonContent.Create(body)
        };
        req.Headers.Add("X-Vortex-Service-Key", ConfiguredServiceKey);
        req.Headers.Add("X-Company-Id", "2");

        var resp = await client.SendAsync(req);
        resp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await resp.Content.ReadAsStringAsync()).Should().Contain("TENANT_MISMATCH");
    }

    [Fact]
    public Task Banking_PostWithBodyAndHeaderCompanyMismatch_Returns403TenantMismatch() =>
        AssertPostTenantMismatchAsync<BankingMs::Program>(
            "/api/integrations/banking/statements/parse",
            new BankStatementParseRequest(1, "012", "0123456789", "CSV", "date,amount\n2026-01-01,100"));

    [Fact]
    public Task Maps_PostWithBodyAndHeaderCompanyMismatch_Returns403TenantMismatch() =>
        AssertPostTenantMismatchAsync<MapsMs::Program>(
            "/api/integrations/maps/route/calculate",
            new MapsRouteRequest(1, new MapsWaypointDto(25.68, -100.31), new MapsWaypointDto(19.43, -99.13)));

    [Fact]
    public Task Telemetry_PostWithBodyAndHeaderCompanyMismatch_Returns403TenantMismatch() =>
        AssertPostTenantMismatchAsync<TelemetryMs::Program>(
            "/api/integrations/telemetry/sync",
            new TelemetrySyncRequest(1, DateTime.UtcNow.AddHours(-1), DateTime.UtcNow));

    [Fact]
    public Task Maps_EnforcesFailClosedServiceKeyAndSecurityHeaders() =>
        AssertFailClosedServiceKeyAndHeadersAsync<MapsMs::Program>(
            HttpMethod.Post,
            "/api/integrations/maps/route/calculate");
}
