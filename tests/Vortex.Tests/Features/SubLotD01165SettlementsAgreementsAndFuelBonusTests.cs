using System;
using System.Collections.Generic;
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

public class SubLotD01165SettlementsAgreementsAndFuelBonusTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01165_SettleFuel_{Guid.NewGuid():N}")
            .Options);

    private static TreasuryService CreateTreasuryService(VortexDbContext db)
    {
        var tenantCtx = new Mock<ITenantContext>();
        tenantCtx.Setup(t => t.CurrentCompanyId).Returns(1);
        return new TreasuryService(
            db, Mock.Of<ITenantPolicyProvider>(), tenantCtx.Object, Mock.Of<IPacTimbradoService>(),
            NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());
    }

    [Fact]
    public async Task L875_And_L876_SettlementControlAndGroupedAgreement_ShouldEnforceRealKmExclusionAndConcept()
    {
        await using var db = CreateDbContext();
        var trSvc = CreateTreasuryService(db);

        var ctrl = await trSvc.UpsertDriverTripSettlementControlLegacyAsync(new UpsertDriverTripSettlementControlLegacyRequest(
            0, 1, 50, 200, "CARLOS RUIZ", 300, "BIT-300", 1, 4500m, 800m, 800m, "liq"));
        var kmUpdated = await trSvc.UpdateSettlementBitacoraRealKmLegacyAsync(
            new UpdateSettlementBitacoraRealKmLegacyRequest(1, ctrl.Value!.Id, 825m, "liq"));
        kmUpdated.Value!.RealKm.Should().Be(825m);

        var advSettled = await trSvc.MarkSettlementAdvanceSettledLegacyAsync(1, ctrl.Value.Id, "liq");
        advSettled.Value!.AdvanceExpenseSettled.Should().BeTrue();

        var excluded = await trSvc.ExcludeBitacoraFromSettlementLegacyAsync(1, ctrl.Value.Id, "liq");
        excluded.Value!.IsExcludedFromSettlement.Should().BeTrue();
        (await trSvc.QueryDriverTripSettlementControlLegacyAsync(1)).Value.Should().BeEmpty();

        var b1 = await trSvc.UpsertPriorSettlementBalanceLegacyAsync(
            new UpsertPriorSettlementBalanceLegacyRequest(0, 1, 200, "CARLOS RUIZ", "LIQ-10", 3000m, "liq"));
        var b2 = await trSvc.UpsertPriorSettlementBalanceLegacyAsync(
            new UpsertPriorSettlementBalanceLegacyRequest(0, 1, 200, "CARLOS RUIZ", "LIQ-11", 1000m, "liq"));

        var noConcept = await trSvc.GenerateGroupedSettlementAgreementLegacyAsync(
            new GenerateGroupedAgreementLegacyRequest(1, 200, new List<int> { b1.Value!.Id }, "", "SEMANAL", 4, DateTime.UtcNow, "liq"));
        noConcept.IsSuccess.Should().BeFalse();
        noConcept.ErrorCode.Should().Be("MISSING_AGREEMENT_CONCEPT");

        var grouped = await trSvc.GenerateGroupedSettlementAgreementLegacyAsync(
            new GenerateGroupedAgreementLegacyRequest(1, 200, new List<int> { b1.Value.Id, b2.Value!.Id }, "CONVENIO ALCANCE", "SEMANAL", 4, DateTime.UtcNow, "liq"));
        grouped.IsSuccess.Should().BeTrue();
        grouped.Value!.GroupedCount.Should().Be(2);
        grouped.Value.TotalAgreedAmount.Should().Be(4000m);
        grouped.Value.InstallmentAmount.Should().Be(1000m);
    }

    [Fact]
    public async Task L877_FuelBonusAudit_ShouldComputeAverageEconomyAndBonusOrPenalty()
    {
        await using var db = CreateDbContext();
        var trSvc = CreateTreasuryService(db);

        var saved = await trSvc.UpsertSettlementFuelBonusAuditLegacyAsync(new UpsertSettlementFuelBonusAuditLegacyRequest(
            0, 1, "LIQ-55", 200, "CARLOS RUIZ", 1200m, 400m, 450m, 2.66m, 22.50m, "liq"));
        saved.IsSuccess.Should().BeTrue();
        saved.Value!.AverageFuelEconomyKmPerLiter.Should().Be(3.0m);
        saved.Value.FuelBonusOrPenaltyAmount.Should().Be(1125m);
    }
}
