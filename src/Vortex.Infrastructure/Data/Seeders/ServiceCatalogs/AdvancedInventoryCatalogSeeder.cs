using Vortex.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

public static partial class AdvancedInventoryCatalogSeeder
{
    public static async Task SeedAsync(VortexDbContext dbContext, int companyId, CancellationToken ct = default)
    {
        if (await dbContext.AdvancedInventoryPhysicalAudits.AnyAsync(a => a.CompanyId == companyId, ct))
            return;

        var audit = new AdvancedInventoryPhysicalAudit
        {
            CompanyId = companyId,
            AuditFolio = $"INV-FIS-{DateTime.UtcNow:yyyyMMdd}-0001",
            WarehouseId = 1,
            WarehouseName = "Almacén Central Refacciones y Carrocería (Patio Monterrey)",
            AuditType = "TOTAL_WALL_TO_WALL",
            Status = "IN_PROGRESS",
            FreezeDateUtc = DateTime.UtcNow.AddDays(-1),
            TotalItemsCounted = 3,
            TotalTheoreticalCost = 145200m,
            TotalPhysicalCost = 144150m,
            TotalCostVariance = -1050m,
            LeadAuditorName = "Ing. Roberto Almaguer Valdez",
            Remarks = "Auditoría anual de corte de ejercicio fiscal y refacciones de tren motriz.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            CreatedBy = "INITIAL_SEED"
        };
        dbContext.AdvancedInventoryPhysicalAudits.Add(audit);
        await dbContext.SaveChangesAsync(ct);

        var details = new List<AdvancedInventoryPhysicalDetail>
        {
            new()
            {
                CompanyId = companyId,
                PhysicalInventoryAuditId = audit.Id,
                ProductId = 101,
                ProductCode = "REF-FLT-2026",
                ProductName = "Filtro de Aceite Sintético Heavy Duty DD15",
                LocationAisleShelf = "Pasillo A - Anaquel 04 - Nivel 2",
                TheoreticalQuantity = 80m,
                PhysicalCountQuantity = 78m,
                VarianceQuantity = -2m,
                UnitCost = 450m,
                VarianceAmount = -900m,
                UnitOfMeasure = "PZA",
                AuditorEmployeeId = 401,
                AuditorEmployeeName = "Carlos Mendoza",
                ItemStatus = "DISCREPANCY",
                DiscrepancyReason = "Diferencia física por merma o entrega a taller pendiente de vale.",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "INITIAL_SEED"
            },
            new()
            {
                CompanyId = companyId,
                PhysicalInventoryAuditId = audit.Id,
                ProductId = 102,
                ProductCode = "BAL-FRE-009",
                ProductName = "Juego de Balatas Delanteras Bendix Spicer",
                LocationAisleShelf = "Pasillo B - Anaquel 01 - Nivel 1",
                TheoreticalQuantity = 35m,
                PhysicalCountQuantity = 35m,
                VarianceQuantity = 0m,
                UnitCost = 1850m,
                VarianceAmount = 0m,
                UnitOfMeasure = "JGO",
                AuditorEmployeeId = 401,
                AuditorEmployeeName = "Carlos Mendoza",
                ItemStatus = "MATCHED",
                DiscrepancyReason = string.Empty,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "INITIAL_SEED"
            },
            new()
            {
                CompanyId = companyId,
                PhysicalInventoryAuditId = audit.Id,
                ProductId = 103,
                ProductCode = "AMOR-TRA-55",
                ProductName = "Amortiguador Gabriel Fleet King Eje Trasero",
                LocationAisleShelf = "Pasillo C - Anaquel 02 - Nivel 3",
                TheoreticalQuantity = 20m,
                PhysicalCountQuantity = 19m,
                VarianceQuantity = -1m,
                UnitCost = 1150m,
                VarianceAmount = -1150m,
                UnitOfMeasure = "PZA",
                AuditorEmployeeId = 402,
                AuditorEmployeeName = "Daniel Arrambide",
                ItemStatus = "DISCREPANCY",
                DiscrepancyReason = "Empaque roto en traslado interno, pendiente de inspección técnica.",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
                CreatedBy = "INITIAL_SEED"
            }
        };
        dbContext.AdvancedInventoryPhysicalDetails.AddRange(details);

        var transfer = new WarehouseStockTransfer
        {
            CompanyId = companyId,
            TransferFolio = $"TRP-{DateTime.UtcNow:yyyyMMdd}-001",
            OriginWarehouseId = 1,
            OriginWarehouseName = "Almacén Central Monterrey",
            DestinationWarehouseId = 2,
            DestinationWarehouseName = "Almacén Taller Nuevo Laredo",
            ShippingTrackingNumber = "GUIA-INTERNA-NL-884",
            CarrierName = "Transfer Fleet Vortex #304",
            SecuritySealNumber = "SEAL-SEC-998812",
            TransferStatus = "IN_TRANSIT",
            ShippedAtUtc = DateTime.UtcNow.AddHours(-12),
            SentByUserName = "Lic. Gerardo Villarreal",
            TotalItemsCount = 25,
            TotalEstimatedCost = 42500m,
            TransferReasonNotes = "Reabastecimiento urgente de amortiguadores y bandas para unidades Seguridad.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-12),
            CreatedBy = "INITIAL_SEED"
        };
        dbContext.WarehouseStockTransfers.Add(transfer);
        await dbContext.SaveChangesAsync(ct);

        dbContext.WarehouseStockTransferItems.AddRange(new List<WarehouseStockTransferItem>
        {
            new()
            {
                CompanyId = companyId,
                WarehouseStockTransferId = transfer.Id,
                ProductId = 103,
                ProductCode = "AMOR-TRA-55",
                ProductName = "Amortiguador Gabriel Fleet King Eje Trasero",
                QuantityShipped = 15m,
                QuantityReceived = 0m,
                VarianceShrinkage = 0m,
                UnitOfMeasure = "PZA",
                UnitCost = 1150m,
                ItemStatus = "SHIPPED",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-12),
                CreatedBy = "INITIAL_SEED"
            },
            new()
            {
                CompanyId = companyId,
                WarehouseStockTransferId = transfer.Id,
                ProductId = 107,
                ProductCode = "BAND-SERP-8PK",
                ProductName = "Banda Serpentina 8 Nervaduras Micro-V",
                QuantityShipped = 10m,
                QuantityReceived = 0m,
                VarianceShrinkage = 0m,
                UnitOfMeasure = "PZA",
                UnitCost = 720m,
                ItemStatus = "SHIPPED",
                CreatedAtUtc = DateTime.UtcNow.AddHours(-12),
                CreatedBy = "INITIAL_SEED"
            }
        });

