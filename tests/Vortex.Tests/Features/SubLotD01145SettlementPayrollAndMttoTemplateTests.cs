using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01145SettlementPayrollAndMttoTemplateTests
{
    [Fact]
    public async Task L755_SettlementRules_ShouldUpsertListAndToggleWithReason()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01145Sett_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);

        var service = new TreasuryService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        var rule = await service.UpsertCompanySettlementRuleLegacyAsync(
            new UpsertCompanySettlementRuleLegacyRequest(1, "VAL_EVIDENCIA_POD", "Validar POD en Liquidación", "LIQUIDACION", true, "admin"));
        rule.IsSuccess.Should().BeTrue();
        rule.Value!.IsActive.Should().BeTrue();

        var toggled = await service.ToggleCompanySettlementRuleStatusLegacyAsync(
            new ToggleCompanySettlementRuleStatusLegacyRequest(1, rule.Value.Id, false, "Desactivado temporalmente por cierre", "admin"));
        toggled.IsSuccess.Should().BeTrue();
        toggled.Value!.IsActive.Should().BeFalse();
        toggled.Value.LastModifiedReason.Should().Be("Desactivado temporalmente por cierre");

        var list = await service.ListCompanySettlementRulesLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);
    }

    [Fact]
    public async Task L756_PayrollConfig_ShouldSegregateRulesAndDynamicReportColumnsAndToggleEnabled()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01145Pay_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);

        var service = new PayrollService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
            Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
            Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

        var badType = await service.UpsertCompanyPayrollConfigSettingLegacyAsync(
            new UpsertCompanyPayrollConfigSettingLegacyRequest(1, "OTRO", "C1", "Invalid", true, 1, "admin"));
        badType.IsSuccess.Should().BeFalse();

        var rule = await service.UpsertCompanyPayrollConfigSettingLegacyAsync(
            new UpsertCompanyPayrollConfigSettingLegacyRequest(1, "REGLA_NOMINA", "VAL_IMSS_ACTIVO", "Validar IMSS Vigente", true, 1, "admin"));
        rule.IsSuccess.Should().BeTrue();

        var col = await service.UpsertCompanyPayrollConfigSettingLegacyAsync(
            new UpsertCompanyPayrollConfigSettingLegacyRequest(1, "COLUMNA_REPORTE", "COL_ISR_RET", "Columna ISR Retenido", false, 2, "admin"));
        col.IsSuccess.Should().BeTrue();

        var enabledCol = await service.ToggleCompanyPayrollConfigSettingLegacyAsync(
            new ToggleCompanyPayrollConfigSettingLegacyRequest(1, col.Value!.Id, true, "admin"));
        enabledCol.IsSuccess.Should().BeTrue();
        enabledCol.Value!.IsEnabled.Should().BeTrue();

        var onlyCols = await service.ListCompanyPayrollConfigSettingsLegacyAsync(1, "COLUMNA_REPORTE");
        onlyCols.IsSuccess.Should().BeTrue();
        onlyCols.Value.Should().HaveCount(1);
        onlyCols.Value![0].ItemCode.Should().Be("COL_ISR_RET");
    }

    [Fact]
    public async Task L757_MaintenanceOrderPdfTemplates_ShouldAssignBlockDuplicateAndSoftDelete()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01145Mtto_{Guid.NewGuid()}")
            .Options;

        await using var db = new VortexDbContext(options);
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(c => c.CurrentCompanyId).Returns(1);

        var service = new WorkshopService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

        var assigned = await service.AssignMaintenanceOrderPdfTemplateLegacyAsync(
            new AssignMaintenanceOrderPdfTemplateLegacyRequest(1, 10, "PREVENTIVO", 501, "ORDEN_MTTO_PDF", "FMT-PREV-01", "admin"));
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value!.OriginModule.Should().Be("ORDEN_MTTO");

        // Duplicate template for same order type rejected
        var dup = await service.AssignMaintenanceOrderPdfTemplateLegacyAsync(
            new AssignMaintenanceOrderPdfTemplateLegacyRequest(1, 10, "PREVENTIVO", 501, "ORDEN_MTTO_PDF", "FMT-PREV-01", "admin"));
        dup.IsSuccess.Should().BeFalse();
        dup.ErrorCode.Should().Be("DUPLICATE_TEMPLATE_LINK");

        var list = await service.ListMaintenanceOrderPdfTemplatesLegacyAsync(1, 10);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().HaveCount(1);

        var deleted = await service.DeleteMaintenanceOrderPdfTemplateLegacyAsync(1, assigned.Value.Id, "admin");
        deleted.IsSuccess.Should().BeTrue();

        var afterDel = await service.ListMaintenanceOrderPdfTemplatesLegacyAsync(1, 10);
        afterDel.Value.Should().BeEmpty();
    }
}
