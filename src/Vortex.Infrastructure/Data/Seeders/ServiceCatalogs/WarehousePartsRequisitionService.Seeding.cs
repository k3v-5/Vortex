using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehousePartsRequisitionService
{
    public async Task EnsureSeedDataAsync(int companyId, CancellationToken ct = default)
    {
        if (await _dbContext.WarehouseLocations.AnyAsync(w => w.CompanyId == companyId, ct))
        {
            return;
        }

        var alm1 = new WarehouseLocation
        {
            CompanyId = companyId,
            WarehouseCode = "ALM-MTY-01",
            WarehouseName = "Almacén Central y Taller Monterrey",
            WarehouseType = "CENTRAL",
            Address = "Av. Parque Industrial Regiomontano 1200",
            City = "Apodaca",
            State = "Nuevo León",
            IsWorkshop = true,
            IsConsignment = true,
            IsTransitTransfer = true,
            IsDieselDispenser = true,
            IsUreaDispenser = true,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var alm2 = new WarehouseLocation
        {
            CompanyId = companyId,
            WarehouseCode = "ALM-NLD-02",
            WarehouseName = "Almacén Fronterizo Nuevo Laredo Seguridad",
            WarehouseType = "WORKSHOP",
            Address = "Blvd. Luis Donaldo Colosio Km 8.5",
            City = "Nuevo Laredo",
            State = "Tamaulipas",
            IsWorkshop = true,
            IsConsignment = true,
            IsTransitTransfer = true,
            IsDieselDispenser = true,
            IsUreaDispenser = true,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var alm3 = new WarehouseLocation
        {
            CompanyId = companyId,
            WarehouseCode = "ALM-QRO-03",
            WarehouseName = "Almacén Satélite Querétaro Bajío",
            WarehouseType = "WORKSHOP",
            Address = "Carretera 57 Km 201",
            City = "El Marqués",
            State = "Querétaro",
            IsWorkshop = true,
            IsConsignment = false,
            IsTransitTransfer = true,
            IsDieselDispenser = true,
            IsUreaDispenser = false,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseLocations.AddRange(alm1, alm2, alm3);
        await _dbContext.SaveChangesAsync(ct);

        var part1 = new WarehousePartItem
        {
            CompanyId = companyId,
            WarehouseId = alm1.Id,
            WarehouseCode = alm1.WarehouseCode,
            PartNumber = "BAL-HD-001",
            Description = "Juego de Balatas Delanteras Heavy Duty Meritor",
            Category = "BRAKES",
            CurrentStock = 18m,
            MinimumStock = 10m,
            MaximumStock = 50m,
            ReorderPoint = 15m,
            AverageUnitCost = 1450.00m,
            LastPurchasePrice = 1480.00m,
            Currency = "MXN",
            BinLocation = "RACK-A-01",
            UnitOfMeasure = "JGO",
            IsConsignment = false,
            RequiresSerialNumberTracking = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var part2 = new WarehousePartItem
        {
            CompanyId = companyId,
            WarehouseId = alm1.Id,
            WarehouseCode = alm1.WarehouseCode,
            PartNumber = "TURBO-ISX-15",
            Description = "Turbocargador Holset Cummins ISX15 VGT",
            Category = "ENGINE",
            CurrentStock = 3m,
            MinimumStock = 4m,
            MaximumStock = 10m,
            ReorderPoint = 5m,
            AverageUnitCost = 42500.00m,
            LastPurchasePrice = 43200.00m,
            Currency = "MXN",
            BinLocation = "VALOR-E-02",
            UnitOfMeasure = "PZA",
            IsConsignment = false,
            RequiresSerialNumberTracking = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var part3 = new WarehousePartItem
        {
            CompanyId = companyId,
            WarehouseId = alm1.Id,
            WarehouseCode = alm1.WarehouseCode,
            PartNumber = "FIL-ACE-LF9009",
            Description = "Filtro de Aceite Lubricante Fleetguard LF9009",
            Category = "LUBRICANTS",
            CurrentStock = 45m,
            MinimumStock = 20m,
            MaximumStock = 120m,
            ReorderPoint = 30m,
            AverageUnitCost = 540.00m,
            LastPurchasePrice = 550.00m,
            Currency = "MXN",
            BinLocation = "RACK-B-04",
            UnitOfMeasure = "PZA",
            IsConsignment = false,
            RequiresSerialNumberTracking = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var part4 = new WarehousePartItem
        {
            CompanyId = companyId,
            WarehouseId = alm2.Id,
            WarehouseCode = alm2.WarehouseCode,
            PartNumber = "ALT-DELCO-28SI",
            Description = "Alternador Delco Remy 28SI 160A 12V",
            Category = "ELECTRICAL",
            CurrentStock = 2m,
            MinimumStock = 5m,
            MaximumStock = 12m,
            ReorderPoint = 6m,
            AverageUnitCost = 8900.00m,
            LastPurchasePrice = 9100.00m,
            Currency = "MXN",
            BinLocation = "RACK-C-02",
            UnitOfMeasure = "PZA",
            IsConsignment = true,
            ConsignmentVendorId = 101,
            ConsignmentVendorName = "Tractopartes del Noreste S.A. de C.V.",
            RequiresSerialNumberTracking = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehousePartItems.AddRange(part1, part2, part3, part4);
        await _dbContext.SaveChangesAsync(ct);

        var req = new WarehouseRequisition
        {
            CompanyId = companyId,
            RequisitionFolio = $"REQ-{DateTime.UtcNow:yyyyMM}-0001",
            WarehouseId = alm1.Id,
            WorkOrderId = 9801,
            WorkOrderFolio = "OT-2026-09801",
            UnitEconomicNumber = "TR-104",
            RequestedBy = "Juan Carlos Mecánico",
            Priority = "URGENT_TRIP_STOPPED",
            RequisitionStatus = "APPROVED",
            TotalEstimatedCost = 43950.00m,
            Notes = "Reemplazo urgente de turbocargador por fuga de aceite en bypass antes de viaje a Laredo.",
            AuthorizedBy = "Ing. Roberto Almaguer",
            AuthorizationDateUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseRequisitions.Add(req);
        await _dbContext.SaveChangesAsync(ct);

        var reqItem1 = new WarehouseRequisitionItem
        {
            CompanyId = companyId,
            RequisitionId = req.Id,
            PartItemId = part2.Id,
            PartNumber = part2.PartNumber,
            Description = part2.Description,
            RequestedQuantity = 1m,
            DispatchedQuantity = 1m,
            UnitCost = 42500.00m,
            LineTotal = 42500.00m,
            ItemStatus = "DISPATCHED",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var reqItem2 = new WarehouseRequisitionItem
        {
            CompanyId = companyId,
            RequisitionId = req.Id,
            PartItemId = part1.Id,
            PartNumber = part1.PartNumber,
            Description = part1.Description,
            RequestedQuantity = 1m,
            DispatchedQuantity = 1m,
            UnitCost = 1450.00m,
            LineTotal = 1450.00m,
            ItemStatus = "DISPATCHED",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseRequisitionItems.AddRange(reqItem1, reqItem2);

        var mov1 = new WarehouseStockMovement
        {
            CompanyId = companyId,
            MovementFolio = $"SAL-{DateTime.UtcNow:yyyyMM}-0001",
            WarehouseId = alm1.Id,
            MovementType = "EXIT_WORK_ORDER",
            PartItemId = part2.Id,
            PartNumber = part2.PartNumber,
            Description = part2.Description,
            Quantity = 1m,
            UnitCost = 42500.00m,
            TotalAmount = 42500.00m,
            ReferenceFolio = "OT-2026-09801",
            SerialNumber = "SN-TURBO-77821-X",
            RecipientPerson = "Juan Carlos Mecánico",
            MovementDateUtc = DateTime.UtcNow,
            Notes = "Salida con número de serie para instalación en unidad TR-104",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseStockMovements.Add(mov1);

        var recovery = new WarehouseMaterialRecovery
        {
            CompanyId = companyId,
            RecoveryFolio = $"REC-MAT-{DateTime.UtcNow:yyyyMM}-0001",
            WarehouseId = alm1.Id,
            OriginalPartNumber = "TURBO-ISX-15",
            RecoveredDescription = "Cuerpo central y caracol de turbo dañado para remanufactura técnica",
            OriginWorkOrderId = 9801,
            OriginUnitEconomicNumber = "TR-104",
            RecoveryCondition = "REMANUFACTURABLE",
            AssignedValuationAmount = 8500.00m,
            Status = "REGISTERED",
            InspectionTechnician = "Téc. Fernando Lozano",
            Notes = "Desmontado de TR-104. Rotor sin daño catastrófico, viable para cambio de sellos y bujes.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseMaterialRecoveries.Add(recovery);

        var transfer = new WarehouseInterTransfer
        {
            CompanyId = companyId,
            TransferFolio = $"TRASP-{DateTime.UtcNow:yyyyMM}-0001",
            SourceWarehouseId = alm1.Id,
            SourceWarehouseName = alm1.WarehouseName,
            DestinationWarehouseId = alm2.Id,
            DestinationWarehouseName = alm2.WarehouseName,
            TransferStatus = "IN_TRANSIT",
            CarrierPersonOrUnit = "Tracto TR-88 (En ruta logística)",
            DepartureDateUtc = DateTime.UtcNow.AddHours(-12),
            TotalItemsCount = 10,
            TotalTransferCost = 14500.00m,
            Notes = "Envío de 10 juegos de balatas de apoyo hacia almacén Nuevo Laredo.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseInterTransfers.Add(transfer);

        var consign = new WarehouseConsignmentReconciliation
        {
            CompanyId = companyId,
            ReconciliationFolio = $"CONC-CONS-{DateTime.UtcNow:yyyyMM}-0001",
            WarehouseId = alm2.Id,
            VendorId = 101,
            VendorName = "Tractopartes del Noreste S.A. de C.V.",
            VendorInvoiceId = 5541,
            VendorInvoiceFolio = "FAC-A-9921",
            PeriodStartDateUtc = DateTime.UtcNow.AddDays(-30),
            PeriodEndDateUtc = DateTime.UtcNow,
            TotalPartsConsumed = 4m,
            TotalAmountPayable = 35600.00m,
            ReconciliationStatus = "CONCILIATED",
            Notes = "Conciliación mensual de 4 alternadores Delco Remy instalados durante el mes.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseConsignmentReconciliations.Add(consign);

        await _dbContext.SaveChangesAsync(ct);
    }
}
