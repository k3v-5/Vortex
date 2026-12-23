using System.Linq;
using Vortex.Application.Features.Payroll;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.Payroll;

internal static class PayrollDtoMappers
{
    public static PayrollEnginePeriodDto MapToPeriodDto(PayrollEnginePeriod p)
    {
        return new PayrollEnginePeriodDto(
            p.Id,
            p.CompanyId,
            p.PeriodCode,
            p.FiscalYear,
            p.PeriodNumber,
            p.PeriodType,
            p.StartDateUtc,
            p.EndDateUtc,
            p.PaymentDateUtc,
            p.DaysCount,
            p.Status,
            p.TotalGrossPerceptions,
            p.TotalDeductions,
            p.TotalNetDisbursed,
            p.TotalEmployeesCount,
            p.AuthorizedByUser,
            p.AuthorizedDateUtc,
            p.SecondAuthorizedByUser,
            p.SecondAuthorizedDateUtc,
            p.DigitalAuthorizationSealSha256,
            p.Notes,
            p.CreatedAtUtc
        );
    }

    public static PayrollEngineReceiptDto MapToReceiptDto(PayrollEngineReceipt r)
    {
        var perceptions = r.Perceptions.Select(p => new PayrollEngineReceiptPerceptionItemDto(
            p.Id,
            p.PayrollReceiptId,
            p.PerceptionCode,
            p.SatPerceptionKey,
            p.Description,
            p.TotalAmount,
            p.TaxableAmount,
            p.ExemptAmount,
            p.AccountingAccountCode
        )).ToList();

        var deductions = r.Deductions.Select(d => new PayrollEngineReceiptDeductionItemDto(
            d.Id,
            d.PayrollReceiptId,
            d.DeductionCode,
            d.SatDeductionKey,
            d.Description,
            d.Amount,
            d.AccountingAccountCode
        )).ToList();

        return new PayrollEngineReceiptDto(
            r.Id,
            r.CompanyId,
            r.PayrollPeriodId,
            r.ReceiptFolio,
            r.EmployeeId,
            r.EmployeeNumber,
            r.EmployeeName,
            r.EmployeeRfc,
            r.EmployeeCurp,
            r.EmployeeNss,
            r.JobPosition,
            r.Department,
            r.DailySalary,
            r.IntegratedDailySalarySbc,
            r.DaysWorked,
            r.DaysIncurredAbsence,
            r.TotalGrossPerceptions,
            r.TotalTaxablePerceptions,
            r.TotalExemptPerceptions,
            r.TotalDeductions,
            r.TotalTaxWithheldIsr,
            r.EmploymentSubsidyApplied,
            r.SocialSecurityEmployeeWithheldImss,
            r.NetSalaryToPay,
            r.SocialSecurityEmployerContributionImss,
            r.InfonavitEmployerContribution,
            r.StatePayrollTaxAmount,
            r.TotalCompanyLaborCost,
            r.BankName,
            r.BankClabe,
            r.DispersionReference,
            r.Status,
            r.FiscalUuid,
            r.StampedDateTimeUtc,
            r.PacProviderName,
            r.DigitalSealCfd,
            r.DigitalSealSat,
            r.OriginalChainSha256,
            r.CreatedAtUtc,
            perceptions,
            deductions
        );
    }
}
