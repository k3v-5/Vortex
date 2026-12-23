using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<TripAdvancesReportResultLegacyDto>> QueryTripAdvancesReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        string? status = null,
        string? operatorName = null,
        string? createdByUser = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripAdvancesReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy validation (brwReporteDeAnticipos.aspx.cs L72-78): FechaInicio y FechaFin obligatorias
        if (!startDateUtc.HasValue || !endDateUtc.HasValue)
            return Result<TripAdvancesReportResultLegacyDto>.Failure("Debes Ingresar la Fecha Inicio y Fecha Fin.", "MISSING_DATES");

        var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc.Value;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.TripAdvanceRequests
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.RequestDateUtc >= start
                && x.RequestDateUtc <= end);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var term = operatorName.Trim();
            query = query.Where(x => x.OperatorName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(createdByUser))
        {
            var term = createdByUser.Trim();
            query = query.Where(x => x.CreatedBy.Contains(term));
        }

        var items = await query
            .OrderByDescending(x => x.RequestDateUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new TripAdvancesReportItemLegacyDto(
                x.Id,
                x.AdvanceFolio,
                x.AssignmentOrderId,
                x.AssignmentOrderFolio,
                x.OperatorEmployeeId,
                x.OperatorName,
                x.UnitEconomicNumber,
                x.RouteName,
                x.RequestDateUtc,
                x.TotalRequestedAmount,
                x.TotalAuthorizedAmount,
                x.TotalDisbursedAmount,
                x.Currency,
                x.Status,
                x.CreatedBy))
            .ToListAsync(ct);

        return Result<TripAdvancesReportResultLegacyDto>.Success(
            new TripAdvancesReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalRequestedAmount),
                items.Sum(i => i.TotalAuthorizedAmount),
                items.Sum(i => i.TotalDisbursedAmount),
                items));
    }
}
