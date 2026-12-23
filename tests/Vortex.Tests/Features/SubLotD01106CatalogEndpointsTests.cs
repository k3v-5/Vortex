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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01106CatalogEndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01106CatalogEndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            CompanyId = 1
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/fleet-taxonomy/legacy/cargo-types")]
    [InlineData("/api/v1/trip-costs/legacy/closure-types")]
    [InlineData("/api/v1/it-assets/legacy/computer-types")]
    [InlineData("/api/v1/trip-incidents/legacy/traffic-incident-types")]
    [InlineData("/api/v1/fleet-maintenance/legacy/operations-incident-types")]
    [InlineData("/api/v1/tire-lifecycle/legacy/tire-usage-types")]
    public async Task D01106_GetEndpoints_ShouldEnforceStrictCompanyId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        var badResp = await _client.SendAsync(badReq);
        var badBody = await badResp.Content.ReadAsStringAsync();
        badResp.StatusCode.Should().Be(HttpStatusCode.BadRequest, $"Body for {basePath}: {badBody}");

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        var okResp = await _client.SendAsync(okReq);
        var okBody = await okResp.Content.ReadAsStringAsync();
        okResp.StatusCode.Should().Be(HttpStatusCode.OK, $"Body for {basePath}: {okBody}");
    }

    [Fact]
    public async Task D01106_HttpRoundtrip_ShouldValidateCrudIsolateTenantAndEnforceTireUsageLinkGuard()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        var badCargo = await _client.PostAsJsonAsync(
            "/api/v1/fleet-taxonomy/legacy/cargo-types?companyId=1",
            new SaveCargoTypeLegacyRequest(null, 1, ""));
        badCargo.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var cargoResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet-taxonomy/legacy/cargo-types?companyId=1",
            new SaveCargoTypeLegacyRequest(null, 1, $"Carga-{suffix}", null, "78101802"));
        cargoResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cargo = await cargoResp.Content.ReadFromJsonAsync<CargoTypeLegacyDto>(JsonOptions);
        cargo!.Id.Should().BeGreaterThan(0);

        (await _client.GetAsync($"/api/v1/fleet-taxonomy/legacy/cargo-types/{cargo.Id}?companyId=2"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);

        var closureResp = await _client.PostAsJsonAsync(
            "/api/v1/trip-costs/legacy/closure-types?companyId=1",
            new SaveTripClosureTypeLegacyRequest(null, 1, $"Cierre-{suffix}", null, "Desc", true, false));
        closureResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var closure = await closureResp.Content.ReadFromJsonAsync<TripClosureTypeLegacyDto>(JsonOptions);

        var compResp = await _client.PostAsJsonAsync(
            "/api/v1/it-assets/legacy/computer-types?companyId=1",
            new SaveComputerEquipmentTypeLegacyRequest(null, 1, $"servidor-{suffix}"));
        compResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var comp = await compResp.Content.ReadFromJsonAsync<ComputerEquipmentTypeLegacyDto>(JsonOptions);
        comp!.Descripcion.Should().Be($"SERVIDOR-{suffix}");

        var trafficResp = await _client.PostAsJsonAsync(
            "/api/v1/trip-incidents/legacy/traffic-incident-types?companyId=1",
            new SaveTrafficIncidentTypeLegacyRequest(null, 1, $"IncTraf-{suffix}", "Demora carretera"));
        trafficResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var traffic = await trafficResp.Content.ReadFromJsonAsync<TrafficIncidentTypeLegacyDto>(JsonOptions);

        var opsResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet-maintenance/legacy/operations-incident-types?companyId=1",
            new SaveOperationsIncidentTypeLegacyRequest(null, 1, $"OP-{suffix}", $"IncOp-{suffix}", "Falla motor"));
        opsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ops = await opsResp.Content.ReadFromJsonAsync<OperationsIncidentTypeLegacyDto>(JsonOptions);

        var tireUsageResp = await _client.PostAsJsonAsync(
            "/api/v1/tire-lifecycle/legacy/tire-usage-types?companyId=1",
            new SaveTireUsageTypeLegacyRequest(null, 1, $"Traccion-{suffix}", "Eje motriz"));
        tireUsageResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tireUsage = await tireUsageResp.Content.ReadFromJsonAsync<TireUsageTypeLegacyDto>(JsonOptions);

        var filteredUsage = await _client.GetFromJsonAsync<List<TireUsageTypeLegacyDto>>(
            $"/api/v1/tire-lifecycle/legacy/tire-usage-types?companyId=1&id={tireUsage!.Id}&nombre={suffix}",
            JsonOptions);
        filteredUsage.Should().ContainSingle(u => u.Id == tireUsage.Id);

        (await _client.DeleteAsync($"/api/v1/fleet-taxonomy/legacy/cargo-types/{cargo.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/trip-costs/legacy/closure-types/{closure!.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/it-assets/legacy/computer-types/{comp.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/trip-incidents/legacy/traffic-incident-types/{traffic!.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/fleet-maintenance/legacy/operations-incident-types/{ops!.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.TireAssetCatalogRecords.Add(new TireAssetCatalogRecord
            {
                CompanyId = 1,
                TireCode = $"TC-{suffix}",
                TireSeries = $"SER-{suffix}",
                UsageTypeId = tireUsage.Id
            });
            await db.SaveChangesAsync();
        }

        var blockedUsageDelete = await _client.DeleteAsync(
            $"/api/v1/tire-lifecycle/legacy/tire-usage-types/{tireUsage.Id}?companyId=1");
        blockedUsageDelete.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}
