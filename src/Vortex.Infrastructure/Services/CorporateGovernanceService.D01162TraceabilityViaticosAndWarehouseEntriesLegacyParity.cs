using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<List<UnitTraceabilityMovementLegacyDto>>> QueryUnitTraceabilityMovementsLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? movementType = null,
        string? unitCategory = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<UnitTraceabilityMovementLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.UnitTraceabilityMovementRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(movementType))
            query = query.Where(x => x.MovementType.Contains(movementType.Trim()));

        if (!string.IsNullOrWhiteSpace(unitCategory))
            query = query.Where(x => x.UnitCategory == unitCategory.Trim().ToUpperInvariant());

        if (startDateUtc.HasValue)
            query = query.Where(x => x.MovementDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.MovementDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.MovementDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<UnitTraceabilityMovementLegacyDto>>.Success(rows.Select(MapTraceabilityDto).ToList());
    }

    public async Task<Result<UnitTraceabilityMovementLegacyDto>> UpsertUnitTraceabilityMovementLegacyAsync(
        UpsertUnitTraceabilityMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertUnitTraceabilityMovementLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UnitTraceabilityMovementLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        UnitTraceabilityMovementRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.UnitTraceabilityMovementRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<UnitTraceabilityMovementLegacyDto>.Failure($"Movimiento de trazabilidad #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new UnitTraceabilityMovementRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.UnitTraceabilityMovementRecords.Add(entity);
        }

        var action = request.ActionCategory.Trim().ToUpperInvariant();
        var (hasFollowUp, pickerKey) = ResolveFollowUpPicker(action);

        entity.SourceMovementId = request.SourceMovementId;
        entity.ActionCategory = action;
        entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        entity.MovementType = request.MovementType.Trim().ToUpperInvariant();
        entity.UnitCategory = request.UnitCategory.Trim().ToUpperInvariant();
        entity.MovementDateUtc = request.MovementDateUtc;
        entity.OriginLocation = request.OriginLocation.Trim();
        entity.DestinationLocation = request.DestinationLocation.Trim();
        entity.OperatorName = request.OperatorName.Trim();
        entity.Observations = request.Observations.Trim();
        entity.HasFollowUpObservations = hasFollowUp;
        entity.FollowUpPickerKey = pickerKey;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<UnitTraceabilityMovementLegacyDto>.Success(MapTraceabilityDto(entity));
    }

    public async Task<Result<UnitTraceabilityFollowUpRouteLegacyDto>> ResolveUnitTraceabilityFollowUpRouteLegacyAsync(
        int companyId,
        int recordId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<UnitTraceabilityFollowUpRouteLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.UnitTraceabilityMovementRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == recordId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<UnitTraceabilityFollowUpRouteLegacyDto>.Failure($"Registro de trazabilidad #{recordId} no encontrado.", "NOT_FOUND");

        var (hasFollowUp, pickerKey) = ResolveFollowUpPicker(entity.ActionCategory);
        var message = hasFollowUp
            ? $"Seguimiento habilitado en {pickerKey}."
            : "Sin observaciones de seguimiento.";

        return Result<UnitTraceabilityFollowUpRouteLegacyDto>.Success(
            new UnitTraceabilityFollowUpRouteLegacyDto(entity.Id, entity.SourceMovementId, entity.ActionCategory, hasFollowUp, pickerKey, message));
    }

    public async Task<Result<TravelExpenseReceiptHistorySummaryLegacyDto>> QueryTravelExpenseReceiptsHistoryLegacyAsync(
        int companyId,
        int? voucherFolio = null,
        string? workerName = null,
        string? concept = null,
        string? destination = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TravelExpenseReceiptHistorySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TravelExpenseReceiptHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (voucherFolio is > 0)
            query = query.Where(x => x.VoucherFolio == voucherFolio.Value);

        if (!string.IsNullOrWhiteSpace(workerName))
            query = query.Where(x => x.WorkerName.Contains(workerName.Trim()));

        if (!string.IsNullOrWhiteSpace(concept))
            query = query.Where(x => x.Concept.Contains(concept.Trim()));

        if (!string.IsNullOrWhiteSpace(destination))
            query = query.Where(x => x.Destination.Contains(destination.Trim()));

        if (startDateUtc.HasValue)
            query = query.Where(x => x.ReceiptDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.ReceiptDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.ReceiptDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapReceiptDto).ToList();

        return Result<TravelExpenseReceiptHistorySummaryLegacyDto>.Success(new TravelExpenseReceiptHistorySummaryLegacyDto(
            items.Count,
            items.Sum(i => i.ReceiptAmount),
            items.Sum(i => i.AuthorizedAmount),
            items));
    }

    public async Task<Result<TravelExpenseReceiptHistoryLegacyDto>> UpsertTravelExpenseReceiptHistoryLegacyAsync(
        UpsertTravelExpenseReceiptHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTravelExpenseReceiptHistoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TravelExpenseReceiptHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        TravelExpenseReceiptHistoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.TravelExpenseReceiptHistoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<TravelExpenseReceiptHistoryLegacyDto>.Failure($"Comprobante de viático #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new TravelExpenseReceiptHistoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.TravelExpenseReceiptHistoryRecords.Add(entity);
        }

        entity.VoucherFolio = request.VoucherFolio;
        entity.WorkerName = request.WorkerName.Trim();
        entity.Destination = request.Destination.Trim();
        entity.ReceiptDateUtc = request.ReceiptDateUtc;
        entity.Concept = request.Concept.Trim();
        entity.ReceiptAmount = request.ReceiptAmount;
        entity.AuthorizedAmount = request.AuthorizedAmount;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "PENDIENTE" : request.Status.Trim().ToUpperInvariant();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<TravelExpenseReceiptHistoryLegacyDto>.Success(MapReceiptDto(entity));
    }

    public async Task<Result<List<WarehouseStockEntryHistoryLegacyDto>>> QueryWarehouseStockEntriesHistoryLegacyAsync(
        int companyId,
        int? warehouseId = null,
        string? itemName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<WarehouseStockEntryHistoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WarehouseStockEntryHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (warehouseId is > 0)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        if (!string.IsNullOrWhiteSpace(itemName))
            query = query.Where(x => x.ItemName.Contains(itemName.Trim()) || x.ItemCode.Contains(itemName.Trim()));

        if (startDateUtc.HasValue)
            query = query.Where(x => x.EntryDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.EntryDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.EntryDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<WarehouseStockEntryHistoryLegacyDto>>.Success(rows.Select(MapWarehouseEntryDto).ToList());
    }

    public async Task<Result<WarehouseStockEntryHistoryLegacyDto>> UpsertWarehouseStockEntryHistoryLegacyAsync(
        UpsertWarehouseStockEntryHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWarehouseStockEntryHistoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehouseStockEntryHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        WarehouseStockEntryHistoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.WarehouseStockEntryHistoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<WarehouseStockEntryHistoryLegacyDto>.Failure($"Entrada de almacén #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new WarehouseStockEntryHistoryRecord
            {
                CompanyId = request.CompanyId,
                Status = "PENDIENTE",
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.WarehouseStockEntryHistoryRecords.Add(entity);
        }

        entity.WarehouseId = request.WarehouseId;
        entity.WarehouseName = request.WarehouseName.Trim();
        entity.ItemCode = request.ItemCode.Trim();
        entity.ItemName = request.ItemName.Trim();
        entity.StockBefore = request.StockBefore;
        entity.Quantity = request.Quantity;
        entity.StockAfter = request.StockBefore + request.Quantity;
        entity.UnitPrice = request.UnitPrice;
        entity.EntryDateUtc = request.EntryDateUtc;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseStockEntryHistoryLegacyDto>.Success(MapWarehouseEntryDto(entity));
    }

    public async Task<Result<WarehouseStockEntryHistoryLegacyDto>> AuthorizeOrCancelWarehouseStockEntryLegacyAsync(
        AuthorizeWarehouseStockEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.EntryId <= 0)
            return Result<WarehouseStockEntryHistoryLegacyDto>.Failure("CompanyId y EntryId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.WarehouseStockEntryHistoryRecords
            .FirstOrDefaultAsync(x => x.Id == request.EntryId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<WarehouseStockEntryHistoryLegacyDto>.Failure($"Entrada de almacén #{request.EntryId} no encontrada.", "NOT_FOUND");

        // Paridad legacy stp_Productos_AutorizacionProductos: retorno -2 si UnitPrice <= 0
        if (request.Approve && entity.UnitPrice <= 0m)
            return Result<WarehouseStockEntryHistoryLegacyDto>.Failure("No es posible realizar el ajuste, producto no cuenta con precio.", "MISSING_PRODUCT_PRICE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.Status = request.Approve ? "ACTIVO" : "CANCELADO";
        entity.AuthorizedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseStockEntryHistoryLegacyDto>.Success(MapWarehouseEntryDto(entity));
    }

    private static (bool HasFollowUp, string PickerKey) ResolveFollowUpPicker(string actionCategory) =>
        actionCategory.ToUpperInvariant() switch
        {
            "PATIO" => (true, "PickComentariosPatioSeguimiento"),
            "TRANSFER" => (true, "PickComentariosTransferSeguimiento"),
            "BITACORA" => (true, "PickComentariosBitacoraSeguimiento"),
            _ => (false, string.Empty)
        };

    private static UnitTraceabilityMovementLegacyDto MapTraceabilityDto(UnitTraceabilityMovementRecord x) => new(
        x.Id, x.CompanyId, x.SourceMovementId, x.ActionCategory, x.UnitNumber, x.MovementType,
        x.UnitCategory, x.MovementDateUtc, x.OriginLocation, x.DestinationLocation,
        x.OperatorName, x.Observations, x.HasFollowUpObservations, x.FollowUpPickerKey);

    private static TravelExpenseReceiptHistoryLegacyDto MapReceiptDto(TravelExpenseReceiptHistoryRecord x) => new(
        x.Id, x.CompanyId, x.VoucherFolio, x.WorkerName, x.Destination,
        x.ReceiptDateUtc, x.Concept, x.ReceiptAmount, x.AuthorizedAmount, x.Status);

    private static WarehouseStockEntryHistoryLegacyDto MapWarehouseEntryDto(WarehouseStockEntryHistoryRecord x) => new(
        x.Id, x.CompanyId, x.WarehouseId, x.WarehouseName, x.ItemCode, x.ItemName,
        x.StockBefore, x.Quantity, x.StockAfter, x.UnitPrice, x.EntryDateUtc, x.Status, x.AuthorizedBy);
}
