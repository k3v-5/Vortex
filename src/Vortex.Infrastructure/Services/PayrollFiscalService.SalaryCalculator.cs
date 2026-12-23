using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class PayrollFiscalService
    {
        public async Task<SalaryCalculationBreakdownDto> CalculateSalaryTaxesAsync(SalaryCalculatorRequest request, CancellationToken ct = default)
        {
            var fiscalYear = await StatutoryReferenceResolver.ResolveActiveFiscalYearAsync(_dbContext, request.CompanyId, ct: ct);

            var isrQuery = _dbContext.TaxWithholdingBracketRecords
                .AsNoTracking()
                .Where(b => !b.IsDeleted && b.IsActive &&
                            (b.CompanyId == request.CompanyId || b.CompanyId == 0) &&
                            b.FiscalYear == fiscalYear &&
                            b.Periodicity == request.Periodicity &&
                            b.BracketType == "ISR");
            var isrCompanyId = await isrQuery.AnyAsync(b => b.CompanyId == request.CompanyId, ct) ? request.CompanyId : 0;
            var brackets = await isrQuery
                .Where(b => b.CompanyId == isrCompanyId)
                .OrderBy(b => b.LowerLimit)
                .ToListAsync(ct);

            var subsidyQuery = _dbContext.TaxWithholdingBracketRecords
                .AsNoTracking()
                .Where(b => !b.IsDeleted && b.IsActive &&
                            (b.CompanyId == request.CompanyId || b.CompanyId == 0) &&
                            b.FiscalYear == fiscalYear &&
                            b.Periodicity == request.Periodicity &&
                            b.BracketType == "EMPLOYMENT_SUBSIDY");
            var subsidyCompanyId = await subsidyQuery.AnyAsync(b => b.CompanyId == request.CompanyId, ct) ? request.CompanyId : 0;
            var subsidies = await subsidyQuery
                .Where(b => b.CompanyId == subsidyCompanyId)
                .OrderBy(b => b.LowerLimit)
                .ToListAsync(ct);

            var imssQuery = _dbContext.SocialSecurityContributionRateRules
                .AsNoTracking()
                .Where(r => !r.IsDeleted && r.IsActive &&
                            (r.CompanyId == request.CompanyId || r.CompanyId == 0) &&
                            r.FiscalYear == fiscalYear);
            var imssCompanyId = await imssQuery.AnyAsync(r => r.CompanyId == request.CompanyId, ct) ? request.CompanyId : 0;
            var imssRates = await imssQuery
                .Where(r => r.CompanyId == imssCompanyId)
                .ToListAsync(ct);

            var uma = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, request.CompanyId, fiscalYear, ct);

            var seniorityRule = await _dbContext.SeniorityIntegrationFactorRules
                .AsNoTracking()
                .Where(s => !s.IsDeleted && s.IsActive && (s.CompanyId == request.CompanyId || s.CompanyId == 0) && s.SeniorityYears == request.SeniorityYears)
                .OrderByDescending(s => s.CompanyId == request.CompanyId)
                .ThenByDescending(s => s.FiscalYear)
                .FirstOrDefaultAsync(ct);

            decimal factor = seniorityRule?.IntegrationFactor ?? 1.049315m;

            decimal grossSalary = request.GrossSalary;
            if (request.CalculateGrossUp && request.TargetNetSalary > 0)
            {
                decimal low = request.TargetNetSalary;
                decimal high = request.TargetNetSalary * 1.6m;
                for (int i = 0; i < 40; i++)
                {
                    decimal mid = (low + high) / 2m;
                    var res = ComputeSingleBreakdown(mid, request.Periodicity, brackets, subsidies, imssRates, uma, factor);
                    if (Math.Abs(res.NetSalary - request.TargetNetSalary) < 0.05m)
                    {
                        grossSalary = mid;
                        break;
                    }
                    if (res.NetSalary < request.TargetNetSalary)
                        low = mid;
                    else
                        high = mid;
                    grossSalary = mid;
                }
            }

            return ComputeSingleBreakdown(grossSalary, request.Periodicity, brackets, subsidies, imssRates, uma, factor);
        }

        private SalaryCalculationBreakdownDto ComputeSingleBreakdown(
            decimal grossSalary,
            string periodicity,
            List<TaxWithholdingBracketRecord> isrBrackets,
            List<TaxWithholdingBracketRecord> subsidyBrackets,
            List<SocialSecurityContributionRateRule> imssRates,
            decimal umaDaily,
            decimal factor)
        {
            decimal isrCalculated = 0m;
            var bracket = isrBrackets.FirstOrDefault(b => grossSalary >= b.LowerLimit && (grossSalary <= b.UpperLimit || b.UpperLimit == 0));
            if (bracket != null)
            {
                var excess = grossSalary - bracket.LowerLimit;
                var taxOverExcess = excess * (bracket.OverLimitPercentage / 100m);
                isrCalculated = bracket.FixedFee + taxOverExcess;
            }

            decimal subsidyAmount = 0m;
            var subsidyBracket = subsidyBrackets.FirstOrDefault(s => grossSalary >= s.LowerLimit && (grossSalary <= s.UpperLimit || s.UpperLimit == 0));
            if (subsidyBracket != null)
            {
                subsidyAmount = subsidyBracket.EmploymentSubsidyAmount;
            }

            decimal netIsr = Math.Max(0m, isrCalculated - subsidyAmount);

            int days = periodicity == "Weekly" ? 7 : (periodicity == "Biweekly" ? 15 : 30);
            decimal dailyGross = grossSalary / days;
            decimal integratedDaily = dailyGross * factor;
            decimal sbc = umaDaily > 0m ? Math.Min(integratedDaily, umaDaily * 25m) : integratedDaily;

            decimal totalEmployeeImss = 0m;
            decimal totalEmployerImss = 0m;
            var branchList = new List<ImssBranchBreakdownDto>();

            foreach (var rate in imssRates)
            {
                decimal baseAmount = sbc * days;
                if (rate.InsuranceBranchCode == "EYM_EXCEDENTE")
                {
                    decimal threeUmas = umaDaily * 3m;
                    if (sbc > threeUmas)
                    {
                        baseAmount = (sbc - threeUmas) * days;
                    }
                    else
                    {
                        baseAmount = 0m;
                    }
                }

                decimal empPart = Math.Round(baseAmount * (rate.EmployeeRatePercentage / 100m), 2);
                decimal ptrPart = Math.Round(baseAmount * ((rate.EmployerRatePercentage + (rate.AppliesRiskClass ? rate.RiskPremiumRate : 0m)) / 100m), 2);

                totalEmployeeImss += empPart;
                totalEmployerImss += ptrPart;

                branchList.Add(new ImssBranchBreakdownDto(rate.InsuranceBranchCode, rate.InsuranceBranchName, ptrPart, empPart));
            }

            decimal netSalary = Math.Round(grossSalary - netIsr - totalEmployeeImss, 2);

            return new SalaryCalculationBreakdownDto(
                GrossSalary: Math.Round(grossSalary, 2),
                NetSalary: netSalary,
                IsrCalculated: Math.Round(isrCalculated, 2),
                EmploymentSubsidy: Math.Round(subsidyAmount, 2),
                NetIsrWithholding: Math.Round(netIsr, 2),
                ImssEmployeeDeduction: Math.Round(totalEmployeeImss, 2),
                ImssEmployerObligation: Math.Round(totalEmployerImss, 2),
                IntegratedDailySalarySbc: Math.Round(sbc, 2),
                IntegrationFactor: factor,
                ImssBranches: branchList
            );
        }
    }
}
