using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class WarehouseInventoryStockAndCatalogTests : WarehouseInventoryTestBase
{
    [Fact]
    public async Task GetKpiSummary_ShouldCalculateAccurateMetrics()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(GetKpiSummary_ShouldCalculateAccurateMetrics));

        context.WarehouseMasters.Add(new WarehouseMaster
        {
            Id = 1,
            CompanyId = 1,
            WarehouseCode = "ALM-01",
            Name = "Bodega Central",
            IsActive = true
        });
        context.WarehouseMasters.Add(new WarehouseMaster
        {
            Id = 2,
            CompanyId = 1,
            WarehouseCode = "ALM-02",
            Name = "Bodega Taller",
            IsActive = true
        });

        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            ProductCode = "SKU-BALERO-01",
            ProductName = "Balero Delantero",
            CurrentStock = 20m,
            ReorderPoint = 5m,
            AverageCostMxn = 500m,
            IsActive = true
        });
        context.WarehouseStockItems.Add(new WarehouseStockItem
        {
            Id = 2,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            ProductCode = "SKU-RETEN-01",
            ProductName = "Retén Cárter",
            CurrentStock = 2m,
            ReorderPoint = 10m,
            AverageCostMxn = 150m,
            IsActive = true
        });

        context.WarehouseMovementDocuments.Add(new WarehouseMovementDocument
        {
            Id = 1,
            CompanyId = 1,
            SourceWarehouseId = 1,
            SourceWarehouseCode = "ALM-01",
            TargetWarehouseId = 2,
            TargetWarehouseCode = "ALM-02",
            DocumentType = WarehouseMovementDocumentType.InterWarehouseTransferOut,
            Folio = "TRASP-001",
            Status = WarehouseMovementStatus.DispatchedInTransit,
            DocumentDateUtc = DateTime.UtcNow
        });

        context.WarehouseCyclicAudits.Add(new WarehouseCyclicAudit
        {
            Id = 1,
            CompanyId = 1,
            WarehouseId = 1,
            WarehouseCode = "ALM-01",
            AuditFolio = "CYC-001",
            ScheduledDateUtc = DateTime.UtcNow,
            Status = WarehouseCyclicAuditStatus.DraftScheduled
        });

        await context.SaveChangesAsync();

        var result = await service.GetKpiSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        var kpis = result.Value;
        kpis.TotalWarehouses.Should().Be(2);
        kpis.TotalCatalogedProducts.Should().Be(2);
        kpis.TotalInventoryValuationMxn.Should().Be(10300m);
        kpis.InTransitTransfers.Should().Be(1);
        kpis.PendingAuditsCount.Should().Be(1);
    }

    [Fact]
    public async Task WarehouseCatalog_CreateGetUpdate_ShouldWorkCorrectly()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(WarehouseCatalog_CreateGetUpdate_ShouldWorkCorrectly));

        var createReq = new CreateWarehouseRequest(
            CompanyId: 1,
            WarehouseCode: "ALM-NVO",
            Name: "Almacén Satélite Oriente",
            WarehouseType: WarehouseType.WorkshopSatellite,
            PhysicalAddress: "Carretera Nacional Km 250",
            AllowsNegativeStock: false,
            RequiresDualSignOffForTransfers: true,
            ManagerEmployeeId: 15,
            ManagerEmployeeName: "Roberto Custodio"
        );

        var createRes = await service.CreateWarehouseAsync(createReq);
        createRes.IsSuccess.Should().BeTrue();
        var created = createRes.Value;
        created.WarehouseCode.Should().Be("ALM-NVO");
        created.Name.Should().Be("Almacén Satélite Oriente");

        var getRes = await service.GetWarehouseByIdAsync(created.Id);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.ManagerEmployeeName.Should().Be("Roberto Custodio");

        var updateReq = new UpdateWarehouseRequest(
            Id: created.Id,
            Name: "Almacén Satélite Oriente Actualizado",
            WarehouseType: WarehouseType.WorkshopSatellite,
            PhysicalAddress: "Carretera Nacional Km 250 Nave B",
            IsActive: true,
            AllowsNegativeStock: false,
            RequiresDualSignOffForTransfers: true,
            ManagerEmployeeId: 16,
            ManagerEmployeeName: "Carlos Nuevo Custodio"
        );
        var updateRes = await service.UpdateWarehouseAsync(updateReq);
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.Name.Should().Be("Almacén Satélite Oriente Actualizado");
        updateRes.Value.ManagerEmployeeName.Should().Be("Carlos Nuevo Custodio");
    }

    [Fact]
    public async Task StockItems_CreateOrUpdateAndQuery_ShouldMaintainQuantitiesAndLocations()
    {
        var (context, service, _) = CreateTestEnvironment(nameof(StockItems_CreateOrUpdateAndQuery_ShouldMaintainQuantitiesAndLocations));

        context.WarehouseMasters.Add(new WarehouseMaster
        {
            Id = 1,
            CompanyId = 1,
            WarehouseCode = "ALM-01",
            Name = "Bodega Principal"
        });
        await context.SaveChangesAsync();

        var createItemReq = new CreateOrUpdateStockItemRequest(
            CompanyId: 1,
            WarehouseId: 1,
            WarehouseCode: "ALM-01",
            ProductId: 101,
            ProductCode: "SKU-FARO-LED",
            ProductName: "Faro Principal LED Tractocamión",
            FamilyCategory: "Eléctrico",
            UnitOfMeasure: "PZA",
            CurrentStock: 15m,
            MinStock: 4m,
            MaxStock: 30m,
            ReorderPoint: 8m,
            AverageCostMxn: 1200m,
            StorageBinLocation: "B-03-02-04"
        );

        var res = await service.CreateOrUpdateStockItemAsync(createItemReq);
        res.IsSuccess.Should().BeTrue();
        var item = res.Value;
        item.ProductCode.Should().Be("SKU-FARO-LED");
        item.CurrentStock.Should().Be(15m);
        item.StorageBinLocation.Should().Be("B-03-02-04");
        item.TotalInventoryValue.Should().Be(18000m);

        var listRes = await service.GetStockItemsAsync(1, 1, "FARO");
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().HaveCount(1);
        listRes.Value[0].ProductName.Should().Be("Faro Principal LED Tractocamión");

        var detailRes = await service.GetStockItemDetailAsync(item.Id);
        detailRes.IsSuccess.Should().BeTrue();
        detailRes.Value.StorageBinLocation.Should().Be("B-03-02-04");
    }
}
