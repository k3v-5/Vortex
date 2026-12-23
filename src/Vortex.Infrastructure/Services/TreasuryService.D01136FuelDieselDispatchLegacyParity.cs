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

public partial class TreasuryService
{
    // =========================================================================
    // L700: brwcargasdiesel.aspx (FuelDieselDispatchTrackingRecords)
    // =========================================================================

    public async Task<Result<List<FuelDieselDispatchItemLegacyDto>>> GetFuelDieselDispatchesAsync(
        int companyId,
        string? unitCode = null,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.FuelDieselDispatchTrackingRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(unitCode))
            {
                var term = unitCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.UnitCode.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var term = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.Status.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.DispatchDate)
                .Select(x => new FuelDieselDispatchItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.DispatchDate,
                    x.UnitCode,
                    x.DriverName,
                    x.StationName,
                    x.WarehouseId,
                    x.VolumeLiters,
                    x.UnitPrice,
                    x.TotalCost,
                    x.OdometerReading,
                    x.FuelType,
                    x.Status,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<FuelDieselDispatchItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<FuelDieselDispatchItemLegacyDto>>.Failure($"Error al consultar despachos de diesel: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<FuelDieselDispatchItemLegacyDto>> SaveFuelDieselDispatchAsync(
        SaveFuelDieselDispatchLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new SaveFuelDieselDispatchLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<FuelDieselDispatchItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            decimal totalCost = Math.Round(request.VolumeLiters * request.UnitPrice, 4);

            var entity = new FuelDieselDispatchTrackingRecord
            {
                CompanyId = request.CompanyId,
                DispatchDate = request.DispatchDate,
                UnitCode = request.UnitCode.Trim(),
                DriverName = request.DriverName.Trim(),
                StationName = request.StationName.Trim(),
                WarehouseId = request.WarehouseId,
                VolumeLiters = request.VolumeLiters,
                UnitPrice = request.UnitPrice,
                TotalCost = totalCost,
                OdometerReading = request.OdometerReading,
                FuelType = request.FuelType.Trim().ToUpperInvariant(),
                Status = "REGISTRADO",
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _context.FuelDieselDispatchTrackingRecords.Add(entity);
            await _context.SaveChangesAsync(ct);

            var dto = new FuelDieselDispatchItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.DispatchDate,
                entity.UnitCode,
                entity.DriverName,
                entity.StationName,
                entity.WarehouseId,
                entity.VolumeLiters,
                entity.UnitPrice,
                entity.TotalCost,
                entity.OdometerReading,
                entity.FuelType,
                entity.Status,
                entity.Notes,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<FuelDieselDispatchItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<FuelDieselDispatchItemLegacyDto>.Failure($"Error al guardar despacho de diesel: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> CancelFuelDieselDispatchAsync(
        CancelFuelDieselDispatchLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new CancelFuelDieselDispatchLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var record = await _context.FuelDieselDispatchTrackingRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (record == null)
            {
                return Result<bool>.Failure("Despacho de diesel no encontrado o ya cancelado.", "NOT_FOUND");
            }

            record.Status = "CANCELADO";
            record.Notes = $"Cancelado: {request.CancellationReason.Trim()}";
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = request.User.Trim();

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al cancelar despacho de diesel: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    // =========================================================================
    // L701: brwCargasDieselALiquidar.aspx (FuelDieselSettlementPendingRecords)
    // =========================================================================

    public async Task<Result<List<FuelDieselSettlementPendingItemLegacyDto>>> GetFuelDieselSettlementPendingListAsync(
        int companyId,
        string? unitCode = null,
        string? settlementStatus = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.FuelDieselSettlementPendingRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(unitCode))
            {
                var term = unitCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.UnitCode.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(settlementStatus))
            {
                var term = settlementStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.SettlementStatus.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.ChargeDate)
                .Select(x => new FuelDieselSettlementPendingItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.FuelChargeId,
                    x.ChargeDate,
                    x.UnitCode,
                    x.DriverId,
                    x.DriverName,
                    x.TripFolio,
                    x.SettlementFolio,
                    x.VolumeLiters,
                    x.TotalAmount,
                    x.SettlementStatus,
                    x.SettleActionDate,
                    x.SettleUser,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<FuelDieselSettlementPendingItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<FuelDieselSettlementPendingItemLegacyDto>>.Failure($"Error al consultar cargas diesel a liquidar: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<int>> ExecuteFuelDieselSettlementBatchAsync(
        ExecuteFuelDieselSettlementBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new ExecuteFuelDieselSettlementBatchLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<int>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            string newStatus = request.ActionCode == 1 ? "LIQUIDADO" : "DESLIGADO";
            var now = DateTime.UtcNow;
            int count = 0;

            var records = await _context.FuelDieselSettlementPendingRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.FuelChargeIds.Contains(x.FuelChargeId))
                .ToListAsync(ct);

            foreach (var rec in records)
            {
                rec.SettlementStatus = newStatus;
                rec.SettlementFolio = request.ActionCode == 1 ? request.SettlementFolio?.Trim() : null;
                rec.SettleActionDate = now;
                rec.SettleUser = request.User.Trim();
                rec.UpdatedAtUtc = now;
                rec.UpdatedBy = request.User.Trim();
                count++;
            }

            if (count > 0)
            {
                await _context.SaveChangesAsync(ct);
            }

            return Result<int>.Success(count);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Error al procesar lote de liquidación diesel: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
