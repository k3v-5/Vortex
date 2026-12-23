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

public partial class AssignmentOrderService
{
    public async Task<Result<LoadPlanCalendarSummaryLegacyDto>> QueryLoadPlanCalendarSummaryLegacyAsync(
        int companyId,
        DateTime monthAnchorDateUtc,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LoadPlanCalendarSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var monthStart = new DateTime(monthAnchorDateUtc.Year, monthAnchorDateUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd = monthStart.AddMonths(1);

        var rows = await _context.LoadPlanCalendarEntryLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.ScheduledDateUtc >= monthStart && x.ScheduledDateUtc < monthEnd)
            .ToListAsync(ct);

        var days = rows
            .GroupBy(x => x.ScheduledDateUtc.Date)
            .OrderBy(g => g.Key)
            .Select(g => new LoadPlanCalendarDayAggregateLegacyDto(
                g.Key,
                g.Count(),
                g.Count(i => string.Equals(i.Status, "ACTIVO", StringComparison.OrdinalIgnoreCase))))
            .ToList();

        var tripTypes = rows.Select(r => r.TripType).Where(t => !string.IsNullOrWhiteSpace(t)).Distinct().OrderBy(t => t).ToList();
        return Result<LoadPlanCalendarSummaryLegacyDto>.Success(new LoadPlanCalendarSummaryLegacyDto(monthStart, tripTypes, days));
    }

    public async Task<Result<List<LoadPlanCalendarEntryLegacyDto>>> QueryLoadPlanCalendarGridLegacyAsync(
        int companyId,
        DateTime dateUtc,
        string? tripType = null,
        string? clientName = null,
        string? businessLine = null,
        string? subBusinessLine = null,
        string? originName = null,
        string? destinationName = null,
        string? trailerCode = null,
        string? loadConfirmation = null,
        string? pickUpNumber = null,
        string? tractorCode = null,
        string? operatorName = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<LoadPlanCalendarEntryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var dayStart = dateUtc.Date;
        var dayEnd = dayStart.AddDays(1);
        var query = _context.LoadPlanCalendarEntryLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.ScheduledDateUtc >= dayStart && x.ScheduledDateUtc < dayEnd);

        if (!string.IsNullOrWhiteSpace(tripType))
            query = query.Where(x => x.TripType.ToUpper() == tripType.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName.ToUpper().Contains(clientName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(businessLine))
            query = query.Where(x => x.BusinessLine.ToUpper().Contains(businessLine.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(subBusinessLine))
            query = query.Where(x => x.SubBusinessLine.ToUpper().Contains(subBusinessLine.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(originName))
            query = query.Where(x => x.OriginName.ToUpper().Contains(originName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(destinationName))
            query = query.Where(x => x.DestinationName.ToUpper().Contains(destinationName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(trailerCode))
            query = query.Where(x => x.TrailerCode.ToUpper().Contains(trailerCode.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(loadConfirmation))
            query = query.Where(x => x.LoadConfirmation.ToUpper().Contains(loadConfirmation.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(pickUpNumber))
            query = query.Where(x => x.PickUpNumber.ToUpper().Contains(pickUpNumber.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(tractorCode))
            query = query.Where(x => x.TractorCode.ToUpper().Contains(tractorCode.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.ToUpper().Contains(operatorName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status.ToUpper() == status.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.ScheduledDateUtc).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<List<LoadPlanCalendarEntryLegacyDto>>.Success(rows.Select(MapCalendarDto).ToList());
    }

    public async Task<Result<LoadPlanCalendarEntryLegacyDto>> SaveLoadPlanCalendarEntryLegacyAsync(
        SaveLoadPlanCalendarEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveLoadPlanCalendarEntryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LoadPlanCalendarEntryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        LoadPlanCalendarEntryLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.LoadPlanCalendarEntryLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, ct);
        }

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        if (entity is null)
        {
            entity = new LoadPlanCalendarEntryLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = actor
            };
            _context.LoadPlanCalendarEntryLegacyRecords.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        entity.ScheduledDateUtc = request.ScheduledDateUtc;
        entity.TripType = request.TripType.Trim().ToUpperInvariant();
        entity.ClientName = request.ClientName.Trim();
        entity.BusinessLine = request.BusinessLine?.Trim() ?? string.Empty;
        entity.SubBusinessLine = request.SubBusinessLine?.Trim() ?? string.Empty;
        entity.OriginName = request.OriginName.Trim();
        entity.DestinationName = request.DestinationName.Trim();
        entity.TrailerCode = request.TrailerCode?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.LoadConfirmation = request.LoadConfirmation?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.PickUpNumber = request.PickUpNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.TractorCode = request.TractorCode?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.OperatorName = request.OperatorName?.Trim() ?? string.Empty;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "PENDIENTE" : request.Status.Trim().ToUpperInvariant();
        entity.RowColor = string.IsNullOrWhiteSpace(request.RowColor) ? "#FFFFFF" : request.RowColor.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<LoadPlanCalendarEntryLegacyDto>.Success(MapCalendarDto(entity));
    }

    private static LoadPlanCalendarEntryLegacyDto MapCalendarDto(LoadPlanCalendarEntryLegacyRecord x) => new(
        x.Id, x.CompanyId, x.ScheduledDateUtc, x.TripType, x.ClientName, x.BusinessLine,
        x.SubBusinessLine, x.OriginName, x.DestinationName, x.TrailerCode, x.LoadConfirmation,
        x.PickUpNumber, x.TractorCode, x.OperatorName, x.Status, x.RowColor);
}
