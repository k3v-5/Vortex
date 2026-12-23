using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01122LegacyParityTests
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

    private static ITenantContext CreateTenant(int companyId = CompanyOne)
    {
        var tc = new TenantContext();
        tc.SetTenant(companyId, "qa.parity");
        return tc;
    }

    private static ExecutiveBiService CreateExecutiveBiService(VortexDbContext db) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateKpiTargetRequest>>(),
        Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
        NullLogger<ExecutiveBiService>.Instance);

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

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = CompanyOne) => new(
        db,
        Mock.Of<ITenantPolicyProvider>(),
        CreateTenant(companyId),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    private static WarehouseInventoryService CreateWarehouseService(VortexDbContext db) =>
        new(db, Mock.Of<ITenantPolicyProvider>());

    [Fact]
    public async Task AiAgentChat_ShouldHandleSessionDirectivesCitationCleaningAndClearHistory()
    {
        await using var db = CreateDb(nameof(AiAgentChat_ShouldHandleSessionDirectivesCitationCleaningAndClearHistory));
        await SeedCompaniesAsync(db);

        var svc = CreateExecutiveBiService(db);

        var sessionRes = await svc.CreateOrResumeAiAgentSessionLegacyAsync(
            CompanyOne,
            new CreateOrResumeAiAgentSessionRequest(CompanyOne, "brwAgenteIA", "thread_demo_1", "qa.ai"),
            "qa.ai");
        sessionRes.IsSuccess.Should().BeTrue();
        int sessionId = sessionRes.Value!.Id;

        var consultaRes = await svc.SendAiAgentMessageLegacyAsync(
            CompanyOne,
            new SendAiAgentMessageRequest(
                CompanyOne,
                sessionId,
                "¿Cuál es el estatus de la Carta Porte?",
                "assistant: CONSULTA Los datos están vigentes【4:0†reglamento_sat.pdf】  correctamente.",
                null,
                null,
                "qa.ai"),
            "qa.ai");
        consultaRes.IsSuccess.Should().BeTrue();
        consultaRes.Value!.AssistantMessage.DirectiveType.Should().Be("CONSULTA");
        consultaRes.Value.AssistantMessage.CleanedContent.Should().Be("Los datos están vigentes correctamente.");

        var actionDeniedRes = await svc.SendAiAgentMessageLegacyAsync(
            CompanyOne,
            new SendAiAgentMessageRequest(
                CompanyOne,
                sessionId,
                "Ejecuta cierre masivo",
                "assistant: ACCION VIBE WONRKING cerrar_mes",
                null,
                null,
                "qa.ai"),
            "qa.ai");
        actionDeniedRes.IsSuccess.Should().BeTrue();
        actionDeniedRes.Value!.AssistantMessage.DirectiveType.Should().Be("ACCION_DENIED");
        actionDeniedRes.Value.AssistantMessage.CleanedContent.Should().Be("FUNCION NO HABILITADA PARA ESTE USUARIO");

        var commonMsgRes = await svc.SendAiAgentMessageLegacyAsync(
            CompanyOne,
            new SendAiAgentMessageRequest(
                CompanyOne,
                sessionId,
                "Hola",
                "MENSAJE-COMUN .- [--Operación registrada sin incidencias.--]",
                null,
                null,
                "qa.ai"),
            "qa.ai");
        commonMsgRes.IsSuccess.Should().BeTrue();
        commonMsgRes.Value!.AssistantMessage.DirectiveType.Should().Be("MENSAJE-COMUN");
        commonMsgRes.Value.AssistantMessage.CleanedContent.Should().Be("Operación registrada sin incidencias.");

        var clearRes = await svc.ClearAiAgentChatSessionLegacyAsync(CompanyOne, sessionId, "qa.ai");
        clearRes.IsSuccess.Should().BeTrue();
        clearRes.Value.Should().Be("Historial de chat depurado.");

        var afterClear = await svc.GetAiAgentSessionMessagesLegacyAsync(CompanyOne, sessionId);
        afterClear.Value!.Messages.Should().BeEmpty();
    }

    [Fact]
    public async Task SettledSupportAndSummaryConcepts_ShouldFilterAggregateAndExport()
    {
        await using var db = CreateDb(nameof(SettledSupportAndSummaryConcepts_ShouldFilterAggregateAndExport));
        await SeedCompaniesAsync(db);

        db.SettledConceptSupportRecords.AddRange(
            new SettledConceptSupportRecord
            {
                CompanyId = CompanyOne,
                ConceptCode = "APOYO-SIND",
                ConceptName = "Apoyo Sindical Convenio",
                MovementType = "DEDUCCION",
                SettlementDateUtc = new DateTime(2026, 8, 5, 0, 0, 0, DateTimeKind.Utc),
                OperatorName = "Juan Perez",
                UnionSupportName = "Sección 12",
                SupportBeneficiary = "Sindicato Nacional",
                AgreementName = "CONVENIO-2026",
                DeductionAmount = 350.25m,
                SupportAmount = 150.50m,
                PerceptionAmount = 0m,
                TotalAmount = 500.75m
            },
            new SettledConceptSupportRecord
            {
                CompanyId = CompanyOne,
                ConceptCode = "BONO-KM",
                ConceptName = "Bono Productividad",
                MovementType = "PERCEPCION",
                SettlementDateUtc = new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc),
                OperatorName = "Juan Perez",
                UnionSupportName = "N/A",
                SupportBeneficiary = "Juan Perez",
                AgreementName = "CONVENIO-2026",
                DeductionAmount = 0m,
                SupportAmount = 0m,
                PerceptionAmount = 1200.00m,
                TotalAmount = 1200.00m
            },
            new SettledConceptSupportRecord
            {
                CompanyId = CompanyTwo,
                ConceptCode = "OTRO",
                ConceptName = "Otra Empresa",
                MovementType = "DEDUCCION",
                SettlementDateUtc = new DateTime(2026, 8, 5, 0, 0, 0, DateTimeKind.Utc),
                OperatorName = "Otro",
                DeductionAmount = 9999m,
                TotalAmount = 9999m
            });
        await db.SaveChangesAsync();

        var payrollSvc = CreatePayrollService(db);
        var treasurySvc = CreateTreasuryService(db);

        var catalog = await payrollSvc.ListSettledSupportConceptsCatalogLegacyAsync(CompanyOne, "DEDUCCION");
        catalog.IsSuccess.Should().BeTrue();
        catalog.Value.Should().ContainSingle(c => c.ConceptCode == "APOYO-SIND");

        var filtered = await payrollSvc.QuerySettledSupportConceptsLegacyAsync(
            CompanyOne,
            "APOYO-SIND",
            new DateTime(2026, 8, 1),
            new DateTime(2026, 8, 31),
            "Juan",
            "Sección 12",
            "Sindicato",
            "CONVENIO-2026");
        filtered.IsSuccess.Should().BeTrue();
        filtered.Value!.TotalRecords.Should().Be(1);
        filtered.Value.TotalDeductionAmount.Should().Be(350.25m);
        filtered.Value.TotalSupportAmount.Should().Be(150.50m);
        filtered.Value.TotalAmountFormatted.Should().Be(500.75m.ToString("C2", CultureInfo.GetCultureInfo("es-MX")));

        var treasurySummary = await treasurySvc.QuerySettledConceptsSummaryLegacyAsync(
            CompanyOne, null, null, "Juan", new DateTime(2026, 8, 1), new DateTime(2026, 8, 31));
        treasurySummary.IsSuccess.Should().BeTrue();
        treasurySummary.Value!.TotalRecords.Should().Be(2);
        treasurySummary.Value.TotalAmount.Should().Be(1700.75m);

        var export = await treasurySvc.ExportSettledConceptsSummaryLegacyAsync(CompanyOne, "PERCEPCION", null, null, null, null);
        export.IsSuccess.Should().BeTrue();
        export.Value!.FileName.Should().StartWith("ReporteConceptosLiquidados").And.EndWith(".xls");
        export.Value.Rows.Should().ContainSingle(r => r.ConceptCode == "BONO-KM");
    }

    [Fact]
    public async Task AnnualAdjustment_ShouldRecalculateArt152TaxesToggleAppliesUpdateCauseAndTaxableBase()
    {
        await using var db = CreateDb(nameof(AnnualAdjustment_ShouldRecalculateArt152TaxesToggleAppliesUpdateCauseAndTaxableBase));
        await SeedCompaniesAsync(db);

        db.AnnualAdjustmentNoCalcCauseCatalogs.Add(new AnnualAdjustmentNoCalcCauseCatalog
        {
            CompanyId = CompanyOne,
            Code = 2,
            Name = "Ingresos anuales superiores a 400,000 MXN"
        });

        var adj = new AnnualPayrollAdjustmentRecord
        {
            CompanyId = CompanyOne,
            FiscalYear = 2026,
            EmployeeId = 71,
            EmployeeCode = "EMP-71",
            EmployeeName = "María López",
            PayrollNumber = "NOM-2026",
            AppliesCalculation = true,
            PaidDays = 365,
            WorkedDays = 365,
            Status = "ABIERTO",
            TaxBreakdown = new AnnualPayrollAdjustmentTaxRecord
            {
                CompanyId = CompanyOne,
                TotalIncome = 240000m,
                AccumulatedTaxableBase = 240000m,
                WithheldTax = 20000m
            }
        };
        db.AnnualPayrollAdjustmentRecords.Add(adj);
        await db.SaveChangesAsync();

        var svc = CreatePayrollService(db);

        var noRowsRecalc = await svc.RecalculateAnnualAdjustmentsLegacyAsync(CompanyOne, 2099, "qa.payroll");
        noRowsRecalc.IsSuccess.Should().BeFalse();
        noRowsRecalc.Error.Should().Be("No se pudo actualizar el registro, por favor contacte a soporte");

        var recalc = await svc.RecalculateAnnualAdjustmentsLegacyAsync(CompanyOne, 2026, "qa.payroll");
        recalc.IsSuccess.Should().BeTrue();
        recalc.Value![0].Art152Tax.Should().BeGreaterThan(0m);
        recalc.Value[0].AnnualTax.Should().BeGreaterThan(0m);

        var updatedBase = await svc.UpdateAnnualAdjustmentTaxableBaseLegacyAsync(CompanyOne, adj.Id, 300000m, "qa.payroll");
        updatedBase.IsSuccess.Should().BeTrue();
        updatedBase.Value!.AccumulatedTaxableBase.Should().Be(300000m);
        updatedBase.Value.Art152Tax.Should().BeGreaterThan(recalc.Value[0].Art152Tax);

        var updatedCause = await svc.UpdateAnnualAdjustmentCauseLegacyAsync(CompanyOne, adj.Id, 2, "qa.payroll");
        updatedCause.IsSuccess.Should().BeTrue();
        updatedCause.Value!.NoAdjustmentCauseCode.Should().Be(2);
        updatedCause.Value.NoAdjustmentCauseName.Should().Contain("400,000");

        var disabledApplies = await svc.UpdateAnnualAdjustmentAppliesLegacyAsync(CompanyOne, adj.Id, false, "qa.payroll");
        disabledApplies.IsSuccess.Should().BeTrue();
        disabledApplies.Value!.AppliesCalculation.Should().BeFalse();
        disabledApplies.Value.AnnualTax.Should().Be(0m);
        disabledApplies.Value.NetSettlementBalance.Should().Be(0m);
    }

    [Fact]
    public async Task WarehouseAdjustments_ShouldBlockAuthorizationDuringOpenInventoryAndToggleAfterClose()
    {
        await using var db = CreateDb(nameof(WarehouseAdjustments_ShouldBlockAuthorizationDuringOpenInventoryAndToggleAfterClose));
        await SeedCompaniesAsync(db);

        var prod = new ProductMasterLegacyRecord
        {
            CompanyId = CompanyOne,
            Code = "FILT-900",
            Description = "Filtro Aceite Motor Diesel",
            UnitOfMeasure = "PZA",
            UnitPrice = 420.50m,
            IsAuthorized = false,
            IsActive = false
        };
        db.ProductMasterLegacyRecords.Add(prod);

        var openAudit = new PhysicalInventoryAudit
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            AuditFolio = "INV-2026-01",
            AuditorEmployeeName = "Auditor QA",
            Status = PhysicalAuditStatus.EnConteo
        };
        db.PhysicalInventoryAudits.Add(openAudit);
        await db.SaveChangesAsync();

        var svc = CreateWarehouseService(db);

        var blocked = await svc.AuthorizeWarehouseAdjustmentProductLegacyAsync(CompanyOne, prod.Id, "qa.wh");
        blocked.IsSuccess.Should().BeFalse();
        blocked.Error.Should().Be("Error al actualizar. Verifique que el inventario no este abierto o contacte a soporte.");

        openAudit.Status = PhysicalAuditStatus.ConciliadoAjustado;
        await db.SaveChangesAsync();

        var authOk = await svc.AuthorizeWarehouseAdjustmentProductLegacyAsync(CompanyOne, prod.Id, "qa.wh");
        authOk.IsSuccess.Should().BeTrue();
        authOk.Value!.IsAuthorized.Should().BeTrue();
        authOk.Value.Message.Should().Be($"Articulo {prod.Id} autorizado.");

        var rejectOk = await svc.RejectWarehouseAdjustmentProductLegacyAsync(CompanyOne, prod.Id, "qa.wh");
        rejectOk.IsSuccess.Should().BeTrue();
        rejectOk.Value!.IsAuthorized.Should().BeFalse();
        rejectOk.Value.Message.Should().Be($"Articulo {prod.Id} rechazado.");
    }
}
