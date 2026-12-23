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
public class SubLotD01101EndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01101EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
        auth.Should().NotBeNull();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/workshop/legacy/workshops/bases")]
    [InlineData("/api/v1/workshop/legacy/workshops")]
    [InlineData("/api/v1/workshop/legacy/task-catalog/classifications")]
    [InlineData("/api/v1/workshop/legacy/task-catalog")]
    [InlineData("/api/v1/workshop/legacy/machinery-tasks")]
    [InlineData("/api/v1/fleet-taxonomy/legacy/model-year-yield-tariffs")]
    [InlineData("/api/v1/fuel-diesel/legacy/honda-fuel-tariffs")]
    [InlineData("/api/v1/commercial-agreements-pricing/legacy/maneuver-tariffs/catalogs")]
    [InlineData("/api/v1/commercial-agreements-pricing/legacy/maneuver-tariffs")]
    public async Task D01101_GetEndpoints_Should_EnforceStrictTenantId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        (await _client.SendAsync(badReq)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        (await _client.SendAsync(okReq)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01101_PostGetAndDeleteEndpoints_Should_PersistValidateAndRejectZeroCompanyId()
    {
        int baseId;
        int classificationId;
        int providerId;
        int serviceTypeId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var suffix = Guid.NewGuid().ToString("N")[..6];

            var opBase = new OperatingBase { CompanyId = 1, Code = $"B{suffix}", Name = $"Base HTTP {suffix}", Status = "ACTIVO" };
            var cls = new TaskClassification { CompanyId = 1, Code = $"C{suffix}", Name = $"Clasif HTTP {suffix}", Description = "Test", IsActive = true };
            var prov = new BeneficiaryMaster { CompanyId = 1, BeneficiaryCode = $"P{suffix}", LegalName = $"Proveedor HTTP {suffix}", TaxId = "PRO010101AAA", Status = "ACTIVO" };
            var svc = new BillingConceptCatalogItem { CompanyId = 1, ConceptCode = $"S{suffix}", ConceptName = $"Servicio HTTP {suffix}", IsActive = true };

            db.OperatingBases.Add(opBase);
            db.TaskClassifications.Add(cls);
            db.BeneficiaryMasters.Add(prov);
            db.BillingConceptCatalogItems.Add(svc);
            await db.SaveChangesAsync();

            baseId = opBase.Id;
            classificationId = cls.Id;
            providerId = prov.Id;
            serviceTypeId = svc.Id;
        }

        var unique = Guid.NewGuid().ToString("N")[..6];

        // 1. abcTalleres
        var wResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/legacy/workshops?companyId=1",
            new SaveWorkshopFacilityLegacyRequest(null, 1, baseId, $"Taller {unique}", "Taller HTTP", "admin"));
        wResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var workshop = await wResp.Content.ReadFromJsonAsync<WorkshopFacilityLegacyDto>(JsonOptions);
        (await _client.GetAsync($"/api/v1/workshop/legacy/workshops/{workshop!.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/v1/workshop/legacy/workshops/{workshop.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/workshop/legacy/workshops/{workshop.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.NotFound);

        // 2. abcTareas
        var tResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/legacy/task-catalog?companyId=1",
            new SaveWorkshopSimpleTaskLegacyRequest(null, 1, classificationId, $"Tarea {unique}", "Descripcion HTTP", "admin"));
        tResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var simpleTask = await tResp.Content.ReadFromJsonAsync<WorkshopSimpleTaskLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/workshop/legacy/task-catalog/{simpleTask!.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. abcTareasMaquinaria
        var mResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/legacy/machinery-tasks?companyId=1",
            new SaveMachineryTaskLegacyRequest(null, 1, $"Maq {unique}", "Mantenimiento maquina", "admin"));
        mResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var machTask = await mResp.Content.ReadFromJsonAsync<MachineryTaskCatalogDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/workshop/legacy/machinery-tasks/{machTask!.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. abcTarifaCobroRendimientoAnioModelo
        var yResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet-taxonomy/legacy/model-year-yield-tariffs?companyId=1",
            new SaveModelYearFuelYieldTariffLegacyRequest(null, 1, 2028, 2.1m, 2.6m, 16.75m, "admin"));
        yResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var yieldTariff = await yResp.Content.ReadFromJsonAsync<ModelYearFuelYieldTariffDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/fleet-taxonomy/legacy/model-year-yield-tariffs/{yieldTariff!.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        // 5. abcTarifaCombustibleHonda
        var hResp = await _client.PostAsJsonAsync(
            "/api/v1/fuel-diesel/legacy/honda-fuel-tariffs?companyId=1",
            new SaveHondaFuelTariffCostingLegacyRequest(null, 1, new DateTime(2028, 3, 14, 0, 0, 0, DateTimeKind.Utc), 25.45m, 3.20m, 7.9531m, "admin"));
        hResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var hondaCosting = await hResp.Content.ReadFromJsonAsync<HondaFuelTariffCostingDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/fuel-diesel/legacy/honda-fuel-tariffs/{hondaCosting!.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        // 6. abcTarifarioManiobras
        var mtResp = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/maneuver-tariffs?companyId=1",
            new SaveManeuverTariffLegacyRequest(null, 1, providerId, serviceTypeId, 500m, 16, 4, "PESOS", true, false, true, "admin"));
        mtResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var maneuverTariff = await mtResp.Content.ReadFromJsonAsync<ManeuverTariffLegacyDto>(JsonOptions);
        maneuverTariff!.TotalAmount.Should().Be(560.00m);
        (await _client.DeleteAsync($"/api/v1/commercial-agreements-pricing/legacy/maneuver-tariffs/{maneuverTariff.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        // FluentValidation and zero-tenant checks
        using var zeroPost = new HttpRequestMessage(HttpMethod.Post, "/api/v1/workshop/legacy/workshops?companyId=0")
        {
            Content = JsonContent.Create(new SaveWorkshopFacilityLegacyRequest(null, 0, baseId, "X", null, "admin"))
        };
        zeroPost.Headers.Add("X-Company-Id", "0");
        (await _client.SendAsync(zeroPost)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var invalidMan = await _client.PostAsJsonAsync(
            "/api/v1/commercial-agreements-pricing/legacy/maneuver-tariffs?companyId=1",
            new SaveManeuverTariffLegacyRequest(null, 1, providerId, serviceTypeId, 0m, 16, 4, "INVALID", false, false, false, "admin"));
        invalidMan.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
