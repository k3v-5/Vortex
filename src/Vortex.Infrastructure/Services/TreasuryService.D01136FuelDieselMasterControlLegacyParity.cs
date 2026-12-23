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
    // L702: brwCargasDieselMaster.aspx (FuelDieselMasterControlRecords)
    // =========================================================================

    public async Task<Result<List<FuelDieselMasterItemLegacyDto>>> GetFuelDieselMasterListAsync(
        int companyId,
        string? unitCode = null,
        string? syncStatus = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.FuelDieselMasterControlRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(unitCode))
            {
                var term = unitCode.Trim().ToUpperInvariant();
                query = query.Where(x => x.UnitCode.ToUpper().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(syncStatus))
            {
                var term = syncStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.EcmDownloadSyncStatus.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.ChargeDate)
                .Select(x => new FuelDieselMasterItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.ChargeDate,
                    x.UnitId,
                    x.UnitCode,
                    x.DriverId,
                    x.DriverName,
                    x.TripLogId,
                    x.TripLogFolio,
                    x.SettlementId,
                    x.WarehouseId,
                    x.FuelSupplierId,
                    x.ExternalTicketFolio,
                    x.LitersPump,
                    x.LitersEcm,
                    x.TotalAmount,
                    x.OdometerStart,
                    x.OdometerEnd,
                    x.EfficiencyKmPerLiter,
                    x.EcmDownloadSyncStatus,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<FuelDieselMasterItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<FuelDieselMasterItemLegacyDto>>.Failure($"Error al consultar cargas diesel master: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<FuelDieselMasterItemLegacyDto>> SaveFuelDieselMasterAsync(
        SaveFuelDieselMasterLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new SaveFuelDieselMasterLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<FuelDieselMasterItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            decimal deltaKm = request.OdometerEnd - request.OdometerStart;
            decimal fuelVolume = request.LitersPump > 0 ? request.LitersPump : (request.LitersEcm > 0 ? request.LitersEcm : 1m);
            decimal efficiency = deltaKm > 0 ? Math.Round(deltaKm / fuelVolume, 4) : 0m;

            var entity = new FuelDieselMasterControlRecord
            {
                CompanyId = request.CompanyId,
                ChargeDate = request.ChargeDate,
                UnitId = request.UnitId,
                UnitCode = request.UnitCode.Trim(),
                DriverId = request.DriverId,
                DriverName = request.DriverName.Trim(),
                TripLogId = request.TripLogId,
                TripLogFolio = request.TripLogFolio?.Trim(),
                SettlementId = request.SettlementId,
                WarehouseId = request.WarehouseId,
                FuelSupplierId = request.FuelSupplierId,
                ExternalTicketFolio = request.ExternalTicketFolio?.Trim(),
                LitersPump = request.LitersPump,
                LitersEcm = request.LitersEcm,
                TotalAmount = request.TotalAmount,
                OdometerStart = request.OdometerStart,
                OdometerEnd = request.OdometerEnd,
                EfficiencyKmPerLiter = efficiency,
                EcmDownloadSyncStatus = string.IsNullOrWhiteSpace(request.EcmDownloadSyncStatus) ? "SIN_ECM" : request.EcmDownloadSyncStatus.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _context.FuelDieselMasterControlRecords.Add(entity);
            await _context.SaveChangesAsync(ct);

            var dto = new FuelDieselMasterItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.ChargeDate,
                entity.UnitId,
                entity.UnitCode,
                entity.DriverId,
                entity.DriverName,
                entity.TripLogId,
                entity.TripLogFolio,
                entity.SettlementId,
                entity.WarehouseId,
                entity.FuelSupplierId,
                entity.ExternalTicketFolio,
                entity.LitersPump,
                entity.LitersEcm,
                entity.TotalAmount,
                entity.OdometerStart,
                entity.OdometerEnd,
                entity.EfficiencyKmPerLiter,
                entity.EcmDownloadSyncStatus,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<FuelDieselMasterItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<FuelDieselMasterItemLegacyDto>.Failure($"Error al guardar carga diesel master: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> DeleteFuelDieselMasterAsync(
        DeleteFuelDieselMasterLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new DeleteFuelDieselMasterLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var record = await _context.FuelDieselMasterControlRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (record == null)
            {
                return Result<bool>.Failure("Carga diesel master no encontrada o ya eliminada.", "NOT_FOUND");
            }

            record.IsDeleted = true;
            record.DeletedAtUtc = DateTime.UtcNow;
            record.DeletedBy = request.User.Trim();

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al eliminar carga diesel master: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
