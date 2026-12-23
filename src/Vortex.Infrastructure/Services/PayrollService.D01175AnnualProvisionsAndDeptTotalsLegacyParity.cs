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
    public async Task<Result<PayrollAnnualProvisionSummaryLegacyDto>> QueryPayrollAnnualProvisionsLegacyAsync(
        int companyId,
        string? payrollNumber = null,
        string? employeeName = null,
        string? rfc = null,
        int? payrollCatalogId = null,
        int? fiscalScheme = null,
        int? fiscalYear = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollAnnualProvisionSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollAnnualProvisionReportRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (fiscalYear.HasValue && fiscalYear.Value > 0)
            query = query.Where(x => x.FiscalYear == fiscalYear.Value);
        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var p = payrollNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.PayrollNumber.ToUpper().Contains(p));
        }
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }
        if (!string.IsNullOrWhiteSpace(rfc))
        {
            var r = rfc.Trim().ToUpperInvariant();
            query = query.Where(x => x.Rfc.ToUpper().Contains(r));
        }
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);
        if (fiscalScheme is 1 or 2)
            query = query.Where(x => x.FiscalScheme == fiscalScheme.Value);

        var rows = await query.OrderByDescending(x => x.FiscalYear).ThenBy(x => x.PayrollNumber).ThenBy(x => x.EmployeeName).ToListAsync(ct);
        var items = rows.Select(MapAnnualProvisionDto).ToList();

        return Result<PayrollAnnualProvisionSummaryLegacyDto>.Success(new PayrollAnnualProvisionSummaryLegacyDto(
            items.Count,
            Math.Round(items.Sum(i => i.ChristmasBonusAnnualTotal), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.VacationAnnualTotal), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.VacationBonusAnnualTotal), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.SeniorityPremiumAnnualTotal), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.EmployerImssAnnualTotal), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.InfonavitIsnAnnualTotal), 2, MidpointRounding.AwayFromZero),
            Math.Round(items.Sum(i => i.GrandTotalProvision), 2, MidpointRounding.AwayFromZero),
            items));
    }

    public async Task<Result<PayrollAnnualProvisionReportLineLegacyDto>> SavePayrollAnnualProvisionLegacyAsync(
        SavePayrollAnnualProvisionReportLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollAnnualProvisionReportLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollAnnualProvisionReportLineLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var num = request.PayrollNumber.Trim().ToUpperInvariant();
        var rfc = request.Rfc.Trim().ToUpperInvariant();
        var grandTotal = Math.Round(
            request.ChristmasBonusAnnualTotal + request.VacationAnnualTotal + request.VacationBonusAnnualTotal
            + request.SeniorityPremiumAnnualTotal + request.EmployerImssAnnualTotal + request.InfonavitIsnAnnualTotal,
            2, MidpointRounding.AwayFromZero);

        var entity = await _dbContext.PayrollAnnualProvisionReportRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.FiscalYear == request.FiscalYear && x.PayrollNumber == num && x.Rfc == rfc, ct);

        if (entity == null)
        {
            entity = new PayrollAnnualProvisionReportRecord
            {
                CompanyId = request.CompanyId,
                FiscalYear = request.FiscalYear,
                PayrollNumber = num,
                PayrollCatalogId = request.PayrollCatalogId,
                CategoryName = request.CategoryName.Trim(),
                CompanyName = request.CompanyName.Trim(),
                EmployeeName = request.EmployeeName.Trim(),
                Rfc = rfc,
                FiscalScheme = request.FiscalScheme,
                ChristmasBonusAnnualTotal = request.ChristmasBonusAnnualTotal,
                VacationAnnualTotal = request.VacationAnnualTotal,
                VacationBonusAnnualTotal = request.VacationBonusAnnualTotal,
                SeniorityPremiumAnnualTotal = request.SeniorityPremiumAnnualTotal,
                EmployerImssAnnualTotal = request.EmployerImssAnnualTotal,
                InfonavitIsnAnnualTotal = request.InfonavitIsnAnnualTotal,
                GrandTotalProvision = grandTotal,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollAnnualProvisionReportRecords.Add(entity);
        }
        else
        {
            entity.ChristmasBonusAnnualTotal = request.ChristmasBonusAnnualTotal;
            entity.VacationAnnualTotal = request.VacationAnnualTotal;
            entity.VacationBonusAnnualTotal = request.VacationBonusAnnualTotal;
            entity.SeniorityPremiumAnnualTotal = request.SeniorityPremiumAnnualTotal;
            entity.EmployerImssAnnualTotal = request.EmployerImssAnnualTotal;
            entity.InfonavitIsnAnnualTotal = request.InfonavitIsnAnnualTotal;
            entity.GrandTotalProvision = grandTotal;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollAnnualProvisionReportLineLegacyDto>.Success(MapAnnualProvisionDto(entity));
    }

    public async Task<Result<PayrollDepartmentConceptResponseLegacyDto>> QueryPayrollDepartmentConceptSummaryLegacyAsync(
        int companyId,
        int? periodTypeId = null,
        int? periodFromId = null,
        int? periodToId = null,
        int? payrollCatalogId = null,
        int? categoryId = null,
        string? periodFromLabel = null,
        string? periodToLabel = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollDepartmentConceptResponseLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (periodFromId.HasValue && periodToId.HasValue && periodFromId.Value > periodToId.Value)
            return Result<PayrollDepartmentConceptResponseLegacyDto>.Failure("El periodo inicial no puede superar al final.", "INVALID_PERIOD_RANGE");

        var header = await ResolveCompanyHeaderLegacyAsync(companyId, ct);
        var query = _dbContext.PayrollConceptTotalByDepartmentRecords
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
        if (categoryId.HasValue && categoryId.Value > 0)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        var rows = await query.OrderBy(x => x.PeriodId).ThenBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync(ct);
        var mapped = rows.Select(MapDeptConceptRowDto).ToList();

        var pType = rows.FirstOrDefault()?.PeriodTypeName ?? "GENERAL";
        var fromTxt = !string.IsNullOrWhiteSpace(periodFromLabel) ? periodFromLabel.Trim() : (rows.FirstOrDefault()?.PeriodLabel ?? string.Empty);
        var toTxt = !string.IsNullOrWhiteSpace(periodToLabel) ? periodToLabel.Trim() : (rows.LastOrDefault()?.PeriodLabel ?? string.Empty);
        var title = $"REPORTE {pType.ToUpperInvariant()} {fromTxt} al {toTxt}".Trim();

        return Result<PayrollDepartmentConceptResponseLegacyDto>.Success(new PayrollDepartmentConceptResponseLegacyDto(
            header, title, Math.Round(mapped.Sum(r => r.Amount ?? 0m), 2, MidpointRounding.AwayFromZero), mapped));
    }

    public async Task<Result<PayrollDepartmentConceptRowLegacyDto>> SavePayrollDepartmentConceptLegacyAsync(
        SavePayrollDepartmentConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollDepartmentConceptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollDepartmentConceptRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PayrollConceptTotalByDepartmentRecord
        {
            CompanyId = request.CompanyId,
            PeriodTypeId = request.PeriodTypeId,
            PeriodTypeName = request.PeriodTypeName.Trim().ToUpperInvariant(),
            PeriodId = request.PeriodId,
            PeriodLabel = request.PeriodLabel.Trim(),
            PayrollCatalogId = request.PayrollCatalogId,
            CategoryId = request.CategoryId,
            DepartmentName = request.DepartmentName.Trim(),
            PayrollConceptCode = request.PayrollConceptCode.Trim().ToUpperInvariant(),
            PayrollConceptName = request.PayrollConceptName.Trim(),
            Amount = request.Amount,
            FiscalYear = request.FiscalYear,
            SortOrder = request.SortOrder,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.PayrollConceptTotalByDepartmentRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollDepartmentConceptRowLegacyDto>.Success(MapDeptConceptRowDto(entity));
    }

    public async Task<Result<PayrollSeveranceConceptSummaryResponseLegacyDto>> QueryPayrollWorkerDeptConceptSummaryLegacyAsync(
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
            return Result<PayrollSeveranceConceptSummaryResponseLegacyDto>.Failure("El periodo inicial no puede superar al final.", "INVALID_PERIOD_RANGE");

        var header = await ResolveCompanyHeaderLegacyAsync(companyId, ct);
        var query = _dbContext.PayrollConceptTotalByWorkerDeptRecords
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
        var mapped = rows.Select(MapWorkerDeptRowDto).ToList();

        var pType = rows.FirstOrDefault()?.PeriodTypeName ?? "GENERAL";
        var fromTxt = !string.IsNullOrWhiteSpace(periodFromLabel) ? periodFromLabel.Trim() : (rows.FirstOrDefault()?.PeriodLabel ?? string.Empty);
        var toTxt = !string.IsNullOrWhiteSpace(periodToLabel) ? periodToLabel.Trim() : (rows.LastOrDefault()?.PeriodLabel ?? string.Empty);
        var title = $"REPORTE {pType.ToUpperInvariant()} {fromTxt} al {toTxt}".Trim();

        return Result<PayrollSeveranceConceptSummaryResponseLegacyDto>.Success(BuildConceptSummaryResponse(header, title, mapped));
    }

    public async Task<Result<PayrollSeveranceConceptRowLegacyDto>> SavePayrollWorkerDeptConceptLegacyAsync(
        SavePayrollWorkerDeptConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollWorkerDeptConceptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollSeveranceConceptRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PayrollConceptTotalByWorkerDeptRecord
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

        _dbContext.PayrollConceptTotalByWorkerDeptRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollSeveranceConceptRowLegacyDto>.Success(MapWorkerDeptRowDto(entity));
    }

    private static PayrollAnnualProvisionReportLineLegacyDto MapAnnualProvisionDto(PayrollAnnualProvisionReportRecord e) =>
        new(e.Id, e.CompanyId, e.FiscalYear, e.PayrollNumber, e.PayrollCatalogId, e.CategoryName, e.CompanyName,
            e.EmployeeName, e.Rfc, e.FiscalScheme, e.ChristmasBonusAnnualTotal, e.VacationAnnualTotal,
            e.VacationBonusAnnualTotal, e.SeniorityPremiumAnnualTotal, e.EmployerImssAnnualTotal,
            e.InfonavitIsnAnnualTotal, e.GrandTotalProvision);

    private static PayrollDepartmentConceptRowLegacyDto MapDeptConceptRowDto(PayrollConceptTotalByDepartmentRecord e)
    {
        var (hlType, hlHex) = !e.Amount.HasValue && !string.IsNullOrWhiteSpace(e.PayrollConceptName)
            ? ("DEPARTMENT_SUBTOTAL_HEADER", "#F9FCB4")
            : ("DETAIL", null);
        return new(e.Id, e.DepartmentName, e.PayrollConceptCode, e.PayrollConceptName, e.Amount,
            hlType, hlHex, e.PeriodId, e.PeriodLabel, e.CategoryId);
    }

    private static PayrollSeveranceConceptRowLegacyDto MapWorkerDeptRowDto(PayrollConceptTotalByWorkerDeptRecord e)
    {
        var (hlType, hlHex) = ResolveConceptRowHighlight(e.PerceptionsAmount, e.ConceptName);
        return new(e.Id, e.DepartmentName, e.EmployeeName, e.ConceptCode, e.ConceptName, e.PerceptionsAmount,
            e.TaxablePerceptionsAmount, e.ExemptPerceptionsAmount, e.DeductionsAmount, e.ObligationsAmount,
            hlType, hlHex, e.PeriodId, e.PeriodLabel, e.FiscalYear, 0, DateTime.MinValue);
    }
}
