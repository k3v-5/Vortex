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
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01109CatalogEndpointsTests : IAsyncLifetime
{
    private const int TenantCompanyId = 1;
    private const int OtherCompanyId = 2;

    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01109CatalogEndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    [InlineData("/api/v1/billing/invoices/payment-types/legacy")]
    [InlineData("/api/v1/vendor-portal/evidence-types/legacy")]
    [InlineData("/api/v1/payroll/week-types/legacy")]
    [InlineData("/api/v1/workshop/service-types/legacy")]
    [InlineData("/api/v1/geographic-territory/soil-types/legacy")]
    [InlineData("/api/v1/fleet-taxonomy/vehicle-types/legacy")]
    public async Task D01109_GetEndpoints_ShouldEnforceStrictCompanyId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        var badResp = await _client.SendAsync(badReq);
        badResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId={TenantCompanyId}");
        okReq.Headers.Add("X-Company-Id", $"{TenantCompanyId}");
        var okResp = await _client.SendAsync(okReq);
        okResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01109_HttpRoundtrip_ShouldValidateCrudRulesConflictsAndTenantIsolation()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        // 1. FluentValidation 400 checks
        (await _client.PostAsJsonAsync(
            $"/api/v1/billing/invoices/payment-types/legacy?companyId={TenantCompanyId}",
            new SaveLegacyPaymentTypeRequest(0, TenantCompanyId, "", "Sin Clave")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync(
            $"/api/v1/fleet-taxonomy/vehicle-types/legacy?companyId={TenantCompanyId}",
            new SaveVehicleTypeCatalogLegacyRequest(0, TenantCompanyId, "VH01", "Camión", "INVALIDO")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // 2. Payment Type CRUD + Conflict + Tenant Isolation
        var payResp = await _client.PostAsJsonAsync(
            $"/api/v1/billing/invoices/payment-types/legacy?companyId={TenantCompanyId}",
            new SaveLegacyPaymentTypeRequest(0, TenantCompanyId, $"P{suffix}", $"Pago {suffix}", "PG", "03"));
        payResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var payDto = await payResp.Content.ReadFromJsonAsync<LegacyPaymentTypeDto>(JsonOptions);

        (await _client.PostAsJsonAsync(
            $"/api/v1/billing/invoices/payment-types/legacy?companyId={TenantCompanyId}",
            new SaveLegacyPaymentTypeRequest(0, TenantCompanyId, $"P{suffix}", "Duplicado")))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);

        (await _client.GetAsync($"/api/v1/billing/invoices/payment-types/legacy/{payDto!.Id}?companyId={OtherCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await _client.DeleteAsync($"/api/v1/billing/invoices/payment-types/legacy/{payDto.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Evidence Type + Week Type + Service Type HTTP CRUD
        var evResp = await _client.PostAsJsonAsync(
            $"/api/v1/vendor-portal/evidence-types/legacy?companyId={TenantCompanyId}",
            new SaveVendorEvidenceTypeLegacyRequest(0, TenantCompanyId, $"Evidencia {suffix}", "Documento sellado"));
        evResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var evDto = await evResp.Content.ReadFromJsonAsync<VendorEvidenceTypeLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/vendor-portal/evidence-types/legacy/{evDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var wkResp = await _client.PostAsJsonAsync(
            $"/api/v1/payroll/week-types/legacy?companyId={TenantCompanyId}",
            new SavePayrollWeekTypeLegacyRequest(0, TenantCompanyId, $"Semana {suffix}", "Operativa"));
        wkResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var wkDto = await wkResp.Content.ReadFromJsonAsync<PayrollWeekTypeLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/payroll/week-types/legacy/{wkDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var svResp = await _client.PostAsJsonAsync(
            $"/api/v1/workshop/service-types/legacy?companyId={TenantCompanyId}",
            new SaveServiceTypeCatalogLegacyRequest(0, TenantCompanyId, $"S{suffix}", $"Servicio {suffix}", "SUR"));
        svResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var svDto = await svResp.Content.ReadFromJsonAsync<ServiceTypeCatalogLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/workshop/service-types/legacy/{svDto!.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. Soil Type uppercase + linked-tire 409 block + unlink + delete
        var soilResp = await _client.PostAsJsonAsync(
            $"/api/v1/geographic-territory/soil-types/legacy?companyId={TenantCompanyId}",
            new SaveSoilTypeLegacyRequest(0, TenantCompanyId, $"suelo {suffix}"));
        soilResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var soilDto = await soilResp.Content.ReadFromJsonAsync<SoilTypeLegacyDto>(JsonOptions);
        soilDto!.Nombre.Should().Be($"SUELO {suffix}");

        int tireId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var tire = new TireAssetCatalogRecord
            {
                CompanyId = TenantCompanyId,
                ConsecutiveNumber = 8801,
                TireCode = $"LL-{suffix}",
                TireSeries = "S1",
                Month = "11",
                Year = "2026",
                SoilTerrainTypeId = soilDto.Id
            };
            db.TireAssetCatalogRecords.Add(tire);
            await db.SaveChangesAsync();
            tireId = tire.Id;
        }

        (await _client.DeleteAsync($"/api/v1/geographic-territory/soil-types/legacy/{soilDto.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var tire = await db.TireAssetCatalogRecords.FindAsync(tireId);
            tire!.IsDeleted = true;
            await db.SaveChangesAsync();
        }

        (await _client.DeleteAsync($"/api/v1/geographic-territory/soil-types/legacy/{soilDto.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 5. Vehicle Type global row 409 protection + company CRUD
        int globalVehId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var gv = new VehicleTypeCatalogRecord
            {
                CompanyId = null,
                Code = $"GL{suffix[..4]}",
                Name = $"GLOBAL {suffix}",
                SubType = "CON MOTOR",
                Status = "ACTIVO",
                CreatedBy = "SYSTEM"
            };
            db.VehicleTypeCatalogRecords.Add(gv);
            await db.SaveChangesAsync();
            globalVehId = gv.Id;
        }

        (await _client.DeleteAsync($"/api/v1/fleet-taxonomy/vehicle-types/legacy/{globalVehId}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);

        var vehResp = await _client.PostAsJsonAsync(
            $"/api/v1/fleet-taxonomy/vehicle-types/legacy?companyId={TenantCompanyId}",
            new SaveVehicleTypeCatalogLegacyRequest(0, TenantCompanyId, $"V{suffix}", $"Remolque {suffix}", "SIN MOTOR"));
        vehResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var vehDto = await vehResp.Content.ReadFromJsonAsync<VehicleTypeCatalogLegacyDto>(JsonOptions);
        vehDto!.IsEditable.Should().BeTrue();

        (await _client.GetAsync($"/api/v1/fleet-taxonomy/vehicle-types/legacy/{vehDto.Id}?companyId={OtherCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);

        (await _client.DeleteAsync($"/api/v1/fleet-taxonomy/vehicle-types/legacy/{vehDto.Id}?companyId={TenantCompanyId}"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
