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

public class SubLotD01172BankMovementsHostlerAndTransferTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01172B_{Guid.NewGuid():N}")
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
    public async Task L916_And_L917_BankMovements_ShouldComputeRunningBalanceAndValidateMonthlyPdfRange()
    {
        await using var ctx = CreateDbContext();
        var treasury = CreateTreasuryService(ctx);
        var monthStart = new DateTime(2026, 11, 1);
        var monthEnd = new DateTime(2026, 11, 30);

        await treasury.SaveBankMovementLegacyAsync(new(
            1, "BBVA-001", "CLABE-99", "DEPOSITO", 1, "SALDO INICIAL", "Empresa", "SI-01", 0, monthStart, 10000m, 0m, 0m, "POL-0", "Activa", 0, "tesoreria"));
        var dep = await treasury.SaveBankMovementLegacyAsync(new(
            1, "BBVA-001", "CLABE-88", "TRANSFERENCIA", 1, "Pago cliente", "Cliente X", "REF-10", 10, monthStart.AddDays(3), 10000m, 0m, 5000m, "POL-1", "Activa", 2, "tesoreria"));
        await treasury.SaveBankMovementLegacyAsync(new(
            1, "BBVA-001", "CLABE-77", "CARGO", -1, "Pago proveedor", "Proveedor Y", "REF-11", 0, monthStart.AddDays(5), 10000m, 2000m, 0m, "POL-2", "Cancelada", 0, "tesoreria"));

        var partialMonth = await treasury.AttachBankStatementPdfLegacyAsync(new(
            1, "BBVA-001", monthStart, monthStart.AddDays(15), "edo_cta.pdf", "tesoreria"));
        partialMonth.IsSuccess.Should().BeFalse();
        partialMonth.ErrorCode.Should().Be("FULL_MONTH_RANGE_REQUIRED");

        var nonPdf = await treasury.AttachBankStatementPdfLegacyAsync(new(
            1, "BBVA-001", monthStart, monthEnd, "edo_cta.xlsx", "tesoreria"));
        nonPdf.IsSuccess.Should().BeFalse();
        nonPdf.ErrorCode.Should().Be("PDF_ONLY_ALLOWED");

        var attached = await treasury.AttachBankStatementPdfLegacyAsync(new(
            1, "BBVA-001", monthStart, monthEnd, "edo_cta_nov.pdf", "tesoreria"));
        attached.IsSuccess.Should().BeTrue();

        var updated = await treasury.UpdateBankMovementEditableLegacyAsync(1, dep.Value!.Id, new(
            1, "BBVA-001", "CLABE-88", "TRANSFERENCIA", 1, "Pago cliente ajustado", "Cliente X", "REF-10A", 10, monthStart.AddDays(3), 10000m, 0m, 6000m, "POL-1", "Activa", 3, "editor"));
        updated.IsSuccess.Should().BeTrue();

        var summary = await treasury.QueryBankMovementsLegacyAsync(1, "BBVA-001", monthStart, monthEnd);
        summary.IsSuccess.Should().BeTrue();
        summary.Value!.InitialBalance.Should().Be(10000m);
        summary.Value.TotalDeposits.Should().Be(6000m);
        summary.Value.TotalWithdrawals.Should().Be(2000m);
        summary.Value.EndingBalance.Should().Be(14000m);
        summary.Value.HasMonthlyStatementPdf.Should().BeTrue();
        summary.Value.Items[2].IsPolicyCancelledRedAlert.Should().BeTrue();

        var deletedPdf = await treasury.DeleteBankStatementPdfLegacyAsync(1, "BBVA-001", "tesoreria");
        deletedPdf.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task L918_And_L919_HostlerYardAndTransferLegs_ShouldValidateSpotsLocalitiesAndEndTimestamps()
    {
        await using var ctx = CreateDbContext();
        var fleet = new FleetMasterService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<FleetMasterService>.Instance,
            new CreateUnitValidator(), new UpdateUnitValidator(), new CreateCompanyValidator(), new UpdateCompanyValidator());

        var sameSpot = await fleet.SaveInternalYardHostlerMovementLegacyAsync(new(
            1, "PAT-01", "PATIO NLD", "REM-53", "ANDEN-1", "ANDEN-1", "MULA-02", "Juan", "ANDEN", "SOLICITADO", "ALTA", "patio"));
        sameSpot.IsSuccess.Should().BeFalse();
        sameSpot.ErrorCode.Should().Be("SAME_ORIGIN_AND_DESTINATION_SPOT");

        var hostler = await fleet.SaveInternalYardHostlerMovementLegacyAsync(new(
            1, "PAT-01", "PATIO NLD", "REM-53", "ANDEN-1", "CAJON-18", "MULA-02", "Juan", "ANDEN", "EN_PROCESO", "ALTA", "patio"));
        hostler.IsSuccess.Should().BeTrue();

        var sameLocality = await fleet.SaveInternationalTransferLegLegacyAsync(new(
            1, 700, "RM-1", "RM-2", 10, "Nuevo Laredo", 10, "Nuevo Laredo", 99, "Cruces", null, "transfer"));
        sameLocality.IsSuccess.Should().BeFalse();

        var assignedTime = new DateTime(2026, 11, 30, 10, 0, 0, DateTimeKind.Utc);
        var leg = await fleet.SaveInternationalTransferLegLegacyAsync(new(
            1, 700, "RM-1", "RM-2", 10, "Nuevo Laredo", 20, "Laredo TX", 99, "Cruce Puente III", assignedTime, "transfer"));
        leg.IsSuccess.Should().BeTrue();

        var earlyEnd = await fleet.CompleteInternationalTransferLegLegacyAsync(new(1, leg.Value!.Id, assignedTime.AddHours(-1), "transfer"));
        earlyEnd.IsSuccess.Should().BeFalse();
        earlyEnd.ErrorCode.Should().Be("INVALID_END_TIMESTAMP");

        var completed = await fleet.CompleteInternationalTransferLegLegacyAsync(new(1, leg.Value.Id, assignedTime.AddHours(2), "transfer"));
        completed.IsSuccess.Should().BeTrue();
        completed.Value!.SegmentStatus.Should().Be("COMPLETADO");

        var doubleComplete = await fleet.CompleteInternationalTransferLegLegacyAsync(new(1, leg.Value.Id, assignedTime.AddHours(3), "transfer"));
        doubleComplete.IsSuccess.Should().BeFalse();
        doubleComplete.ErrorCode.Should().Be("TRANSFER_LEG_ALREADY_COMPLETED");
    }
}
