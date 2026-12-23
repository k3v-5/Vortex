using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Application.Features.AdvancedInventory.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class AdvancedInventoryPhase131Tests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var db = new VortexDbContext(options);
        AdvancedInventoryCatalogSeeder.SeedAsync(db, 1).GetAwaiter().GetResult();
        AdvancedInventoryCatalogSeeder.SeedAsync(db, 2).GetAwaiter().GetResult();
        return db;
    }

    [Fact]
    public void AdvancedInventoryPolicies_ShouldDifferentiateBetweenDefaultAndSpecialized()
    {

        var defaultPolicy = new AdvancedInventoryDefaultPolicy();
        var strictPolicy = new AdvancedInventoryStrictPolicy();

        defaultPolicy.PhysicalCountVarianceTolerancePercentage.Should().Be(2.0m);
        defaultPolicy.PhysicalCountVarianceAmountMaxThreshold.Should().Be(2500m);
        defaultPolicy.DefaultValuationMethod.Should().Be("AVERAGE_COST");
        defaultPolicy.CriticalStockSafetyMultiplier.Should().Be(1.20m);
        defaultPolicy.RequiresDualAuthorizationForTransfers(40000m).Should().BeFalse();
        defaultPolicy.RequiresDualAuthorizationForTransfers(60000m).Should().BeTrue();
        defaultPolicy.ValidateUreaDensity(1.082m).Should().BeTrue();
        defaultPolicy.RequiresEvidenceOnWarehouseEntry(5000m).Should().BeFalse();
        defaultPolicy.RequiresEvidenceOnWarehouseEntry(15000m).Should().BeTrue();

        strictPolicy.PhysicalCountVarianceTolerancePercentage.Should().Be(0.5m);
        strictPolicy.PhysicalCountVarianceAmountMaxThreshold.Should().Be(500m);
        strictPolicy.DefaultValuationMethod.Should().Be("FIFO_PEPS");
        strictPolicy.CriticalStockSafetyMultiplier.Should().Be(1.50m);
        strictPolicy.RequiresDualAuthorizationForTransfers(8000m).Should().BeFalse();
        strictPolicy.RequiresDualAuthorizationForTransfers(15000m).Should().BeTrue();
        strictPolicy.ValidateUreaDensity(1.082m).Should().BeFalse(); 
        strictPolicy.ValidateUreaDensity(1.0905m).Should().BeTrue();
        strictPolicy.RequiresEvidenceOnWarehouseEntry(500m).Should().BeTrue();
    }

    [Fact]
    public async Task AdvancedInventoryService_GetDashboardKpis_ShouldSeedAndReturnMetrics()
    {

        var db = CreateInMemoryDbContext("Inv_Kpis_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IAdvancedInventoryPolicy>(It.IsAny<int>()))
            .Returns(new AdvancedInventoryDefaultPolicy());

        var service = new AdvancedInventoryService(db, policyProvider.Object, NullLogger<AdvancedInventoryService>.Instance);

        var result = await service.GetDashboardKpisAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalPhysicalAuditsCount.Should().BeGreaterThan(0);
        result.Value.ActiveTransfersInTransitCount.Should().BeGreaterThanOrEqualTo(1);
        result.Value.TotalInventoryValuationMxn.Should().BeGreaterThan(0m);
        result.Value.CriticalItemsBelowMinimumCount.Should().BeGreaterThan(0);
        result.Value.MonthlyUreaDispersedLiters.Should().BeGreaterThan(0m);
    }

    [Fact]
    public async Task AdvancedInventoryService_CreateAndRecordCountItem_ShouldCalculateVariances()
    {

        var db = CreateInMemoryDbContext("Inv_Count_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IAdvancedInventoryPolicy>(It.IsAny<int>()))
            .Returns(new AdvancedInventoryDefaultPolicy());

        var service = new AdvancedInventoryService(db, policyProvider.Object, NullLogger<AdvancedInventoryService>.Instance);

        var createAuditResult = await service.CreatePhysicalAuditAsync(1, new CreatePhysicalInventoryAuditRequest(
            WarehouseId: 1,
            WarehouseName: "Almacén Central MTY",
            AuditType: "CYCLIC_ABC",
            LeadAuditorName: "Ing. Laura Garza",
            Remarks: "Conteo rotativo de alta rotación"
        ));

        createAuditResult.IsSuccess.Should().BeTrue();
        int auditId = createAuditResult.Value.Id;

        var countResult = await service.CreatePhysicalCountItemAsync(1, new RecordPhysicalCountItemRequest(
            AuditId: auditId,
            ProductId: 201,
            ProductCode: "DISC-FRE-01",
            ProductName: "Disco de Freno Bendix",
            LocationAisleShelf: "Pasillo D - Nivel 1",
            TheoreticalQuantity: 50m,
            PhysicalCountQuantity: 47m, 
            UnitCost: 1200m,
            UnitOfMeasure: "PZA",
            AuditorEmployeeId: 501,
            AuditorEmployeeName: "Laura Garza",
            DiscrepancyReason: "Posible entrega a taller sin registrar"
        ));

        countResult.IsSuccess.Should().BeTrue();
        countResult.Value.VarianceQuantity.Should().Be(-3m);
        countResult.Value.VarianceAmount.Should().Be(-3600m);
        countResult.Value.ItemStatus.Should().Be("DISCREPANCY");

        var auditHeader = await service.GetPhysicalAuditByIdAsync(1, auditId);
        auditHeader.Value.TotalItemsCounted.Should().Be(1);
        auditHeader.Value.TotalTheoreticalCost.Should().Be(60000m);
        auditHeader.Value.TotalPhysicalCost.Should().Be(56400m);
        auditHeader.Value.TotalCostVariance.Should().Be(-3600m);
    }

    [Fact]
    public async Task AdvancedInventoryService_ReconcileAndApplyAdjustment_ShouldEnforcePolicyAndGenerateToken()
    {

        var db = CreateInMemoryDbContext("Inv_Reconcile_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IAdvancedInventoryPolicy>(It.IsAny<int>()))
            .Returns(new AdvancedInventoryDefaultPolicy());

        var service = new AdvancedInventoryService(db, policyProvider.Object, NullLogger<AdvancedInventoryService>.Instance);

        var audit = await service.CreatePhysicalAuditAsync(1, new CreatePhysicalInventoryAuditRequest(
            WarehouseId: 1, WarehouseName: "Almacén Central MTY", AuditType: "TOTAL_WALL_TO_WALL",
            LeadAuditorName: "Auditor Líder", Remarks: "Auditoría integral"
        ));

        await service.CreatePhysicalCountItemAsync(1, new RecordPhysicalCountItemRequest(
            AuditId: audit.Value.Id, ProductId: 301, ProductCode: "VALV-NEU", ProductName: "Válvula Neumática",
            LocationAisleShelf: "Pasillo E", TheoreticalQuantity: 100m, PhysicalCountQuantity: 99m, UnitCost: 500m,
            UnitOfMeasure: "PZA", AuditorEmployeeId: 1, AuditorEmployeeName: "Auditor", DiscrepancyReason: "Diferencia menor 1%"
        ));

        var reconcileRes = await service.ReconcileAuditAsync(1, new ReconcileAuditRequest(audit.Value.Id, "Diferencia analizada y aclarada"));
        reconcileRes.IsSuccess.Should().BeTrue();
        reconcileRes.Value.Status.Should().Be("RECONCILED");

        var applyRes = await service.ApplyAuditAdjustmentAsync(1, new ApplyAuditAdjustmentRequest(
            AuditId: audit.Value.Id,
            ApprovedByUserName: "Gerente Operativo",
            ApprovalSignatureToken: null 
        ));

        applyRes.IsSuccess.Should().BeTrue();
        applyRes.Value.Status.Should().Be("APPLIED");
        applyRes.Value.ApprovalSignatureToken.Should().NotBeNullOrWhiteSpace();

        var adjustments = await service.GetAdjustmentReceiptsAsync(1, 1, 10);
        adjustments.Items.Should().Contain(a => a.Reason.Contains(applyRes.Value.AuditFolio));
    }

    [Fact]
    public async Task AdvancedInventoryService_StockTransferWorkflow_ShouldCreateAndReceiveWithShrinkage()
    {

        var db = CreateInMemoryDbContext("Inv_Transfer_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IAdvancedInventoryPolicy>(It.IsAny<int>()))
            .Returns(new AdvancedInventoryDefaultPolicy());

        var service = new AdvancedInventoryService(db, policyProvider.Object, NullLogger<AdvancedInventoryService>.Instance);

        var createTransfer = await service.CreateStockTransferAsync(1, new CreateStockTransferRequest(
            OriginWarehouseId: 1,
            OriginWarehouseName: "Almacén Central MTY",
            DestinationWarehouseId: 2,
            DestinationWarehouseName: "Almacén Nuevo Laredo",
            CarrierName: "Flota Interna Vortex",
            ShippingTrackingNumber: "TRP-TRACK-001",
            SecuritySealNumber: "SEAL-998811",
            SentByUserName: "Jefe Almacén MTY",
            TransferReasonNotes: "Surtido urgente",
            Items: new List<CreateStockTransferItemRequest>
            {
                new(ProductId: 101, ProductCode: "REF-FLT-2026", ProductName: "Filtro DD15", QuantityShipped: 20m, UnitOfMeasure: "PZA", UnitCost: 450m),
                new(ProductId: 102, ProductCode: "BAL-FRE-009", ProductName: "Balatas Spicer", QuantityShipped: 10m, UnitOfMeasure: "JGO", UnitCost: 1850m)
            }
        ));

        createTransfer.IsSuccess.Should().BeTrue();
        int transferId = createTransfer.Value.Id;
        createTransfer.Value.TransferStatus.Should().Be("IN_TRANSIT");

        var receiveTransfer = await service.ReceiveStockTransferAsync(1, new ReceiveStockTransferRequest(
            TransferId: transferId,
            ReceivedByUserName: "Receptor Almacén NLD",
            SecuritySealVerificationStatus: "INTACT_AND_VERIFIED",
            ReceivedItems: new List<ReceiveStockTransferItemRequest>
            {
                new(ProductId: 101, QuantityReceived: 18m, ItemNotes: "2 piezas dañadas en trayecto"),
                new(ProductId: 102, QuantityReceived: 10m, ItemNotes: "Completo conforme")
            }
        ));

        receiveTransfer.IsSuccess.Should().BeTrue();
        receiveTransfer.Value.TransferStatus.Should().Be("PARTIAL");
        var filterItem = receiveTransfer.Value.Items.Find(i => i.ProductId == 101);
        filterItem.Should().NotBeNull();
        filterItem!.VarianceShrinkage.Should().Be(2m);
        filterItem.ItemStatus.Should().Be("RECEIVED_PARTIAL");
    }

    [Fact]
    public async Task AdvancedInventoryService_DispatchUrea_ShouldEnforceDensityCompliance()
    {

        var db = CreateInMemoryDbContext("Inv_Urea_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IAdvancedInventoryPolicy>(2)) 
            .Returns(new AdvancedInventoryStrictPolicy());

        var service = new AdvancedInventoryService(db, policyProvider.Object, NullLogger<AdvancedInventoryService>.Instance);

        var failDispatch = await service.DispatchUreaAsync(2, new DispatchUreaRequest(
            OriginWarehouseId: 1, OriginWarehouseName: "Tanque Central",
            DestinationWarehouseId: 2, DestinationWarehouseName: "Dispensario 01",
            LitersDispatched: 1000m, LiquidDensityGramsCm3: 1.082m, 
            ManufacturerBatchNumber: "LOT-BAD-01", TankIdentifier: "TK-01",
            TargetVehicleEconomicNumber: "T-102", VehicleOdometerReading: 200000m,
            UnitPricePerLiter: 15.0m, OperatorOrReceiverName: "Juan Pérez", DispenserPumpReading: "PUMP-1"
        ));

        failDispatch.IsSuccess.Should().BeFalse();
        failDispatch.Error.Should().Contain("ISO 22241");

        var okDispatch = await service.DispatchUreaAsync(2, new DispatchUreaRequest(
            OriginWarehouseId: 1, OriginWarehouseName: "Tanque Central",
            DestinationWarehouseId: 2, DestinationWarehouseName: "Dispensario 01",
            LitersDispatched: 1000m, LiquidDensityGramsCm3: 1.0905m, 
            ManufacturerBatchNumber: "LOT-GOOD-99", TankIdentifier: "TK-01",
            TargetVehicleEconomicNumber: "T-102", VehicleOdometerReading: 200000m,
            UnitPricePerLiter: 15.0m, OperatorOrReceiverName: "Juan Pérez", DispenserPumpReading: "PUMP-1"
        ));

        okDispatch.IsSuccess.Should().BeTrue();
        okDispatch.Value.TotalCostAmount.Should().Be(15000m);
    }

    [Fact]
    public async Task AdvancedInventoryService_SimulateStockReorder_ShouldProvidePredictiveAnalysis()
    {

        var db = CreateInMemoryDbContext("Inv_Sim_Db");
        var policyProvider = new Mock<ITenantPolicyProvider>();
        policyProvider.Setup(p => p.GetPolicy<IAdvancedInventoryPolicy>(1))
            .Returns(new AdvancedInventoryDefaultPolicy());

        var service = new AdvancedInventoryService(db, policyProvider.Object, NullLogger<AdvancedInventoryService>.Instance);

        var result = await service.CalculateStockReorderAsync(1, new StockReorderSimulationRequest(
            CurrentStock: 15m,
            MinimumStock: 20m,
            MaximumStock: 100m,
            AverageDailyConsumption: 2.5m,
            SupplierLeadTimeDays: 7
        ));

        result.IsSuccess.Should().BeTrue();
        result.Value.SuggestedReorderQuantity.Should().Be(85m);
        result.Value.EstimatedDaysUntilStockout.Should().Be(6); 
        result.Value.ReorderRecommended.Should().BeTrue();
        result.Value.UrgencyLevel.Should().Be("MEDIUM");
    }

    [Fact]
    public void AdvancedInventoryValidators_ShouldRejectInvalidRequests()
    {

        var auditValidator = new CreateAdvancedPhysicalAuditValidator();
        var transferValidator = new CreateStockTransferValidator();
        var ureaValidator = new DispatchUreaValidator();

        auditValidator.Validate(new CreatePhysicalInventoryAuditRequest(0, "", "INVALID_TYPE", null, null)).IsValid.Should().BeFalse();
        auditValidator.Validate(new CreatePhysicalInventoryAuditRequest(1, "Almacén", "TOTAL_WALL_TO_WALL", null, null)).IsValid.Should().BeTrue();

        transferValidator.Validate(new CreateStockTransferRequest(1, "A", 1, "A", "Chofer", null, null, "User", null, new())).IsValid.Should().BeFalse();

        ureaValidator.Validate(new DispatchUreaRequest(1, "A", 2, "B", 100m, 0.85m, "LOT", "TK", "T-1", 100m, 15m, "Op", "Pump")).IsValid.Should().BeFalse();
    }
}
