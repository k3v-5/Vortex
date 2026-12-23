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
    public async Task<Result<WorkshopCalendarMonthResultLegacyDto>> GetWorkshopCalendarMonthAsync(
        WorkshopCalendarFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        var val = await new WorkshopCalendarFilterLegacyRequestValidator().ValidateAsync(filter, ct);
        if (!val.IsValid)
            return Result<WorkshopCalendarMonthResultLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var monthStart = new DateTime(filter.Year, filter.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEndExclusive = monthStart.AddMonths(1);

        var rows = await BuildFilteredAppointmentsQuery(
                filter.CompanyId,
                monthStart,
                monthEndExclusive.AddTicks(-1),
                filter.WorkshopFilter,
                filter.UnitFilter,
                filter.StatusFilter)
            .ToListAsync(ct);

        var nowUtc = DateTime.UtcNow;
        var mapped = rows.Select(x => MapCalendarAppointmentDto(x, nowUtc)).ToList();

        var dayGroups = mapped
            .GroupBy(x => x.ScheduledDateUtc.Date)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var items = g.OrderBy(a => a.ScheduledDateUtc).ThenBy(a => a.Id).ToList();
                return new WorkshopCalendarMonthDaySummaryLegacyDto(
                    g.Key,
                    items.Count,
                    items.Count(a => a.Status == "EN ESPERA"),
                    items.Count(a => a.Status == "TERMINADO"),
                    items.Count(a => a.Status == "CANCELADO"),
                    items.Count(a => a.PreventiveAlertStatus == "VENCIDA"),
                    items);
            })
            .ToList();

        return Result<WorkshopCalendarMonthResultLegacyDto>.Success(
            new WorkshopCalendarMonthResultLegacyDto(filter.Year, filter.Month, mapped.Count, dayGroups));
    }

    public async Task<Result<List<WorkshopCalendarAppointmentItemLegacyDto>>> GetWorkshopCalendarAppointmentsListAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? workshopFilter = null,
        string? unitFilter = null,
        string? statusFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<WorkshopCalendarAppointmentItemLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION_ERROR");

        var rows = await BuildFilteredAppointmentsQuery(companyId, startDateUtc, endDateUtc, workshopFilter, unitFilter, statusFilter)
            .ToListAsync(ct);

        var nowUtc = DateTime.UtcNow;
        return Result<List<WorkshopCalendarAppointmentItemLegacyDto>>.Success(
            rows.Select(x => MapCalendarAppointmentDto(x, nowUtc)).ToList());
    }

    public async Task<Result<WorkshopCalendarAppointmentItemLegacyDto>> GetWorkshopCalendarAppointmentByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.WorkshopCalendarAppointmentRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == id, ct);

        if (entity == null)
            return Result<WorkshopCalendarAppointmentItemLegacyDto>.Failure("Cita de taller no encontrada.", "NOT_FOUND");

        return Result<WorkshopCalendarAppointmentItemLegacyDto>.Success(MapCalendarAppointmentDto(entity, DateTime.UtcNow));
    }

    public async Task<Result<WorkshopCalendarAppointmentItemLegacyDto>> SaveOrUpdateWorkshopCalendarAppointmentAsync(
        SaveWorkshopCalendarAppointmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveWorkshopCalendarAppointmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WorkshopCalendarAppointmentItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        WorkshopCalendarAppointmentRecord entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.WorkshopCalendarAppointmentRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);
            if (existing == null)
                return Result<WorkshopCalendarAppointmentItemLegacyDto>.Failure("Cita de taller no encontrada para actualización.", "NOT_FOUND");

            entity = existing;
            entity.WorkshopId = request.WorkshopId;
            entity.WorkshopName = request.WorkshopName.Trim();
            entity.ScheduledDateUtc = request.ScheduledDateUtc;
            entity.OdometerKm = request.OdometerKm;
            entity.Observations = request.Observations?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new WorkshopCalendarAppointmentRecord
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant(),
                WorkshopId = request.WorkshopId,
                WorkshopName = request.WorkshopName.Trim(),
                ScheduledDateUtc = request.ScheduledDateUtc,
                OdometerKm = request.OdometerKm,
                Observations = request.Observations?.Trim() ?? string.Empty,
                ConfirmationStatus = "PENDIENTE",
                Status = "EN ESPERA",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.WorkshopCalendarAppointmentRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<WorkshopCalendarAppointmentItemLegacyDto>.Success(MapCalendarAppointmentDto(entity, nowUtc));
    }

    public async Task<Result<bool>> DeleteWorkshopCalendarAppointmentAsync(
        DeleteWorkshopCalendarAppointmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new DeleteWorkshopCalendarAppointmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<bool>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.WorkshopCalendarAppointmentRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);
        if (entity == null)
            return Result<bool>.Failure("Cita de taller no encontrada.", "NOT_FOUND");

        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private IQueryable<WorkshopCalendarAppointmentRecord> BuildFilteredAppointmentsQuery(
        int companyId,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        string? workshopFilter,
        string? unitFilter,
        string? statusFilter)
    {
        var query = _dbContext.WorkshopCalendarAppointmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.ScheduledDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.ScheduledDateUtc <= endDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(workshopFilter))
        {
            var term = workshopFilter.Trim().ToLowerInvariant();
            query = query.Where(x => x.WorkshopName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(unitFilter))
        {
            var unitTerm = unitFilter.Trim().ToLowerInvariant();
            query = query.Where(x => x.EconomicNumber.ToLower().Contains(unitTerm));
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) && !string.Equals(statusFilter.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var statusNormalized = statusFilter.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == statusNormalized);
        }

        return query.OrderBy(x => x.ScheduledDateUtc).ThenBy(x => x.Id);
    }

    private static WorkshopCalendarAppointmentItemLegacyDto MapCalendarAppointmentDto(WorkshopCalendarAppointmentRecord x, DateTime nowUtc)
    {
        var statusUpper = x.Status.Trim().ToUpperInvariant();
        var isOverdue = statusUpper == "EN ESPERA" && x.ScheduledDateUtc.Date < nowUtc.Date;
        var calendarColor = statusUpper switch
        {
            "TERMINADO" => "#10b981",
            "CANCELADO" => "#6b7280",
            _ when isOverdue => "#dc2626",
            _ => "#2563eb"
        };
        var preventiveAlert = isOverdue ? "VENCIDA" : (statusUpper == "TERMINADO" ? "ATENDIDA" : "EN_TIEMPO");

        return new WorkshopCalendarAppointmentItemLegacyDto(
            x.Id,
            x.CompanyId,
            x.UnitId,
            x.EconomicNumber,
            x.WorkshopId,
            x.WorkshopName,
            x.ScheduledDateUtc,
            x.OdometerKm,
            x.Observations,
            x.ConfirmationStatus,
            x.Status,
            x.IsConfirmed,
            x.WorkOrderId,
            x.IsClosed,
            calendarColor,
            preventiveAlert,
            x.CreatedAtUtc,
            x.CreatedBy);
    }
}
