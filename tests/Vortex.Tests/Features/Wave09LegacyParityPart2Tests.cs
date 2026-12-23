using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave09LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave09Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1686_L1689_L1690_L1740ToL1747_L1769_L1774_L1781_L1797ToL1804_FuelWorkshopStockGlPayrollTrainingIsoViaticos_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var fuelEv = new FuelLoadingEvent { CompanyId = CompanyOne, LoadingFolio = "C-901", VehicleCode = "U-901", DriverId = 1, DriverFullName = "Pepe", FuelDateUtc = now, LitersLoaded = 80m, CostPerLiter = 25m, CreatedBy = "seed" };
        ctx.FuelLoadingEvents.Add(fuelEv);
        var reqPart = new WorkOrderPartRequisition { CompanyId = CompanyOne, WorkOrderId = 10, ProductPartId = 2, ProductCode = "REF-90", PartDescription = "Filtro", QuantityRequested = 5m, UnitCost = 100m, Status = "Pendiente", CreatedBy = "seed" };
        ctx.WorkOrderPartRequisitions.Add(reqPart);
        var stock = new WarehouseStockItem { CompanyId = CompanyOne, WarehouseStoreId = 1, ProductCode = "REF-90", Description = "Filtro", CurrentPhysicalStock = 10m, AvailableStock = 10m, CreatedBy = "seed" };
        ctx.WarehouseStockItems.Add(stock);
        var unit = new Unit(0, "U-901", "1VIN9010000000001", "P-901", "FRUEHAUF", 2025, "REMOLQUE", CompanyOne);
        ctx.Units.Add(unit);
        var po = new PurchaseOrder(CompanyOne, "OC-901", 1, "Refaccionaria SA", 1, "Comprador", 1, "Almacen Central", "MTY", "MXN", "Test", "seed");
        ctx.PurchaseOrders.Add(po);
        ctx.PayrollReceipts.Add(new PayrollReceipt { CompanyId = CompanyOne, PayrollPeriodId = 1, EmployeeId = 1, EmployeeNumber = "E-901", EmployeeName = "Carlos", JobTitle = "OPERADOR", DailySalary = 450m, Folio = "NOM-901", CreatedBy = "seed" });
        ctx.IsoDocumentArchiveLocations.Add(new IsoDocumentArchiveLocation { CompanyId = CompanyOne, LocationCode = "BOV-01", LocationName = "Boveda Central", IsCloudStorage = true, Status = "ACTIVO", CreatedBy = "seed" });
        var entry = new AccountingJournalEntry { CompanyId = CompanyOne, Folio = "POL-9", Series = "DR", EntryDateUtc = now, FiscalYear = 2026, FiscalMonth = 5, Concept = "GL", Status = JournalEntryStatus.Applied, CreatedBy = "seed" };
        ctx.AccountingJournalEntries.Add(entry);
        var cf = new CollectionForecastRecord { CompanyId = CompanyOne, CustomerId = 5, CustomerName = "Deudor SA", FreightInvoiceId = 90, InvoiceFolio = "F-90", InvoiceIssueDateUtc = now.AddDays(-60), DueDateUtc = now.AddDays(-30), CurrentBalance = 1500m, ProjectedCollectionAmount = 1500m, CreatedBy = "seed" };
        ctx.CollectionForecastRecords.Add(cf);
        var exp = new TripExpenseVoucherExpense { CompanyId = CompanyOne, TripAdvanceRequestId = 88, ExpenseCategory = "CASETAS", SubtotalAmount = 100m, VatAmount = 16m, TotalAmount = 116m, CreatedBy = "seed" };
        ctx.TripExpenseVouchers.Add(exp);
        await ctx.SaveChangesAsync();

        var jItem = new AccountingJournalEntryItem { AccountingJournalEntryId = entry.Id, LineNumber = 1, AccountCode = "6010", AccountName = "Gastos", Debit = 100m, LineConcept = "Predial", CreatedBy = "seed" };
        ctx.AccountingJournalEntryItems.Add(jItem);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Fuel confirm liters + ECM attachment
        var fuelSvc = new FuelDieselService(ctx, tenant, policy);
        (await fuelSvc.ConfirmFuelLitersLoadedWave09Async(CompanyOne, new ConfirmFuelLitersWave09Request(CompanyOne, fuelEv.Id, 120m))).IsSuccess.Should().BeTrue();
        (await ctx.FuelLoadingEvents.FirstAsync(f => f.Id == fuelEv.Id)).TotalCost.Should().Be(3000m);
        (await fuelSvc.SaveEcmDownloadAttachmentWave09Async(CompanyOne, new SaveEcmDownloadAttachmentWave09Request(CompanyOne, 1, "DDEC", "ecm.pdf", "/ecm.pdf"))).IsSuccess.Should().BeTrue();

        // 2. Workshop spare part qty guard (exceeds requested fails, valid succeeds)
        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        (await wkSvc.ConfirmSparePartQuantityWave09Async(CompanyOne, new ConfirmSparePartQuantityWave09Request(CompanyOne, reqPart.Id, 9m))).IsSuccess.Should().BeFalse();
        (await wkSvc.ConfirmSparePartQuantityWave09Async(CompanyOne, new ConfirmSparePartQuantityWave09Request(CompanyOne, reqPart.Id, 5m))).IsSuccess.Should().BeTrue();

        // 3. Warehouse stock removal + Fleet dismount tire + PurchaseOrder attachment
        var whSvc = new WarehouseInventoryService(ctx, policy);
        var remStock = await whSvc.RemoveProductStockQuantityWave09Async(CompanyOne, new RemoveWarehouseProductStockWave09Request(CompanyOne, stock.Id, 4m));
        remStock.Value.Should().Be(6m);

        var fleetSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await fleetSvc.DismountUnitTireWave09Async(CompanyOne, new DismountUnitTireWave09Request(CompanyOne, unit.Id, "POS-1", "DESGASTE", "ALM-LLANTAS"))).IsSuccess.Should().BeTrue();

        var poSvc = new PurchaseOrderService(ctx, policy, NullLogger<PurchaseOrderService>.Instance);
        (await poSvc.AttachPurchaseOrderDocumentWave09Async(CompanyOne, new ManagePurchaseOrderAttachmentWave09Request(CompanyOne, po.Id, "oc.pdf", "/oc.pdf"))).IsSuccess.Should().BeTrue();

        // 4. Payroll layouts + Training attachment + ISO disposition
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.GetStagedWorkerSalaryLayoutsWave09Async(CompanyOne)).Value.Should().ContainSingle(x => x.PayrollFolio == "NOM-901");

        var trSvc = new EmployeeTrainingService(ctx, policy, NullLogger<EmployeeTrainingService>.Instance);
        (await trSvc.AttachCourseEvidenceDocumentWave09Async(CompanyOne, new CourseAttachmentWave09Request(CompanyOne, 5, "dc3.pdf", "DC3", "/dc3.pdf"))).IsSuccess.Should().BeTrue();

        var isoSvc = new IsoQualityAndComplianceService(ctx, policy);
        (await isoSvc.GetIsoEndRetentionDispositionLocationsWave09Async(CompanyOne)).Value.Should().ContainSingle(x => x.LocationCode == "BOV-01");

        // 5. GL cost center / P&L / bulk deactivate / uncollectible + TripAdvance edit
        var glSvc = new GeneralLedgerService(ctx, policy,
            Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
            Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
            Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
        (await glSvc.AssignGlCostCenterAndPropertyTaxWave09Async(CompanyOne, new GlCostCenterMappingWave09Request(CompanyOne, jItem.Id, "CC-9", "PRED-99"))).Value.Should().Be("Se actualizaron las Cuentas Contables");
        (await glSvc.UpsertPnlGlAccountWave09Async(CompanyOne, new UpsertPnlGlAccountWave09Request(CompanyOne, null, "6020", "Mantenimiento PNL"))).Value.Should().Be("Se agrego la cuenta");
        var pnlAcct = await ctx.GeneralLedgerAccounts.FirstAsync(a => a.AccountCode == "6020");
        (await glSvc.BulkDeactivateGlAccountsWave09Async(CompanyOne, new GlBulkDeactivateAccountsWave09Request(CompanyOne, new List<int> { pnlAcct.Id }))).Value.Should().Be(1);
        (await glSvc.MarkClientBalanceUncollectibleWave09Async(CompanyOne, new ClientUncollectibleBalanceWave09Request(CompanyOne, cf.Id, "Quiebra"))).IsSuccess.Should().BeTrue();

        var taSvc = new TripAdvanceService(ctx, policy, NullLogger<TripAdvanceService>.Instance);
        var expEdit = await taSvc.EditOrDeleteTripAdvanceExpenseWave09Async(CompanyOne, new EditTripAdvanceExpenseWave09Request(CompanyOne, exp.Id, 200m, 32m));
        expEdit.Value!.TotalAmount.Should().Be(232m);
    }
}
