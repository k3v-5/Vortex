using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01173NettingAndPayrollCalcTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01173B_{Guid.NewGuid():N}")
            .Options);

    private static PayrollService CreatePayrollService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
        Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(),
        Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
        Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(),
        Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());

    [Fact]
    public async Task L923_ClientVendorNetting_ShouldEnforceMixedPartyLockAndStampLifecycle()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        var header = await gov.CreateClientVendorNettingHeaderLegacyAsync(new(
            1, 400, "Transportes Integrados SA", 1m, null, "cxp"));
        header.IsSuccess.Should().BeTrue();
        header.Value!.SatPaymentForm.Should().Be("17");

        var wrongParty = await gov.AddClientVendorNettingLineLegacyAsync(new(
            1, header.Value.Id, "COMPROBANTE_FISCAL", 10, "F-100", 999, 5000m, 2500m, "cxp"));
        wrongParty.IsSuccess.Should().BeFalse();
        wrongParty.ErrorCode.Should().Be("MIXED_PARTY_NOT_ALLOWED");

        var cf = await gov.AddClientVendorNettingLineLegacyAsync(new(
            1, header.Value.Id, "COMPROBANTE_FISCAL", 10, "F-100", 400, 10000m, 8000m, "cxp"));
        cf.IsSuccess.Should().BeTrue();

        var applied = await gov.ApplyClientVendorNettingLegacyAsync(1, header.Value.Id, "cxp");
        applied.IsSuccess.Should().BeTrue();
        applied.Value!.Status.Should().Be("APLICADO");
        applied.Value.TotalCustomerApplied.Should().Be(8000m);

        var unapplied = await gov.UnapplyClientVendorNettingLegacyAsync(1, header.Value.Id, "cxp");
        unapplied.IsSuccess.Should().BeTrue();
        unapplied.Value!.Status.Should().Be("PENDIENTE");

        await gov.ApplyClientVendorNettingLegacyAsync(1, header.Value.Id, "cxp");
        var stamped = await gov.StampClientVendorNettingLegacyAsync(1, header.Value.Id, "cfdi");
        stamped.IsSuccess.Should().BeTrue();
        stamped.Value!.CfdiUuid.Should().NotBeNullOrWhiteSpace();

        var blockedUnapply = await gov.UnapplyClientVendorNettingLegacyAsync(1, header.Value.Id, "cfdi");
        blockedUnapply.IsSuccess.Should().BeFalse();
        blockedUnapply.ErrorCode.Should().Be("CANNOT_UNAPPLY_STAMPED_NETTING");

        var cancelled = await gov.CancelClientVendorNettingLegacyAsync(1, header.Value.Id, "cfdi");
        cancelled.IsSuccess.Should().BeTrue();
        cancelled.Value!.Status.Should().Be("CANCELADO");
        cancelled.Value.CancellationMotivo.Should().Be("03");
    }

    [Fact]
    public async Task L924_And_L925_PayrollCalculatorAndReceiptCostCenters_ShouldMatchLegacyMathAndClear()
    {
        await using var ctx = CreateDbContext();
        var payroll = CreatePayrollService(ctx);

        var sim = await payroll.CalculatePayrollSalarySimulationLegacyAsync(new(
            1, "Juan Perez", "MENSUAL", 30, 108.57m, 15m, 12m, 25m, 15000m, null, 10m, "rh"));
        sim.IsSuccess.Should().BeTrue();
        sim.Value!.IntegrationFactor.Should().Be(1.05m);
        sim.Value.DailySalary.Should().Be(500m);
        sim.Value.IntegratedDailySalary.Should().Be(525m);
        sim.Value.ImssWorkerQuota.Should().BeGreaterThan(0m);

        var targetNetSim = await payroll.CalculatePayrollSalarySimulationLegacyAsync(new(
            1, "Mario Solis", "MENSUAL", 30, 108.57m, 15m, 12m, 25m, null, 12000m, 10m, "rh"));
        targetNetSim.IsSuccess.Should().BeTrue();
        targetNetSim.Value!.NetPeriodIncome.Should().BeApproximately(12000m, 0.5m);

        var rec = await payroll.SavePayrollReceiptCostCenterLegacyAsync(new(
            1, 8001, "NOM-2026-22", 1, 22, "Operador 1", 9500m, 0, string.Empty, string.Empty, "nomina"));
        rec.IsSuccess.Should().BeTrue();

        var assigned = await payroll.BatchAssignReceiptCostCenterLegacyAsync(new(
            1, [rec.Value!.Id], 301, "CC-FLT-MTY", "Flota Monterrey", "contabilidad"));
        assigned.IsSuccess.Should().BeTrue();
        assigned.Value![0].CostCenterCode.Should().Be("CC-FLT-MTY");

        var cleared = await payroll.ClearPayrollReceiptCostCenterLegacyAsync(1, rec.Value.Id, "contabilidad");
        cleared.IsSuccess.Should().BeTrue();
        cleared.Value!.CostCenterId.Should().Be(0);
        cleared.Value.CostCenterCode.Should().BeEmpty();
    }
}
