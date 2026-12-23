using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Billing.DTOs;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01120LegacyParityTests
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private static VortexDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options;
        return new VortexDbContext(opts);
    }

    private static async Task SeedCompaniesAsync(VortexDbContext db)
    {
        db.Companies.AddRange(
            new Company(CompanyOne, "Vortex Transportes Uno SA", "Vortex Uno", "VTU010101AAA", "V1"),
            new Company(CompanyTwo, "Vortex Transportes Dos SA", "Vortex Dos", "VTD020202BBB", "V2"));
        await db.SaveChangesAsync();
    }

    private static ITenantContext CreateTenant(int companyId)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId, "qa.parity");
        return tc;
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
        Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
        Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
        Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

    private static ExecutiveBiService CreateExecutiveBiService(VortexDbContext db) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateKpiTargetRequest>>(),
        Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
        NullLogger<ExecutiveBiService>.Instance);

    private static FleetMasterService CreateFleetMasterService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        NullLogger<FleetMasterService>.Instance,
        Mock.Of<IValidator<CreateUnitRequest>>(),
        Mock.Of<IValidator<UpdateUnitRequest>>(),
        Mock.Of<IValidator<CreateCompanyRequest>>(),
        Mock.Of<IValidator<UpdateCompanyRequest>>());

    private static InvoiceService CreateInvoiceService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());

    private static PayrollService CreatePayrollService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
        Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
        Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
        Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

    [Fact]
    public async Task ActionPlanKanban_ShouldGroupCardsTransitionBidirectionallyAndEnforceTenantIsolation()
    {
        await using var db = CreateDb(nameof(ActionPlanKanban_ShouldGroupCardsTransitionBidirectionallyAndEnforceTenantIsolation));
        await SeedCompaniesAsync(db);
        var svc = CreateWorkshopService(db);

        var createRes = await svc.CreateActionPlanKanbanCardLegacyAsync(
            CompanyOne,
            new CreateActionPlanKanbanCardRequest(CompanyOne, "Inspección frenos", "Revisar balatas eje trasero", "Por Desarrollar", "Taller"),
            "mecanico.uno");
        createRes.IsSuccess.Should().BeTrue();
        var cardId = createRes.Value!.Id;

        var invalidBack = await svc.TransitionActionPlanKanbanCardLegacyAsync(
            CompanyOne, new TransitionActionPlanKanbanCardRequest(CompanyOne, cardId, "<<"), "mecanico.uno");
        invalidBack.IsSuccess.Should().BeFalse();
        invalidBack.ErrorCode.Should().Be("INVALID_TRANSITION");

        var toDev = await svc.TransitionActionPlanKanbanCardLegacyAsync(
            CompanyOne, new TransitionActionPlanKanbanCardRequest(CompanyOne, cardId, ">>"), "mecanico.uno");
        toDev.IsSuccess.Should().BeTrue();
        toDev.Value!.Status.Should().Be("Desarrollando");

        var toFin = await svc.TransitionActionPlanKanbanCardLegacyAsync(
            CompanyOne, new TransitionActionPlanKanbanCardRequest(CompanyOne, cardId, "NEXT"), "mecanico.uno");
        toFin.IsSuccess.Should().BeTrue();
        toFin.Value!.Status.Should().Be("Finalizado");

        var invalidFwd = await svc.TransitionActionPlanKanbanCardLegacyAsync(
            CompanyOne, new TransitionActionPlanKanbanCardRequest(CompanyOne, cardId, ">>"), "mecanico.uno");
        invalidFwd.IsSuccess.Should().BeFalse();

        var backToDev = await svc.TransitionActionPlanKanbanCardLegacyAsync(
            CompanyOne, new TransitionActionPlanKanbanCardRequest(CompanyOne, cardId, "<<"), "mecanico.uno");
        backToDev.IsSuccess.Should().BeTrue();
        backToDev.Value!.Status.Should().Be("Desarrollando");

        var crossTenant = await svc.TransitionActionPlanKanbanCardLegacyAsync(
            CompanyTwo, new TransitionActionPlanKanbanCardRequest(CompanyTwo, cardId, ">>"), "intruder");
        crossTenant.IsSuccess.Should().BeFalse();
        crossTenant.ErrorCode.Should().Be("NOT_FOUND");

        var board = await svc.GetActionPlanKanbanBoardLegacyAsync(CompanyOne);
        board.IsSuccess.Should().BeTrue();
        board.Value!.Developing.Should().ContainSingle(c => c.Id == cardId);
        board.Value.ToDevelop.Should().BeEmpty();
        board.Value.Finished.Should().BeEmpty();
    }

    [Fact]
    public async Task FixedAssetsBrowser_ShouldComputeBookValueWithResidualFloorAndFilter()
    {
        await using var db = CreateDb(nameof(FixedAssetsBrowser_ShouldComputeBookValueWithResidualFloorAndFilter));
        await SeedCompaniesAsync(db);
        var svc = CreateWorkshopService(db);

        var created = await svc.SaveFixedAssetTemplateLegacyAsync(
            CompanyOne,
            new SaveFixedAssetTemplateRequest(CompanyOne, 0, "AF-001", "Prensa Hidráulica 40T", "MAQUINARIA", 10.0m, "PL-MAQ-01", 100000m, 15000m, 92000m),
            "contabilidad");
        created.IsSuccess.Should().BeTrue();
        created.Value!.CurrentBookValue.Should().Be(15000m);

        var updated = await svc.SaveFixedAssetTemplateLegacyAsync(
            CompanyOne,
            new SaveFixedAssetTemplateRequest(CompanyOne, created.Value.Id, "AF-001", "Prensa Hidráulica 50T", "MAQUINARIA", 10.0m, "PL-MAQ-01", 100000m, 15000m, 40000m),
            "contabilidad");
        updated.IsSuccess.Should().BeTrue();
        updated.Value!.CurrentBookValue.Should().Be(60000m);

        var filtered = await svc.ListFixedAssetTemplatesBrowserLegacyAsync(CompanyOne, "50T", "MAQUINARIA", "ACTIVO");
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value!.Should().ContainSingle(x => x.Code == "AF-001" && x.CurrentBookValue == 60000m);
    }

    [Fact]
    public async Task IdleUnitsWithoutTrips_ShouldEnforcePermissionSaveYardToggleHideAndExportXls()
    {
        await using var db = CreateDb(nameof(IdleUnitsWithoutTrips_ShouldEnforcePermissionSaveYardToggleHideAndExportXls));
        await SeedCompaniesAsync(db);
        var yard = new YardLocation { CompanyId = CompanyOne, Code = "PAT-SUR", Name = "Patio Sur SLP", IsActive = true };
        db.YardLocations.Add(yard);
        await db.SaveChangesAsync();

        db.IdleUnitWithoutActiveTripRecords.Add(new IdleUnitWithoutActiveTripRecord
        {
            CompanyId = CompanyOne,
            UnitId = 501,
            TripId = 7001,
            UnitEconomicNumber = "TR-501",
            OperatorId = 88,
            OperatorFullName = "Carlos Mendez",
            UnitStatus = "DISPONIBLE",
            Observations = "En espera de carga",
            YardId = yard.Id,
            YardName = yard.Name,
            HideOperator = false,
            LastMovementAtUtc = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc)
        });
        await db.SaveChangesAsync();

        var svc = CreateExecutiveBiService(db);

        var denied = await svc.SaveIdleUnitWithoutTripStatusLegacyAsync(
            CompanyOne,
            new SaveIdleUnitWithoutTripStatusRequest(CompanyOne, 501, "MANTENIMIENTO", "Llanta ponchada", yard.Id, HasEditPermission: false),
            "trafico");
        denied.IsSuccess.Should().BeFalse();
        denied.ErrorCode.Should().Be("FORBIDDEN_RULE");

        var saved = await svc.SaveIdleUnitWithoutTripStatusLegacyAsync(
            CompanyOne,
            new SaveIdleUnitWithoutTripStatusRequest(CompanyOne, 501, "MANTENIMIENTO", "Llanta trasera", yard.Id, HasEditPermission: true),
            "trafico");
        saved.IsSuccess.Should().BeTrue();
        saved.Value.Should().Be("Datos Guardados.");

        var toggled = await svc.ToggleHideOperatorIdleUnitLegacyAsync(
            CompanyOne,
            new ToggleHideOperatorIdleUnitRequest(CompanyOne, 501, 7001),
            "trafico");
        toggled.IsSuccess.Should().BeTrue();
        toggled.Value!.HideOperator.Should().BeTrue();

        var statuses = await svc.ListIdleUnitObservationStatusesLegacyAsync(CompanyOne);
        statuses.IsSuccess.Should().BeTrue();
        statuses.Value!.Should().Contain(s => s.Description == "MANTENIMIENTO");

        var export = await svc.ExportIdleUnitsWithoutTripsLegacyAsync(CompanyOne, "Carlos", "TR-501", null, null, true);
        export.IsSuccess.Should().BeTrue();
        export.Value!.FileName.Should().StartWith("ActualizacionUnidadesSinViajesActivo").And.EndWith(".xls");
        export.Value.Rows.Should().ContainSingle(r => r.UnitEconomicNumber == "TR-501" && r.UnitStatus == "MANTENIMIENTO");
    }

    [Fact]
    public async Task ExternalImportConceptDetails_ShouldValidateLegacyMessagesAndBulkUpdate()
    {
        await using var db = CreateDb(nameof(ExternalImportConceptDetails_ShouldValidateLegacyMessagesAndBulkUpdate));
        await SeedCompaniesAsync(db);

        var concept = new BillingConceptCatalogItem { CompanyId = CompanyOne, ConceptCode = "MAN", ConceptName = "Maniobras Patio", IsActive = true };
        var foreignConcept = new BillingConceptCatalogItem { CompanyId = CompanyTwo, ConceptCode = "EXT", ConceptName = "Externo", IsActive = true };
        db.BillingConceptCatalogItems.AddRange(concept, foreignConcept);
        await db.SaveChangesAsync();

        var detail = new ExternalImportInvoiceConceptDetailRecord
        {
            CompanyId = CompanyOne,
            DetailId = 4100,
            InvoiceFolio = "FAC-900",
            InvoiceUuid = "UUID-900",
            SupplierOrClientName = "Cliente Norte SA",
            EmissionDateUtc = new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc),
            ConceptId = 1,
            ConceptDescription = "Previo",
            Subtotal = 1000m,
            TaxAmount = 160m,
            TotalAmount = 1160m
        };
        db.ExternalImportInvoiceConceptDetailRecords.Add(detail);
        await db.SaveChangesAsync();

        var svc = CreateFleetMasterService(db);

        var missingConcept = await svc.BulkUpdateExternalImportInvoiceConceptsLegacyAsync(
            CompanyOne, new BulkUpdateExternalImportConceptRequest(CompanyOne, 0, [detail.Id]), "finanzas");
        missingConcept.IsSuccess.Should().BeFalse();
        missingConcept.Error.Should().Be("Debe seleccionar un concepto.");

        var missingSelection = await svc.BulkUpdateExternalImportInvoiceConceptsLegacyAsync(
            CompanyOne, new BulkUpdateExternalImportConceptRequest(CompanyOne, concept.Id, []), "finanzas");
        missingSelection.IsSuccess.Should().BeFalse();
        missingSelection.Error.Should().Be("No fue seleccionado ningún registro!.");

        var updated = await svc.BulkUpdateExternalImportInvoiceConceptsLegacyAsync(
            CompanyOne, new BulkUpdateExternalImportConceptRequest(CompanyOne, concept.Id, [4100]), "finanzas");
        updated.IsSuccess.Should().BeTrue();
        updated.Value.Should().Be("Se actualizaron los conceptos.");

        var rows = await svc.ListExternalImportInvoiceDetailsLegacyAsync(
            CompanyOne, new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 30, 0, 0, 0, DateTimeKind.Utc));
        rows.IsSuccess.Should().BeTrue();
        rows.Value!.Should().ContainSingle(r => r.ConceptId == concept.Id && r.ConceptDescription == "MAN - Maniobras Patio");
    }

    [Fact]
    public async Task MassiveWorkerSalaries_ShouldValidateStageFilterAndSyncEmployeeRates()
    {
        await using var db = CreateDb(nameof(MassiveWorkerSalaries_ShouldValidateStageFilterAndSyncEmployeeRates));
        await SeedCompaniesAsync(db);

        var emp = new Employee(301, CompanyOne, "TR-301", "Mario", null, "Lopez", "Ruiz", "LORM850101AAA", "LORM850101HDFRRN01", "OPERADOR", "m@vortex.local", "8110001122");
        emp.SetEmployment(new EmployeeEmployment(301, new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), "OPS", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 400m, 12000m, 2800m, 2.5m, "BBVA", "1", "1"));
        emp.SetSocialSecurity(new EmployeeSocialSecurity(301, "12345678901", 400m, 418.08m, null, 0m, "605", "64000"));
        db.Employees.Add(emp);
        await db.SaveChangesAsync();

        var svc = CreateInvoiceService(db);

        var emptyRes = await svc.StageMassiveWorkerSalariesLegacyAsync(
            CompanyOne, new StageMassiveWorkerSalariesRequest(CompanyOne, "vacio.xlsx", []), "rh");
        emptyRes.IsSuccess.Should().BeTrue();
        emptyRes.Value!.StatusCode.Should().Be(-1);
        emptyRes.Value.Message.Should().Be("Debes seleccionar un archivo");

        var negRes = await svc.StageMassiveWorkerSalariesLegacyAsync(
            CompanyOne,
            new StageMassiveWorkerSalariesRequest(CompanyOne, "negativo.xlsx", [new StageWorkerSalaryRowInput(301, "TR-301", -10m, 500m, 500m)]),
            "rh");
        negRes.IsSuccess.Should().BeTrue();
        negRes.Value!.StatusCode.Should().Be(-400);

        var badFilter = await svc.ListStagedWorkerSalariesByTokenLegacyAsync(CompanyOne, "0");
        badFilter.IsSuccess.Should().BeFalse();
        badFilter.Error.Should().Be("Debes seleccionar un filtro válido.");

        var stageOk = await svc.StageMassiveWorkerSalariesLegacyAsync(
            CompanyOne,
            new StageMassiveWorkerSalariesRequest(CompanyOne, "ajuste_junio.xlsx", [new StageWorkerSalaryRowInput(301, "TR-301", 550m, 577.50m, 577.50m, "Mario Lopez")], "TOK-2026-06"),
            "rh");
        stageOk.IsSuccess.Should().BeTrue();
        stageOk.Value!.StatusCode.Should().Be(1);
        stageOk.Value.Message.Should().Be("Se cargó la información");

        var tokens = await svc.ListMassiveSalaryUploadTokensLegacyAsync(CompanyOne);
        tokens.Value!.Should().ContainSingle(t => t.Token == "TOK-2026-06");

        var applied = await svc.ApplyMassiveWorkerSalariesLegacyAsync(
            CompanyOne, new ApplyMassiveWorkerSalariesRequest(CompanyOne, "TOK-2026-06"), "rh.dir");
        applied.IsSuccess.Should().BeTrue();
        applied.Value!.UpdatedCount.Should().Be(1);

        var reloaded = await db.Employees.Include(e => e.Employment).Include(e => e.SocialSecurity).FirstAsync(e => e.Id == 301);
        reloaded.Employment!.DailySalary.Should().Be(550m);
        reloaded.SocialSecurity!.Sdi.Should().Be(577.50m);
        reloaded.SocialSecurity.ImssSalary.Should().Be(577.50m);
    }

    [Fact]
    public async Task AccumulatedPayroll_ShouldFilterAndFormatEsMxCurrencyTotals()
    {
        await using var db = CreateDb(nameof(AccumulatedPayroll_ShouldFilterAndFormatEsMxCurrencyTotals));
        await SeedCompaniesAsync(db);

        var pType = new PayrollPeriodTypeCatalogLegacyRecord { CompanyId = CompanyOne, Nombre = "SEMANAL", IsActive = true };
        db.PayrollPeriodTypeCatalogLegacyRecords.Add(pType);
        await db.SaveChangesAsync();

        db.PayrollAccumulatedReportRecords.AddRange(
            new PayrollAccumulatedReportRecord
            {
                CompanyId = CompanyOne,
                EmployeeId = 1,
                EmployeeNumber = "E-01",
                EmployeeName = "Ana Ruiz",
                PeriodId = 10,
                PeriodTypeId = pType.Id,
                PeriodTypeName = "SEMANAL",
                IsFiscal = 1,
                PeriodStartUtc = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                PeriodEndUtc = new DateTime(2026, 6, 7, 0, 0, 0, DateTimeKind.Utc),
                TotalPayrollAmount = 5200.50m,
                ExemptPayrollAmount = 400.25m,
                IsrWithheldAmount = 610.10m
            },
            new PayrollAccumulatedReportRecord
            {
                CompanyId = CompanyOne,
                EmployeeId = 2,
                EmployeeNumber = "E-02",
                EmployeeName = "Beto Diaz",
                PeriodId = 11,
                PeriodTypeId = pType.Id,
                PeriodTypeName = "SEMANAL",
                IsFiscal = 1,
                PeriodStartUtc = new DateTime(2026, 6, 8, 0, 0, 0, DateTimeKind.Utc),
                PeriodEndUtc = new DateTime(2026, 6, 14, 0, 0, 0, DateTimeKind.Utc),
                TotalPayrollAmount = 4800.00m,
                ExemptPayrollAmount = 200.00m,
                IsrWithheldAmount = 500.00m
            });
        await db.SaveChangesAsync();

        var svc = CreatePayrollService(db);
        var typesRes = await svc.ListPayrollPeriodTypesLegacyAsync(CompanyOne);
        typesRes.Value!.Should().ContainSingle(t => t.Name == "SEMANAL");

        var report = await svc.GetPayrollAccumulatedReportLegacyAsync(CompanyOne, null, null, 1, 10, 11, pType.Id);
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalPayrollSum.Should().Be(10000.50m);
        report.Value.ExemptPayrollSum.Should().Be(600.25m);
        report.Value.IsrWithheldSum.Should().Be(1110.10m);
        report.Value.FormattedTotalPayroll.Should().Be(10000.50m.ToString("C", CultureInfo.GetCultureInfo("es-MX")));
    }
}