        dbContext.UreaTransferDispersions.Add(new UreaTransferDispersion
        {
            CompanyId = companyId,
            DispersionFolio = $"UREA-{DateTime.UtcNow:yyyyMMdd}-001",
            OriginWarehouseId = 1,
            OriginWarehouseName = "Patio Central Monterrey",
            DestinationWarehouseId = 1,
            DestinationWarehouseName = "Dispensador Móvil Patio 2",
            LitersDispatched = 3500m,
            LiquidDensityGramsCm3 = 1.0905m,
            ManufacturerBatchNumber = "LOT-YARA-2026-X11",
            TankIdentifier = "TK-UREA-01",
            TargetVehicleEconomicNumber = "PIPA-DIST-03",
            VehicleOdometerReading = 184520m,
            UnitPricePerLiter = 14.80m,
            TotalCostAmount = 51800m,
            Status = "DISPATCHED",
            OperatorOrReceiverName = "Manuel Garza Morales",
            DispenserPumpReading = "BOMBA-02 / CONTADOR 441098.5 L",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-6),
            CreatedBy = "INITIAL_SEED"
        });

        dbContext.InventoryValuationBatches.Add(new InventoryValuationBatch
        {
            CompanyId = companyId,
            BatchFolio = $"VAL-{DateTime.UtcNow:yyyyMM}-001",
            WarehouseId = 1,
            WarehouseName = "Almacén Central Monterrey",
            ValuationMethod = "AVERAGE_COST",
            TotalProductsValuated = 1240,
            TotalInventoryCostValue = 4820000m,
            CriticalItemsBelowMinimum = 18,
            OverstockedItemsAboveMaximum = 7,
            ValuationDateUtc = DateTime.UtcNow.AddDays(-2),
            ValuationStatus = "CERTIFIED",
            PerformedByUserName = "Auditoría Interna Vortex",
            AuditorNotes = "Valuación mensual conforme a NIF C-4 y Costo Promedio Ponderado.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
            CreatedBy = "INITIAL_SEED"
        });

        var kit = new WarehouseProductKit
        {
            CompanyId = companyId,
            KitCode = "KIT-AFIN-DD15",
            KitName = "Kit Afinación Mayor 60,000 KM Detroit DD15",
            MaintenanceCategory = "PREVENTIVE_A",
            Description = "Paquete integral de filtros, sellos y lubricantes para servicio tipo A.",
            EstimatedTotalCost = 6850m,
            IsActive = true,
            CompatibleVehicleModels = "Cascadia Evolution / Kenworth T680",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
            CreatedBy = "INITIAL_SEED"
        };
        dbContext.WarehouseProductKits.Add(kit);
        await dbContext.SaveChangesAsync(ct);

        dbContext.WarehouseKitComponents.AddRange(new List<WarehouseKitComponent>
        {
            new()
            {
                CompanyId = companyId,
                WarehouseProductKitId = kit.Id,
                ProductId = 101,
                ProductCode = "REF-FLT-2026",
                ProductName = "Filtro de Aceite Sintético Heavy Duty DD15",
                RequiredQuantity = 2m,
                UnitOfMeasure = "PZA",
                UnitCost = 450m,
                IsMandatory = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
                CreatedBy = "INITIAL_SEED"
            },
            new()
            {
                CompanyId = companyId,
                WarehouseProductKitId = kit.Id,
                ProductId = 104,
                ProductCode = "FLT-COM-DD15",
                ProductName = "Filtro Primario de Combustible y Separador de Agua",
                RequiredQuantity = 1m,
                UnitOfMeasure = "PZA",
                UnitCost = 850m,
                IsMandatory = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-10),
                CreatedBy = "INITIAL_SEED"
            }
        });

        dbContext.WarehouseAdjustmentReceipts.Add(new WarehouseAdjustmentReceipt
        {
            CompanyId = companyId,
            AdjustmentFolio = $"AJU-{DateTime.UtcNow:yyyyMMdd}-001",
            WarehouseId = 1,
            WarehouseName = "Almacén Central Monterrey",
            AdjustmentType = "SHRINKAGE_LOSS",
            Reason = "Merma justificada por empaque dañado en maniobra de descarga.",
            VendorId = 55,
            VendorName = "Distribuidora de Autopartes Diesel del Norte S.A.",
            TotalAmount = 1450m,
            AccountingVoucherNumber = "POL-ALM-2026-440",
            Status = "APPROVED",
            AuthorizedBy = "Gerente de Mantenimiento",
            AuthorizedAtUtc = DateTime.UtcNow.AddDays(-3),
            CreatedAtUtc = DateTime.UtcNow.AddDays(-3),
            CreatedBy = "INITIAL_SEED"
        });

        await dbContext.SaveChangesAsync(ct);
    }
}
