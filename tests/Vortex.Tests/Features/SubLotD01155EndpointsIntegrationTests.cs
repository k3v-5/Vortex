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
public class SubLotD01155EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01155EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/executive-bi/uva-dictamens?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fuel-diesel/yard-dispensers/audits?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync("/api/v1/executive-bi/trip-dispersion-orders/query", new TripDispersionOrderFilterLegacyRequest(1)))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/trailer-availability-monitoring?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/tractor-availability-monitoring?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/yard-availability?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L812ToL817_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var badAssign = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/trip-dispersion-orders/assign-carrier",
            new AssignCarrierToDispersionOrdersLegacyRequest(CompanyOne, 0, "Prov", [], "admin"));
        badAssign.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var uvaPost = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/uva-dictamens",
            new UpsertUvaVerificationDictamenLegacyRequest(
                CompanyOne, $"INSP-{suffix}", $"TR-{suffix}", $"UVA-{suffix}", "CENTRO SICT", $"HOL-{suffix}",
                DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddMonths(6), "APROBADO", "FISICO_MECANICA", "Ing. Diaz", null, "admin"));
        uvaPost.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/executive-bi/uva-dictamens?companyId=1&hologramNumber=HOL-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var fuelPost = await _client.PostAsJsonAsync(
            "/api/v1/fuel-diesel/yard-dispensers/audits",
            new RegisterYardFuelDispenserAuditLegacyRequest(
                CompanyOne, $"DISP-{suffix}", "TK-01", "B-01", $"TR-{suffix}", "Carlos Ruiz",
                DateTime.UtcNow, 120m, 10360m, 10355m, 10000m, 2.8m, "admin"));
        fuelPost.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fuel-diesel/yard-dispensers/audits?companyId=1&economicNumber=TR-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var orderResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/trip-dispersion-orders",
            new UpsertTripDispersionOrderLegacyRequest(
                CompanyOne, 9501, $"SUAT-{suffix}", "CONVENIO SUR", "FORANEO", 14200m, 1, "MTY", "QRO", DateTime.UtcNow, 48, null, "admin"));
        orderResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var assignResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/trip-dispersion-orders/assign-carrier",
            new AssignCarrierToDispersionOrdersLegacyRequest(
                CompanyOne, 88, "Permisionario Sur", [new TripDispersionOrderPowerUnitItemLegacyDto(9501, 12, "TR-12")], "admin"));
        assignResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/executive-bi/trip-dispersion-orders/9501/suat-payload?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var monPost = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/availability-monitoring",
            new UpsertFleetUnitMonitoringLegacyRequest(
                CompanyOne, 5, "CAJAS 53", "REMOLQUE", "SECA", $"REM-{suffix}", null, "ACME", null, "MTY", "NLD",
                DateTime.UtcNow, null, "#E0F7FA", "EN PATIO", "admin"));
        monPost.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/fleet/units/trailer-availability-monitoring?companyId=1&unitGroupId=5"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var availZones = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/yard-availability/zones-batch",
            new UpdateUnitAvailabilityZonesBatchLegacyRequest(
                CompanyOne, [$"TR-{suffix}"], DateTime.UtcNow.Date, "ZONA A", false, "Coord. Test", "admin"));
        availZones.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fleet/units/yard-availability?companyId=1&unitNumber=TR-{suffix}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
