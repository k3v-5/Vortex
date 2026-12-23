using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01171PettyCashAuthAndVouchersTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01171A_{Guid.NewGuid():N}")
            .Options);

    private static TreasuryService CreateTreasuryService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    [Fact]
    public async Task L908_PettyCashMovementAuth_ShouldProcessBatchDecisionAndLockAuthorizedMovements()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);
        var today = DateTime.UtcNow.Date;

        var m1 = await treasury.SavePettyCashAuthMovementLegacyAsync(new(
            1, "CCH-001", "CAJA MTY", "Juan Perez", "Peajes", 1200m, today, "PENDIENTE", "Urgente", "solicitante"));
        var m2 = await treasury.SavePettyCashAuthMovementLegacyAsync(new(
            1, "CCH-002", "CAJA MTY", "Luis Diaz", "Maniobra", 800m, today, "PENDIENTE", "Patio", "solicitante"));

        var emptySelection = await treasury.ProcessPettyCashAuthDecisionLegacyAsync(new(1, Array.Empty<int>(), true, "supervisor"));
        emptySelection.IsSuccess.Should().BeFalse();

        var batchApproved = await treasury.ProcessPettyCashAuthDecisionLegacyAsync(new(
            1, [m1.Value!.Id, m2.Value!.Id], true, "supervisor"));
        batchApproved.IsSuccess.Should().BeTrue();
        batchApproved.Value!.Should().OnlyContain(x => x.Status == "AUTORIZADO" && !x.CanModifyDecision);

        var blockedDelete = await treasury.DeletePettyCashAuthMovementLegacyAsync(1, m1.Value.Id, "admin");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.ErrorCode.Should().Be("CANNOT_DELETE_AUTHORIZED_MOVEMENT");
    }

    [Fact]
    public async Task L909_PettyCashVoucherClearance_ShouldExecutePayrollAdjustmentUndoAndTotals()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);
        var today = DateTime.UtcNow.Date;

        var v1 = await treasury.SavePettyCashVoucherClearanceLegacyAsync(new(
            1, "VC-100", 1, "CAJA CENTRAL", "Carlos Ruiz", "Viatico", 2000m, 1400m, today, today, null, "AUTORIZADO", "POL-100", "tesoreria"));
        v1.IsSuccess.Should().BeTrue();
        v1.Value!.PendingBalance.Should().Be(600m);

        var discounted = await treasury.ExecutePettyCashClearanceActionLegacyAsync(new(1, v1.Value.Id, "DESCONTAR", "conta"));
        discounted.IsSuccess.Should().BeTrue();
        discounted.Value!.PayrollAdjustmentType.Should().Be("DESCUENTO VIA NOMINA");
        discounted.Value.Status.Should().Be("COMPROBADO");

        var undone = await treasury.ExecutePettyCashClearanceActionLegacyAsync(new(1, v1.Value.Id, "DESHACER", "conta"));
        undone.Value!.Status.Should().Be("PENDIENTE");
        undone.Value.PayrollAdjustmentType.Should().BeEmpty();

        var policyCleared = await treasury.ExecutePettyCashClearanceActionLegacyAsync(new(1, v1.Value.Id, "ELIMINAR_POLIZA", "conta"));
        policyCleared.Value!.PolicyNumber.Should().BeEmpty();

        var summary = await treasury.QueryPettyCashVouchersLegacyAsync(1);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.TotalRequestedAmount.Should().Be(2000m);
        summary.Value.TotalVerifiedAmount.Should().Be(1400m);
        summary.Value.TotalPendingBalance.Should().Be(600m);
        summary.Value.TotalDeliveredVouchers.Should().Be(2000m);
    }
}
