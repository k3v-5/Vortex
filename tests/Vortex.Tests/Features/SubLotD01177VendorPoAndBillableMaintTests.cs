using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01177VendorPoAndBillableMaintTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01177A_{Guid.NewGuid():N}")
            .Options);

    private static WorkshopService CreateWorkshopService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
        Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
        Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
        Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

    [Fact]
    public async Task L944_VendorPurchaseOrders_ShouldFilterByFolioSupplierRequesterStatusAssignedUserAndDates()
    {
        await using var ctx = CreateDbContext();
        var gov = new CorporateGovernanceService(
            ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<CorporateGovernanceService>.Instance);

        var baseDate = new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc);
        await gov.SaveVendorPurchaseOrderLegacyAsync(new(
            1, 4401, "OC-4401", "Refacciones del Norte SA", "Carlos Ruiz", "comprador1", baseDate, 3, 10000m, 11600m, "AUTORIZADA", true, "sys"));
        await gov.SaveVendorPurchaseOrderLegacyAsync(new(
            1, 4402, "OC-4402", "Llantas del Bajio", "Ana Lopez", "comprador2", baseDate.AddDays(2), 1, 5000m, 5800m, "ENTREGADO", false, "sys"));
        await gov.SaveVendorPurchaseOrderLegacyAsync(new(
            1, 4403, "OC-4403", "Refacciones del Norte SA", "Carlos Ruiz", "comprador1", baseDate.AddDays(5), 2, 2000m, 2320m, "PARCIALMENTE ENTREGADO", true, "sys"));

        var bySupplierAndUser = await gov.QueryVendorPurchaseOrdersLegacyAsync(
            1, supplierName: "norte", assignedUser: "COMPRADOR1");
        bySupplierAndUser.IsSuccess.Should().BeTrue();
        bySupplierAndUser.Value.Should().HaveCount(2);

        var todas = await gov.QueryVendorPurchaseOrdersLegacyAsync(1, status: "TODAS", startDateUtc: baseDate, endDateUtc: baseDate.AddDays(3));
        todas.IsSuccess.Should().BeTrue();
        todas.Value.Should().HaveCount(2);

        var exactStatus = await gov.QueryVendorPurchaseOrdersLegacyAsync(1, orderFolio: "4403", status: "PARCIALMENTE ENTREGADO", requesterName: "Ruiz");
        exactStatus.IsSuccess.Should().BeTrue();
        exactStatus.Value.Should().ContainSingle(x => x.PurchaseOrderId == 4403 && x.EmailSent);
    }

    [Fact]
    public async Task L945_And_L946_BillableMaintenance_ShouldEnforceDefaultWindowHoursUpdateAndBillingModes()
    {
        await using var ctx = CreateDbContext();
        var workshop = CreateWorkshopService(ctx);
        var today = DateTime.UtcNow.Date;
        var inMonth = new DateTime(today.Year, today.Month, Math.Min(today.Day, 15), 0, 0, 0, DateTimeKind.Utc);
        var oldMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(-5);

        var o1 = await workshop.SaveBillableMaintenanceOrderLegacyAsync(new(1, 501, "TR-501", "MTY", 10, "Cliente Uno", true, inMonth, 2.5m, 3500m, "taller"));
        var o2 = await workshop.SaveBillableMaintenanceOrderLegacyAsync(new(1, 502, "TR-502", "NLD", 10, "Cliente Uno", true, inMonth, 1.0m, 1800m, "taller"));
        var o3 = await workshop.SaveBillableMaintenanceOrderLegacyAsync(new(1, 503, "TR-503", "GDL", 0, "Publico General", true, today.AddDays(1), 4.0m, 6200m, "taller"));
        await workshop.SaveBillableMaintenanceOrderLegacyAsync(new(1, 504, "TR-504", "MTY", 10, "Cliente Uno", true, oldMonth, 3.0m, 4100m, "taller"));

        var defaultPending = await workshop.QueryBillableMaintenanceOrdersLegacyAsync(1);
        defaultPending.IsSuccess.Should().BeTrue();
        defaultPending.Value!.Should().HaveCount(3);
        defaultPending.Value!.Should().NotContain(x => x.MaintenanceOrderId == 504);

        var excelRows = await workshop.QueryBillableMaintenanceExcelExportLegacyAsync(1);
        excelRows.IsSuccess.Should().BeTrue();
        excelRows.Value!.Should().HaveCount(3);
        excelRows.Value!.Should().Contain(x => x.MaintenanceOrderId == 501 && x.EconomicNumber == "TR-501");

        var negHours = await workshop.UpdateMaintenanceOrderQuotedHoursLegacyAsync(new(1, o1.Value!.Id, -1m, "auditor"));
        negHours.IsSuccess.Should().BeFalse();
        negHours.ErrorCode.Should().Be("VALIDATION_ERROR");

        var okHours = await workshop.UpdateMaintenanceOrderQuotedHoursLegacyAsync(new(1, o1.Value!.Id, 6.75m, "auditor"));
        okHours.IsSuccess.Should().BeTrue();
        okHours.Value!.QuotedHours.Should().Be(6.75m);

        var emptySel = await workshop.SendMaintenanceOrdersToBillingLegacyAsync(new(1, new(), "v2", null, "facturista"));
        emptySel.IsSuccess.Should().BeFalse();
        emptySel.ErrorCode.Should().Be("EMPTY_BILLING_SELECTION");

        var missingClient = await workshop.SendMaintenanceOrdersToBillingLegacyAsync(new(1, new() { o1.Value!.Id, o2.Value!.Id }, "todos", null, "facturista"));
        missingClient.IsSuccess.Should().BeFalse();
        missingClient.ErrorCode.Should().Be("MISSING_CLIENT_FOR_MASTER_BILLING");

        var masterBill = await workshop.SendMaintenanceOrdersToBillingLegacyAsync(new(1, new() { o1.Value!.Id, o2.Value!.Id }, "todos", 10, "facturista"));
        masterBill.IsSuccess.Should().BeTrue();
        masterBill.Value!.GeneratedInvoiceIds.Should().ContainSingle();
        masterBill.Value.BilledOrdersCount.Should().Be(2);
        masterBill.Value.UpdatedOrders.Should().OnlyContain(x => x.BillingStatus == "FACTURADO" && x.GeneratedInvoiceId == masterBill.Value.GeneratedInvoiceIds[0]);

        var v2Bill = await workshop.SendMaintenanceOrdersToBillingLegacyAsync(new(1, new() { o3.Value!.Id }, "v2", null, "facturista"));
        v2Bill.IsSuccess.Should().BeTrue();
        v2Bill.Value!.GeneratedInvoiceIds.Should().ContainSingle();
        v2Bill.Value.GeneratedInvoiceIds[0].Should().BeGreaterThan(masterBill.Value.GeneratedInvoiceIds[0]);

        var doubleBill = await workshop.SendMaintenanceOrdersToBillingLegacyAsync(new(1, new() { o3.Value!.Id }, "unoauno", null, "facturista"));
        doubleBill.IsSuccess.Should().BeFalse();
        doubleBill.ErrorCode.Should().Be("ALREADY_BILLED");

        var remainingPending = await workshop.QueryBillableMaintenanceOrdersLegacyAsync(1);
        remainingPending.Value!.Should().BeEmpty();
    }
}
