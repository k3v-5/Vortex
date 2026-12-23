using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeVacationIncidentService
{
    public async Task<Result<DriverIncidentsSummaryReportWave02Dto>> QueryDriverIncidentsSummaryWave02Async(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? employeeSearch = null,
        string? incidentTypeCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DriverIncidentsSummaryReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.EmployeeWorkIncidents
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(i => i.IncidentDate >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(i => i.IncidentDate <= e);
        }

        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var term = employeeSearch.Trim();
            query = query.Where(i => i.EmployeeFullName.Contains(term) || i.EmployeeNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(incidentTypeCode))
        {
            var code = incidentTypeCode.Trim();
            query = query.Where(i => i.IncidentTypeCode.Contains(code));
        }

        var rows = await query.ToListAsync(ct);

        var items = rows
            .GroupBy(i => new { i.EmployeeId, i.EmployeeNumber, i.EmployeeFullName, i.IncidentTypeCode, i.IncidentTypeName })
            .OrderBy(g => g.Key.EmployeeFullName)
            .ThenBy(g => g.Key.IncidentTypeCode)
            .Select(g => new DriverIncidentsSummaryItemWave02Dto(
                g.Key.EmployeeId,
                g.Key.EmployeeNumber,
                g.Key.EmployeeFullName,
                g.Key.IncidentTypeCode,
                g.Key.IncidentTypeName,
                g.Count(),
                g.Sum(x => x.DaysCount),
                g.Count(x => x.Status == IncidentStatus.Aprobada),
                g.Count(x => x.Status == IncidentStatus.Registrada)))
            .ToList();

        return Result<DriverIncidentsSummaryReportWave02Dto>.Success(
            new DriverIncidentsSummaryReportWave02Dto(
                companyId,
                items.Count,
                items.Sum(i => i.IncidentCount),
                items.Sum(i => i.TotalDays),
                items));
    }
}
