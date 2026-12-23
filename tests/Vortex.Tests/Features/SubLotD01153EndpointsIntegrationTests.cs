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
public class SubLotD01153EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01153EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();

        (await anon.GetAsync("/api/v1/corporate-governance/assignment-details?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/auxiliary-ledger-detail?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/savings-fund-schedule?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/voucher-origin-detail?companyId=1&originSystem=FACT.%20PROV"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fuel-diesel/reefer-efficiency-detail?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/petty-cash-replenishments?companyId=1&replenishmentFolio=REP-1&excludeEliminated=true"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L800ToL805_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badSavings = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/savings-fund-schedule",
            new CalculateSavingsFundAmortizationLegacyRequest(CompanyOne, $"E-{suffix}", "Operador", "SEMANAL", 3000m, 5000m, 10m, 4, DateTime.UtcNow, "admin"));
        badSavings.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badOrigin = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/voucher-origin-detail",
            new UpsertVoucherOriginDrilldownLegacyRequest(CompanyOne, "INVALIDO", 1, null, "F-1", "1100", "B1", "Ben", DateTime.UtcNow, "ACTIVA", null, null, null, 100m, 0m, false, null, null, "admin"));
        badOrigin.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L800: Trip assignment detail
        var tripResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/assignment-details",
            new UpsertTripAssignmentDetailLegacyRequest(
                CompanyOne, $"TR-{suffix}", "U-10", null, "LOGISTICA", "R-1", null, "PEDRO", 1500m,
                null, 0m, 3000m, DateTime.UtcNow, DateTime.UtcNow.AddHours(8), false, null, null,
                new[] { new TripAssignmentSegmentInputLegacyDto(1, 1, "QRO-GDL", "CARGADO", 320m, false) },
                new[] { new TripAssignmentTollBoothInputLegacyDto(90, "Salamanca", 280m, null) },
                "admin"));
        tripResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L801: Auxiliary ledger detail
        var auxResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/auxiliary-ledger-detail",
            new UpsertAuxiliaryAccountingLedgerEntryLegacyRequest(
                CompanyOne, "1105-002", "CAJA GENERAL", $"P-{suffix}", "DIARIO", "VIGENTE", "DEP. CAJA",
                "BENEF", "REF-1", "CONCEPTO", DateTime.UtcNow, 800m, 200m, null, null, 1, "admin"));
        auxResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L802: Savings fund schedule
        var savResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/savings-fund-schedule",
            new CalculateSavingsFundAmortizationLegacyRequest(
                CompanyOne, $"E-{suffix}", "Operador Prueba", "QUINCENAL", 8000m, 4000m, 5m, 2, DateTime.UtcNow, "admin"));
        savResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L803: Voucher origin detail
        var originResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/voucher-origin-detail",
            new UpsertVoucherOriginDrilldownLegacyRequest(
                CompanyOne, "DEP. LIQ", 55, 700, $"F-{suffix}", "1105-002", "B-9", "OPERADOR B",
                DateTime.UtcNow, "PAGADO", null, null, DateTime.UtcNow, 2100m, 2100m, true, 12, null, "admin"));
        originResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L804: Reefer efficiency detail query
        var thermoResp = await _client.GetAsync($"/api/v1/fuel-diesel/reefer-efficiency-detail?companyId={CompanyOne}");
        thermoResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L805: Petty cash replenishment
        var repResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/petty-cash-replenishments",
            new UpsertPettyCashReplenishmentMovementLegacyRequest(
                CompanyOne, $"REP-{suffix}", "CAJA SUR", 1, DateTime.UtcNow, 1500m, 650m,
                "MARIO", "COMPROBADO", "FACTURA", $"CFDI-{suffix}", "PROVEEDOR Z", "Caseta", 3, 4, "admin"));
        repResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
