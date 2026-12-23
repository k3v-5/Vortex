using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01171PettyCashConfirmHistoryAndReplenishmentTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01171B_{Guid.NewGuid():N}")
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
    public async Task L910_PettyCashDeliveryConfirmation_ShouldComputeTotalAndLockAfterDelivery()
    {
        await using var ctx = CreateDbContext();
        var fleet = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());
        var today = DateTime.UtcNow.Date;

        var c1 = await fleet.SavePettyCashConfirmationLegacyAsync(new(
            1, "CONF-01", "CAJA NORTE", "Mario Lopez", "Diesel emergencia", 1500m, today, "AUTORIZADO", "ops"));
        await fleet.SavePettyCashConfirmationLegacyAsync(new(
            1, "CONF-02", "CAJA NORTE", "Pedro Vera", "Talacha", 500m, today, "AUTORIZADO", "ops"));

        var list = await fleet.QueryPettyCashConfirmationsLegacyAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value!.TotalAmount.Should().Be(2000m);

        var delivered = await fleet.DecidePettyCashDeliveryLegacyAsync(new(1, c1.Value!.Id, true, "cajero"));
        delivered.IsSuccess.Should().BeTrue();
        delivered.Value!.DeliveryStatus.Should().Be("ENTREGADO");
        delivered.Value.CanAcceptOrReject.Should().BeFalse();

        var blockedReject = await fleet.DecidePettyCashDeliveryLegacyAsync(new(1, c1.Value.Id, false, "cajero"));
        blockedReject.IsSuccess.Should().BeFalse();
        blockedReject.ErrorCode.Should().Be("ALREADY_DELIVERED");
    }

    [Fact]
    public async Task L911ToL913_ReplenishmentHistoryAndBatches_ShouldGenerateConAndSinReposicionSafely()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);
        var today = DateTime.UtcNow.Date;

        var hist = await treasury.SavePettyCashReplenishmentHistoryLegacyAsync(new(
            1, "HIST-01", "CAJA MTY", "BATCH-911", "Operador 1", 950m, today, "PENDIENTE", "tesoreria"));
        var histAuth = await treasury.DecidePettyCashReplenishmentHistoryLegacyAsync(1, hist.Value!.Id, true, "gerencia");
        histAuth.IsSuccess.Should().BeTrue();
        histAuth.Value!.ReplenishmentStatus.Should().Be("AUTORIZADO");

        var q1 = await treasury.SavePettyCashReplenishmentQueueLegacyAsync(new(
            1, "REP-01", "CAJA SUR", "Beneficiario A", "Gasto A", 1100m, today, "AUTORIZADO", "tesoreria"));
        var q2 = await treasury.SavePettyCashReplenishmentQueueLegacyAsync(new(
            1, "REP-02", "CAJA SUR", "Beneficiario B", "Gasto B", 400m, today, "AUTORIZADO", "tesoreria"));

        var batchRep = await treasury.GeneratePettyCashReplenishmentBatchLegacyAsync(new(
            1, [q1.Value!.Id], false, "cajero"));
        batchRep.IsSuccess.Should().BeTrue();
        batchRep.Value!.ReplenishmentMode.Should().Be("CON_REPOSICION");
        batchRep.Value.TotalBatchAmount.Should().Be(1100m);

        var duplicateBatch = await treasury.GeneratePettyCashReplenishmentBatchLegacyAsync(new(
            1, [q1.Value.Id], false, "cajero"));
        duplicateBatch.IsSuccess.Should().BeFalse();
        duplicateBatch.ErrorCode.Should().Be("ALREADY_REPLENISHED");

        var batchSinRep = await treasury.GeneratePettyCashReplenishmentBatchLegacyAsync(new(
            1, [q2.Value!.Id], true, "cajero"));
        batchSinRep.IsSuccess.Should().BeTrue();
        batchSinRep.Value!.ReplenishmentMode.Should().Be("SIN_REPOSICION");
        batchSinRep.Value.BatchFolio.Should().StartWith("CCH-SR-");
    }
}
