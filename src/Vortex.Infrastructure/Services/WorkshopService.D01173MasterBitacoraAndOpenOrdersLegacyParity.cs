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

public partial class WorkshopService
{
    public async Task<Result<WorkshopMasterBitacoraSummaryLegacyDto>> QueryWorkshopMasterBitacoraReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? timeInterval = null,
        string? groupByField = null,
        string? includeWorkshop = null,
        string? excludeWorkshop = null,
        string? includeUnit = null,
        string? excludeUnit = null,
        string? includeTask = null,
        string? excludeTask = null,
        string? includeMaintType = null,
        string? excludeMaintType = null,
        string? reportMode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WorkshopMasterBitacoraSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMttoBitacoraMaster.aspx.cs defaults range to [FirstDayOfMonth, Today.AddDays(1)].
        var today = DateTime.UtcNow.Date;
        var winStart = (startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date;
        var winEnd = (endDateUtc ?? today.AddDays(1)).Date;
        if (winStart > winEnd)
            return Result<WorkshopMasterBitacoraSummaryLegacyDto>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _dbContext.WorkshopMasterBitacoraReportRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ExecutionDateUtc.Date >= winStart && x.ExecutionDateUtc.Date <= winEnd);

        if (!string.IsNullOrWhiteSpace(includeWorkshop))
            query = query.Where(x => x.WorkshopName.Contains(includeWorkshop.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(excludeWorkshop))
            query = query.Where(x => !x.WorkshopName.Contains(excludeWorkshop.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(includeUnit))
            query = query.Where(x => x.UnitEconomicNumber.Contains(includeUnit.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(excludeUnit))
            query = query.Where(x => !x.UnitEconomicNumber.Contains(excludeUnit.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(includeTask))
            query = query.Where(x => x.TaskName.Contains(includeTask.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(excludeTask))
            query = query.Where(x => !x.TaskName.Contains(excludeTask.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(includeMaintType))
            query = query.Where(x => x.MaintenanceType.Contains(includeMaintType.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(excludeMaintType))
            query = query.Where(x => !x.MaintenanceType.Contains(excludeMaintType.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(timeInterval))
            query = query.Where(x => x.TimeBucket.Contains(timeInterval.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderBy(x => x.WorkshopName).ThenByDescending(x => x.ExecutionDateUtc).ToListAsync(ct);
        var dtos = rows.Select(MapBitacoraMasterDto).ToList();
        var mode = string.IsNullOrWhiteSpace(reportMode) ? "IMPORTE" : reportMode.Trim().ToUpperInvariant();
        var groupBy = string.IsNullOrWhiteSpace(groupByField) ? "TALLER" : groupByField.Trim().ToUpperInvariant();

        return Result<WorkshopMasterBitacoraSummaryLegacyDto>.Success(
            new WorkshopMasterBitacoraSummaryLegacyDto(
                winStart, winEnd, mode, groupBy, dtos.Sum(d => d.QuantityCount), dtos.Sum(d => d.TotalCostAmount), dtos));
    }

    public async Task<Result<WorkshopMasterBitacoraReportLegacyDto>> SaveWorkshopMasterBitacoraRecordLegacyAsync(
        SaveWorkshopMasterBitacoraRecordLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveWorkshopMasterBitacoraRecordLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WorkshopMasterBitacoraReportLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.WorkOrderFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var execDate = (request.ExecutionDateUtc ?? DateTime.UtcNow).Date;

        var entity = await _dbContext.WorkshopMasterBitacoraReportRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.WorkOrderFolio == folio, ct);

        if (entity == null)
        {
            entity = new WorkshopMasterBitacoraReportRecord
            {
                CompanyId = request.CompanyId,
                WorkOrderFolio = folio,
                WorkshopName = request.WorkshopName.Trim(),
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                TaskName = request.TaskName.Trim(),
                MaintenanceType = string.IsNullOrWhiteSpace(request.MaintenanceType) ? "PREVENTIVO" : request.MaintenanceType.Trim().ToUpperInvariant(),
                TimeBucket = request.TimeBucket.Trim().ToUpperInvariant(),
                QuantityCount = request.QuantityCount,
                TotalCostAmount = request.TotalCostAmount,
                ExecutionDateUtc = execDate,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.WorkshopMasterBitacoraReportRecords.Add(entity);
        }
        else
        {
            entity.WorkshopName = request.WorkshopName.Trim();
            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.TaskName = request.TaskName.Trim();
            entity.MaintenanceType = string.IsNullOrWhiteSpace(request.MaintenanceType) ? entity.MaintenanceType : request.MaintenanceType.Trim().ToUpperInvariant();
            entity.TimeBucket = request.TimeBucket.Trim().ToUpperInvariant();
            entity.QuantityCount = request.QuantityCount;
            entity.TotalCostAmount = request.TotalCostAmount;
            entity.ExecutionDateUtc = execDate;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopMasterBitacoraReportLegacyDto>.Success(MapBitacoraMasterDto(entity));
    }

    public async Task<Result<List<OpenMaintenanceOrderMonitorLegacyDto>>> QueryOpenMaintenanceOrdersMonitorLegacyAsync(
        int companyId,
        int? workOrderId = null,
        string? economicNumber = null,
        string? workshopName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<OpenMaintenanceOrderMonitorLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy brwMttoMonitoreoOrdenesAbiertas.aspx.cs defaults range to [FirstDayOfMonth, Today].
        var today = DateTime.UtcNow.Date;
        var winStart = (startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date;
        var winEnd = (endDateUtc ?? today).Date;
        if (winStart > winEnd)
            return Result<List<OpenMaintenanceOrderMonitorLegacyDto>>.Failure("La fecha inicial no puede superar a la final.", "INVALID_DATE_RANGE");

        var query = _dbContext.OpenMaintenanceOrderMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.OpenedAtUtc.Date >= winStart && x.OpenedAtUtc.Date <= winEnd);

        if (workOrderId.HasValue && workOrderId.Value > 0)
            query = query.Where(x => x.WorkOrderId == workOrderId.Value);
        if (!string.IsNullOrWhiteSpace(economicNumber))
            query = query.Where(x => x.UnitEconomicNumber.Contains(economicNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(workshopName))
            query = query.Where(x => x.WorkshopName.Contains(workshopName.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderByDescending(x => x.OpenDaysCount).ThenByDescending(x => x.OpenedAtUtc).ToListAsync(ct);
        return Result<List<OpenMaintenanceOrderMonitorLegacyDto>>.Success(rows.Select(MapOpenOrderDto).ToList());
    }

    public async Task<Result<OpenMaintenanceOrderMonitorLegacyDto>> SaveOpenMaintenanceOrderMonitorLegacyAsync(
        SaveOpenMaintenanceOrderMonitorLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveOpenMaintenanceOrderMonitorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<OpenMaintenanceOrderMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var openedDate = (request.OpenedAtUtc ?? DateTime.UtcNow).Date;

        var entity = await _dbContext.OpenMaintenanceOrderMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.WorkOrderId == request.WorkOrderId, ct);

        if (entity == null)
        {
            entity = new OpenMaintenanceOrderMonitorRecord
            {
                CompanyId = request.CompanyId,
                WorkOrderId = request.WorkOrderId,
                UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
                WorkshopName = request.WorkshopName.Trim(),
                FailureSummary = request.FailureSummary.Trim(),
                OpenedAtUtc = openedDate,
                OpenDaysCount = request.OpenDaysCount,
                RowBackColorName = string.IsNullOrWhiteSpace(request.RowBackColorName) ? "White" : request.RowBackColorName.Trim(),
                RowForeColorName = string.IsNullOrWhiteSpace(request.RowForeColorName) ? "Black" : request.RowForeColorName.Trim(),
                FontSizePoints = request.FontSizePoints > 0 ? request.FontSizePoints : 9,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.OpenMaintenanceOrderMonitorRecords.Add(entity);
        }
        else
        {
            entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant();
            entity.WorkshopName = request.WorkshopName.Trim();
            entity.FailureSummary = request.FailureSummary.Trim();
            entity.OpenedAtUtc = openedDate;
            entity.OpenDaysCount = request.OpenDaysCount;
            entity.RowBackColorName = string.IsNullOrWhiteSpace(request.RowBackColorName) ? entity.RowBackColorName : request.RowBackColorName.Trim();
            entity.RowForeColorName = string.IsNullOrWhiteSpace(request.RowForeColorName) ? entity.RowForeColorName : request.RowForeColorName.Trim();
            entity.FontSizePoints = request.FontSizePoints > 0 ? request.FontSizePoints : entity.FontSizePoints;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<OpenMaintenanceOrderMonitorLegacyDto>.Success(MapOpenOrderDto(entity));
    }

    private static WorkshopMasterBitacoraReportLegacyDto MapBitacoraMasterDto(WorkshopMasterBitacoraReportRecord e) =>
        new(
            e.Id, e.CompanyId, e.WorkOrderFolio, e.WorkshopName, e.UnitEconomicNumber, e.TaskName,
            e.MaintenanceType, e.TimeBucket, e.QuantityCount, e.TotalCostAmount, e.ExecutionDateUtc);

    private static OpenMaintenanceOrderMonitorLegacyDto MapOpenOrderDto(OpenMaintenanceOrderMonitorRecord e) =>
        new(
            e.Id, e.CompanyId, e.WorkOrderId, e.UnitEconomicNumber, e.WorkshopName, e.FailureSummary,
            e.OpenedAtUtc, e.OpenDaysCount, e.RowBackColorName, e.RowForeColorName, e.FontSizePoints);
}
