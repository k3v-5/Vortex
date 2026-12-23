using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01166TeamSettlementDeductionsAndMarginTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01166_TeamDed_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L878_And_L879_TeamSettlementFormulaAndDeductionsSummary_ShouldComputeNetAndFiscalTotals()
    {
        await using var db = CreateDbContext();
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);

        var trSvc = new TreasuryService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());

        var saved = await trSvc.SaveTeamDriverSettlementCalculationLegacyAsync(new SaveTeamDriverSettlementCalculationLegacyRequest(
            0, 1, "TOK-B1", 10, "TITULAR", 20, "AYUDANTE", "DOLARES", 19.5m,
            5000m, 3000m, 1000m, 500m, 1200m, 600m, 400m, 200m, 300m, 100m, "101,102", "liq"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.CurrencyCode.Should().Be("USD");
        saved.Value.PrimaryNetTotal.Should().Be(5300m);
        saved.Value.SecondaryNetTotal.Should().Be(3200m);

        var gen = await trSvc.GenerateTeamDriverSettlementLegacyAsync(1, saved.Value.Id, "liq");
        gen.Value!.Status.Should().Be("GENERADA");
        gen.Value.ReportFileKey.Should().Be("Qr_Liquidacion.rpt");

        await trSvc.UpsertSettlementDeductionDetailLegacyAsync(new UpsertSettlementDeductionDetailLegacyRequest(
            0, 1, 90, "TITULAR", "ISR", "Retencion ISR", 450m, "002", true, "REC-01", "liq"));
        await trSvc.UpsertSettlementDeductionDetailLegacyAsync(new UpsertSettlementDeductionDetailLegacyRequest(
            0, 1, 90, "TITULAR", "ANTICIPO", "Anticipo caja", 800m, "", false, "ANT-05", "liq"));

        var summary = await trSvc.QuerySettlementDeductionDetailsLegacyAsync(1, settlementId: 90);
        summary.Value!.TotalAmount.Should().Be(1250m);
        summary.Value.FiscalAmount.Should().Be(450m);
        summary.Value.NonFiscalAmount.Should().Be(800m);
    }

    [Fact]
    public async Task L880_TripSettlementMarginBi_ShouldComputeGrossProfitPercentAndEvaluation()
    {
        await using var db = CreateDbContext();
        var fleetSvc = new FleetMasterService(
            db, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new Vortex.Application.Features.FleetMaster.Validators.CreateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateUnitValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.CreateCompanyValidator(),
            new Vortex.Application.Features.FleetMaster.Validators.UpdateCompanyValidator());

        var high = await fleetSvc.UpsertTripSettlementMarginBiLegacyAsync(new UpsertTripSettlementMarginBiLegacyRequest(
            0, 1, "ORD-900", "Ford Motor", "MTY-SILAO", 500m, 20000m, 14000m, "bi"));
        high.Value!.GrossProfitMxn.Should().Be(6000m);
        high.Value.ProfitMarginPercent.Should().Be(30m);
        high.Value.MarginPerKm.Should().Be(12m);
        high.Value.ProfitabilityEvaluation.Should().Be("RENTABLE");
    }
}
