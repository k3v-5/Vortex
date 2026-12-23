using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart33Async(CancellationToken cancellationToken)
    {

        var store1 = new WarehouseStore
        {
            Id = 1,
            CompanyId = 1,
            Code = "ALM-MTY-01",
            Name = "Almacén Central y Taller Monterrey",
            WarehouseType = WarehouseStoreType.GeneralRefacciones,
            StreetAddress = "Av. Parque Industrial Regiomontano 1200",
            City = "Apodaca",
            State = "Nuevo León",
            Telephone = "81-8300-1120",
            ManagerEmployeeId = 1,
            ManagerName = "Ing. Roberto Almaguer",
            StorageCapacityM3 = 1200.0m,
            IsDefault = true,
            IsActive = true,
            AccountingAccountCode = "1150-01-001",
            Notes = "Almacén principal de refacciones de tractocamiones y lubricantes para Vortex Transportes."
        };

        var store2 = new WarehouseStore
        {
            Id = 2,
            CompanyId = 2,
            Code = "ALM-LDO-01",
            Name = "Almacén Transfronterizo Nuevo Laredo Seguridad",
            WarehouseType = WarehouseStoreType.LlantasNeumaticos,
            StreetAddress = "Blvd. Luis Donaldo Colosio Km 8.5",
            City = "Nuevo Laredo",
            State = "Tamaulipas",
            Telephone = "867-712-9900",
            ManagerEmployeeId = 2,
            ManagerName = "Lic. Gerardo Villarreal",
            StorageCapacityM3 = 850.0m,
            IsDefault = true,
            IsActive = true,
            AccountingAccountCode = "1150-02-001",
            Notes = "Bodega de alta seguridad Seguridad con stock de refacciones críticas y llantas Michelin para cruce internacional."
        };

        var stock1 = new WarehouseStockItem
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "REF-BALATAS-T3",
            Description = "Balatas de Freno de Servicio Heavy Duty T3S2",
            ProductCategory = "Frenos y Suspensión",
            UnitOfMeasure = "JGO",
            CurrentPhysicalStock = 45.0m,
            ReservedStock = 4.0m,
            AvailableStock = 41.0m,
            MinimumStock = 10.0m,
            MaximumStock = 80.0m,
            ReorderPoint = 15.0m,
            Aisle = "A",
            Rack = "02",
            Shelf = "03",
            BinLocation = "A-02-03",
            AverageUnitCost = 850.00m,
            LastPurchaseCost = 850.00m,
            TotalInventoryValue = 38250.00m,
            LastMovementAtUtc = DateTime.UtcNow.AddDays(-1)
        };

        var stock2 = new WarehouseStockItem
        {
            Id = 2,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "REF-FILTRO-ACEITE",
            Description = "Filtro de Aceite Diésel Fleetguard LF9009 Cummins ISX",
            ProductCategory = "Filtración",
            UnitOfMeasure = "PZA",
            CurrentPhysicalStock = 120.0m,
            ReservedStock = 0.0m,
            AvailableStock = 120.0m,
            MinimumStock = 20.0m,
            MaximumStock = 150.0m,
            ReorderPoint = 30.0m,
            Aisle = "B",
            Rack = "01",
            Shelf = "01",
            BinLocation = "B-01-01",
            AverageUnitCost = 420.00m,
            LastPurchaseCost = 420.00m,
            TotalInventoryValue = 50400.00m,
            LastMovementAtUtc = DateTime.UtcNow.AddHours(-6)
        };

        var stock3 = new WarehouseStockItem
        {
            Id = 3,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "REF-TURBO-ISX",
            Description = "Turbocompresor Holset HE451VE Cummins ISX15",
            ProductCategory = "Motor",
            UnitOfMeasure = "PZA",
            CurrentPhysicalStock = 4.0m,
            ReservedStock = 1.0m,
            AvailableStock = 3.0m,
            MinimumStock = 2.0m,
            MaximumStock = 8.0m,
            ReorderPoint = 3.0m,
            Aisle = "C",
            Rack = "03",
            Shelf = "01",
            BinLocation = "C-03-01",
            AverageUnitCost = 24500.00m,
            LastPurchaseCost = 24500.00m,
            TotalInventoryValue = 98000.00m,
            LastMovementAtUtc = DateTime.UtcNow.AddDays(-3)
        };

        var stock4 = new WarehouseStockItem
        {
            Id = 4,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ProductCode = "REF-LIQUIDO-UREA",
            Description = "AdBlue / Urea Automotriz Grado SCR Tambor 200 Litros",
            ProductCategory = "Fluidos Ecológicos",
            UnitOfMeasure = "TMB",
            CurrentPhysicalStock = 15.0m,
            ReservedStock = 0.0m,
            AvailableStock = 15.0m,
            MinimumStock = 5.0m,
            MaximumStock = 30.0m,
            ReorderPoint = 8.0m,
            Aisle = "D",
            Rack = "01",
            Shelf = "N/A",
            BinLocation = "D-PISO-01",
            AverageUnitCost = 2100.00m,
            LastPurchaseCost = 2100.00m,
            TotalInventoryValue = 31500.00m,
            LastMovementAtUtc = DateTime.UtcNow.AddDays(-2)
        };

        var receipt1 = new WarehouseInboundReceipt
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            ReceiptFolio = "REC-2026-001",
            PurchaseOrderId = 1,
            PurchaseOrderFolio = "OC-2026-010",
            SupplierId = 1,
            SupplierRfc = "TPN880214JK1",
            SupplierName = "TRACTO PARTES DEL NORTE SA DE CV",
            SupplierInvoiceOrRemision = "FAC-A-99214",
            ReceiptDateUtc = DateTime.UtcNow.AddDays(-2),
            ReceivedByEmployeeName = "Juan Carlos Treviño",
            Currency = "MXN",
            ExchangeRate = 1.0m,
            SubtotalAmount = 7600.00m,
            VatAmount = 1216.00m,
            TotalAmount = 8816.00m,
            Status = WarehouseInboundStatus.Recibido,
            QualityInspectionNotes = "Inspección física aprobada al 100%. Empaque original y sellos intactos.",
            Notes = "Recepción programada para mantenimiento preventivo de tractos T-101 y T-102."
        };

        receipt1.Items.Add(new WarehouseInboundItem
        {
            Id = 1,
            WarehouseInboundReceiptId = 1,
            ProductCode = "REF-FILTRO-ACEITE",
            Description = "Filtro de Aceite Diésel Fleetguard LF9009 Cummins ISX",
            UnitOfMeasure = "PZA",
            QuantityReceived = 10.0m,
            UnitCost = 420.00m,
            TotalCost = 4200.00m,
            BatchNumber = "LOT-2026-04",
            SerialNumber = string.Empty,
            TargetShelfLocation = "B-01-01"
        });

        receipt1.Items.Add(new WarehouseInboundItem
        {
            Id = 2,
            WarehouseInboundReceiptId = 1,
            ProductCode = "REF-BALATAS-T3",
            Description = "Balatas de Freno de Servicio Heavy Duty T3S2",
            UnitOfMeasure = "JGO",
            QuantityReceived = 4.0m,
            UnitCost = 850.00m,
            TotalCost = 3400.00m,
            BatchNumber = "LOT-2026-02",
            SerialNumber = string.Empty,
            TargetShelfLocation = "A-02-03"
        });

        var dispatch1 = new WarehouseOutboundDispatch
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            DispatchFolio = "SAL-2026-001",
            DispatchType = WarehouseDispatchType.MantenimientoOrdenTrabajo,
            WorkOrderId = 1,
            VehicleEconomicNumber = "T-101",
            DestinationWarehouseStoreId = null,
            TransferTrackingToken = string.Empty,
            RequestedByEmployeeName = "Mecánico Martín De la Rosa",
            DispatchedByEmployeeName = "Juan Carlos Treviño",
            DispatchDateUtc = DateTime.UtcNow.AddHours(-18),
            TotalCostValue = 840.00m,
            Status = WarehouseDispatchStatus.Despachado,
            Notes = "Consumo de 2 filtros de aceite para servicio B de 50,000 km en tracto T-101."
        };

        dispatch1.Items.Add(new WarehouseOutboundItem
        {
            Id = 1,
            WarehouseOutboundDispatchId = 1,
            ProductCode = "REF-FILTRO-ACEITE",
            Description = "Filtro de Aceite Diésel Fleetguard LF9009 Cummins ISX",
            QuantityDispatched = 2.0m,
            UnitCostValuation = 420.00m,
            TotalCostValuation = 840.00m,
            PreviousStock = 122.0m,
            PostStock = 120.0m
        });

        var physAudit1 = new PhysicalInventoryAudit
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            AuditFolio = "AUD-2026-01",
            AuditType = PhysicalAuditType.CiclicoPorFamilia,
            ScheduledDateUtc = DateTime.UtcNow.AddDays(-5),
            ExecutedDateUtc = DateTime.UtcNow.AddDays(-4),
            AuditorEmployeeName = "C.P. Mónica Saucedo (Auditoría Interna)",
            Status = PhysicalAuditStatus.ConciliadoAjustado,
            TotalItemsAudited = 4,
            DiscrepantItemsCount = 0,
            TotalNetCostAdjustment = 0.00m,
            Notes = "Auditoría cíclica de familia de filtros y fluidos. Existencias físicas cuadradas al 100% con saldo en sistema."
        };

        var kardex1 = new InventoryKardexMovement
        {
            Id = 1,
            CompanyId = 1,
            WarehouseStoreId = 1,
            MovementDateUtc = DateTime.UtcNow.AddDays(-2),
            MovementFolio = "REC-2026-001",
            MovementType = KardexMovementType.EntradaCompra,
            ProductCode = "REF-FILTRO-ACEITE",
            Description = "Filtro de Aceite Diésel Fleetguard LF9009 Cummins ISX",
            QuantityChange = 10.0m,
            BalanceQuantity = 122.0m,
            UnitCost = 420.00m,
            TotalTransactionValue = 4200.00m,
            BalanceTotalValue = 51240.00m,
            ReferenceDocument = "Entrada REC-2026-001 - TRACTO PARTES DEL NORTE",
            CreatedByUser = "Juan Carlos Treviño"
        };

        var kardex2 = new InventoryKardexMovement
        {
            Id = 2,
            CompanyId = 1,
            WarehouseStoreId = 1,
            MovementDateUtc = DateTime.UtcNow.AddHours(-18),
            MovementFolio = "SAL-2026-001",
            MovementType = KardexMovementType.SalidaMantenimiento,
            ProductCode = "REF-FILTRO-ACEITE",
            Description = "Filtro de Aceite Diésel Fleetguard LF9009 Cummins ISX",
            QuantityChange = -2.0m,
            BalanceQuantity = 120.0m,
            UnitCost = 420.00m,
            TotalTransactionValue = -840.00m,
            BalanceTotalValue = 50400.00m,
            ReferenceDocument = "Salida SAL-2026-001 - Mantenimiento T-101",
            CreatedByUser = "Juan Carlos Treviño"
        };

        store1.StockItems.Add(stock1);
        store1.StockItems.Add(stock2);
        store1.StockItems.Add(stock3);
        store1.StockItems.Add(stock4);
        store1.InboundReceipts.Add(receipt1);
        store1.OutboundDispatches.Add(dispatch1);

        _context.WarehouseStores.Add(store1);
        _context.WarehouseStores.Add(store2);
        _context.PhysicalInventoryAudits.Add(physAudit1);
        _context.InventoryKardexMovements.Add(kardex1);
        _context.InventoryKardexMovements.Add(kardex2);
    }
}
