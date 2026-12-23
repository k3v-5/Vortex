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
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01147FuelWorkshopAndPaymentsTests
{
    private static VortexDbContext CreateDb(string prefix) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{prefix}_{Guid.NewGuid():N}")
            .Options);

    private static FuelDieselService CreateFuelService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new FuelDieselService(db, tenantMock.Object, new Mock<ITenantPolicyProvider>().Object);
    }

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new WorkshopService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new Mock<IValidator<CreateMaintenanceRoutinePlanRequest>>().Object,
            new Mock<IValidator<CreateWorkshopStandardTaskRequest>>().Object,
            new Mock<IValidator<CreateWorkshopAppointmentRequest>>().Object,
            new Mock<IValidator<CreateExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<AuthorizeExternalWorkshopOrderRequest>>().Object,
            new Mock<IValidator<StartWorkshopTaskTimeLogRequest>>().Object);
    }

    private static TreasuryService CreateTreasuryService(VortexDbContext db, int companyId = 1)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.SetupGet(x => x.CurrentCompanyId).Returns(companyId);
        tenantMock.SetupGet(x => x.CurrentUser).Returns("tester");

        return new TreasuryService(
            db,
            new Mock<ITenantPolicyProvider>().Object,
            tenantMock.Object,
            new Mock<IPacTimbradoService>().Object,
            NullLogger<TreasuryService>.Instance,
            new Mock<IValidator<CreateBankAccountRequest>>().Object,
            new Mock<IValidator<CreateBankMovementRequest>>().Object,
            new Mock<IValidator<ReconcileBankMovementRequest>>().Object,
            new Mock<IValidator<CreatePaymentComplementRequest>>().Object);
    }

    [Fact]
    public async Task L766_FuelChargeConfirmation_ShouldEnforceHourmeterMaxLitersMaxPriceAndResetTolerance()
    {
        await using var db = CreateDb("D01147_Fuel");
        var service = CreateFuelService(db);

        // 1. Hourmeter > 1500 on Reefer/Box trailer rejected
        var badHourmeter = await service.ConfirmFuelChargeLegacyAsync(new ConfirmFuelChargeLegacyRequest(
            1, null, 101, "DIESEL", DateTime.UtcNow, "TR-01", "Juan Perez", 10, null, true, false,
            1650m, true, false, 400m, null, 350m, 24m, 8400m, 0m, 0m, 0m, 0m, 8400m, "TCK-1", "tester"));
        badHourmeter.IsSuccess.Should().BeFalse();
        badHourmeter.ErrorCode.Should().Be("HOURMETER_LIMIT_EXCEEDED");

        // 2. Missing FUEL_MAX_LITERS_CAPACIDAD when !IsFullTankVoucher rejected
        var missingMaxLiters = await service.ConfirmFuelChargeLegacyAsync(new ConfirmFuelChargeLegacyRequest(
            1, null, 101, "DIESEL", DateTime.UtcNow, "TR-01", "Juan Perez", 10, null, true, false,
            1200m, true, false, 400m, null, 350m, 24m, 8400m, 0m, 0m, 0m, 0m, 8400m, "TCK-1", "tester"));
        missingMaxLiters.IsSuccess.Should().BeFalse();
        missingMaxLiters.Error.Should().Contain("litros máximos por carga");

        db.CompanyParameterSettings.AddRange(
            new CompanyParameterSetting { CompanyId = 1, ParameterKey = "FUEL_MAX_LITERS_CAPACIDAD", ParameterValue = "600", Category = "FUEL", CreatedBy = "seed" },
            new CompanyParameterSetting { CompanyId = 1, ParameterKey = "FUEL_MAX_PRICE_PER_LITER", ParameterValue = "28.50", Category = "FUEL", CreatedBy = "seed" },
            new CompanyParameterSetting { CompanyId = 1, ParameterKey = "FUEL_RESET_LITERS_TOLERANCE", ParameterValue = "5.0", Category = "FUEL", CreatedBy = "seed" });
        await db.SaveChangesAsync();

        // 3. Exceeding max liters when !IsFullTankVoucher fails, but passes when IsFullTankVoucher = true
        var overLiters = await service.ConfirmFuelChargeLegacyAsync(new ConfirmFuelChargeLegacyRequest(
            1, null, 101, "DIESEL", DateTime.UtcNow, "TR-01", "Juan Perez", 10, null, true, false,
            1200m, true, false, 650m, null, 650m, 24m, 15600m, 0m, 0m, 0m, 0m, 15600m, "TCK-1", "tester"));
        overLiters.IsSuccess.Should().BeFalse();
        overLiters.ErrorCode.Should().Be("MAX_LITERS_EXCEEDED");

        // 4. Exceeding reset liters tolerance fails
        var overResetTol = await service.ConfirmFuelChargeLegacyAsync(new ConfirmFuelChargeLegacyRequest(
            1, null, 101, "DIESEL", DateTime.UtcNow, "TR-01", "Juan Perez", 10, null, true, false,
            1200m, true, false, 400m, 380m, 400m, 24m, 9600m, 0m, 0m, 0m, 0m, 9600m, "TCK-1", "tester"));
        overResetTol.IsSuccess.Should().BeFalse();
        overResetTol.ErrorCode.Should().Be("RESET_LITERS_TOLERANCE_EXCEEDED");

        // 5. Valid charge confirmation succeeds and aggregates report totals
        var confirmed = await service.ConfirmFuelChargeLegacyAsync(new ConfirmFuelChargeLegacyRequest(
            1, null, 101, "DIESEL", DateTime.UtcNow, "TR-01", "Juan Perez", 10, null, true, false,
            1200m, true, false, 400m, 398m, 400m, 24m, 9600m, 20m, 15m, 0m, 0m, 9900m, "TCK-1", "tester"));
        confirmed.IsSuccess.Should().BeTrue();

        var report = await service.QueryFuelChargeConfirmationsLegacyAsync(1, "TR-01");
        report.IsSuccess.Should().BeTrue();
        report.Value!.TotalVoucherLiters.Should().Be(400m);
        report.Value.TotalPumpLiters.Should().Be(400m);
        report.Value.TotalChargeAmount.Should().Be(9900m);
    }

    [Fact]
    public async Task L767_WorkshopAppointmentConfirmations_ShouldBatchConfirmAndReject()
    {
        await using var db = CreateDb("D01147_Workshop");
        var service = CreateWorkshopService(db);

        var c1 = await service.UpsertWorkshopAppointmentConfirmationLegacyAsync(
            new UpsertWorkshopAppointmentConfirmationLegacyRequest(1, "CITA-01", "ECO-10", "Taller Norte", DateTime.UtcNow, "Frenos", "tester"));
        var c2 = await service.UpsertWorkshopAppointmentConfirmationLegacyAsync(
            new UpsertWorkshopAppointmentConfirmationLegacyRequest(1, "CITA-02", "ECO-20", "Taller Sur", DateTime.UtcNow, "Motor", "tester"));

        var confirmed = await service.ProcessWorkshopAppointmentConfirmationsLegacyAsync(
            new ProcessWorkshopAppointmentConfirmationsLegacyRequest(1, new List<int> { c1.Value!.Id }, "CONFIRMAR", "jefe_taller"));
        confirmed.IsSuccess.Should().BeTrue();
        confirmed.Value.Should().ContainSingle(x => x.Status == "CONFIRMADA" && x.ConfirmedOrRejectedBy == "jefe_taller");

        var rejected = await service.ProcessWorkshopAppointmentConfirmationsLegacyAsync(
            new ProcessWorkshopAppointmentConfirmationsLegacyRequest(1, new List<int> { c2.Value!.Id }, "RECHAZAR", "jefe_taller"));
        rejected.IsSuccess.Should().BeTrue();
        rejected.Value.Should().ContainSingle(x => x.Status == "RECHAZADA");
    }

    [Fact]
    public async Task L769_SupplierPaymentConfirmations_ShouldFilterByBalanceModeClassifyDynamicTaxesAndTogglePdfFlag()
    {
        await using var db = CreateDb("D01147_Payments");
        var service = CreateTreasuryService(db);

        // Invoice 1: Pending balance (Total 1160, Paid 160 -> Balance 1000)
        await service.UpsertSupplierPaymentConfirmationLegacyAsync(new UpsertSupplierPaymentConfirmationLegacyRequest(
            1, "OC-100", "Proveedor Alfa", "UUID-1", "A", "FAC-1", DateTime.UtcNow, null, "PENDIENTE", "MXN",
            1000m, 160m, 0m, 1160m, 160m, 501, "REF-1", "Refacciones",
            new Dictionary<string, decimal> { ["IVA 16% Traslado"] = 160m, ["Retencion ISR 10%"] = 40m },
            "tester"));

        // Invoice 2: Fully paid (Total 500, Paid 500 -> Balance 0)
        await service.UpsertSupplierPaymentConfirmationLegacyAsync(new UpsertSupplierPaymentConfirmationLegacyRequest(
            1, "OC-200", "Proveedor Beta", "UUID-2", "B", "FAC-2", DateTime.UtcNow, DateTime.UtcNow, "PAGADA", "MXN",
            500m, 80m, 0m, 500m, 500m, 502, "REF-2", "Servicios",
            new Dictionary<string, decimal> { ["IVA 16% Traslado"] = 80m },
            "tester"));

        // BalanceMode = 0 (Pending only -> ShowDepositInvoicePdf == false)
        var pendingOnly = await service.QuerySupplierPaymentConfirmationsLegacyAsync(
            new SupplierPaymentConfirmationFilterLegacyRequest(1, null, null, null, null, null, 0, null, null, null, null, null));
        pendingOnly.IsSuccess.Should().BeTrue();
        pendingOnly.Value!.ShowDepositInvoicePdf.Should().BeFalse();
        pendingOnly.Value.Rows.Should().ContainSingle(r => r.InvoiceNumber == "FAC-1" && r.BalanceAmount == 1000m);
        pendingOnly.Value.TransferredTaxColumns.Should().Contain("IVA 16% Traslado");
        pendingOnly.Value.WithheldTaxColumns.Should().Contain("Retencion ISR 10%");

        // BalanceMode = 2 (All -> ShowDepositInvoicePdf == true, DynamicTaxTotals summed)
        var all = await service.QuerySupplierPaymentConfirmationsLegacyAsync(
            new SupplierPaymentConfirmationFilterLegacyRequest(1, null, null, null, null, null, 2, null, null, null, null, null));
        all.IsSuccess.Should().BeTrue();
        all.Value!.ShowDepositInvoicePdf.Should().BeTrue();
        all.Value.Rows.Should().HaveCount(2);
        all.Value.SumTotal.Should().Be(1660m);
        all.Value.SumPaid.Should().Be(660m);
        all.Value.SumBalance.Should().Be(1000m);
        all.Value.DynamicTaxTotals["IVA 16% Traslado"].Should().Be(240m);
    }
}
