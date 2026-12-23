using System;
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
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01111EndpointsTests : IAsyncLifetime
{
    private const int TenantCompanyId = 1;
    private const int OtherCompanyId = 2;

    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01111EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            CompanyId = TenantCompanyId
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/fleet-accessories/legacy/unit-accessories")]
    [InlineData("/api/v1/operations-compliance/legacy/measurement-units")]
    [InlineData("/api/v1/fleet-teams/foreign-units/legacy")]
    [InlineData("/api/v1/ecm-telematics/legacy/external-gps/satellites")]
    [InlineData("/api/v1/fleet/units/legacy/expense-policies")]
    [InlineData("/api/v1/fleet/units/legacy/expense-policies/history")]
    [InlineData("/api/v1/fleet/units/legacy/toll-cards?unitId=1")]
    [InlineData("/api/v1/fleet/units/legacy/additional-insurances?unitId=1")]
    [InlineData("/api/v1/fleet/units/legacy/gps-details?unitId=1")]
    [InlineData("/api/v1/fleet/units/legacy/sat-cargo-products?unitId=1")]
    [InlineData("/api/v1/fleet/units/legacy/performance-rates?unitId=1")]
    public async Task D01111_GetEndpoints_ShouldEnforceStrictCompanyId_AndReturn200WhenValid(string basePath)
    {
        var sep = basePath.Contains('?') ? "&" : "?";

        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}{sep}companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        var badResp = await _client.SendAsync(badReq);
        badResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}{sep}companyId={TenantCompanyId}");
        okReq.Headers.Add("X-Company-Id", $"{TenantCompanyId}");
        var okResp = await _client.SendAsync(okReq);
        okResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01111_HttpRoundtrip_ShouldValidateCrudConflictsAndTenantIsolation()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        int seededUnitId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var unit = new Unit
            {
                CompanyId = TenantCompanyId,
                EconomicNumber = $"TR-{suffix}",
                Vin = $"VIN{suffix}D01111",
                Plate = $"P-{suffix}",
                Brand = "KENWORTH",
                ModelYear = 2024,
                UnitType = "TRACTOCAMION",
                Status = "DISPONIBLE"
            };
            db.Units.Add(unit);
            await db.SaveChangesAsync();
            seededUnitId = unit.Id;
        }

        // 1. Measurement Unit (FluentValidation + CRUD + Tenant Isolation)
        (await _client.PostAsJsonAsync(
            $"/api/v1/operations-compliance/legacy/measurement-units?companyId={TenantCompanyId}",
            new SaveLegacyMeasurementUnitRequest(0, TenantCompanyId, "", "Sin codigo")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var muResp = await _client.PostAsJsonAsync(
            $"/api/v1/operations-compliance/legacy/measurement-units?companyId={TenantCompanyId}",
            new SaveLegacyMeasurementUnitRequest(0, TenantCompanyId, $"U{suffix[..4]}", $"Unidad {suffix}"));
        muResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var muDto = await muResp.Content.ReadFromJsonAsync<LegacyMeasurementUnitDto>(JsonOptions);

        (await _client.GetAsync($"/api/v1/operations-compliance/legacy/measurement-units/{muDto!.Id}?companyId={OtherCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await _client.DeleteAsync($"/api/v1/operations-compliance/legacy/measurement-units/{muDto.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Foreign Unit HTTP CRUD + Conflict
        var fuResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet-teams/foreign-units/legacy?companyId={TenantCompanyId}",
            new SaveForeignUnitLegacyRequest(0, TenantCompanyId, null, $"FU-{suffix}", 1, "UTILITY", "3000R", "2024",
                $"VINFU{suffix}", $"TX-{suffix}", "CAJA SECA", "53 PIES", "53", 5m, "TX", 1, "USA CARRIER", "C2R2"));
        fuResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var fuDto = await fuResp.Content.ReadFromJsonAsync<ForeignUnitLegacyDto>(JsonOptions);

        (await _client.PostAsJsonAsync(
            $"/api/v1/fleet-teams/foreign-units/legacy?companyId={TenantCompanyId}",
            new SaveForeignUnitLegacyRequest(0, TenantCompanyId, null, $"FU-{suffix}", 1, "UTILITY", "3000R", "2024",
                $"VINFU{suffix}", $"TX-{suffix}", "CAJA SECA", "53 PIES", "53", 5m, "TX", 1, "USA CARRIER", "C2R2")))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);

        (await _client.DeleteAsync($"/api/v1/fleet-teams/foreign-units/legacy/{fuDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Unit Accessories Stage HTTP Workflow
        var accResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet-accessories/legacy/unit-accessories?companyId={TenantCompanyId}",
            new SaveUnitAccessoryAssignmentRequest(
                0, TenantCompanyId, null, seededUnitId, null, 1, 2, null, DateTime.UtcNow, "PRESTAMO", null, null,
                [new SaveUnitAccessoryItemInput(0, 10, $"ART-{suffix}", "Lona", 1, 2, 0, 0, 0)]));
        accResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var accDto = await accResp.Content.ReadFromJsonAsync<UnitAccessoryAssignmentHeaderDto>(JsonOptions);

        (await _client.PostAsJsonAsync(
            $"/api/v1/fleet-accessories/legacy/unit-accessories/process?companyId={TenantCompanyId}",
            new ProcessUnitAccessoryStageRequest(accDto!.Id, TenantCompanyId, "GuardaPrimerAsignacion",
                [new SaveUnitAccessoryItemInput(accDto.Items[0].Id, 10, $"ART-{suffix}", "Lona", 1, 2, 0, 0, 0)])))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.GetAsync($"/api/v1/fleet-accessories/legacy/unit-accessories/{accDto.Id}/history?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. External GPS + Workshop + Unit Expense Policy HTTP Roundtrip
        var gpsResp = await _client.PostAsJsonAsync(
            $"/api/v1/ecm-telematics/legacy/external-gps?companyId={TenantCompanyId}",
            new SaveUnitExternalGpsLinkRequest(TenantCompanyId, seededUnitId, $"COP-{suffix}"));
        gpsResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var polResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet/units/legacy/expense-policies?companyId={TenantCompanyId}",
            new SaveUnitTravelExpensePolicyRequest(TenantCompanyId, seededUnitId, 1, "Norte", $"FC-{suffix}", $"TG-{suffix}", 700m, 1200m, 8000m, 300m, "HTTP Policy"));
        polResp.StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.GetAsync($"/api/v1/fleet/units/legacy/expense-policies/unit/{seededUnitId}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
