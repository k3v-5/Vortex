using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsService
{
    public async Task<Result<YardMovementsReportResultLegacyDto>> QueryYardMovementsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? orderOrBooking = null,
        string? movementReason = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardMovementsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.YardMovementOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => !m.IsDeleted && m.CompanyId == companyId && m.ScheduledAtUtc >= start && m.ScheduledAtUtc <= end);

        if (!string.IsNullOrWhiteSpace(orderOrBooking))
        {
            var term = orderOrBooking.Trim();
            query = query.Where(m => m.MovementFolio.Contains(term)
                                  || (m.ContainerOrBooking != null && m.ContainerOrBooking.Contains(term))
                                  || m.UnitOrTrailerIdentifier.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(movementReason))
        {
            var term = movementReason.Trim();
            query = query.Where(m => m.MovementReason.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(m => m.Status.ToUpper() == st);
        }

        var items = await query
            .OrderByDescending(m => m.ScheduledAtUtc)
            .ThenByDescending(m => m.Id)
            .Select(m => new YardMovementReportItemLegacyDto(
                m.Id,
                m.MovementFolio,
                m.YardLocationId,
                m.UnitOrTrailerIdentifier,
                m.ContainerOrBooking ?? string.Empty,
                m.OriginSlotCode,
                m.DestinationSlotCode,
                m.MovementReason,
                m.YardMuleEconomicNumber ?? string.Empty,
                m.YardOperatorFullName,
                m.Status,
                m.CycleDurationMinutes,
                m.CostAmount,
                m.ScheduledAtUtc))
            .ToListAsync(ct);

        return Result<YardMovementsReportResultLegacyDto>.Success(
            new YardMovementsReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.CostAmount),
                items.Sum(i => i.CycleDurationMinutes),
                items));
    }
}
