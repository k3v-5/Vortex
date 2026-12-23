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
public class SubLotD01154EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01154EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet/units/trip-route-detail?companyId=1&bitacoraId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/deposit-returns?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/warehouse-returns/eligible-entries?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/corporate-governance/termination-uniform-returns?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/pneumatic-leak-diagnostics?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/adjuster-claim-dictamens?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L806ToL811_HttpEndpoints_ShouldValidateBadInputAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        // FluentValidation 400 checks
        var badDepositCancel = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/deposit-returns/cancel",
            new CancelClientDepositReturnsLegacyRequest(CompanyOne, Array.Empty<int>(), 0, DateTime.UtcNow, "admin"));
        badDepositCancel.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var badDictamen = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/adjuster-claim-dictamens",
            new UpsertInsuranceAdjusterDictamenLegacyRequest(
                CompanyOne, $"SIN-{suffix}", "BIT-1", "U-1", "Op", "Adj", "Ins", "Pol",
                DateTime.UtcNow, null, "INVALIDA", 100m, 0m, 0m, "ABIERTO", null, "admin"));
        badDictamen.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L806: Trip route detail
        var routeResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/trip-route-detail",
            new UpsertTripRouteDetailLegacyRequest(
                CompanyOne, 6010, $"VJ-{suffix}", 200m, 50m,
                new[] { new TripRouteDetailSegmentInputLegacyDto(1, "MTY-SALT", "CARGADO", 95m, false, 7) },
                new[] { new TripRouteDetailTollInputLegacyDto("MTY-SALT", "Caseta Autopista", 120m, false) },
                "admin"));
        routeResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L807: Client deposit return + cancel
        var depResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/deposit-returns",
            new UpsertClientDepositReturnLegacyRequest(CompanyOne, $"DEP-{suffix}", "Cliente E2E", DateTime.UtcNow, 4500m, "admin"));
        depResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var depDto = await depResp.Content.ReadFromJsonAsync<ClientDepositReturnLegacyDto>(JsonOptions);

        var cancelResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/deposit-returns/cancel",
            new CancelClientDepositReturnsLegacyRequest(CompanyOne, new[] { depDto!.Id }, 110501, DateTime.UtcNow, "admin"));
        cancelResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L808: Warehouse eligible entry + supplier return
        var entResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-returns/eligible-entries",
            new UpsertWarehouseEntryPendingReturnLegacyRequest(
                CompanyOne, 8801, 4401, "VTX180101AAA", "Proveedor E2E", $"P-{suffix}", "Balata",
                DateTime.UtcNow, 5m, 180m, "admin"));
        entResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var entDto = await entResp.Content.ReadFromJsonAsync<WarehouseEntryPendingReturnLegacyDto>(JsonOptions);

        var whRetResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/warehouse-returns",
            new SubmitWarehouseSupplierReturnLegacyRequest(
                CompanyOne, 777, 3000m, "Defecto fábrica", DateTime.UtcNow,
                new[] { new WarehouseSupplierReturnLineLegacyDto(entDto!.Id, 2m, 180m) }, "admin"));
        whRetResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L809: Termination uniform returns
        var uniResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/termination-uniform-returns",
            new UpsertEmployeeUniformTerminationReturnLegacyRequest(
                CompanyOne, $"EMP-{suffix}", "Empleado E2E", DateTime.UtcNow, "BOT-1", "Botas", 1, 0, 900m, true, "admin"));
        uniResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L810: Pneumatic leak diagnostics
        var leakResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/pneumatic-leak-diagnostics",
            new UpsertPneumaticAirLeakDiagnosticLegacyRequest(
                CompanyOne, $"FG-{suffix}", "U-300", "TRACTO_EJES", "Línea Aire", 90m, 75m, 5.5m, "DETECTADA", null, DateTime.UtcNow, "admin"));
        leakResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L811: Adjuster claim dictamen
        var claimResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/adjuster-claim-dictamens",
            new UpsertInsuranceAdjusterDictamenLegacyRequest(
                CompanyOne, $"SIN-{suffix}", $"BIT-{suffix}", "U-300", "Chofer E2E", "Ajustador E2E", "GNP", $"POL-{suffix}",
                DateTime.UtcNow, DateTime.UtcNow, "RESPONSABLE", 12000m, 2500m, 0m, "EN_DICTAMEN", "Caso prueba", "admin"));
        claimResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
