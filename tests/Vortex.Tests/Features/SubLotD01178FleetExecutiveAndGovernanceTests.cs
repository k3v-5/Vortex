using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01178FleetExecutiveAndGovernanceTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01178A_{Guid.NewGuid():N}")
            .Options);

    private static FleetMasterService CreateFleetService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        NullLogger<FleetMasterService>.Instance,
        new CreateUnitValidator(),
        new UpdateUnitValidator(),
        new CreateCompanyValidator(),
        new UpdateCompanyValidator());

    private static ExecutiveBiService CreateExecutiveService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<IValidator<CreateKpiTargetRequest>>(),
        Mock.Of<IValidator<ResolveControlTowerAlertRequest>>(),
        NullLogger<ExecutiveBiService>.Instance);

    private static SecurityEscortService CreateSecurityService(VortexDbContext ctx)
    {
        var pp = new Mock<ITenantPolicyProvider>();
        pp.Setup(p => p.GetPolicy<ISecurityEscortAndRiskPolicy>(It.IsAny<int>()))
            .Returns(new DefaultSecurityEscortPolicy());
        return new SecurityEscortService(ctx, pp.Object);
    }

    [Fact]
    public async Task L950_MonitoringPanelV3_ShouldBuildAlternatingThemeSlotsDrillDownUrlsAndTimer()
    {
        await using var ctx = CreateDbContext();
        var fleet = CreateFleetService(ctx);

        await fleet.SaveMonitoringPanelV3IndicatorLegacyAsync(new(
            1, "PANEL_CARD", "En Ruta Norte", "14", "Demora Patio", "3", "", "", "Sin GPS", "2",
            TimerRefreshIntervalMs: 45000, SortOrder: 1, User: "mon"));
        await fleet.SaveMonitoringPanelV3IndicatorLegacyAsync(new(
            1, "SUMMARY_ROW", "N/A", "0", SummaryCategory: "VIAJES ACTIVOS", SummaryCount: 17, TimerRefreshIntervalMs: 45000, SortOrder: 1, User: "mon"));

        var dash = await fleet.QueryMonitoringPanelV3DashboardLegacyAsync(1);
        dash.IsSuccess.Should().BeTrue();
        dash.Value!.RefreshTimerIntervalMs.Should().Be(45000);
        dash.Value.PanelCards.Should().ContainSingle();
        var card = dash.Value.PanelCards[0];
        card.Slot1.Visible.Should().BeTrue();
        card.Slot1.ThemeTone.Should().Be("primary-blue");
        card.Slot1.DrillDownUrl.Should().Be("pickPanelMonitoreo.aspx?Nombre=En%20Ruta%20Norte");
        card.Slot2.Visible.Should().BeTrue();
        card.Slot2.ThemeTone.Should().Be("neutral-gray");
        card.Slot3.Visible.Should().BeFalse();
        card.Slot4.Visible.Should().BeTrue();
        dash.Value.SummaryRows.Should().ContainSingle(x => x.SummaryCategory == "VIAJES ACTIVOS" && x.SummaryCount == 17);
    }

    [Fact]
    public async Task L951_AccountingParameters_ShouldValidatePossibleValuesAndRequiredAccountConditionally()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        var p1 = await gov.SaveAccountingParameterConfigLegacyAsync(new(
            null, 1, "CXP", "TIPO_POLIZA", "DIARIO", null, null, null, "Tipo de poliza automatica",
            CaptureParameterValue: true, PossibleValuesCsv: "DIARIO, EGRESO, PROVISION", AccountRequired: false, User: "admin"));
        p1.IsSuccess.Should().BeTrue();
        p1.Value!.PossibleValuesOptions.Should().Equal("DIARIO", "EGRESO", "PROVISION");

        var invalidOpt = await gov.SaveAccountingParameterConfigLegacyAsync(new(
            p1.Value.Id, 1, "CXP", "TIPO_POLIZA", SelectedValue: "INVALIDO", User: "admin"));
        invalidOpt.IsSuccess.Should().BeFalse();
        invalidOpt.ErrorCode.Should().Be("INVALID_PARAMETER_VALUE");

        var acctReqMissing = await gov.SaveAccountingParameterConfigLegacyAsync(new(
            null, 1, "BANCOS", "CUENTA_PUENTE", null, null, null, null, "Cuenta puente",
            CaptureParameterValue: false, PossibleValuesCsv: "", AccountRequired: true, User: "admin"));
        acctReqMissing.IsSuccess.Should().BeFalse();
        acctReqMissing.ErrorCode.Should().Be("ACCOUNT_REQUIRED");

        var acctReqOk = await gov.SaveAccountingParameterConfigLegacyAsync(new(
            null, 1, "BANCOS", "CUENTA_PUENTE", null, 1050, "1105-001", "Bancos Moneda Nacional", "Cuenta puente",
            CaptureParameterValue: false, PossibleValuesCsv: "", AccountRequired: true, User: "admin"));
        acctReqOk.IsSuccess.Should().BeTrue();

        var filtered = await gov.QueryAccountingParametersLegacyAsync(1, "PUENTE");
        filtered.Value!.Should().ContainSingle(x => x.AccountId == 1050 && x.AccountCode == "1105-001");
    }

    [Fact]
    public async Task L952_And_L954_VolumetricControlsAndEngineCutLogs_ShouldRejectDuplicateSatCodeAndQueryDispatches()
    {
        await using var ctx = CreateDbContext();
        var bi = CreateExecutiveService(ctx);
        var sec = CreateSecurityService(ctx);

        var header = await bi.SaveVolumetricControlHeaderLegacyAsync(new(1, 18.45m, "TERMINAL PEMEX CADEREYTA", "admin"));
        header.IsSuccess.Should().BeTrue();
        var paramId = header.Value!.Id;

        var prod1 = await bi.AddVolumetricControlSatProductLegacyAsync(new(1, paramId, "15101514", "DIESEL AUTOMOTRIZ ULTRA BAJO AZUFRE", "admin"));
        prod1.IsSuccess.Should().BeTrue();

        var dupProd = await bi.AddVolumetricControlSatProductLegacyAsync(new(1, paramId, "15101514", "DIESEL DUPLICADO", "admin"));
        dupProd.IsSuccess.Should().BeFalse();
        dupProd.ErrorCode.Should().Be("DUPLICATE_SAT_PRODUCT");

        var del = await bi.DeleteVolumetricControlSatProductLegacyAsync(1, prod1.Value!.Id, "admin");
        del.IsSuccess.Should().BeTrue();

        var cfgAfter = await bi.GetVolumetricControlConfigLegacyAsync(1);
        cfgAfter.Value!.AverageUnitFreightCostPerKm.Should().Be(18.45m);
        cfgAfter.Value.Products.Should().BeEmpty();

        await sec.ExecuteEngineCutProtocolLegacyAsync(new ExecuteEngineCutProtocolLegacyRequest(
            1, 401, "T-401", "864501040001122", "Activar", "DETENCION_SEGURA", "MONITOR_JEFE", "FMB640", "8110001122", 15, "12.9V", "95%", "25.68", "-100.31"));
        await sec.ExecuteEngineCutProtocolLegacyAsync(new ExecuteEngineCutProtocolLegacyRequest(
            1, 401, "T-401", "864501040001122", "Desactivar", "LIBERACION_AUTORIZADA", "MONITOR_JEFE", "FMB640", "8110001122", 0, "13.1V", "97%", "25.68", "-100.31"));

        var logsSummary = await bi.QueryRemoteEngineCutLogsLegacyAsync(1, imei: "864501040001122");
        logsSummary.IsSuccess.Should().BeTrue();
        logsSummary.Value!.TotalLogs.Should().Be(2);
        logsSummary.Value.ActivateCommandsCount.Should().Be(1);
        logsSummary.Value.RestoreCommandsCount.Should().Be(1);
        logsSummary.Value.MaxSpeedRecordedKmH.Should().Be(15);

        var actOnly = await bi.QueryRemoteEngineCutLogsLegacyAsync(1, actionType: "Activar");
        actOnly.Value!.Items.Should().ContainSingle(x => x.CommandText == "setdigout 1111");
    }
}
