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
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01120EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01120EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task AllD01120Routes_ShouldRequireAuthorization()
    {
        using var anon = _factory.CreateClient();
        (await anon.GetAsync("/api/v1/workshop/legacy/action-plan-kanban?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/legacy/fixed-assets-browser?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/executive-bi/legacy/idle-units-without-trips?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/legacy/external-import-concepts/details?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/billing/invoices/legacy/massive-worker-salaries/tokens?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/payroll/legacy/accumulated-payroll/report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task WorkshopD01120ActionPlanAndFixedAssetEndpoints_ShouldWorkEndToEnd()
    {
        var createResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/legacy/action-plan-kanban?companyId=1",
            new CreateActionPlanKanbanCardRequest(CompanyOne, "Card API D01120", "Calibrar sensores", "Por Desarrollar", "Patio"));
        createResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var card = await createResp.Content.ReadFromJsonAsync<ActionPlanKanbanCardDto>(JsonOptions);

        var moveResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/legacy/action-plan-kanban/transition?companyId=1",
            new TransitionActionPlanKanbanCardRequest(CompanyOne, card!.Id, ">>"));
        moveResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var moved = await moveResp.Content.ReadFromJsonAsync<ActionPlanKanbanCardDto>(JsonOptions);
        moved!.Status.Should().Be("Desarrollando");

        var boardResp = await _client.GetFromJsonAsync<ActionPlanKanbanBoardDto>(
            "/api/v1/workshop/legacy/action-plan-kanban?companyId=1", JsonOptions);
        boardResp!.Developing.Should().Contain(c => c.Id == card.Id);

        var faSaveResp = await _client.PostAsJsonAsync(
            "/api/v1/workshop/legacy/fixed-assets-browser/save?companyId=1",
            new SaveFixedAssetTemplateRequest(CompanyOne, 0, "AF-INT-1", "Compresor Industrial", "MAQUINARIA", 12m, "PL-IND", 50000m, 5000m, 10000m));
        faSaveResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var fa = await faSaveResp.Content.ReadFromJsonAsync<FixedAssetTemplateBrowserRowDto>(JsonOptions);
        fa!.CurrentBookValue.Should().Be(40000m);

        var faListC2 = await _client.GetFromJsonAsync<List<FixedAssetTemplateBrowserRowDto>>(
            "/api/v1/workshop/legacy/fixed-assets-browser?companyId=2&filtro=AF-INT-1", JsonOptions);
        faListC2!.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecutiveBiD01120IdleUnitsEndpoints_ShouldEnforcePermissionSaveToggleAndExport()
    {
        int yardId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var yard = new YardLocation { CompanyId = CompanyOne, Code = "PAT-D01120", Name = "Patio D01120", IsActive = true };
            db.YardLocations.Add(yard);
            await db.SaveChangesAsync();
            yardId = yard.Id;

            db.IdleUnitWithoutActiveTripRecords.Add(new IdleUnitWithoutActiveTripRecord
            {
                CompanyId = CompanyOne,
                UnitId = 91201,
                TripId = 91202,
                UnitEconomicNumber = "TR-91201",
                OperatorFullName = "Operador API 91201",
                UnitStatus = "DISPONIBLE",
                YardId = yardId,
                YardName = yard.Name
            });
            await db.SaveChangesAsync();
        }

        var forbiddenResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/legacy/idle-units-without-trips/save-status?companyId=1",
            new SaveIdleUnitWithoutTripStatusRequest(CompanyOne, 91201, "EN_PATIO", "Sin permiso", yardId, HasEditPermission: false));
        forbiddenResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var saveResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/legacy/idle-units-without-trips/save-status?companyId=1",
            new SaveIdleUnitWithoutTripStatusRequest(CompanyOne, 91201, "EN_PATIO", "Actualizado API", yardId, HasEditPermission: true));
        saveResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var toggleResp = await _client.PostAsJsonAsync(
            "/api/v1/executive-bi/legacy/idle-units-without-trips/toggle-hide-operator?companyId=1",
            new ToggleHideOperatorIdleUnitRequest(CompanyOne, 91201, 91202));
        toggleResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var toggled = await toggleResp.Content.ReadFromJsonAsync<IdleUnitWithoutTripRowDto>(JsonOptions);
        toggled!.HideOperator.Should().BeTrue();

        var export = await _client.GetFromJsonAsync<IdleUnitWithoutTripExportDto>(
            "/api/v1/executive-bi/legacy/idle-units-without-trips/export?companyId=1&unitFilter=TR-91201", JsonOptions);
        export!.FileName.Should().EndWith(".xls");
        export.Rows.Should().Contain(r => r.UnitId == 91201 && r.UnitStatus == "EN_PATIO");
    }

    [Fact]
    public async Task FleetInvoicesAndPayrollD01120Endpoints_ShouldWorkEndToEnd()
    {
        int conceptId;
        int detailId;
        int periodTypeId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var concept = new BillingConceptCatalogItem { CompanyId = CompanyOne, ConceptCode = "EST9", ConceptName = "Estadias D01120", IsActive = true };
            db.BillingConceptCatalogItems.Add(concept);
            await db.SaveChangesAsync();
            conceptId = concept.Id;

            var detail = new ExternalImportInvoiceConceptDetailRecord
            {
                CompanyId = CompanyOne,
                DetailId = 91205,
                InvoiceFolio = "F-91205",
                InvoiceUuid = "UUID-91205",
                SupplierOrClientName = "Proveedor API",
                EmissionDateUtc = new DateTime(2026, 6, 20, 0, 0, 0, DateTimeKind.Utc),
                ConceptId = 1,
                ConceptDescription = "Anterior",
                Subtotal = 500m,
                TaxAmount = 80m,
                TotalAmount = 580m
            };
            db.ExternalImportInvoiceConceptDetailRecords.Add(detail);

            if (!await db.Employees.IgnoreQueryFilters().AnyAsync(e => e.Id == 91206))
            {
                var emp = new Employee(91206, CompanyOne, "TR-91206", "Juan", null, "Perez", "Sol", "PESJ880101AAA", "PESJ880101HDFRRN01", "OPERADOR", "j91206@vortex.local", "8111112233");
                emp.SetEmployment(new EmployeeEmployment(91206, new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), "OPS", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 350m, 10500m, 2450m, 2.5m, "BBVA", "1", "1"));
                emp.SetSocialSecurity(new EmployeeSocialSecurity(91206, "11111111111", 350m, 367.50m, null, 0m, "605", "64000"));
                db.Employees.Add(emp);
            }

            var pt = new PayrollPeriodTypeCatalogLegacyRecord { CompanyId = CompanyOne, Nombre = "CATORCENAL_API", IsActive = true };
            db.PayrollPeriodTypeCatalogLegacyRecords.Add(pt);
            await db.SaveChangesAsync();
            detailId = detail.Id;
            periodTypeId = pt.Id;

            db.PayrollAccumulatedReportRecords.Add(new PayrollAccumulatedReportRecord
            {
                CompanyId = CompanyOne,
                EmployeeId = 91206,
                EmployeeNumber = "TR-91206",
                EmployeeName = "Juan Perez Sol",
                PeriodId = 20,
                PeriodTypeId = periodTypeId,
                PeriodTypeName = "CATORCENAL_API",
                IsFiscal = 1,
                PeriodStartUtc = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                PeriodEndUtc = new DateTime(2026, 6, 14, 0, 0, 0, DateTimeKind.Utc),
                TotalPayrollAmount = 7500.00m,
                ExemptPayrollAmount = 500.00m,
                IsrWithheldAmount = 850.00m
            });
            await db.SaveChangesAsync();
        }

        var bulkResp = await _client.PostAsJsonAsync(
            "/api/v1/fleet/units/legacy/external-import-concepts/bulk-update?companyId=1",
            new BulkUpdateExternalImportConceptRequest(CompanyOne, conceptId, [detailId]));
        bulkResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var stageResp = await _client.PostAsJsonAsync(
            "/api/v1/billing/invoices/legacy/massive-worker-salaries/stage?companyId=1",
            new StageMassiveWorkerSalariesRequest(CompanyOne, "api_salarios.xlsx", [new StageWorkerSalaryRowInput(91206, "TR-91206", 600m, 630m, 630m, "Juan Perez")], "TOK-API-91206"));
        stageResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var applyResp = await _client.PostAsJsonAsync(
            "/api/v1/billing/invoices/legacy/massive-worker-salaries/apply?companyId=1",
            new ApplyMassiveWorkerSalariesRequest(CompanyOne, "TOK-API-91206"));
        applyResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var applyBody = await applyResp.Content.ReadFromJsonAsync<ApplyMassiveWorkerSalariesResponse>(JsonOptions);
        applyBody!.UpdatedCount.Should().Be(1);

        var payrollResp = await _client.GetFromJsonAsync<PayrollAccumulatedReportResponseDto>(
            $"/api/v1/payroll/legacy/accumulated-payroll/report?companyId=1&periodTypeId={periodTypeId}", JsonOptions);
        payrollResp!.TotalPayrollSum.Should().Be(7500.00m);
        payrollResp.IsrWithheldSum.Should().Be(850.00m);
    }
}
