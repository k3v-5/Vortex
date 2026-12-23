using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<AnnualAdjustmentCatalogsDto>> GetAnnualAdjustmentCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AnnualAdjustmentCatalogsDto>.Failure("Empresa requerida.");

        var years = await _dbContext.AnnualPayrollAdjustmentRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .Select(a => a.FiscalYear)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync(ct);

        if (years.Count == 0)
            years.Add(DateTime.UtcNow.Year);

        var causes = await _dbContext.AnnualAdjustmentNoCalcCauseCatalogs
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderBy(c => c.Code)
            .Select(c => new AnnualAdjustmentCauseOptionDto(c.Code, c.Name))
            .ToListAsync(ct);

        return Result<AnnualAdjustmentCatalogsDto>.Success(new AnnualAdjustmentCatalogsDto(years, causes));
    }

    public async Task<Result<IReadOnlyList<AnnualAdjustmentRowDto>>> ListAnnualAdjustmentsLegacyAsync(
        int companyId,
        int fiscalYear,
        string? employeeName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AnnualAdjustmentRowDto>>.Failure("Empresa requerida.");

        var query = _dbContext.AnnualPayrollAdjustmentRecords
            .AsNoTracking()
            .Include(a => a.TaxBreakdown)
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.FiscalYear == fiscalYear);

        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            string nameFilter = employeeName.Trim();
            query = query.Where(a => a.EmployeeName.Contains(nameFilter) || a.EmployeeCode.Contains(nameFilter));
        }

        var rows = await query
            .OrderBy(a => a.EmployeeName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<AnnualAdjustmentRowDto>>.Success(rows.Select(MapAnnualAdjustmentDto).ToList());
    }

    public async Task<Result<IReadOnlyList<AnnualAdjustmentRowDto>>> RecalculateAnnualAdjustmentsLegacyAsync(
        int companyId,
        int fiscalYear,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AnnualAdjustmentRowDto>>.Failure("Empresa requerida.");
        if (fiscalYear <= 0)
            return Result<IReadOnlyList<AnnualAdjustmentRowDto>>.Failure("No se pudo actualizar el registro, por favor contacte a soporte");

        var records = await _dbContext.AnnualPayrollAdjustmentRecords
            .Include(a => a.TaxBreakdown)
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.FiscalYear == fiscalYear && a.Status != "CERRADO")
            .ToListAsync(ct);

        if (records.Count == 0)
            return Result<IReadOnlyList<AnnualAdjustmentRowDto>>.Failure("No se pudo actualizar el registro, por favor contacte a soporte");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var policy = _policyProvider.GetPolicy<IPayrollEnginePolicy>(companyId) ?? new DefaultPayrollEnginePolicy();

        foreach (var record in records)
        {
            var tax = record.TaxBreakdown ?? new AnnualPayrollAdjustmentTaxRecord
            {
                CompanyId = companyId,
                AnnualAdjustmentId = record.Id,
                CreatedBy = cleanActor
            };

            RecomputeAnnualTaxBreakdown(record.AppliesCalculation, tax.AccumulatedTaxableBase, tax, policy);
            record.UpdatedBy = cleanActor;
            record.UpdatedAtUtc = DateTime.UtcNow;
            tax.UpdatedBy = cleanActor;
            tax.UpdatedAtUtc = DateTime.UtcNow;
            if (record.TaxBreakdown is null)
            {
                record.TaxBreakdown = tax;
                _dbContext.AnnualPayrollAdjustmentTaxRecords.Add(tax);
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return await ListAnnualAdjustmentsLegacyAsync(companyId, fiscalYear, null, ct);
    }

    public async Task<Result<AnnualAdjustmentRowDto>> UpdateAnnualAdjustmentAppliesLegacyAsync(
        int companyId,
        int id,
        bool appliesCalculation,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AnnualAdjustmentRowDto>.Failure("Empresa requerida.");

        var record = await _dbContext.AnnualPayrollAdjustmentRecords
            .Include(a => a.TaxBreakdown)
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == id && !a.IsDeleted, ct);
        if (record is null)
            return Result<AnnualAdjustmentRowDto>.Failure("No se pudo actualizar el registro, por favor contacte a soporte", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var policy = _policyProvider.GetPolicy<IPayrollEnginePolicy>(companyId) ?? new DefaultPayrollEnginePolicy();
        record.AppliesCalculation = appliesCalculation;
        record.UpdatedBy = cleanActor;
        record.UpdatedAtUtc = DateTime.UtcNow;

        if (record.TaxBreakdown is not null)
        {
            RecomputeAnnualTaxBreakdown(appliesCalculation, record.TaxBreakdown.AccumulatedTaxableBase, record.TaxBreakdown, policy);
            record.TaxBreakdown.UpdatedBy = cleanActor;
            record.TaxBreakdown.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<AnnualAdjustmentRowDto>.Success(MapAnnualAdjustmentDto(record));
    }

    public async Task<Result<AnnualAdjustmentRowDto>> UpdateAnnualAdjustmentCauseLegacyAsync(
        int companyId,
        int id,
        int causeCode,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AnnualAdjustmentRowDto>.Failure("Empresa requerida.");

        var record = await _dbContext.AnnualPayrollAdjustmentRecords
            .Include(a => a.TaxBreakdown)
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == id && !a.IsDeleted, ct);
        if (record is null)
            return Result<AnnualAdjustmentRowDto>.Failure("No se pudo actualizar el registro, por favor contacte a soporte", "NOT_FOUND");

        string? causeName = null;
        if (causeCode > 0)
        {
            var cause = await _dbContext.AnnualAdjustmentNoCalcCauseCatalogs
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Code == causeCode && !c.IsDeleted, ct);
            causeName = cause?.Name;
        }

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        record.NoAdjustmentCauseCode = causeCode > 0 ? causeCode : null;
        record.NoAdjustmentCauseName = causeName;
        record.UpdatedBy = cleanActor;
        record.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AnnualAdjustmentRowDto>.Success(MapAnnualAdjustmentDto(record));
    }

    public async Task<Result<AnnualAdjustmentRowDto>> UpdateAnnualAdjustmentTaxableBaseLegacyAsync(
        int companyId,
        int id,
        decimal taxableBaseAmount,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AnnualAdjustmentRowDto>.Failure("Empresa requerida.");

        var record = await _dbContext.AnnualPayrollAdjustmentRecords
            .Include(a => a.TaxBreakdown)
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == id && !a.IsDeleted, ct);
        if (record is null)
            return Result<AnnualAdjustmentRowDto>.Failure("No se pudo actualizar el registro, por favor contacte a soporte", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var policy = _policyProvider.GetPolicy<IPayrollEnginePolicy>(companyId) ?? new DefaultPayrollEnginePolicy();

        var tax = record.TaxBreakdown ?? new AnnualPayrollAdjustmentTaxRecord
        {
            CompanyId = companyId,
            AnnualAdjustmentId = record.Id,
            CreatedBy = cleanActor
        };
        if (record.TaxBreakdown is null)
        {
            record.TaxBreakdown = tax;
            _dbContext.AnnualPayrollAdjustmentTaxRecords.Add(tax);
        }

        RecomputeAnnualTaxBreakdown(record.AppliesCalculation, taxableBaseAmount, tax, policy);
        tax.UpdatedBy = cleanActor;
        tax.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = cleanActor;
        record.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        return Result<AnnualAdjustmentRowDto>.Success(MapAnnualAdjustmentDto(record));
    }

    public async Task<Result<AnnualAdjustmentExportDto>> ExportAnnualAdjustmentsLegacyAsync(
        int companyId,
        int fiscalYear,
        string? employeeName = null,
        CancellationToken ct = default)
    {
        var listRes = await ListAnnualAdjustmentsLegacyAsync(companyId, fiscalYear, employeeName, ct);
        if (!listRes.IsSuccess || listRes.Value is null)
            return Result<AnnualAdjustmentExportDto>.Failure(listRes.Error ?? "Error al exportar ajuste anual.");

        var rows = listRes.Value;
        return Result<AnnualAdjustmentExportDto>.Success(new AnnualAdjustmentExportDto(
            $"ReporteNominaAjusteAnual{DateTime.UtcNow:ddMMyyHHmmss}.xls",
            fiscalYear,
            rows.Count,
            rows.Sum(r => r.FinalTaxPayable),
            rows.Sum(r => r.FinalTaxCreditable),
            rows));
    }

    private static void RecomputeAnnualTaxBreakdown(
        bool appliesCalculation,
        decimal accumulatedTaxableBase,
        AnnualPayrollAdjustmentTaxRecord tax,
        IPayrollEnginePolicy policy)
    {
        tax.AccumulatedTaxableBase = Math.Round(Math.Max(0m, accumulatedTaxableBase), 4);
        if (!appliesCalculation)
        {
            tax.Art152Tax = 0m;
            tax.ApplicableSubsidy = 0m;
            tax.AnnualTax = 0m;
            tax.BalancePayable = 0m;
            tax.BalanceCreditable = 0m;
            tax.FinalTaxPayable = 0m;
            tax.FinalTaxCreditable = 0m;
            tax.NetSettlementBalance = 0m;
            return;
        }

        decimal monthlyBase = Math.Round(tax.AccumulatedTaxableBase / 12m, 4);
        decimal art152Tax = Math.Round(policy.CalculateProgressiveIsr(monthlyBase, PayrollPeriodType.Mensual) * 12m, 4);
        decimal subsidy = Math.Round(policy.CalculateEmploymentSubsidy(monthlyBase, PayrollPeriodType.Mensual) * 12m, 4);
        decimal annualTax = Math.Max(0m, Math.Round(art152Tax - subsidy, 4));
        decimal diff = Math.Round(annualTax - tax.WithheldTax, 4);

        tax.Art152Tax = art152Tax;
        tax.ApplicableSubsidy = subsidy;
        tax.AnnualTax = annualTax;
        tax.BalancePayable = diff > 0m ? diff : 0m;
        tax.BalanceCreditable = diff < 0m ? Math.Abs(diff) : 0m;
        tax.FinalTaxPayable = Math.Max(0m, Math.Round(tax.BalancePayable - tax.CompensationsWithholdingsApplied, 4));
        tax.FinalTaxCreditable = Math.Max(0m, Math.Round(tax.BalanceCreditable - tax.CompensationsWithholdingsApplied, 4));
        tax.NetSettlementBalance = Math.Round(tax.FinalTaxPayable - tax.FinalTaxCreditable, 4);
    }

    private static AnnualAdjustmentRowDto MapAnnualAdjustmentDto(AnnualPayrollAdjustmentRecord r)
    {
        var t = r.TaxBreakdown;
        return new AnnualAdjustmentRowDto(
            r.Id, r.CompanyId, r.FiscalYear, r.EmployeeId, r.EmployeeCode, r.EmployeeName, r.PayrollNumber,
            r.AppliesCalculation, r.NoAdjustmentCauseCode, r.NoAdjustmentCauseName, r.PaidDays, r.WorkedDays, r.Status,
            t?.TotalIncome ?? 0m,
            t?.AccumulatedTaxableBase ?? 0m,
            t?.ProjectedTaxableBase ?? 0m,
            t?.Art152Tax ?? 0m,
            t?.ApplicableSubsidy ?? 0m,
            t?.AccumulatedSubsidy ?? 0m,
            t?.AnnualTax ?? 0m,
            t?.WithheldTax ?? 0m,
            t?.BalancePayable ?? 0m,
            t?.BalanceCreditable ?? 0m,
            t?.FinalTaxPayable ?? 0m,
            t?.FinalTaxCreditable ?? 0m,
            t?.NetSettlementBalance ?? 0m);
    }
}
