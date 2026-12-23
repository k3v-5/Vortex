using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.WarehousePartsRequisition.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehousePartsRequisitionService
{
    public async Task<IReadOnlyList<WarehouseStockMovementDto>> GetStockMovementsAsync(int companyId, int? warehouseId = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.WarehouseStockMovements
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId);

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(m => m.WarehouseId == warehouseId.Value);
        }

        var list = await query.OrderByDescending(m => m.MovementDateUtc).ToListAsync(ct);

        return list.Select(m => new WarehouseStockMovementDto(
            m.Id,
            m.CompanyId,
            m.MovementFolio,
            m.WarehouseId,
            m.MovementType,
            m.PartItemId,
            m.PartNumber,
            m.Description,
            m.Quantity,
            m.UnitCost,
            m.TotalAmount,
            m.ReferenceFolio,
            m.SerialNumber,
            m.RecipientPerson,
            m.MovementDateUtc,
            m.Notes
        )).ToList();
    }

    public async Task<WarehouseStockMovementDto> RegisterStockMovementAsync(int companyId, RegisterStockMovementRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.WarehouseStockMovements.CountAsync(m => m.CompanyId == companyId, ct);
        var prefix = request.MovementType.StartsWith("ENTRY") ? "ENT" : "SAL";
        var folio = $"{prefix}-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

        var totalAmount = request.Quantity * request.UnitCost;

        var entity = new WarehouseStockMovement
        {
            CompanyId = companyId,
            MovementFolio = folio,
            WarehouseId = request.WarehouseId,
            MovementType = request.MovementType.Trim().ToUpperInvariant(),
            PartItemId = request.PartItemId,
            PartNumber = request.PartNumber.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            Quantity = request.Quantity,
            UnitCost = request.UnitCost,
            TotalAmount = totalAmount,
            ReferenceFolio = request.ReferenceFolio?.Trim() ?? string.Empty,
            SerialNumber = request.SerialNumber?.Trim(),
            RecipientPerson = request.RecipientPerson?.Trim() ?? string.Empty,
            MovementDateUtc = DateTime.UtcNow,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseStockMovements.Add(entity);

        var partItem = await _dbContext.WarehousePartItems
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == request.PartItemId, ct);

        if (partItem != null)
        {
            if (request.MovementType.StartsWith("ENTRY"))
            {
                partItem.CurrentStock += request.Quantity;
                partItem.LastPurchasePrice = request.UnitCost;
            }
            else
            {
                partItem.CurrentStock = Math.Max(0m, partItem.CurrentStock - request.Quantity);
            }
            partItem.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);

        return new WarehouseStockMovementDto(
            entity.Id,
            entity.CompanyId,
            entity.MovementFolio,
            entity.WarehouseId,
            entity.MovementType,
            entity.PartItemId,
            entity.PartNumber,
            entity.Description,
            entity.Quantity,
            entity.UnitCost,
            entity.TotalAmount,
            entity.ReferenceFolio,
            entity.SerialNumber,
            entity.RecipientPerson,
            entity.MovementDateUtc,
            entity.Notes
        );
    }

    public async Task<IReadOnlyList<WarehouseMaterialRecoveryDto>> GetMaterialRecoveriesAsync(int companyId, int? warehouseId = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.WarehouseMaterialRecoveries
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(r => r.WarehouseId == warehouseId.Value);
        }

        var list = await query.OrderByDescending(r => r.CreatedAtUtc).ToListAsync(ct);

        return list.Select(r => new WarehouseMaterialRecoveryDto(
            r.Id,
            r.CompanyId,
            r.RecoveryFolio,
            r.WarehouseId,
            r.OriginalPartNumber,
            r.RecoveredDescription,
            r.OriginWorkOrderId,
            r.OriginUnitEconomicNumber,
            r.RecoveryCondition,
            r.AssignedValuationAmount,
            r.Status,
            r.InspectionTechnician,
            r.Notes
        )).ToList();
    }

    public async Task<WarehouseMaterialRecoveryDto> RegisterMaterialRecoveryAsync(int companyId, RegisterMaterialRecoveryRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.WarehouseMaterialRecoveries.CountAsync(r => r.CompanyId == companyId, ct);
        var folio = $"REC-MAT-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

        var entity = new WarehouseMaterialRecovery
        {
            CompanyId = companyId,
            RecoveryFolio = folio,
            WarehouseId = request.WarehouseId,
            OriginalPartNumber = request.OriginalPartNumber.Trim().ToUpperInvariant(),
            RecoveredDescription = request.RecoveredDescription.Trim(),
            OriginWorkOrderId = request.OriginWorkOrderId,
            OriginUnitEconomicNumber = request.OriginUnitEconomicNumber?.Trim(),
            RecoveryCondition = request.RecoveryCondition.Trim().ToUpperInvariant(),
            AssignedValuationAmount = request.AssignedValuationAmount,
            Status = "REGISTERED",
            InspectionTechnician = request.InspectionTechnician?.Trim(),
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseMaterialRecoveries.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new WarehouseMaterialRecoveryDto(
            entity.Id,
            entity.CompanyId,
            entity.RecoveryFolio,
            entity.WarehouseId,
            entity.OriginalPartNumber,
            entity.RecoveredDescription,
            entity.OriginWorkOrderId,
            entity.OriginUnitEconomicNumber,
            entity.RecoveryCondition,
            entity.AssignedValuationAmount,
            entity.Status,
            entity.InspectionTechnician,
            entity.Notes
        );
    }

    public async Task<IReadOnlyList<WarehouseInterTransferDto>> GetInterTransfersAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var list = await _dbContext.WarehouseInterTransfers
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId)
            .OrderByDescending(t => t.DepartureDateUtc)
            .ToListAsync(ct);

        return list.Select(t => new WarehouseInterTransferDto(
            t.Id,
            t.CompanyId,
            t.TransferFolio,
            t.SourceWarehouseId,
            t.SourceWarehouseName,
            t.DestinationWarehouseId,
            t.DestinationWarehouseName,
            t.TransferStatus,
            t.CarrierPersonOrUnit,
            t.DepartureDateUtc,
            t.ReceivedDateUtc,
            t.TotalItemsCount,
            t.TotalTransferCost,
            t.Notes
        )).ToList();
    }

    public async Task<WarehouseInterTransferDto> CreateInterTransferAsync(int companyId, CreateInterTransferRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.WarehouseInterTransfers.CountAsync(t => t.CompanyId == companyId, ct);
        var folio = $"TRASP-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

        var entity = new WarehouseInterTransfer
        {
            CompanyId = companyId,
            TransferFolio = folio,
            SourceWarehouseId = request.SourceWarehouseId,
            SourceWarehouseName = request.SourceWarehouseName.Trim(),
            DestinationWarehouseId = request.DestinationWarehouseId,
            DestinationWarehouseName = request.DestinationWarehouseName.Trim(),
            TransferStatus = "IN_TRANSIT",
            CarrierPersonOrUnit = request.CarrierPersonOrUnit.Trim(),
            DepartureDateUtc = DateTime.UtcNow,
            TotalItemsCount = request.TotalItemsCount,
            TotalTransferCost = request.TotalTransferCost,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseInterTransfers.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new WarehouseInterTransferDto(
            entity.Id,
            entity.CompanyId,
            entity.TransferFolio,
            entity.SourceWarehouseId,
            entity.SourceWarehouseName,
            entity.DestinationWarehouseId,
            entity.DestinationWarehouseName,
            entity.TransferStatus,
            entity.CarrierPersonOrUnit,
            entity.DepartureDateUtc,
            entity.ReceivedDateUtc,
            entity.TotalItemsCount,
            entity.TotalTransferCost,
            entity.Notes
        );
    }

    public async Task<IReadOnlyList<WarehouseConsignmentReconciliationDto>> GetConsignmentReconciliationsAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var list = await _dbContext.WarehouseConsignmentReconciliations
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId)
            .OrderByDescending(c => c.PeriodEndDateUtc)
            .ToListAsync(ct);

        return list.Select(c => new WarehouseConsignmentReconciliationDto(
            c.Id,
            c.CompanyId,
            c.ReconciliationFolio,
            c.WarehouseId,
            c.VendorId,
            c.VendorName,
            c.VendorInvoiceId,
            c.VendorInvoiceFolio,
            c.PeriodStartDateUtc,
            c.PeriodEndDateUtc,
            c.TotalPartsConsumed,
            c.TotalAmountPayable,
            c.ReconciliationStatus,
            c.Notes
        )).ToList();
    }

    public async Task<WarehouseConsignmentReconciliationDto> CreateConsignmentReconciliationAsync(int companyId, CreateConsignmentReconciliationRequest request, CancellationToken ct = default)
    {
        var count = await _dbContext.WarehouseConsignmentReconciliations.CountAsync(c => c.CompanyId == companyId, ct);
        var folio = $"CONC-CONS-{DateTime.UtcNow:yyyyMM}-{count + 1:D4}";

        var entity = new WarehouseConsignmentReconciliation
        {
            CompanyId = companyId,
            ReconciliationFolio = folio,
            WarehouseId = request.WarehouseId,
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            VendorInvoiceId = request.VendorInvoiceId,
            VendorInvoiceFolio = request.VendorInvoiceFolio?.Trim(),
            PeriodStartDateUtc = request.PeriodStartDateUtc,
            PeriodEndDateUtc = request.PeriodEndDateUtc,
            TotalPartsConsumed = request.TotalPartsConsumed,
            TotalAmountPayable = request.TotalAmountPayable,
            ReconciliationStatus = "CONCILIATED",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseConsignmentReconciliations.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new WarehouseConsignmentReconciliationDto(
            entity.Id,
            entity.CompanyId,
            entity.ReconciliationFolio,
            entity.WarehouseId,
            entity.VendorId,
            entity.VendorName,
            entity.VendorInvoiceId,
            entity.VendorInvoiceFolio,
            entity.PeriodStartDateUtc,
            entity.PeriodEndDateUtc,
            entity.TotalPartsConsumed,
            entity.TotalAmountPayable,
            entity.ReconciliationStatus,
            entity.Notes
        );
    }
}
