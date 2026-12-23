using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.WarehousePartsRequisition;
using Vortex.Application.Features.WarehousePartsRequisition.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class WarehousePartsRequisitionPhase139Tests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new VortexDbContext(options);
    }

    [Fact]
    public void DefaultPolicy_ShouldValidateCompanyAndThresholds()
    {

        var policy = new DefaultWarehousePartsRequisitionPolicy();

        policy.CompanyId.Should().Be(1);
        policy.MaxDirectEntryWithoutPurchaseOrderAmount.Should().Be(15000.00m);
        policy.RequiresSerialNumberForMajorComponents.Should().BeTrue();
        policy.MaxTransferTransitDaysAllowed.Should().Be(3);

        policy.IsStockBelowMinimumAlert(5m, 10m).Should().BeTrue();
        policy.IsStockBelowMinimumAlert(12m, 10m).Should().BeFalse();

        policy.CanAutoApproveRequisition(3000m, "NORMAL").Should().BeTrue();
        policy.CanAutoApproveRequisition(8000m, "NORMAL").Should().BeFalse();
        policy.CanAutoApproveRequisition(50000m, "URGENT_TRIP_STOPPED").Should().BeTrue();

        policy.ValidateTransferDiscrepancy(10m, 10m).Should().BeTrue();
        policy.ValidateTransferDiscrepancy(10m, 9m).Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ShouldApplyCrossBorderBufferAndDualApproval()
    {

        var policy = new StrictProfileWarehousePartsRequisitionPolicy();

        policy.CompanyId.Should().Be(2);
        policy.MaxDirectEntryWithoutPurchaseOrderAmount.Should().Be(50000.00m);
        policy.RequiresDualApprovalForDirectEntries.Should().BeTrue();
        policy.MaxTransferTransitDaysAllowed.Should().Be(5);

        policy.IsStockBelowMinimumAlert(110m, 100m).Should().BeTrue();
        policy.IsStockBelowMinimumAlert(120m, 100m).Should().BeFalse();

        policy.CanAutoApproveRequisition(2000m, "NORMAL").Should().BeTrue();
        policy.CanAutoApproveRequisition(3000m, "NORMAL").Should().BeFalse();
        policy.CanAutoApproveRequisition(20000m, "URGENT_TRIP_STOPPED").Should().BeTrue();
        policy.CanAutoApproveRequisition(30000m, "URGENT_TRIP_STOPPED").Should().BeFalse();
    }

    [Fact]
    public async Task Service_EnsureSeedData_ShouldPopulateInitialInventory()
    {

        var db = CreateInMemoryDbContext("Db_Phase139_Seed");
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IWarehousePartsRequisitionPolicy>(1))
            .Returns(new DefaultWarehousePartsRequisitionPolicy());

        var service = new WarehousePartsRequisitionService(db, policyMock.Object, NullLogger<WarehousePartsRequisitionService>.Instance);

        await service.EnsureSeedDataAsync(1);
        var locations = await service.GetWarehouseLocationsAsync(1);
        var parts = await service.GetPartItemsAsync(1);
        var reqs = await service.GetRequisitionsAsync(1);

        locations.Should().HaveCount(3);
        locations.Should().Contain(l => l.WarehouseCode == "ALM-MTY-01");
        parts.Should().HaveCount(4);
        parts.Should().Contain(p => p.PartNumber == "TURBO-ISX-15" && p.IsBelowMinimumAlert);
        reqs.Should().HaveCount(1);
        reqs[0].RequisitionFolio.Should().StartWith("REQ-");
        reqs[0].Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task Service_CreateAndApproveRequisition_ShouldUpdateStatus()
    {

        var db = CreateInMemoryDbContext("Db_Phase139_Requisition");
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IWarehousePartsRequisitionPolicy>(1))
            .Returns(new DefaultWarehousePartsRequisitionPolicy());

        var service = new WarehousePartsRequisitionService(db, policyMock.Object, NullLogger<WarehousePartsRequisitionService>.Instance);
        await service.EnsureSeedDataAsync(1);

        var parts = await service.GetPartItemsAsync(1);
        var part = parts.First();

        var request = new CreateWarehouseRequisitionRequest(
            WarehouseId: part.WarehouseId,
            WorkOrderId: 9910,
            WorkOrderFolio: "OT-9910",
            UnitEconomicNumber: "TR-55",
            RequestedBy: "Carlos Mecánico",
            Priority: "NORMAL",
            Notes: "Requisición de balatas",
            Items: new List<CreateWarehouseRequisitionItemRequest>
            {
                new CreateWarehouseRequisitionItemRequest(part.Id, part.PartNumber, part.Description, 10m, 1500m)
            }
        );

        var created = await service.CreateRequisitionAsync(1, request);
        created.RequisitionStatus.Should().Be("PENDING_APPROVAL");

        var approved = await service.ApproveRequisitionAsync(1, created.Id, "Ing. Roberto");

        approved.RequisitionStatus.Should().Be("APPROVED");
        approved.AuthorizedBy.Should().Be("Ing. Roberto");
        approved.AuthorizationDateUtc.Should().NotBeNull();
        approved.Items[0].ItemStatus.Should().Be("APPROVED");
    }

    [Fact]
    public async Task Service_StockMovement_ShouldUpdateItemStock()
    {

        var db = CreateInMemoryDbContext("Db_Phase139_Movement");
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IWarehousePartsRequisitionPolicy>(1))
            .Returns(new DefaultWarehousePartsRequisitionPolicy());

        var service = new WarehousePartsRequisitionService(db, policyMock.Object, NullLogger<WarehousePartsRequisitionService>.Instance);
        await service.EnsureSeedDataAsync(1);

        var parts = await service.GetPartItemsAsync(1);
        var part = parts.First(p => p.PartNumber == "BAL-HD-001");
        var initialStock = part.CurrentStock;

        var exitMovement = new RegisterStockMovementRequest(
            WarehouseId: part.WarehouseId,
            MovementType: "EXIT_WORK_ORDER",
            PartItemId: part.Id,
            PartNumber: part.PartNumber,
            Description: part.Description,
            Quantity: 4m,
            UnitCost: part.AverageUnitCost,
            ReferenceFolio: "OT-9922",
            SerialNumber: null,
            RecipientPerson: "Téc. López",
            Notes: "Salida para mantenimiento de frenos"
        );

        var movResult = await service.RegisterStockMovementAsync(1, exitMovement);
        movResult.MovementFolio.Should().StartWith("SAL-");

        var updatedParts = await service.GetPartItemsAsync(1);
        var updatedPart = updatedParts.First(p => p.Id == part.Id);
        updatedPart.CurrentStock.Should().Be(initialStock - 4m);

        var entryMovement = new RegisterStockMovementRequest(
            WarehouseId: part.WarehouseId,
            MovementType: "ENTRY_PURCHASE",
            PartItemId: part.Id,
            PartNumber: part.PartNumber,
            Description: part.Description,
            Quantity: 10m,
            UnitCost: 1500m,
            ReferenceFolio: "OC-8891",
            SerialNumber: null,
            RecipientPerson: "Almacenista",
            Notes: "Entrada por compra"
        );

        await service.RegisterStockMovementAsync(1, entryMovement);

        var finalParts = await service.GetPartItemsAsync(1);
        var finalPart = finalParts.First(p => p.Id == part.Id);
        finalPart.CurrentStock.Should().Be(initialStock - 4m + 10m);
        finalPart.LastPurchasePrice.Should().Be(1500m);
    }

    [Fact]
    public async Task Service_KpiSummary_ShouldReturnConsistentTotals()
    {

        var db = CreateInMemoryDbContext("Db_Phase139_Kpis");
        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetPolicy<IWarehousePartsRequisitionPolicy>(1))
            .Returns(new DefaultWarehousePartsRequisitionPolicy());

        var service = new WarehousePartsRequisitionService(db, policyMock.Object, NullLogger<WarehousePartsRequisitionService>.Instance);
        await service.EnsureSeedDataAsync(1);

        var kpis = await service.GetKpiSummaryAsync(1);

        kpis.ActiveWarehousesCount.Should().Be(3);
        kpis.TotalInventoryValuation.Should().BeGreaterThan(0m);
        kpis.ItemsBelowMinimumCount.Should().BeGreaterThan(0);
        kpis.InTransitTransfersCount.Should().Be(1);
        kpis.RecoveredPartsCount.Should().Be(1);
    }
}
