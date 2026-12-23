using System.Text;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SeveranceSettlementService
{
    public async Task<List<EmployeeSeveranceSettlementDto>> GetSettlementsAsync(int companyId)
    {
        var list = await _context.PayrollSeveranceSettlements
            .Include(s => s.ConceptItems)
            .Where(s => s.CompanyId == companyId)
            .OrderByDescending(s => s.Id)
            .ToListAsync();

        return list.Select(MapToDto).ToList();
    }

    public async Task<EmployeeSeveranceSettlementDto?> GetSettlementByIdAsync(int id, int companyId)
    {
        var s = await _context.PayrollSeveranceSettlements
            .Include(x => x.ConceptItems)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId);

        return s == null ? null : MapToDto(s);
    }

    public async Task<EmployeeSeveranceSettlementDto> CalculateSettlementAsync(int companyId, CalculateEmployeeSeveranceRequest request)
    {
        var policy = GetPolicy(companyId);
        var cause = await _context.EmployeeTerminationCauses.FirstOrDefaultAsync(c => c.Id == request.TerminationCauseId);

        var yearsOfService = Math.Max(0.1m, Math.Round((decimal)(request.TerminationDate - request.HireDate).TotalDays / 365.25m, 2));
        var monthlySalary = request.DailySalary * 30m;

        var daysInYear = (decimal)(request.TerminationDate - new DateTime(request.TerminationDate.Year, 1, 1)).TotalDays + 1;
        var propAguinaldoDays = Math.Round(15m * (daysInYear / 365m), 2);
        var propAguinaldoAmount = Math.Round(propAguinaldoDays * request.DailySalary, 2);

        decimal annualVacationDays = yearsOfService switch
        {
            < 1m => 12m,
            < 2m => 14m,
            < 3m => 16m,
            < 4m => 18m,
            < 5m => 20m,
            < 10m => 22m,
            < 15m => 24m,
            < 20m => 26m,
            _ => 28m
        };

        var propVacationDays = Math.Round(annualVacationDays * (daysInYear / 365m), 2);
        var propVacationAmount = Math.Round(propVacationDays * request.DailySalary, 2);
        var propVacationPremium = Math.Round(propVacationAmount * policy.VacationPremiumPercentage, 2);

        var pendingSalaryAmount = Math.Round(request.WorkedDaysInPeriod * request.DailySalary, 2);

        decimal constIndemnity = 0m;
        decimal twentyDaysPerYear = 0m;
        decimal seniorityPremium = 0m;

        if (request.IsFullSeveranceIndemnity)
        {
            constIndemnity = Math.Round(90m * request.IntegratedDailySalary, 2);
            twentyDaysPerYear = Math.Round(20m * request.IntegratedDailySalary * yearsOfService, 2);

            var cappedDailySalary = Math.Min(request.DailySalary, policy.SeniorityDailySalaryCapSmg);
            seniorityPremium = Math.Round(12m * cappedDailySalary * yearsOfService, 2);
        }
        else if (yearsOfService >= 15m || !policy.StrictFifteenYearsSeniorityForResignation)
        {
            var cappedDailySalary = Math.Min(request.DailySalary, policy.SeniorityDailySalaryCapSmg);
            seniorityPremium = Math.Round(12m * cappedDailySalary * yearsOfService, 2);
        }

        var otherCompensations = request.NonFiscalCompensationBonus + policy.UnitHandoverBonusAmount;

        var totalGross = pendingSalaryAmount + propAguinaldoAmount + propVacationAmount + propVacationPremium +
                         constIndemnity + twentyDaysPerYear + seniorityPremium + otherCompensations;

        var umaValue = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_context, companyId, request.TerminationDate.Year);
        var exemptAguinaldo = Math.Min(propAguinaldoAmount, 30m * umaValue);
        var exemptVacationPremium = Math.Min(propVacationPremium, 15m * umaValue);
        var exemptSeverance = request.IsFullSeveranceIndemnity ? Math.Min(constIndemnity + twentyDaysPerYear + seniorityPremium, 90m * umaValue * yearsOfService) : 0m;

        var totalExempt = Math.Round(exemptAguinaldo + exemptVacationPremium + exemptSeverance, 2);
        var taxablePerceptions = Math.Max(0m, totalGross - totalExempt - otherCompensations);

        var isrOrdinary = Math.Round((pendingSalaryAmount + (propAguinaldoAmount - exemptAguinaldo) + propVacationAmount + (propVacationPremium - exemptVacationPremium)) * 0.12m, 2);
        var isrSeverance = request.IsFullSeveranceIndemnity ? Math.Round(Math.Max(0m, (constIndemnity + twentyDaysPerYear + seniorityPremium) - exemptSeverance) * 0.18m, 2) : 0m;

        var imssDeduction = Math.Round(request.WorkedDaysInPeriod * 35.00m, 2);
        var totalDeductions = isrOrdinary + isrSeverance + imssDeduction + request.ScheduledLoansDeduction + request.OtherDeductionsAmount;

        var netFiscal = Math.Round(totalGross - otherCompensations - totalDeductions, 2);
        var netNonFiscal = otherCompensations;
        var totalNet = netFiscal + netNonFiscal;

        var count = await _context.PayrollSeveranceSettlements.CountAsync(s => s.CompanyId == companyId);
        var folioPrefix = request.IsFullSeveranceIndemnity ? "LIQ" : "FIN";
        var folio = $"{folioPrefix}-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var settlement = new PayrollEmployeeSeveranceSettlement
        {
            CompanyId = companyId,
            Folio = folio,
            EmployeeId = request.EmployeeId,
            EmployeeCode = request.EmployeeCode,
            EmployeeFullName = request.EmployeeFullName,
            DepartmentName = request.DepartmentName,
            PositionTitle = request.PositionTitle,
            HireDate = request.HireDate,
            TerminationDate = request.TerminationDate,
            YearsOfService = yearsOfService,
            DailySalary = request.DailySalary,
            IntegratedDailySalary = request.IntegratedDailySalary,
            MonthlySalary = monthlySalary,
            TerminationCauseId = request.TerminationCauseId,
            TerminationCauseName = cause?.Description ?? "Baja Laboral",
            IsFullSeveranceIndemnity = request.IsFullSeveranceIndemnity,
            WorkedDaysInPeriod = request.WorkedDaysInPeriod,
            PendingSalaryAmount = pendingSalaryAmount,
            ProportionalAguinaldoDays = propAguinaldoDays,
            ProportionalAguinaldoAmount = propAguinaldoAmount,
            ProportionalVacationDays = propVacationDays,
            ProportionalVacationAmount = propVacationAmount,
            ProportionalVacationPremiumAmount = propVacationPremium,
            ConstitutionalIndemnityAmount = constIndemnity,
            TwentyDaysPerYearAmount = twentyDaysPerYear,
            SeniorityPremiumAmount = seniorityPremium,
            OtherCompensationsAmount = otherCompensations,
            TotalGrossPerceptions = totalGross,
            ExemptPerceptions = totalExempt,
            TaxablePerceptions = taxablePerceptions,
            IsrOrdinaryRetained = isrOrdinary,
            IsrSeveranceRetained = isrSeverance,
            ImssEmployeeDeduction = imssDeduction,
            InfonavitPendingDeduction = 0m,
            ScheduledLoansDeduction = request.ScheduledLoansDeduction,
            OtherDeductionsAmount = request.OtherDeductionsAmount,
            TotalDeductions = totalDeductions,
            NetFiscalPayable = netFiscal,
            NetNonFiscalPayable = netNonFiscal,
            TotalNetPayable = totalNet,
            IsStampedCfdi = false,
            LaborConciliationRatificationFolio = request.LaborConciliationRatificationFolio,
            SettlementStatus = "Calculated"
        };
        _context.PayrollSeveranceSettlements.Add(settlement);
        await _context.SaveChangesAsync();

        var items = new List<SeveranceSettlementConceptItem>
        {
            new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "SUELDO_DEV", ConceptName = "Sueldo Ordinario Devengado", SatConceptCode = "001", ConceptType = "Perception", UnitsOrDays = request.WorkedDaysInPeriod, Amount = pendingSalaryAmount, TaxableAmount = pendingSalaryAmount, ExemptAmount = 0m },
            new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "AGUINALDO_PROP", ConceptName = "Aguinaldo Proporcional LFT", SatConceptCode = "002", ConceptType = "Perception", UnitsOrDays = propAguinaldoDays, Amount = propAguinaldoAmount, TaxableAmount = Math.Max(0, propAguinaldoAmount - exemptAguinaldo), ExemptAmount = exemptAguinaldo },
            new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "VACACIONES_PROP", ConceptName = "Vacaciones Proporcionales Dignas", SatConceptCode = "001", ConceptType = "Perception", UnitsOrDays = propVacationDays, Amount = propVacationAmount, TaxableAmount = propVacationAmount, ExemptAmount = 0m },
            new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "PRIMA_VAC_PROP", ConceptName = "Prima Vacacional Proporcional", SatConceptCode = "021", ConceptType = "Perception", UnitsOrDays = 0, Amount = propVacationPremium, TaxableAmount = Math.Max(0, propVacationPremium - exemptVacationPremium), ExemptAmount = exemptVacationPremium }
        };

        if (request.IsFullSeveranceIndemnity)
        {
            items.Add(new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "INDEM_CONST", ConceptName = "Indemnización Constitucional 90 Días (Art. 48 LFT)", SatConceptCode = "022", ConceptType = "Indemnity", UnitsOrDays = 90, Amount = constIndemnity, TaxableAmount = constIndemnity - exemptSeverance, ExemptAmount = exemptSeverance });
            items.Add(new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "VEINTE_DIAS_ANO", ConceptName = "Indemnización 20 Días por Año (Art. 50 LFT)", SatConceptCode = "023", ConceptType = "Indemnity", UnitsOrDays = 20 * yearsOfService, Amount = twentyDaysPerYear, TaxableAmount = twentyDaysPerYear, ExemptAmount = 0m });
            items.Add(new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "PRIMA_ANTIG", ConceptName = "Prima de Antigüedad (Art. 162 LFT)", SatConceptCode = "024", ConceptType = "Indemnity", UnitsOrDays = 12 * yearsOfService, Amount = seniorityPremium, TaxableAmount = seniorityPremium, ExemptAmount = 0m });
        }

        items.Add(new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "ISR_ORDINARIO", ConceptName = "Retención ISR Ordinario Art. 96", SatConceptCode = "002", ConceptType = "Deduction", UnitsOrDays = 0, Amount = isrOrdinary, TaxableAmount = 0, ExemptAmount = 0 });
        if (isrSeverance > 0)
        {
            items.Add(new() { CompanyId = companyId, SeveranceSettlementId = settlement.Id, ConceptCode = "ISR_SEVERANCE", ConceptName = "Retención ISR Indemnizaciones Art. 95", SatConceptCode = "002", ConceptType = "Deduction", UnitsOrDays = 0, Amount = isrSeverance, TaxableAmount = 0, ExemptAmount = 0 });
        }

        _context.SeveranceSettlementConceptItems.AddRange(items);

        var obligImss = new SeveranceEmployerObligationItem
        {
            CompanyId = companyId,
            SeveranceSettlementId = settlement.Id,
            SettlementFolio = settlement.Folio,
            EmployeeId = settlement.EmployeeId,
            EmployeeFullName = settlement.EmployeeFullName,
            ObligationCode = "IMSS_PAT",
            ObligationName = "Cuota Patronal IMSS & RCV Devengada",
            BaseAmount = request.IntegratedDailySalary * request.WorkedDaysInPeriod,
            ContributionPercentage = 0.2045m,
            TotalAmount = Math.Round(request.IntegratedDailySalary * request.WorkedDaysInPeriod * 0.2045m, 2),
            Status = "Provisioned"
        };
        _context.SeveranceEmployerObligationItems.Add(obligImss);

        _context.SeveranceAuditLogs.Add(new SeveranceAuditLog
        {
            CompanyId = companyId,
            Action = "CalculateSettlement",
            Folio = settlement.Folio,
            EmployeeId = settlement.EmployeeId,
            Description = $"Cálculo de finiquito/liquidación para {settlement.EmployeeFullName} ({settlement.Folio}) por ${settlement.TotalNetPayable:N2} MXN.",
            TotalAmount = settlement.TotalNetPayable,
            PerformedBy = "SYSTEM",
            SecurityHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{settlement.Folio}|{settlement.TotalNetPayable}|{DateTime.UtcNow}")
        });

        await _context.SaveChangesAsync();
        settlement.ConceptItems = items;

        return MapToDto(settlement);
    }
}
