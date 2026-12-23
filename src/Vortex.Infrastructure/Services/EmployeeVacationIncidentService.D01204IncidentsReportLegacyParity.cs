using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeVacationIncidentService
{
    public async Task<Result<VacationIncidentsReportResultLegacyDto>> QueryVacationIncidentsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? employeeName = null,
        string? recordKind = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VacationIncidentsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var items = new List<VacationIncidentReportItemLegacyDto>();
        var kindFilter = recordKind?.Trim().ToUpperInvariant() ?? "ALL";

        if (kindFilter is "ALL" or "VACATION")
        {
            var vacQuery = _context.VacationLeaveRequests
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(v => !v.IsDeleted && v.CompanyId == companyId && v.StartDate >= start && v.StartDate <= end);

            if (!string.IsNullOrWhiteSpace(employeeName))
            {
                var term = employeeName.Trim();
                vacQuery = vacQuery.Where(v => v.EmployeeFullName.Contains(term) || v.EmployeeNumber.Contains(term));
            }

            var vacRows = await vacQuery
                .Select(v => new VacationIncidentReportItemLegacyDto(
                    v.Id,
                    "VACATION",
                    v.Folio,
                    v.EmployeeId,
                    v.EmployeeNumber,
                    v.EmployeeFullName,
                    "VACACIONES",
                    v.StartDate,
                    v.EndDate,
                    v.RequestedDays,
                    v.Status.ToString(),
                    v.VacationBonusPaymentAmount,
                    v.Notes ?? string.Empty))
                .ToListAsync(ct);

            items.AddRange(vacRows);
        }

        if (kindFilter is "ALL" or "INCIDENT")
        {
            var incQuery = _context.EmployeeWorkIncidents
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.IncidentDate >= start && i.IncidentDate <= end);

            if (!string.IsNullOrWhiteSpace(employeeName))
            {
                var term = employeeName.Trim();
                incQuery = incQuery.Where(i => i.EmployeeFullName.Contains(term) || i.EmployeeNumber.Contains(term));
            }

            var incRows = await incQuery
                .Select(i => new VacationIncidentReportItemLegacyDto(
                    i.Id,
                    "INCIDENT",
                    i.Folio,
                    i.EmployeeId,
                    i.EmployeeNumber,
                    i.EmployeeFullName,
                    i.IncidentTypeName,
                    i.IncidentDate,
                    i.IncidentEndDate ?? i.IncidentDate,
                    i.DaysCount,
                    i.Status.ToString(),
                    0m,
                    i.SupervisorNotes ?? string.Empty))
                .ToListAsync(ct);

            items.AddRange(incRows);
        }

        var ordered = items
            .OrderByDescending(i => i.StartDateUtc)
            .ThenByDescending(i => i.RecordId)
            .ToList();

        return Result<VacationIncidentsReportResultLegacyDto>.Success(
            new VacationIncidentsReportResultLegacyDto(
                companyId,
                start,
                end,
                ordered.Count,
                ordered.Count(i => i.RecordKind == "VACATION"),
                ordered.Count(i => i.RecordKind == "INCIDENT"),
                ordered.Sum(i => i.DaysCount),
                ordered));
    }
}
