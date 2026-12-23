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
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave10LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave10Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1805ToL1841_IsoOrdersWarehousePayrollTreasuryFleetYardFuel_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        ctx.IsoDocumentHierarchies.Add(new IsoDocumentHierarchy { CompanyId = CompanyOne, HierarchyCode = "N1", LevelName = "Manual Calidad", ProcessArea = "SGC", CreatedBy = "seed" });
        ctx.IsoDocumentTypeCatalogs.Add(new IsoDocumentTypeCatalog { CompanyId = CompanyOne, TypeCode = "PROC", TypeName = "Procedimiento", HierarchyRank = 2, CreatedBy = "seed" });
        ctx.IsoDocumentRetentionPolicies.Add(new IsoDocumentRetentionPolicy { CompanyId = CompanyOne, PolicyCode = "RET-5", PolicyName = "Fiscal 5y", ActiveArchiveYears = 5, InactiveArchiveYears = 5, CreatedBy = "seed" });
        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-101", OriginLocationName = "MTY", DestinationLocationName = "CDMX", CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order);
        var stock = new WarehouseStockItem { CompanyId = CompanyOne, WarehouseStoreId = 1, ProductCode = "P-101", Description = "Sensor", CurrentPhysicalStock = 5m, AvailableStock = 5m, CreatedBy = "seed" };
        ctx.WarehouseStockItems.Add(stock);
        var sav = new EmployeeSavingsAccount { CompanyId = CompanyOne, AccountNumber = "CA-101", EmployeeId = 1, EmployeeFullName = "Pepe", SavingsCycleId = 1, ScheduledDeductionAmount = 150m, CreatedBy = "seed" };
        ctx.EmployeeSavingsAccounts.Add(sav);
        var mov = new BankMovement { CompanyId = CompanyOne, BankAccountId = 1, MovementFolio = "BAN-101", Amount = 1000m, Concept = "Inicial", ReferenceNumber = "R1", CreatedBy = "seed" };
        ctx.BankMovements.Add(mov);
        var unit = new Unit(0, "PERM-101", "1VIN1010000000001", "P-101", "FREIGHTLINER", 2024, "PERMISIONARIO", CompanyOne);
        ctx.Units.Add(unit);
        ctx.ComputerAssignments.Add(new ComputerAssignment { CompanyId = CompanyOne, WorkerId = 1, WorkerName = "Ana TI", ComputerAssetId = 9, Observations = "Laptop" });
        var fuelEv = new FuelLoadingEvent { CompanyId = CompanyOne, LoadingFolio = "DSL-101", VehicleCode = "U-1", DriverId = 1, DriverFullName = "Juan", FuelDateUtc = now, LitersLoaded = 150m, CreatedBy = "seed" };
        ctx.FuelLoadingEvents.Add(fuelEv);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. ISO Catalogs
        var isoSvc = new IsoQualityAndComplianceService(ctx, policy);
        (await isoSvc.GetIsoHierarchyWave10Async(CompanyOne)).Value.Should().ContainSingle(h => h.HierarchyCode == "N1");
        (await isoSvc.GetIsoDocTypesWave10Async(CompanyOne)).Value.Should().ContainSingle(t => t.TypeCode == "PROC");
        (await isoSvc.GetIsoRetentionPoliciesWave10Async(CompanyOne)).Value.Should().ContainSingle(p => p.PolicyCode == "RET-5");

        // 2. Freight Orders docs + required equipment
        var foSvc = new FreightOrderService(ctx, policy);
        var docRes = await foSvc.ManageFreightOrderDocumentWave10Async(CompanyOne, new ManageOrderDocumentWave10Request(CompanyOne, order.Id, "CARTA_PORTE", "cp.pdf", "/cp.pdf"));
        docRes.IsSuccess.Should().BeTrue();
        (await foSvc.UpdateOrderRequiredEquipmentWave10Async(CompanyOne, new UpdateOrderRequiredEquipmentWave10Request(CompanyOne, order.Id, "THERMO 53 PIES"))).IsSuccess.Should().BeTrue();
        (await ctx.CustomerFreightOrders.FirstAsync(o => o.Id == order.Id)).Notes.Should().Contain("THERMO 53 PIES");

        // 3. Warehouse related product & serials + PurchaseOrder requisition attachments
        var whSvc = new WarehouseInventoryService(ctx, policy);
        (await whSvc.UpdateRelatedWarehouseProductWave10Async(CompanyOne, new UpdateRelatedWarehouseProductWave10Request(CompanyOne, stock.Id, "A-01-B", 2m))).Value.Should().Be("Registro Actualizado");
        (await whSvc.AssignWarehouseEntrySerialsWave10Async(CompanyOne, new AssignWarehouseEntrySerialsWave10Request(CompanyOne, stock.Id, new List<string> { "SN1", "SN2" }))).IsSuccess.Should().BeTrue();
        var poSvc = new PurchaseOrderService(ctx, policy, NullLogger<PurchaseOrderService>.Instance);
        (await poSvc.ManageRequisitionAttachmentWave10Async(CompanyOne, new ManageDigitalAttachmentWave10Request(CompanyOne, "REQUISICION", "77", "COT", "cot.pdf", "/cot.pdf"))).IsSuccess.Should().BeTrue();

        // 4. Payroll scheduled deduction & disability attachment
        var paySvc = new PayrollService(ctx, policy, tenant,
            Mock.Of<IValidator<CreatePayrollEnginePeriodRequest>>(), Mock.Of<IValidator<AuthorizePayrollEnginePeriodRequest>>(),
            Mock.Of<IValidator<CalculatePayrollEngineReceiptRequest>>(), Mock.Of<IValidator<CreatePayrollEnginePerceptionRequest>>(),
            Mock.Of<IValidator<CreatePayrollEngineDeductionRequest>>(), Mock.Of<IValidator<PayrollEngineGrossNetSimulationRequest>>());
        (await paySvc.UpdateScheduledDeductionAmountWave10Async(CompanyOne, new UpdateScheduledDeductionWave10Request(CompanyOne, sav.Id, 320m))).Value.Should().Be(320m);
        (await paySvc.ManageDisabilityAttachmentWave10Async(CompanyOne, new ManageDigitalAttachmentWave10Request(CompanyOne, "INCAPACIDAD", "10", "ST2", "st2.pdf", "/st2.pdf"))).IsSuccess.Should().BeTrue();

        // 5. Treasury edit bank movement + Petty Cash movement evidence
        var trSvc = new TreasuryService(ctx, policy, tenant, Mock.Of<IPacTimbradoService>(), NullLogger<TreasuryService>.Instance,
            Mock.Of<IValidator<CreateBankAccountRequest>>(), Mock.Of<IValidator<CreateBankMovementRequest>>(),
            Mock.Of<IValidator<ReconcileBankMovementRequest>>(), Mock.Of<IValidator<CreatePaymentComplementRequest>>());
        (await trSvc.EditBankMovementWave10Async(CompanyOne, new EditBankMovementWave10Request(CompanyOne, mov.Id, 1250m, "Ajustado", "REF-9"))).IsSuccess.Should().BeTrue();
        (await ctx.BankMovements.FirstAsync(m => m.Id == mov.Id)).Amount.Should().Be(1250m);

        // 6. Fleet permisionario eco + KPI + foreign container + Yard image + IT assets + Fuel auth email
        var fleetSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        (await fleetSvc.UpdatePermisionarioEconomicNumberWave10Async(CompanyOne, new UpdatePermisionarioUnitEcoWave10Request(CompanyOne, unit.Id, "PERM-999"))).IsSuccess.Should().BeTrue();
        (await fleetSvc.ToggleEnterpriseKpiChartWave10Async(CompanyOne, new ToggleEnterpriseKpiChartWave10Request(CompanyOne, "KPI-ON-TIME", true))).IsSuccess.Should().BeTrue();
        (await fleetSvc.ManageForeignContainerAttachmentWave10Async(CompanyOne, new ManageDigitalAttachmentWave10Request(CompanyOne, "CAJA_EXTRANJERA", "CJ-1", "EIR", "eir.pdf", "/eir.pdf"))).IsSuccess.Should().BeTrue();

        var yardSvc = new YardManagementService(ctx, policy, tenant, NullLogger<YardManagementService>.Instance);
        var img = await yardSvc.ManageInspectionImageWave10Async(CompanyOne, new ManageDigitalAttachmentWave10Request(CompanyOne, "INSPECCION_IMAGEN", "1", "FOTO", "foto.jpg", "/foto.jpg"));
        img.IsSuccess.Should().BeTrue();

        var itSvc = new ItAssetsService(ctx, policy, NullLogger<ItAssetsService>.Instance);
        var assignId = (await ctx.ComputerAssignments.FirstAsync()).Id;
        (await itSvc.SaveAssignedAccessoriesWave10Async(CompanyOne, new AssignItAccessoriesWave10Request(CompanyOne, assignId, new List<string> { "Mouse", "Mochila" }))).IsSuccess.Should().BeTrue();

        var fuelSvc = new FuelDieselService(ctx, tenant, policy);
        (await fuelSvc.DispatchFuelAuthorizationEmailWave10Async(CompanyOne, new FuelAuthorizationDispatchWave10Request(CompanyOne, fuelEv.Id, "flota@vortex.mx", 160m))).IsSuccess.Should().BeTrue();
    }
}
