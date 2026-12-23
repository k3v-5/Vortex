using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopService
{
    public async Task<Result<TireTreadInventorySummaryLegacyDto>> QueryTireTreadInventoryLegacyAsync(
        int companyId,
        string? filter = null,
        string? conditionStatus = null,
        string? brand = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireTreadInventorySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TireTreadInventoryLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x =>
                x.TireCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.SerialNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Brand.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Model.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.CurrentUnitNumber.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(conditionStatus) && !string.Equals(conditionStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var status = conditionStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.ConditionStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(brand) && !string.Equals(brand, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var b = brand.Trim();
            query = query.Where(x => x.Brand.Equals(b, StringComparison.OrdinalIgnoreCase));
        }

        var rows = await query.OrderBy(x => x.CurrentTreadDepthMm).ThenBy(x => x.TireCode).ToListAsync(ct);
        var items = rows.Select(MapTireDto).ToList();
        var avgDepth = items.Count > 0 ? Math.Round(items.Average(x => x.CurrentTreadDepthMm), 2) : 0m;

        return Result<TireTreadInventorySummaryLegacyDto>.Success(new TireTreadInventorySummaryLegacyDto(
            items.Count,
            items.Count(x => x.ConditionStatus == "OPTIMA"),
            items.Count(x => x.ConditionStatus == "PREVENTIVO"),
            items.Count(x => x.ConditionStatus == "CRITICO_RETIRO"),
            avgDepth,
            items));
    }

    public async Task<Result<TireTreadInventoryLegacyDto>> UpsertTireTreadInventoryLegacyAsync(
        UpsertTireTreadInventoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTireTreadInventoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TireTreadInventoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var code = request.TireCode.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.TireTreadInventoryLegacyRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.TireCode == code && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new TireTreadInventoryLegacyRecord
            {
                CompanyId = request.CompanyId,
                TireCode = code,
                CreatedBy = actor
            };
            _dbContext.TireTreadInventoryLegacyRecords.Add(entity);
        }

        entity.SerialNumber = request.SerialNumber.Trim().ToUpperInvariant();
        entity.Brand = request.Brand.Trim();
        entity.Model = request.Model.Trim();
        entity.Size = request.Size.Trim();
        entity.TireType = string.IsNullOrWhiteSpace(request.TireType) ? "TRACCION" : request.TireType.Trim().ToUpperInvariant();
        entity.CurrentUnitNumber = request.CurrentUnitNumber.Trim().ToUpperInvariant();
        entity.AxlePosition = request.AxlePosition.Trim();
        entity.CurrentTreadDepthMm = request.CurrentTreadDepthMm;
        entity.MinimumAllowedMm = request.MinimumAllowedMm;
        entity.RetreadCount = request.RetreadCount;
        entity.ConditionStatus = request.CurrentTreadDepthMm <= request.MinimumAllowedMm
            ? "CRITICO_RETIRO"
            : (request.CurrentTreadDepthMm <= request.MinimumAllowedMm + 2.5m ? "PREVENTIVO" : "OPTIMA");
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<TireTreadInventoryLegacyDto>.Success(MapTireDto(entity));
    }

    public async Task<Result<TrailerMaintenanceOrderBrowserSummaryDto>> QueryTrailerMaintenanceOrdersBrowserLegacyAsync(
        int companyId,
        string? trailerNumber = null,
        string? status = null,
        string? maintenanceType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TrailerMaintenanceOrderBrowserSummaryDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TrailerMaintenanceOrderBrowserRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(trailerNumber))
        {
            var term = trailerNumber.Trim();
            query = query.Where(x => x.TrailerNumber.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var s = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == s);
        }

        if (!string.IsNullOrWhiteSpace(maintenanceType) && !string.Equals(maintenanceType, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var m = maintenanceType.Trim().ToUpperInvariant();
            query = query.Where(x => x.MaintenanceType == m);
        }

        var rows = await query.OrderByDescending(x => x.ScheduledDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapTrailerMaintDto).ToList();
        var openCount = items.Count(x => x.Status is "PROGRAMADA" or "EN_PROCESO");
        var totalCost = items.Sum(x => x.TotalCost);

        return Result<TrailerMaintenanceOrderBrowserSummaryDto>.Success(
            new TrailerMaintenanceOrderBrowserSummaryDto(items.Count, openCount, totalCost, items));
    }

    public async Task<Result<TrailerMaintenanceOrderBrowserDto>> UpsertTrailerMaintenanceOrderBrowserLegacyAsync(
        UpsertTrailerMaintenanceOrderBrowserRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTrailerMaintenanceOrderBrowserRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TrailerMaintenanceOrderBrowserDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.Folio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.TrailerMaintenanceOrderBrowserRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Folio == folio && !x.IsDeleted, ct);

        if (entity == null)
        {
            entity = new TrailerMaintenanceOrderBrowserRecord
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                CreatedBy = actor
            };
            _dbContext.TrailerMaintenanceOrderBrowserRecords.Add(entity);
        }

        entity.TrailerNumber = request.TrailerNumber.Trim().ToUpperInvariant();
        entity.TrailerType = request.TrailerType.Trim();
        entity.MaintenanceType = request.MaintenanceType.Trim().ToUpperInvariant();
        entity.Priority = string.IsNullOrWhiteSpace(request.Priority) ? "MEDIA" : request.Priority.Trim().ToUpperInvariant();
        entity.WorkshopName = request.WorkshopName.Trim();
        entity.MechanicName = request.MechanicName.Trim();
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "PROGRAMADA" : request.Status.Trim().ToUpperInvariant();
        entity.TotalCost = request.TotalCost;
        entity.ScheduledDateUtc = request.ScheduledDateUtc == default ? DateTime.UtcNow : request.ScheduledDateUtc;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<TrailerMaintenanceOrderBrowserDto>.Success(MapTrailerMaintDto(entity));
    }

    private static TireTreadInventoryLegacyDto MapTireDto(TireTreadInventoryLegacyRecord x) => new(
        x.Id, x.CompanyId, x.TireCode, x.SerialNumber, x.Brand, x.Model, x.Size, x.TireType,
        x.CurrentUnitNumber, x.AxlePosition, x.CurrentTreadDepthMm, x.MinimumAllowedMm,
        x.RetreadCount, x.ConditionStatus);

    private static TrailerMaintenanceOrderBrowserDto MapTrailerMaintDto(TrailerMaintenanceOrderBrowserRecord x) => new(
        x.Id, x.CompanyId, x.Folio, x.TrailerNumber, x.TrailerType, x.MaintenanceType,
        x.Priority, x.WorkshopName, x.MechanicName, x.Status, x.TotalCost, x.ScheduledDateUtc);
}
