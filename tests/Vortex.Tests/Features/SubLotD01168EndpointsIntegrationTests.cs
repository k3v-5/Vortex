using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01168EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01168EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
        }

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = CompanyOne
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/dealers-map?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/localities-map?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/pre-bitacora-route-legs?companyId=1&preBitacoraId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/pre-bitacora-ferry-tickets?companyId=1&preBitacoraId=1&tripReference=V1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/sat-voucher-metadata?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/kpi-metrics-catalog?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L890ToL895_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/kpi-metrics-catalog",
            new SaveExecutiveKpiMetricTargetLegacyRequest(0, CompanyOne, $"KPI-{suffix}", 2026, 2, 100m, 31, 20, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/dealers-map",
            new UpsertDealerNetworkGeoMapLegacyRequest(CompanyOne, $"DL-{suffix}", $"Distribuidor {suffix}", "Saltillo", 25.4m, -100.9m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/commercial-agreements-pricing/dealers-map?companyId=1&search={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/localities-map",
            new UpsertLocalityGeoMapLegacyRequest(CompanyOne, $"LOC-{suffix}", $"Localidad {suffix}", "Coahuila", "25000", "HUB", 25.42m, -101.0m, true, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/localities-map?companyId=1&filter={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/pre-bitacora-route-legs",
            new AddPreBitacoraRouteSegmentLegacyRequest(CompanyOne, 912, 1, $"SG-{suffix}", "MTY", "NLD", "CARGADO", 220m, 550m, 400m, true, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/fleet/units/pre-bitacora-route-legs?companyId=1&preBitacoraId=912"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/pre-bitacora-ferry-tickets",
            new SavePreBitacoraFerryTicketLegacyRequest(CompanyOne, 912, $"VJ-{suffix}", $"FER-{suffix}", "Observacion ferry", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/corporate-governance/pre-bitacora-ferry-tickets?companyId=1&preBitacoraId=912&tripReference=VJ-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/sat-voucher-metadata",
            new UpsertSatDownloadedVoucherMetadataLegacyRequest(CompanyOne, $"UUID-{suffix}", "AAA010101AA1", $"Emisor {suffix}", "BBB020202BB2", DateTime.UtcNow, 9800m, "I", "VIGENTE", null, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/executive-bi/sat-voucher-metadata?companyId=1&filter={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/kpi-metrics-catalog",
            new SaveExecutiveKpiMetricTargetLegacyRequest(0, CompanyOne, $"Meta-{suffix}", 2026, 3, 50000m, 31, 22, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/executive-bi/kpi-metrics-catalog?companyId=1&concept={suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
