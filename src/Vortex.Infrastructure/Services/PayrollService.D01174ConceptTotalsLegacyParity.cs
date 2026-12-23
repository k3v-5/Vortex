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

public partial class PayrollService
{
    public async Task<Result<PayrollSeveranceConceptSummaryResponseLegacyDto>> QueryPayrollSeveranceConceptSummaryByDeptPeriodLegacyAsync(
        int companyId,
        int? periodTypeId = null,
        int? periodFromId = null,
        int? periodToId = null,
        int? payrollCatalogId = null,
        string? periodFromLabel = null,
        string? periodToLabel = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollSeveranceConceptSummaryResponseLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (periodFromId.HasValue && periodToId.HasValue && periodFromId.Value > periodToId.Value)
            return Result<PayrollSeveranceConceptSummaryResponseLegacyDto>.Failure("El periodo inicial no puede superar al periodo final.", "INVALID_PERIOD_RANGE");

        var header = await ResolveCompanyHeaderLegacyAsync(companyId, ct);
        var query = _dbContext.PayrollSeveranceConceptSummaryByDeptPeriodRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (periodTypeId.HasValue && periodTypeId.Value > 0)
            query = query.Where(x => x.PeriodTypeId == periodTypeId.Value);
        if (periodFromId.HasValue && periodFromId.Value > 0)
            query = query.Where(x => x.PeriodId >= periodFromId.Value);
        if (periodToId.HasValue && periodToId.Value > 0)
            query = query.Where(x => x.PeriodId <= periodToId.Value);
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);

        var rows = await query.OrderBy(x => x.PeriodId).ThenBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync(ct);
        var mapped = rows.Select(MapConceptDeptRowDto).ToList();

        var periodTypeName = rows.FirstOrDefault()?.PeriodTypeName ?? "GENERAL";
        var fromTxt = !string.IsNullOrWhiteSpace(periodFromLabel) ? periodFromLabel.Trim() : (rows.FirstOrDefault()?.PeriodLabel ?? string.Empty);
        var toTxt = !string.IsNullOrWhiteSpace(periodToLabel) ? periodToLabel.Trim() : (rows.LastOrDefault()?.PeriodLabel ?? string.Empty);
        var title = $"REPORTE {periodTypeName.ToUpperInvariant()} {fromTxt} al {toTxt}".Trim();

