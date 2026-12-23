using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CargoInsuranceService
{
    public async Task<Result<RoadAccidentsBrowserReportWave03Dto>> QueryRoadAccidentsBrowserWave03Async(
        int companyId,
        string? folio = null,
        string? unitCode = null,
        string? severity = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RoadAccidentsBrowserReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.AccidentSiniestroRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(s => s.SiniestroFolio.Contains(term) || s.InsuranceReportNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(unitCode))
            query = query.Where(s => s.UnitEconomicNumber.Contains(unitCode.Trim()));

        if (!string.IsNullOrWhiteSpace(severity))
            query = query.Where(s => s.SiniestroSeverity == severity.Trim());

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.IncidentDateUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(x => x.IncidentDateUtc <= e);
        }

        var items = await query
            .OrderByDescending(s => s.IncidentDateUtc)
            .Select(s => new RoadAccidentItemWave03Dto(
                s.Id,
                s.SiniestroFolio,
                s.InsuranceReportNumber,
                s.UnitEconomicNumber,
                s.OperatorName,
                s.IncidentDateUtc,
                s.HighwayLocationDescription,
                s.SiniestroType,
                s.SiniestroSeverity,
                s.HasInjuries))
            .ToListAsync(ct);

        return Result<RoadAccidentsBrowserReportWave03Dto>.Success(
            new RoadAccidentsBrowserReportWave03Dto(companyId, items.Count, items.Count(i => i.HasInjuries), items));
    }

    public async Task<Result<RoadAccidentDetailWave03Dto>> GetRoadAccidentDetailWave03Async(
        int companyId,
        int siniestroId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || siniestroId <= 0)
            return Result<RoadAccidentDetailWave03Dto>.Failure("Identificador de siniestro inválido.", "VALIDATION_ERROR");

        var s = await _context.AccidentSiniestroRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == siniestroId, ct);

        if (s is null)
            return Result<RoadAccidentDetailWave03Dto>.Failure("Siniestro no encontrado.", "NOT_FOUND");

        var assessment = await _context.SiniestroAdjusterAssessments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId && a.AccidentSiniestroRecordId == s.Id)
            .OrderByDescending(a => a.AssessmentDateUtc)
            .FirstOrDefaultAsync(ct);

        return Result<RoadAccidentDetailWave03Dto>.Success(
            new RoadAccidentDetailWave03Dto(
                s.Id,
                s.SiniestroFolio,
                s.InsuranceReportNumber,
                s.UnitEconomicNumber,
                s.OperatorName,
                s.IncidentDateUtc,
                s.HighwayLocationDescription,
                s.SiniestroType,
                s.SiniestroSeverity,
                s.HasInjuries,
                assessment?.TotalEstimatedLossAmount ?? 0m,
                assessment?.DeductiblePayableAmount ?? 0m,
                assessment?.ResponsibilityVerdict,
                assessment?.AdjusterFullName));
    }
}
