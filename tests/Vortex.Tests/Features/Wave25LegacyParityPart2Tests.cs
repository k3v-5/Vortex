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
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave25LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave25Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L400ToL855_TreasuryPettyCashBillingAssignmentAndGovernance_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();

        var trsSvc = new TreasuryService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(),
            Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(),
            Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
            Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trsSvc.SaveTreasuryLayoutsLedgersOrDepositsWave25Async(
            new TreasuryLayoutsLedgersDepositsWave25Request(CompanyOne, "LAYOUT_PROV", "LAY-25", 12500m, "102-01")))
            .IsSuccess.Should().BeTrue();

        var pcSvc = new PettyCashService(ctx, Mock.Of<ITenantPolicyProvider>());
        (await pcSvc.SavePettyCashReplenishmentOrExtraordinaryWave25Async(
            new PettyCashReplenishmentsExtraordinaryWave25Request(CompanyOne, 99999, "REPOSICION", "REP-FAIL", 500m)))
            .Error.Should().Contain("no encontrada");
        (await pcSvc.SavePettyCashReplenishmentOrExtraordinaryWave25Async(
            new PettyCashReplenishmentsExtraordinaryWave25Request(CompanyOne, 0, "GASTO_EXT", "GX-25", 750m)))
            .IsSuccess.Should().BeTrue();

        var invSvc = new InvoiceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IPacTimbradoService>());
        (await invSvc.SaveBillingPendingStampingOrSettlementWave25Async(
            new BillingPendingStampingSettlementsWave25Request(CompanyOne, "TIMBRAR_NISSAN", "NIS-25", 8900m, "MXN")))
            .IsSuccess.Should().BeTrue();

        var aoSvc = new AssignmentOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<AssignmentOrderService>.Instance);
        (await aoSvc.SaveAssignmentAvailabilityDispersionOrRouteWave25Async(
            new AssignmentAvailabilityDispersionRouteWave25Request(CompanyOne, "DISPERSION", "DISP-25", 1)))
            .IsSuccess.Should().BeTrue();

        var govSvc = new CorporateGovernanceService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);
        (await govSvc.SaveGovernanceCrmAttachmentsKpiOrWarehouseWave25Async(
            new GovernanceCrmAttachmentsKpiWarehouseWave25Request(CompanyOne, "PAIS", "MEX", "México")))
            .IsSuccess.Should().BeTrue();

        new TreasuryLayoutsLedgersDepositsWave25RequestValidator()
            .Validate(new TreasuryLayoutsLedgersDepositsWave25Request(CompanyOne, "LAYOUT", "L1", -1m)).IsValid.Should().BeFalse();
        new GovernanceCrmAttachmentsKpiWarehouseWave25RequestValidator()
            .Validate(new GovernanceCrmAttachmentsKpiWarehouseWave25Request(CompanyOne, "KPI", "", "T")).IsValid.Should().BeFalse();
    }
}
