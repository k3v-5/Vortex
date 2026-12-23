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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01107CatalogEndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01107CatalogEndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    [InlineData("/api/v1/commercial-channels/return-types/legacy")]
    [InlineData("/api/v1/corporate-governance/company-group-types/legacy")]
    [InlineData("/api/v1/payroll-incidents/incident-types/legacy")]
    [InlineData("/api/v1/payroll-incidents/incident-types/legacy/rule-status")]
    [InlineData("/api/v1/trip-incidents/client-incident-types/legacy")]
    [InlineData("/api/v1/tire-lifecycle/legacy/tire-types")]
    [InlineData("/api/v1/trip-transit-audit/movement-types/legacy")]
    public async Task D01107_GetEndpoints_ShouldEnforceStrictCompanyId_AndReturn200WhenValid(string basePath)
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
    public async Task D01107_HttpRoundtrip_ShouldValidateCrudIsolateTenantAndEnforceGuards()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        // 1. Validation failures -> 400
        (await _client.PostAsJsonAsync(
            "/api/v1/commercial-channels/return-types/legacy?companyId=1",
            new SaveReturnTypeCatalogLegacyRequest(0, 1, "")))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync(
            "/api/v1/tire-lifecycle/legacy/tire-types?companyId=1",
            new SaveTireTypeCatalogLegacyRequest(0, 1, "Bridgestone", "R283", "11R22.5", 35, 150000m)))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.PostAsJsonAsync(
            "/api/v1/trip-transit-audit/movement-types/legacy?companyId=1",
            new SaveTripMovementTypeLegacyRequest(0, 1, "Movimiento", -1m)))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // 2. Return Types CRUD + duplicate 409 + cross-tenant 404
        var retResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-channels/return-types/legacy?companyId=1",
            new SaveReturnTypeCatalogLegacyRequest(0, 1, $"dev-{suffix}", null, "COMERCIAL", true, false));
        retResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var retDto = await retResp.Content.ReadFromJsonAsync<ReturnTypeCatalogLegacyDto>(JsonOptions);
        retDto!.Nombre.Should().Be($"DEV-{suffix}");

        (await _client.GetAsync($"/api/v1/commercial-channels/return-types/legacy/{retDto.Id}?companyId=2"))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.PostAsJsonAsync(
            "/api/v1/commercial-channels/return-types/legacy?companyId=1",
            new SaveReturnTypeCatalogLegacyRequest(0, 1, $"DEV-{suffix}")))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await _client.DeleteAsync($"/api/v1/commercial-channels/return-types/legacy/{retDto.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Company Group Types + delete guard
        var grpResp = await _client.PostAsJsonAsync(
            "/api/v1/corporate-governance/company-group-types/legacy?companyId=1",
            new SaveCompanyGroupTypeLegacyRequest(0, 1, $"grp-{suffix}", "Descripcion grupo"));
        grpResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var grpDto = await grpResp.Content.ReadFromJsonAsync<CompanyGroupTypeLegacyDto>(JsonOptions);

        // 4. Enable HACE_DEVOLUCIONES dynamically via DB + save Payroll Incident Type
        using (var scope = _factory.Services.CreateScope())
        {
            const int tenantCompanyId = 1;
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var existingRule = await db.WorkflowActiveValidationRules
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => r.CompanyId == tenantCompanyId && r.ValidationRuleCode == "HACE_DEVOLUCIONES");
            if (existingRule is null)
            {
                db.WorkflowActiveValidationRules.Add(new WorkflowActiveValidationRule
                {
                    CompanyId = 1,
                    WorkflowArea = "NOMINA",
                    ValidationRuleCode = "HACE_DEVOLUCIONES",
                    ValidationRuleName = "Habilita devoluciones en incidencias",
                    IsActiveForCompany = true
                });
            }
            else
            {
                existingRule.IsDeleted = false;
                existingRule.IsActiveForCompany = true;
            }
            await db.SaveChangesAsync();
        }

        var ruleStatus = await _client.GetFromJsonAsync<PayrollIncidentTypeRuleStatusDto>(
            "/api/v1/payroll-incidents/incident-types/legacy/rule-status?companyId=1", JsonOptions);
        ruleStatus!.AllowsReturnGeneration.Should().BeTrue();

        var incResp = await _client.PostAsJsonAsync(
            "/api/v1/payroll-incidents/incident-types/legacy?companyId=1",
            new SavePayrollIncidentTypeLegacyRequest(0, 1, $"inc-{suffix}", true));
        incResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var incDto = await incResp.Content.ReadFromJsonAsync<PayrollIncidentTypeLegacyDto>(JsonOptions);
        incDto!.GeneraRetorno.Should().BeTrue();

        // 5. Client Incident Types & Tire Types & Movement Types
        var cliResp = await _client.PostAsJsonAsync(
            "/api/v1/trip-incidents/client-incident-types/legacy?companyId=1",
            new SaveClientIncidentTypeLegacyRequest(0, 1, $"cli-inc-{suffix}", null, "Ruta", true));
        cliResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cliDto = await cliResp.Content.ReadFromJsonAsync<ClientIncidentTypeLegacyCatalogDto>(JsonOptions);

        var tireResp = await _client.PostAsJsonAsync(
            "/api/v1/tire-lifecycle/legacy/tire-types?companyId=1",
            new SaveTireTypeCatalogLegacyRequest(0, 1, $"Brand-{suffix}", "M1", "295/75R22.5", 22, 165000.25m));
        tireResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tireDto = await tireResp.Content.ReadFromJsonAsync<TireTypeCatalogLegacyDto>(JsonOptions);

        var filteredTires = await _client.GetFromJsonAsync<List<TireTypeCatalogLegacyDto>>(
            $"/api/v1/tire-lifecycle/legacy/tire-types?companyId=1&id={tireDto!.Id}&marca={suffix}", JsonOptions);
        filteredTires.Should().ContainSingle(t => t.Id == tireDto.Id && t.VidaUtilEstimadaKm == 165000.25m);

        var movResp = await _client.PostAsJsonAsync(
            "/api/v1/trip-transit-audit/movement-types/legacy?companyId=1",
            new SaveTripMovementTypeLegacyRequest(0, 1, $"mov-{suffix}", 925.50m, null, true, false));
        movResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var movDto = await movResp.Content.ReadFromJsonAsync<TripMovementTypeLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/trip-transit-audit/movement-types/legacy/{movDto!.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // 6. Seed reference guards -> DELETE returns 409 Conflict
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.CorporateCompanyGroups.Add(new CorporateCompanyGroup
            {
                CompanyId = 1,
                GroupCode = $"G-{suffix}",
                GroupName = $"Grupo {suffix}",
                GroupType = grpDto!.Nombre
            });
            db.AguinaldoIncidentImpactConfigs.Add(new AguinaldoIncidentImpactConfig
            {
                CompanyId = 1,
                IncidentTypeId = incDto.Id,
                IncidentTypeCode = incDto.Code,
                IncidentTypeName = incDto.Nombre
            });
            db.ClientIncidentReportRecords.Add(new ClientIncidentReportRecord
            {
                CompanyId = 1,
                ClientIncidentTypeId = cliDto!.Id,
                ClientName = $"Cliente {suffix}"
            });
            db.TireAssetCatalogRecords.Add(new TireAssetCatalogRecord
            {
                CompanyId = 1,
                TireCode = $"T-{suffix}",
                TireSeries = $"S-{suffix}",
                TireTypeId = tireDto.Id
            });
            await db.SaveChangesAsync();
        }

        (await _client.DeleteAsync($"/api/v1/corporate-governance/company-group-types/legacy/{grpDto!.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await _client.DeleteAsync($"/api/v1/payroll-incidents/incident-types/legacy/{incDto.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await _client.DeleteAsync($"/api/v1/trip-incidents/client-incident-types/legacy/{cliDto!.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await _client.DeleteAsync($"/api/v1/tire-lifecycle/legacy/tire-types/{tireDto.Id}?companyId=1"))
            .StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}
