using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;

namespace Vortex.Infrastructure.Services;

public partial class PayrollFiscalService
{
    public async Task<SeniorityTableInfoLegacyDto> GetSeniorityTableInfoLegacyAsync(
        int companyId,
        DateTime hireDate,
        DateTime calcDate,
        CancellationToken ct = default)
    {

        int years = calcDate.Year - hireDate.Year;
        if (calcDate.Date < hireDate.Date.AddYears(years))
            years--;
        int effectiveYears = Math.Max(1, years);
        int targetYear = await StatutoryReferenceResolver.ResolveActiveFiscalYearAsync(_dbContext, companyId, calcDate.Year, ct);

        var baseSeniorityQuery = _dbContext.SeniorityIntegrationFactorRules
            .AsNoTracking()
            .Where(r => (r.CompanyId == companyId || r.CompanyId == 0) && r.IsActive && !r.IsDeleted);

        var seniorityYear = await baseSeniorityQuery.AnyAsync(r => r.FiscalYear == targetYear, ct)
            ? targetYear
            : (await baseSeniorityQuery.OrderByDescending(r => r.FiscalYear).Select(r => (int?)r.FiscalYear).FirstOrDefaultAsync(ct) ?? targetYear);

        var yearRules = baseSeniorityQuery.Where(r => r.FiscalYear == seniorityYear);
        var seniorityCompanyId = await yearRules.AnyAsync(r => r.CompanyId == companyId, ct) ? companyId : 0;

        var rule = await yearRules
            .Where(r => r.CompanyId == seniorityCompanyId)
            .OrderByDescending(r => r.SeniorityYears)
            .FirstOrDefaultAsync(r => r.SeniorityYears <= effectiveYears, ct)
            ?? await yearRules
                .Where(r => r.CompanyId == seniorityCompanyId)
                .OrderBy(r => r.SeniorityYears)
                .FirstOrDefaultAsync(ct);

        int aguinaldoDays = rule?.YearEndBonusDays ?? 15;
        int vacationDays = rule?.VacationDays ?? 12;
        decimal primaPct = rule?.VacationPremiumPercentage ?? 25m;
        decimal factor = rule?.IntegrationFactor ?? 1.049315m;

        var stateTax = await _dbContext.StatePayrollTaxRateConfigurations
            .AsNoTracking()
            .Where(s => !s.IsDeleted && s.Status == "ACTIVO" && (s.CompanyId == companyId || s.CompanyId == 0))
            .OrderByDescending(s => s.CompanyId == companyId)
            .Select(s => (decimal?)s.TaxRatePercentage)
            .FirstOrDefaultAsync(ct);

        decimal isnPct = stateTax.HasValue && stateTax.Value > 0m
            ? (stateTax.Value < 1m ? stateTax.Value * 100m : stateTax.Value)
            : 3.00m;

        return new SeniorityTableInfoLegacyDto(
            effectiveYears,
            aguinaldoDays,
            vacationDays,
            primaPct,
            factor,
            isnPct);
    }

    public async Task<PeriodTypeInfoLegacyDto> GetPeriodTypeInfoLegacyAsync(
        int companyId,
        string periodType,
        DateTime calcDate,
        CancellationToken ct = default)
    {
        var (normalized, days, labelName) = ResolveLegacyPeriodMeta(periodType);
        var targetYear = calcDate.Year > 0 ? calcDate.Year : DateTime.UtcNow.Year;
        var uma = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, companyId, targetYear, ct);

        return new PeriodTypeInfoLegacyDto(normalized, days, uma, $"Ingreso {labelName} Bruto:");
    }

    public async Task<SalaryCalculatorLegacyResultDto> SimulateSalaryCalculatorLegacyAsync(
        SalaryCalculatorLegacyRequest request,
        CancellationToken ct = default)
    {
        var seniority = await GetSeniorityTableInfoLegacyAsync(request.CompanyId, request.HireDate, request.CalcDate, ct);
        var periodInfo = await GetPeriodTypeInfoLegacyAsync(request.CompanyId, request.PeriodType, request.CalcDate, ct);

        var breakdown = await CalculateSalaryTaxesAsync(new SalaryCalculatorRequest(
            GrossSalary: request.GrossAmount,
            Periodicity: periodInfo.PeriodType,
            SeniorityYears: seniority.SeniorityYears,
            CalculateGrossUp: request.CalculateGrossUp,
            TargetNetSalary: request.TargetNetAmount,
            CompanyId: request.CompanyId), ct);

        decimal sd = periodInfo.DiasPeriodo > 0
            ? Math.Round(breakdown.GrossSalary / periodInfo.DiasPeriodo, 2)
            : 0m;
        decimal isnAmount = Math.Round(breakdown.GrossSalary * (seniority.PorcentajeIsn / 100m), 2);

        return new SalaryCalculatorLegacyResultDto(
            GrossAmount: breakdown.GrossSalary,
            NetAmount: breakdown.NetSalary,
            DailySalarySd: sd,
            IntegratedDailySalarySdi: breakdown.IntegratedDailySalarySbc,
            IntegrationFactor: breakdown.IntegrationFactor,
            DiasPeriodo: periodInfo.DiasPeriodo,
            UmaDaily: periodInfo.UmaDaily,
            SeniorityYears: seniority.SeniorityYears,
            DiasAguinaldo: seniority.DiasAguinaldo,
            DiasVacaciones: seniority.DiasVacaciones,
            PorcentajePrimaVacacional: seniority.PorcentajePrimaVacacional,
            IsrWithheld: breakdown.NetIsrWithholding,
            EmploymentSubsidy: breakdown.EmploymentSubsidy,
            ImssEmployeeDeduction: breakdown.ImssEmployeeDeduction,
            ImssEmployerObligation: breakdown.ImssEmployerObligation,
            PorcentajeIsn: seniority.PorcentajeIsn,
            EmployerIsnAmount: isnAmount);
    }

    private static (string PeriodType, int DiasPeriodo, string Label) ResolveLegacyPeriodMeta(string? periodType)
    {
        var key = (periodType ?? "Weekly").Trim().ToUpperInvariant();
        return key switch
        {
            "QUINCENAL" or "BIWEEKLY" => ("Biweekly", 15, "QUINCENAL"),
            "MENSUAL" or "MONTHLY" => ("Monthly", 30, "MENSUAL"),
            _ => ("Weekly", 7, "SEMANAL")
        };
    }
}
