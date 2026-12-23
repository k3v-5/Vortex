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
public class SubLotD01164EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01164EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.Timeout = TimeSpan.FromMinutes(3);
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
        anon.Timeout = TimeSpan.FromMinutes(3);

        (await anon.GetAsync("/api/v1/workshop/trailer-air-brake-inspections?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/checklist-inspection-summaries?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/pretrip-followup-orders?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/reefer-thermograph-inventory?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/yard-uniform-inventory?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-product-kardex?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L866ToL871_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // L866: Trailer air brakes
        (await _client.PostAsJsonAsync("/api/v1/workshop/trailer-air-brake-inspections",
            new UpsertTrailerAirBrakeInspectionLegacyRequest(0, CompanyOne, $"FA-{suffix}", $"R-{suffix}", DateTime.UtcNow, "ING. TORRES", 36m, 37m, 10m, 10m, 0.5m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L867: Checklist physical/mechanical
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/checklist-inspection-summaries",
            new UpsertChecklistInspectionSummaryLegacyRequest(0, CompanyOne, $"CHK-{suffix}", $"U-{suffix}", "CARLOS", "ING. TORRES", DateTime.UtcNow, 18, 0, "Todo OK", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L868: Pre-trip inspection follow-up order
        var ptResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/pretrip-followup-orders",
            new UpsertPreTripInspectionFollowUpLegacyRequest(0, CompanyOne, 501, $"U-{suffix}", 12, 34, "", "Fuga", "admin"));
        ptResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ptDto = await ptResp.Content.ReadFromJsonAsync<PreTripInspectionFollowUpOrderLegacyDto>(JsonOptions);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/pretrip-followup-orders/generate-order",
            new GeneratePreTripMaintenanceOrderLegacyRequest(CompanyOne, ptDto!.Id, new List<string>(), "admin")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync("/api/v1/fleet/units/pretrip-followup-orders/generate-order",
            new GeneratePreTripMaintenanceOrderLegacyRequest(CompanyOne, ptDto.Id, new List<string> { "SUSPENSION" }, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L869: Reefer inventory
        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/reefer-thermograph-inventory",
            new UpsertReeferThermographInventoryLegacyRequest(0, CompanyOne, $"RF-{suffix}", $"SN-{suffix}", "CARRIER", "X4-7300", $"R-{suffix}", 1, 900m, 190m, "OPERATIVO", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L870: Yard uniforms
        (await _client.PostAsJsonAsync("/api/v1/executive-bi/yard-uniform-inventory",
            new UpsertYardUniformInventoryLegacyRequest(0, CompanyOne, $"UNI-{suffix}", "Casco Blanco", "EPP", "STPS", "Patio Sur", 4m, 8m, 150m, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L871: Warehouse Kardex
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/warehouse-product-kardex",
            new RecordWarehouseProductKardexLegacyRequest(CompanyOne, 5, "Almacen Sur", 99, $"PRD-{suffix}", "Bujia", "ENTRADA", DateTime.UtcNow, 10m, 5m, 80m, $"OC-{suffix}", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
