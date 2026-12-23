using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSeveranceService
{
    public async Task<Result<EmployeeSeveranceSettlementResponseDto>> CalculateSeveranceCalculationAsync(CalculateSeveranceSettlementDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _calculateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ISeverancePolicy>(dto.CompanyId);
        var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_context, dto.CompanyId, dto.TerminationDateUtc.Year, cancellationToken);
        var minDailyWage = await StatutoryReferenceResolver.ResolveMinimumWageGeneralAsync(_context, dto.CompanyId, dto.TerminationDateUtc.Year, cancellationToken);
        var settlement = CalculateSettlementInternal(dto, policy, umaDaily, minDailyWage);

        return Result<EmployeeSeveranceSettlementResponseDto>.Success(MapToResponseDto(settlement));
    }

    public async Task<Result<EmployeeSeveranceSettlementResponseDto>> CalculateSeveranceSettlementAsync(CalculateSeveranceSettlementDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _calculateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<EmployeeSeveranceSettlementResponseDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ISeverancePolicy>(dto.CompanyId);
        var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_context, dto.CompanyId, dto.TerminationDateUtc.Year, cancellationToken);
        var minDailyWage = await StatutoryReferenceResolver.ResolveMinimumWageGeneralAsync(_context, dto.CompanyId, dto.TerminationDateUtc.Year, cancellationToken);
        var settlement = CalculateSettlementInternal(dto, policy, umaDaily, minDailyWage);

        var count = await _context.EmployeeSeveranceSettlements.CountAsync(s => s.CompanyId == dto.CompanyId, cancellationToken);
        settlement.SettlementFolio = $"FIN-{DateTime.UtcNow.Year}-{dto.CompanyId:D2}-{(count + 1):D4}";

        _context.EmployeeSeveranceSettlements.Add(settlement);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<EmployeeSeveranceSettlementResponseDto>.Success(MapToResponseDto(settlement));
    }

    private EmployeeSeveranceSettlement CalculateSettlementInternal(
        CalculateSeveranceSettlementDto dto,
        ISeverancePolicy policy,
        decimal umaDailyValue,
        decimal minimumDailyWageGeneral)
    {
        var terminationType = (TerminationType)dto.TerminationType;
        var hire = dto.HireDateUtc.Date;
        var term = dto.TerminationDateUtc.Date;

        var totalDays = Math.Max(1, (term - hire).Days + 1);
        var seniorityYears = totalDays / 365;
        var seniorityDaysInLastYear = totalDays % 365;

        var vacationEntitlementDays = CalculateVacationDaysLFT(seniorityYears + 1);
        var propVacationDays = Math.Round((seniorityDaysInLastYear / 365m) * vacationEntitlementDays, 2);
        var propVacationAmount = Math.Round(propVacationDays * dto.DailyBaseSalary, 2);

        var propVacationBonusAmount = Math.Round(propVacationAmount * 0.25m, 2);

        var daysWorkedInCurrentYear = (term - new DateTime(term.Year, 1, 1)).Days + 1;
        if (hire.Year == term.Year)
            daysWorkedInCurrentYear = (term - hire).Days + 1;
        daysWorkedInCurrentYear = Math.Clamp(daysWorkedInCurrentYear, 1, 365);

        var propAnnualBonusDays = Math.Round((daysWorkedInCurrentYear / 365m) * 15m, 2);
        var propAnnualBonusAmount = Math.Round(propAnnualBonusDays * dto.DailyBaseSalary, 2);

        var workedDaysPending = Math.Round(dto.WorkedDaysPendingAmount, 2);

        var constIndemnityDays = policy.RequiresConstitutionalIndemnity(terminationType) ? 90 : 0;
        var constIndemnityAmount = constIndemnityDays > 0 ? Math.Round(90m * dto.IntegratedDailySalarySdi, 2) : 0m;

        var seniorityIndemnityDaysPerYear = policy.Requires20DaysPerYearIndemnity(terminationType) ? 20m : 0m;
        var fractionalYears = seniorityYears + (seniorityDaysInLastYear / 365m);
        var seniorityIndemnityAmount = seniorityIndemnityDaysPerYear > 0 ? Math.Round(fractionalYears * 20m * dto.IntegratedDailySalarySdi, 2) : 0m;

        var requiresSeniorityPremium = policy.RequiresSeniorityPremium(terminationType, seniorityYears);
        var seniorityPremiumDays = requiresSeniorityPremium ? Math.Round(fractionalYears * 12m, 2) : 0m;
        var effectiveMinWage = minimumDailyWageGeneral > 0m ? minimumDailyWageGeneral : dto.DailyBaseSalary;
        var cappedDailySalary = policy.CalculateSeniorityPremiumDailySalaryCap(dto.DailyBaseSalary, effectiveMinWage);
        var seniorityPremiumAmount = requiresSeniorityPremium ? Math.Round(seniorityPremiumDays * cappedDailySalary, 2) : 0m;

        var gratificationAmount = policy.GetGratificationBonusAmount(terminationType, dto.DailyBaseSalary);

        var grossFiniquito = propVacationAmount + propVacationBonusAmount + propAnnualBonusAmount + workedDaysPending;
        var grossLiquidacion = constIndemnityAmount + seniorityIndemnityAmount + seniorityPremiumAmount + gratificationAmount;
        var grossTotal = grossFiniquito + grossLiquidacion;

        var exemptAguinaldo = Math.Min(propAnnualBonusAmount, Math.Round(30m * umaDailyValue, 2));

        var exemptPrimaVacacional = Math.Min(propVacationBonusAmount, Math.Round(15m * umaDailyValue, 2));

        var exemptLiquidacion = 0m;
        if (grossLiquidacion > 0)
        {
            var maxExemptionLiquidacion = policy.CalculateExemptSeveranceAmount(umaDailyValue, seniorityYears);
            exemptLiquidacion = Math.Min(grossLiquidacion, maxExemptionLiquidacion);
        }

        var totalExempt = exemptAguinaldo + exemptPrimaVacacional + exemptLiquidacion;
        var totalTaxable = Math.Max(0m, grossTotal - totalExempt);

        var isrWithholding = CalculateEstimatedIsr(totalTaxable);
        var netToPay = Math.Max(0m, grossTotal - isrWithholding);

        var settlement = new EmployeeSeveranceSettlement
        {
            CompanyId = dto.CompanyId,
            EmployeeId = dto.EmployeeId,
            EmployeeNumber = dto.EmployeeNumber,
            EmployeeFullName = dto.EmployeeFullName,
            Department = dto.Department,
            JobPosition = dto.JobPosition,
            SettlementFolio = string.Empty,
            HireDateUtc = hire,
            TerminationDateUtc = term,
            SeniorityYears = seniorityYears,
            SeniorityDaysInLastYear = seniorityDaysInLastYear,
            TerminationType = terminationType,
            Status = SeveranceSettlementStatus.Calculado,
            DailyBaseSalary = dto.DailyBaseSalary,
            IntegratedDailySalarySdi = dto.IntegratedDailySalarySdi,
            ProportionalVacationDays = propVacationDays,
            ProportionalVacationAmount = propVacationAmount,
            ProportionalVacationBonusAmount = propVacationBonusAmount,
            ProportionalAnnualBonusDays = propAnnualBonusDays,
            ProportionalAnnualBonusAmount = propAnnualBonusAmount,
            WorkedDaysPendingAmount = workedDaysPending,
            ConstitutionalIndemnityDays = constIndemnityDays,
            ConstitutionalIndemnityAmount = constIndemnityAmount,
            SeniorityIndemnityDaysPerYear = seniorityIndemnityDaysPerYear,
            SeniorityIndemnityAmount = seniorityIndemnityAmount,
            SeniorityPremiumDays = seniorityPremiumDays,
            SeniorityPremiumAmount = seniorityPremiumAmount,
            AdditionalGratificationAmount = gratificationAmount,
            GrossSeveranceAmount = Math.Round(grossTotal, 2),
            ExemptSeveranceAmount = Math.Round(totalExempt, 2),
            TaxableSeveranceAmount = Math.Round(totalTaxable, 2),
            IsrWithholdingAmount = Math.Round(isrWithholding, 2),
            TotalDeductionsAmount = 0m,
            NetSeveranceAmountToPay = Math.Round(netToPay, 2),
            Notes = dto.Notes ?? string.Empty
        };

        settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
        {
            CompanyId = dto.CompanyId,
            PerceptionConceptCode = "P-001",
            ConceptDescription = "Días laborados pendientes de pago",
            SatPerceptionCode = "001",
            FactorDays = workedDaysPending > 0 ? Math.Round(workedDaysPending / dto.DailyBaseSalary, 2) : 0m,
            GrossAmount = workedDaysPending,
            ExemptAmount = 0m,
            TaxableAmount = workedDaysPending,
            Notes = "Salario devengado ordinario"
        });

        settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
        {
            CompanyId = dto.CompanyId,
            PerceptionConceptCode = "P-002",
            ConceptDescription = "Aguinaldo proporcional LFT (Art. 87)",
            SatPerceptionCode = "002",
            FactorDays = propAnnualBonusDays,
            GrossAmount = propAnnualBonusAmount,
            ExemptAmount = exemptAguinaldo,
            TaxableAmount = Math.Max(0m, propAnnualBonusAmount - exemptAguinaldo),
            Notes = "Parte proporcional del ejercicio"
        });

        settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
        {
            CompanyId = dto.CompanyId,
            PerceptionConceptCode = "P-003",
            ConceptDescription = "Vacaciones proporcionales LFT (Art. 76-81)",
            SatPerceptionCode = "001",
            FactorDays = propVacationDays,
            GrossAmount = propVacationAmount,
            ExemptAmount = 0m,
            TaxableAmount = propVacationAmount,
            Notes = "Vacaciones no disfrutadas del último ciclo"
        });

        settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
        {
            CompanyId = dto.CompanyId,
            PerceptionConceptCode = "P-004",
            ConceptDescription = "Prima vacacional proporcional 25%",
            SatPerceptionCode = "021",
            FactorDays = propVacationDays,
            GrossAmount = propVacationBonusAmount,
            ExemptAmount = exemptPrimaVacacional,
            TaxableAmount = Math.Max(0m, propVacationBonusAmount - exemptPrimaVacacional),
            Notes = "25% legal sobre vacaciones proporcionales"
        });

        if (constIndemnityAmount > 0)
        {
            settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
            {
                CompanyId = dto.CompanyId,
                PerceptionConceptCode = "P-022",
                ConceptDescription = "Indemnización Constitucional 90 días (LFT Art. 48)",
                SatPerceptionCode = "022",
                FactorDays = 90m,
                GrossAmount = constIndemnityAmount,
                ExemptAmount = Math.Min(constIndemnityAmount, exemptLiquidacion),
                TaxableAmount = Math.Max(0m, constIndemnityAmount - Math.Min(constIndemnityAmount, exemptLiquidacion)),
                Notes = "3 meses de SDI por rescisión injustificada"
            });
        }

        if (seniorityIndemnityAmount > 0)
        {
            settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
            {
                CompanyId = dto.CompanyId,
                PerceptionConceptCode = "P-023",
                ConceptDescription = "Indemnización 20 días por año de servicio (LFT Art. 50)",
                SatPerceptionCode = "022",
                FactorDays = Math.Round(fractionalYears * 20m, 2),
                GrossAmount = seniorityIndemnityAmount,
                ExemptAmount = 0m,
                TaxableAmount = seniorityIndemnityAmount,
                Notes = "Indemnización de 20 días por cada año laborado"
            });
        }

        if (seniorityPremiumAmount > 0)
        {
            settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
            {
                CompanyId = dto.CompanyId,
                PerceptionConceptCode = "P-025",
                ConceptDescription = "Prima de Antigüedad LFT Art. 162",
                SatPerceptionCode = "025",
                FactorDays = seniorityPremiumDays,
                GrossAmount = seniorityPremiumAmount,
                ExemptAmount = 0m,
                TaxableAmount = seniorityPremiumAmount,
                Notes = $"12 días de salario por año laborado (Salario diario topado: {cappedDailySalary:C2})"
            });
        }

        if (gratificationAmount > 0)
        {
            settlement.Perceptions.Add(new EmployeeSeverancePerceptionItem
            {
                CompanyId = dto.CompanyId,
                PerceptionConceptCode = "P-050",
                ConceptDescription = "Gratificación especial por mutuo acuerdo",
                SatPerceptionCode = "046",
                FactorDays = 15m,
                GrossAmount = gratificationAmount,
                ExemptAmount = 0m,
                TaxableAmount = gratificationAmount,
                Notes = "Prestación superior por convenio de retiro amistoso"
            });
        }

        return settlement;
    }

    private void RecalculateSettlementTotals(EmployeeSeveranceSettlement settlement)
    {
        var totalDeductions = settlement.Deductions.Sum(d => d.Amount);
        settlement.TotalDeductionsAmount = Math.Round(totalDeductions, 2);
        settlement.NetSeveranceAmountToPay = Math.Max(0m, Math.Round(settlement.GrossSeveranceAmount - settlement.IsrWithholdingAmount - totalDeductions, 2));
    }

    private static decimal CalculateEstimatedIsr(decimal taxableAmount)
    {
        if (taxableAmount <= 0) return 0m;
        if (taxableAmount <= 10000m) return Math.Round(taxableAmount * 0.08m, 2);
        if (taxableAmount <= 30000m) return Math.Round(800m + (taxableAmount - 10000m) * 0.15m, 2);
        if (taxableAmount <= 75000m) return Math.Round(3800m + (taxableAmount - 30000m) * 0.20m, 2);
        return Math.Round(12800m + (taxableAmount - 75000m) * 0.30m, 2);
    }

    private static int CalculateVacationDaysLFT(int yearOfService)
    {
        if (yearOfService <= 1) return 12;
        if (yearOfService == 2) return 14;
        if (yearOfService == 3) return 16;
        if (yearOfService == 4) return 18;
        if (yearOfService == 5) return 20;
        if (yearOfService <= 10) return 22;
        if (yearOfService <= 15) return 24;
        if (yearOfService <= 20) return 26;
        if (yearOfService <= 25) return 28;
        return 30;
    }
}
