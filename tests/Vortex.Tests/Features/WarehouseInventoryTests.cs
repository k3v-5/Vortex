using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class WarehouseInventoryTests
{
    private static (VortexDbContext Context, WarehouseInventoryService Service) CreateTestEnvironment(string dbName)
    {
        var services = new ServiceCollection();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddTransient<DefaultWarehouseInventoryPolicy>();
        services.AddTransient<StrictProfileWarehouseInventoryPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var service = new WarehouseInventoryService(context, policyProvider);
        return (context, service);
    }

    [Fact]
    public async Task CreateWarehouseStore_ShouldPersistStore_AndReturnDto()
    {

        var (context, service) = CreateTestEnvironment(nameof(CreateWarehouseStore_ShouldPersistStore_AndReturnDto));
        var request = new CreateWarehouseStoreDto(
            CompanyId: 1,
            Code: "ALM-TEST-01",
            Name: "Almacén Central de Pruebas",
            WarehouseType: WarehouseStoreType.GeneralRefacciones,
            StreetAddress: "Av. Pruebas 123",
            City: "Monterrey",
            State: "Nuevo León",
            Telephone: "81-1234-5678",
            ManagerEmployeeId: 10,
            ManagerName: "Ing. Juan Almacenista",
            StorageCapacityM3: 500m,
            IsDefault: true,
            AccountingAccountCode: "1150-01-001",
            Notes: "Almacén inicial de pruebas unitarias"
        );

        var result = await service.CreateWarehouseStoreAsync(request);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.Code.Should().Be("ALM-TEST-01");
        result.IsDefault.Should().BeTrue();

        var dbStore = await context.WarehouseStores.FirstOrDefaultAsync(w => w.Id == result.Id);
        dbStore.Should().NotBeNull();
        dbStore!.Name.Should().Be("Almacén Central de Pruebas");
    }

    [Fact]
    public async Task CreateStockItem_WithInitialStock_ShouldCreateKardexMovement()
    {

        var (context, service) = CreateTestEnvironment(nameof(CreateStockItem_WithInitialStock_ShouldCreateKardexMovement));
        var store = new WarehouseStore
        {
            Id = 1,
            CompanyId = 1,
            Code = "ALM-01",
            Name = "Bodega Monterrey",
            WarehouseType = WarehouseStoreType.GeneralRefacciones
        };
        context.WarehouseStores.Add(store);
        await context.SaveChangesAsync();

        var request = new CreateWarehouseStockItemDto(
            CompanyId: 1,
            WarehouseStoreId: 1,
            ProductCode: "SKU-BALATA-01",
            Description: "Juego de Balatas Delanteras",
            ProductCategory: "Frenos",
            UnitOfMeasure: "JGO",
            InitialStock: 20m,
            MinimumStock: 5m,
            MaximumStock: 50m,
            ReorderPoint: 10m,
            Aisle: "A",
            Rack: "01",
            Shelf: "02",
            BinLocation: "A-01-02",
            UnitCost: 750m
        );

        var result = await service.CreateOrUpdateStockItemAsync(request);

        result.Should().NotBeNull();
        result.CurrentPhysicalStock.Should().Be(20m);
        result.AverageUnitCost.Should().Be(750m);
        result.TotalInventoryValue.Should().Be(15000m);

        var kardex = await context.InventoryKardexMovements
            .FirstOrDefaultAsync(k => k.ProductCode == "SKU-BALATA-01");
        kardex.Should().NotBeNull();
        kardex!.QuantityChange.Should().Be(20m);
        kardex.MovementType.Should().Be(KardexMovementType.AjusteFisicoAlta);
    }

    [Fact]
    public async Task ReceiveInboundReceipt_ShouldIncreaseStock_AndCalculateWeightedAverageCost()
    {

        var (context, service) = CreateTestEnvironment(nameof(ReceiveInboundReceipt_ShouldIncreaseStock_AndCalculateWeightedAverageCost));
        var store = new WarehouseStore
        {
            Id = 1,
            CompanyId = 1,
            Code = "ALM-01",
            Name = "Bodega Principal"
        };
        var stock = new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "SKU-FILTRO-01",
            Description = "Filtro de Aceite",
            CurrentPhysicalStock = 10m,
            AvailableStock = 10m,
            AverageUnitCost = 400m,
            TotalInventoryValue = 4000m
        };
        context.WarehouseStores.Add(store);
        context.WarehouseStockItems.Add(stock);
        await context.SaveChangesAsync();

        var receiptRequest = new CreateWarehouseInboundReceiptDto(
            CompanyId: 1,
            WarehouseStoreId: 1,
            ReceiptFolio: "REC-TEST-001",
            PurchaseOrderId: 100,
            PurchaseOrderFolio: "OC-100",
            SupplierId: 5,
            SupplierRfc: "PRV880101AA1",
            SupplierName: "PROVEEDORA DIESEL SA",
            SupplierInvoiceOrRemision: "FAC-991",
            ReceivedByEmployeeName: "Almacenista Pedro",
            Currency: "MXN",
            ExchangeRate: 1.0m,
            Notes: "Entrada de filtros",
            Items: new List<AddInboundItemDto>
            {
                new("SKU-FILTRO-01", "Filtro de Aceite", "PZA", 10m, 500m, "LOT-01", null, "A-01")
            }
        );

        var createdReceipt = await service.CreateInboundReceiptAsync(receiptRequest);

        var received = await service.ReceiveAndStockInboundReceiptAsync(createdReceipt.Id, "Inspector Calidad");

        received.Status.Should().Be(WarehouseInboundStatus.Recibido);

        var updatedStock = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        updatedStock.CurrentPhysicalStock.Should().Be(20m);
        updatedStock.AverageUnitCost.Should().Be(450m); 
        updatedStock.TotalInventoryValue.Should().Be(9000m);

        var kardex = await context.InventoryKardexMovements
            .Where(k => k.MovementFolio == "REC-TEST-001")
            .FirstOrDefaultAsync();
        kardex.Should().NotBeNull();
        kardex!.QuantityChange.Should().Be(10m);
        kardex.BalanceQuantity.Should().Be(20m);
    }

    [Fact]
    public async Task OutboundDispatch_WithSufficientStock_ShouldReduceStock_AndRecordKardex()
    {

        var (context, service) = CreateTestEnvironment(nameof(OutboundDispatch_WithSufficientStock_ShouldReduceStock_AndRecordKardex));
        var store = new WarehouseStore
        {
            Id = 1,
            CompanyId = 1,
            Code = "ALM-01",
            Name = "Bodega Principal"
        };
        var stock = new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "SKU-ACEITE-15W40",
            Description = "Aceite Motor 15W40 Tambor",
            CurrentPhysicalStock = 10m,
            AvailableStock = 10m,
            AverageUnitCost = 3000m,
            TotalInventoryValue = 30000m
        };
        context.WarehouseStores.Add(store);
        context.WarehouseStockItems.Add(stock);
        await context.SaveChangesAsync();

        var dispatchRequest = new CreateWarehouseOutboundDispatchDto(
            CompanyId: 1,
            WarehouseStoreId: 1,
            DispatchFolio: "SAL-TEST-01",
            DispatchType: WarehouseDispatchType.MantenimientoOrdenTrabajo,
            WorkOrderId: 50,
            VehicleEconomicNumber: "T-105",
            DestinationWarehouseStoreId: null,
            RequestedByEmployeeName: "Mecánico Luis",
            DispatchedByEmployeeName: "Almacenista Pedro",
            Notes: "Cambio de aceite preventivo",
            Items: new List<AddOutboundItemDto>
            {
                new("SKU-ACEITE-15W40", 2m)
            }
        );

        var result = await service.CreateOutboundDispatchAsync(dispatchRequest);

        result.Should().NotBeNull();
        result.Status.Should().Be(WarehouseDispatchStatus.Despachado);
        result.TotalCostValue.Should().Be(6000m); 

        var updatedStock = await context.WarehouseStockItems.FirstAsync(s => s.Id == 1);
        updatedStock.CurrentPhysicalStock.Should().Be(8m);
        updatedStock.AvailableStock.Should().Be(8m);
        updatedStock.TotalInventoryValue.Should().Be(24000m);

        var kardex = await context.InventoryKardexMovements
            .FirstOrDefaultAsync(k => k.MovementFolio == "SAL-TEST-01");
        kardex.Should().NotBeNull();
        kardex!.QuantityChange.Should().Be(-2m);
        kardex.BalanceQuantity.Should().Be(8m);
    }

    [Fact]
    public async Task OutboundDispatch_WithInsufficientStock_ShouldBeRejectedByPolicy()
    {

        var (context, service) = CreateTestEnvironment(nameof(OutboundDispatch_WithInsufficientStock_ShouldBeRejectedByPolicy));
        var store = new WarehouseStore
        {
            Id = 1,
            CompanyId = 1,
            Code = "ALM-01",
            Name = "Bodega Principal"
        };
        var stock = new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "SKU-TURBO-01",
            Description = "Turbocompresor",
            CurrentPhysicalStock = 1m,
            AvailableStock = 1m,
            AverageUnitCost = 20000m,
            TotalInventoryValue = 20000m
        };
        context.WarehouseStores.Add(store);
        context.WarehouseStockItems.Add(stock);
        await context.SaveChangesAsync();

        var dispatchRequest = new CreateWarehouseOutboundDispatchDto(
            CompanyId: 1,
            WarehouseStoreId: 1,
            DispatchFolio: "SAL-EXCESS-01",
            DispatchType: WarehouseDispatchType.MantenimientoOrdenTrabajo,
            WorkOrderId: 55,
            VehicleEconomicNumber: "T-102",
            DestinationWarehouseStoreId: null,
            RequestedByEmployeeName: "Mecánico Luis",
            DispatchedByEmployeeName: "Almacenista Pedro",
            Notes: "Intento de salida sin stock suficiente",
            Items: new List<AddOutboundItemDto>
            {
                new("SKU-TURBO-01", 3m) 
            }
        );

        var act = async () => await service.CreateOutboundDispatchAsync(dispatchRequest);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Stock insuficiente*");
    }

    [Fact]
    public async Task GetDashboardSummary_ShouldReturnCorrectKpis()
    {

        var (context, service) = CreateTestEnvironment(nameof(GetDashboardSummary_ShouldReturnCorrectKpis));
        var store = new WarehouseStore
        {
            Id = 1,
            CompanyId = 1,
            Code = "ALM-KPI-01",
            Name = "Bodega KPI"
        };
        var stock1 = new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "SKU-01",
            Description = "Item Normal",
            CurrentPhysicalStock = 50m,
            AvailableStock = 50m,
            ReorderPoint = 20m,
            TotalInventoryValue = 5000m
        };
        var stock2 = new WarehouseStockItem
        {
            Id = 2,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "SKU-02",
            Description = "Item en Alerta de Reorden",
            CurrentPhysicalStock = 5m,
            AvailableStock = 5m,
            ReorderPoint = 15m, 
            TotalInventoryValue = 1200m
        };
        context.WarehouseStores.Add(store);
        context.WarehouseStockItems.Add(stock1);
        context.WarehouseStockItems.Add(stock2);
        await context.SaveChangesAsync();

        var dashboard = await service.GetDashboardSummaryAsync(1);

        dashboard.Should().NotBeNull();
        dashboard.TotalWarehousesCount.Should().Be(1);
        dashboard.TotalSkusTracked.Should().Be(2);
        dashboard.TotalInventoryValuation.Should().Be(6200m);
        dashboard.TotalActiveStockAlerts.Should().Be(1); 
    }
}
