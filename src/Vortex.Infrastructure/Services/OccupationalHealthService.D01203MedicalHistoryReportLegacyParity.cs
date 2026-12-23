using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthService
{
    public async Task<Result<MedicalHistoryReportResultLegacyDto>> QueryMedicalHistoryReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? operatorName = null,
        int? age = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MedicalHistoryReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default range (brwReporteHistorialMedico.aspx.cs L25-26): 1st day of month .. Today
        var nowUtc = DateTime.UtcNow;
        var defaultStart = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var start = DateTime.SpecifyKind((startDateUtc ?? defaultStart).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var examQuery = _dbContext.DriverMedicalExams
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.ExamDateUtc >= start && x.ExamDateUtc <= end);

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var term = operatorName.Trim();
            examQuery = examQuery.Where(x => x.EmployeeFullName.Contains(term));
        }

        if (age is > 0)
            examQuery = examQuery.Where(x => x.Age == age.Value);

        var examRows = await examQuery
            .OrderByDescending(x => x.ExamDateUtc)
            .Select(x => new MedicalHistoryReportItemLegacyDto(
                x.Id,
                "EXAM",
                x.EmployeeId,
                x.EmployeeFullName,
                x.Age,
                x.ExamDateUtc,
                x.ExamFolio,
                x.MedicalFitnessResult.ToString(),
                x.ClinicalObservations))
            .ToListAsync(ct);

        var combined = new List<MedicalHistoryReportItemLegacyDto>(examRows);

        if (!age.HasValue || age.Value <= 0)
        {
            var histQuery = _dbContext.EmployeeMedicalHistories
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(h => !h.IsDeleted
                    && h.CompanyId == companyId
                    && h.ElaborationDateUtc >= start
                    && h.ElaborationDateUtc <= end);

            if (!string.IsNullOrWhiteSpace(operatorName))
            {
                var term = operatorName.Trim();
                histQuery = histQuery.Where(h => h.EmployeeName.Contains(term));
            }

            var histRows = await histQuery
                .OrderByDescending(h => h.ElaborationDateUtc)
                .Select(h => new MedicalHistoryReportItemLegacyDto(
                    h.Id,
                    "HISTORY",
                    h.EmployeeId,
                    h.EmployeeName,
                    null,
                    h.ElaborationDateUtc,
                    h.ElaborationTime,
                    h.Status,
                    h.Notes))
                .ToListAsync(ct);

            combined.AddRange(histRows);
        }

        var ordered = combined
            .OrderByDescending(x => x.RecordDateUtc)
            .ThenByDescending(x => x.RecordId)
            .ToList();

        return Result<MedicalHistoryReportResultLegacyDto>.Success(
            new MedicalHistoryReportResultLegacyDto(
                companyId,
                start,
                end,
                ordered.Count,
                ordered));
    }
}
