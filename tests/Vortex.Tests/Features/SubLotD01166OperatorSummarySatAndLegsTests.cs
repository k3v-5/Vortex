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

public class SubLotD01166OperatorSummarySatAndLegsTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"D01166_SatLegs_{Guid.NewGuid():N}")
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
    public async Task L881_And_L882_OperatorSummaryAndSatReceipt_ShouldComputeNetAndRequireUuidWhenStamped()
    {
        await using var db = CreateDbContext();
        var trSvc = CreateTreasuryService(db);

        var sum = await trSvc.UpsertOperatorSettlementSummaryLegacyAsync(new UpsertOperatorSettlementSummaryLegacyRequest(
            0, 1, "LIQ-881", DateTime.UtcNow, "PEDRO GOMEZ", "PORCENTAJE", 1450m, 45000m, 9500m, 1500m, "MXN", "APLICADA", "liq"));
        sum.Value!.NetPayableAmount.Should().Be(8000m);

        var badStamp = await trSvc.UpsertSettlementPayrollSatReceiptLegacyAsync(new UpsertSettlementPayrollSatReceiptLegacyRequest(
            0, 1, "LIQ-881", "PEDRO GOMEZ", "", 8000m, "TIMBRADO", "nomina"));
        badStamp.IsSuccess.Should().BeFalse();
        badStamp.ErrorCode.Should().Be("MISSING_SAT_UUID");

        var stamped = await trSvc.UpsertSettlementPayrollSatReceiptLegacyAsync(new UpsertSettlementPayrollSatReceiptLegacyRequest(
            0, 1, "LIQ-881", "PEDRO GOMEZ", "550e8400-e29b-41d4-a716-446655440000", 8000m, "TIMBRADO", "nomina"));
        stamped.IsSuccess.Should().BeTrue();
        stamped.Value!.StampedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task L883_RouteLegsPayment_ShouldComputeKmAndPercentageModes()
    {
        await using var db = CreateDbContext();
        var trSvc = CreateTreasuryService(db);

        var kmLeg = await trSvc.UpsertOperatorSettlementRouteLegLegacyAsync(new UpsertOperatorSettlementRouteLegLegacyRequest(
            0, 1, 70, "OA-10", "MTY", "QRO", 700m, true, 18000m, 3.5m, "KM", "liq"));
        kmLeg.Value!.SubtotalLegEarnings.Should().Be(2450m);

        var pctLeg = await trSvc.UpsertOperatorSettlementRouteLegLegacyAsync(new UpsertOperatorSettlementRouteLegLegacyRequest(
            0, 1, 70, "OA-11", "QRO", "CDMX", 220m, true, 12000m, 15m, "PORCENTAJE", "liq"));
        pctLeg.Value!.SubtotalLegEarnings.Should().Be(1800m);
    }
}
