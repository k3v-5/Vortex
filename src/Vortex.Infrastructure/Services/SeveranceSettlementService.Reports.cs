using Vortex.Application.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SeveranceSettlementService
{
    public async Task<List<SeveranceDepartmentSummaryDto>> GetDepartmentSummariesAsync(int companyId)
    {
        var settlements = await _context.PayrollSeveranceSettlements
            .Where(s => s.CompanyId == companyId)
            .ToListAsync();

        return settlements
            .GroupBy(s => s.DepartmentName)
            .Select(g => new SeveranceDepartmentSummaryDto(
                DepartmentName: g.Key,
                TotalEmployeesSettled: g.Count(),
                TotalPerceptions: g.Sum(x => x.PendingSalaryAmount + x.ProportionalAguinaldoAmount + x.ProportionalVacationAmount + x.ProportionalVacationPremiumAmount),
                TotalIndemnities: g.Sum(x => x.ConstitutionalIndemnityAmount + x.TwentyDaysPerYearAmount + x.SeniorityPremiumAmount + x.OtherCompensationsAmount),
                TotalDeductions: g.Sum(x => x.TotalDeductions),
                NetDisbursedAmount: g.Sum(x => x.TotalNetPayable)
            ))
            .ToList();
    }

    public async Task<List<SeverancePayrollListReportDto>> GetPayrollListReportAsync(int companyId)
    {
        var settlements = await _context.PayrollSeveranceSettlements
            .Where(s => s.CompanyId == companyId)
            .OrderByDescending(s => s.Id)
            .ToListAsync();

        return settlements.Select(s => new SeverancePayrollListReportDto(
            SettlementId: s.Id,
            Folio: s.Folio,
            EmployeeCode: s.EmployeeCode,
            EmployeeFullName: s.EmployeeFullName,
            DepartmentName: s.DepartmentName,
            TerminationDate: s.TerminationDate,
            TerminationType: s.IsFullSeveranceIndemnity ? "Liquidación Indemnizatoria" : "Finiquito Ordinario",
            ProportionalAguinaldo: s.ProportionalAguinaldoAmount,
            ProportionalVacations: s.ProportionalVacationAmount,
            VacationPremium: s.ProportionalVacationPremiumAmount,
            ConstitutionalIndemnity: s.ConstitutionalIndemnityAmount,
            SeniorityPremium: s.SeniorityPremiumAmount,
            GrossTotal: s.TotalGrossPerceptions,
            RetainedIsr: s.IsrOrdinaryRetained + s.IsrSeveranceRetained,
            NetPayable: s.TotalNetPayable,
            IsStamped: s.IsStampedCfdi,
            Status: s.SettlementStatus
        )).ToList();
    }
}