        return Result<PayrollSeveranceConceptSummaryResponseLegacyDto>.Success(BuildConceptSummaryResponse(header, title, mapped));
    }

    public async Task<Result<PayrollSeveranceConceptRowLegacyDto>> SavePayrollSeveranceConceptByDeptPeriodLegacyAsync(
        SavePayrollSeveranceConceptByDeptPeriodLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollSeveranceConceptByDeptPeriodLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollSeveranceConceptRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PayrollSeveranceConceptSummaryByDeptPeriodRecord
        {
            CompanyId = request.CompanyId,
            PeriodTypeId = request.PeriodTypeId,
            PeriodTypeName = request.PeriodTypeName.Trim().ToUpperInvariant(),
            PeriodId = request.PeriodId,
            PeriodLabel = request.PeriodLabel.Trim(),
            PayrollCatalogId = request.PayrollCatalogId,
            DepartmentName = request.DepartmentName.Trim(),
            EmployeeName = request.EmployeeName.Trim(),
            ConceptCode = request.ConceptCode.Trim().ToUpperInvariant(),
            ConceptName = request.ConceptName.Trim(),
            PerceptionsAmount = request.PerceptionsAmount,
            TaxablePerceptionsAmount = request.TaxablePerceptionsAmount,
            ExemptPerceptionsAmount = request.ExemptPerceptionsAmount,
            DeductionsAmount = request.DeductionsAmount,
            ObligationsAmount = request.ObligationsAmount,
            FiscalYear = request.FiscalYear,
            SortOrder = request.SortOrder,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.PayrollSeveranceConceptSummaryByDeptPeriodRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollSeveranceConceptRowLegacyDto>.Success(MapConceptDeptRowDto(entity));
    }

    public async Task<Result<PayrollSeveranceConceptSummaryResponseLegacyDto>> QueryPayrollSeveranceConceptSummaryByDateLegacyAsync(
        int companyId,
        int? fiscalYear = null,
        int? monthNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollSeveranceConceptSummaryResponseLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var targetYear = fiscalYear.GetValueOrDefault() > 0 ? fiscalYear!.Value : DateTime.UtcNow.Year;
        var header = await ResolveCompanyHeaderLegacyAsync(companyId, ct);

        var query = _dbContext.PayrollSeveranceConceptSummaryByDateRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.FiscalYear == targetYear);

        if (monthNumber.HasValue && monthNumber.Value >= 1 && monthNumber.Value <= 12)
            query = query.Where(x => x.MonthNumber == monthNumber.Value);

        var rows = await query.OrderBy(x => x.MonthNumber).ThenBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync(ct);
        var mapped = rows.Select(MapConceptDateRowDto).ToList();
        var title = monthNumber is >= 1 and <= 12
            ? $"REPORTE FINIQUITOS EJERCICIO {targetYear} MES {monthNumber.Value:D2}"
            : $"REPORTE FINIQUITOS EJERCICIO {targetYear}";

        return Result<PayrollSeveranceConceptSummaryResponseLegacyDto>.Success(BuildConceptSummaryResponse(header, title, mapped));
    }

    public async Task<Result<PayrollSeveranceConceptRowLegacyDto>> SavePayrollSeveranceConceptByDateLegacyAsync(
        SavePayrollSeveranceConceptByDateLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollSeveranceConceptByDateLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollSeveranceConceptRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PayrollSeveranceConceptSummaryByDateRecord
        {
            CompanyId = request.CompanyId,
            FiscalYear = request.FiscalYear,
            MonthNumber = request.MonthNumber,
            DepartmentName = request.DepartmentName.Trim(),
            EmployeeName = request.EmployeeName.Trim(),
            ConceptCode = request.ConceptCode.Trim().ToUpperInvariant(),
            ConceptName = request.ConceptName.Trim(),
            PerceptionsAmount = request.PerceptionsAmount,
            TaxablePerceptionsAmount = request.TaxablePerceptionsAmount,
            ExemptPerceptionsAmount = request.ExemptPerceptionsAmount,
            DeductionsAmount = request.DeductionsAmount,
            ObligationsAmount = request.ObligationsAmount,
            TerminationDateUtc = request.TerminationDateUtc.Date,
            SortOrder = request.SortOrder,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.PayrollSeveranceConceptSummaryByDateRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollSeveranceConceptRowLegacyDto>.Success(MapConceptDateRowDto(entity));
    }

    private async Task<PayrollCompanyHeaderLegacyDto> ResolveCompanyHeaderLegacyAsync(int companyId, CancellationToken ct)
    {
        var comp = await _dbContext.Companies.AsNoTracking().Include(c => c.TaxProfile).FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);
        return comp == null
            ? new PayrollCompanyHeaderLegacyDto(companyId, string.Empty, string.Empty, string.Empty)
            : new PayrollCompanyHeaderLegacyDto(companyId, comp.BusinessName, comp.Rfc, comp.TaxProfile?.ImssEmployerRegistration ?? string.Empty);
    }

    private static (string RowHighlightType, string? HighlightHex) ResolveConceptRowHighlight(decimal? perceptionsAmount, string conceptName)
    {
        if (string.Equals(conceptName?.Trim(), "RESUMEN POR CONCEPTO", StringComparison.OrdinalIgnoreCase))
            return ("CONCEPT_SUMMARY", "#B4F9FC");
        if (!perceptionsAmount.HasValue && !string.IsNullOrWhiteSpace(conceptName))
            return ("DEPARTMENT_SUBTOTAL_HEADER", "#F9FCB4");
        return ("DETAIL", null);
    }

    private static PayrollSeveranceConceptSummaryResponseLegacyDto BuildConceptSummaryResponse(
        PayrollCompanyHeaderLegacyDto header, string title, List<PayrollSeveranceConceptRowLegacyDto> mapped) =>
        new(
            header,
            title,
            Math.Round(mapped.Sum(r => r.PerceptionsAmount ?? 0m), 2, MidpointRounding.AwayFromZero),
            Math.Round(mapped.Sum(r => r.TaxablePerceptionsAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(mapped.Sum(r => r.ExemptPerceptionsAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(mapped.Sum(r => r.DeductionsAmount), 2, MidpointRounding.AwayFromZero),
            Math.Round(mapped.Sum(r => r.ObligationsAmount), 2, MidpointRounding.AwayFromZero),
            mapped);

    private static PayrollSeveranceConceptRowLegacyDto MapConceptDeptRowDto(PayrollSeveranceConceptSummaryByDeptPeriodRecord e)
    {
        var (hlType, hlHex) = ResolveConceptRowHighlight(e.PerceptionsAmount, e.ConceptName);
        return new(e.Id, e.DepartmentName, e.EmployeeName, e.ConceptCode, e.ConceptName, e.PerceptionsAmount,
            e.TaxablePerceptionsAmount, e.ExemptPerceptionsAmount, e.DeductionsAmount, e.ObligationsAmount,
            hlType, hlHex, e.PeriodId, e.PeriodLabel, e.FiscalYear, 0, DateTime.MinValue);
    }

    private static PayrollSeveranceConceptRowLegacyDto MapConceptDateRowDto(PayrollSeveranceConceptSummaryByDateRecord e)
    {
        var (hlType, hlHex) = ResolveConceptRowHighlight(e.PerceptionsAmount, e.ConceptName);
        return new(e.Id, e.DepartmentName, e.EmployeeName, e.ConceptCode, e.ConceptName, e.PerceptionsAmount,
            e.TaxablePerceptionsAmount, e.ExemptPerceptionsAmount, e.DeductionsAmount, e.ObligationsAmount,
            hlType, hlHex, 0, $"{e.FiscalYear}-{e.MonthNumber:D2}", e.FiscalYear, e.MonthNumber, e.TerminationDateUtc);
    }
}
