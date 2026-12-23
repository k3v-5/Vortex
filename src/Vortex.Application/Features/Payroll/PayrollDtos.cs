using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.Payroll;

public record PayrollEnginePeriodDto(
    int Id,
    int CompanyId,
    string PeriodCode,
    int FiscalYear,
    int PeriodNumber,
    PayrollPeriodType PeriodType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime PaymentDateUtc,
    int DaysCount,
    PayrollPeriodStatus Status,
    decimal TotalGrossPerceptions,
    decimal TotalDeductions,
    decimal TotalNetDisbursed,
    int TotalEmployeesCount,
    string? AuthorizedByUser,
    DateTime? AuthorizedDateUtc,
    string? SecondAuthorizedByUser,
    DateTime? SecondAuthorizedDateUtc,
    string DigitalAuthorizationSealSha256,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreatePayrollEnginePeriodRequest(
    string PeriodCode,
    int FiscalYear,
    int PeriodNumber,
    PayrollPeriodType PeriodType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    DateTime PaymentDateUtc,
    string? Notes
);

public record AuthorizePayrollEnginePeriodRequest(
    string AuthorizedByUser,
    string? SecondAuthorizedByUser
);

public record PayrollEngineReceiptPerceptionItemDto(
    int Id,
    int PayrollReceiptId,
    string PerceptionCode,
    string SatPerceptionKey,
    string Description,
    decimal TotalAmount,
    decimal TaxableAmount,
    decimal ExemptAmount,
    string AccountingAccountCode
);

public record PayrollEngineReceiptDeductionItemDto(
    int Id,
    int PayrollReceiptId,
    string DeductionCode,
    string SatDeductionKey,
    string Description,
    decimal Amount,
    string AccountingAccountCode
);

public record PayrollEngineReceiptDto(
    int Id,
    int CompanyId,
    int PayrollPeriodId,
    string ReceiptFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string EmployeeRfc,
    string EmployeeCurp,
    string EmployeeNss,
    string JobPosition,
    string Department,
    decimal DailySalary,
    decimal IntegratedDailySalarySbc,
    decimal DaysWorked,
    decimal DaysIncurredAbsence,
    decimal TotalGrossPerceptions,
    decimal TotalTaxablePerceptions,
    decimal TotalExemptPerceptions,
    decimal TotalDeductions,
    decimal TotalTaxWithheldIsr,
    decimal EmploymentSubsidyApplied,
    decimal SocialSecurityEmployeeWithheldImss,
    decimal NetSalaryToPay,
    decimal SocialSecurityEmployerContributionImss,
    decimal InfonavitEmployerContribution,
    decimal StatePayrollTaxAmount,
    decimal TotalCompanyLaborCost,
    string BankName,
    string BankClabe,
    string DispersionReference,
    PayrollReceiptStatus Status,
    string? FiscalUuid,
    DateTime? StampedDateTimeUtc,
    string? PacProviderName,
    string? DigitalSealCfd,
    string? DigitalSealSat,
    string? OriginalChainSha256,
    DateTime CreatedAtUtc,
    IReadOnlyList<PayrollEngineReceiptPerceptionItemDto> Perceptions,
    IReadOnlyList<PayrollEngineReceiptDeductionItemDto> Deductions
);

public record CalculatePayrollEngineReceiptRequest(
    int PayrollPeriodId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string EmployeeRfc,
    string EmployeeCurp,
    string EmployeeNss,
    string JobPosition,
    string Department,
    decimal DailySalary,
    int YearsSeniority,
    decimal DaysWorked,
    string BankName,
    string BankClabe,
    decimal AdditionalBonuses,
    decimal OvertimePay,
    decimal AdditionalDeductions
);

public record PayrollEnginePerceptionCatalogDto(
    int Id,
    int CompanyId,
    string Code,
    string SatKey,
    string Name,
    PayrollPerceptionTypeSat Category,
    bool IsTaxable,
    decimal UmaExemptCap,
    string DefaultAccountingAccount,
    bool IsActive
);

public record CreatePayrollEnginePerceptionRequest(
    string Code,
    string SatKey,
    string Name,
    PayrollPerceptionTypeSat Category,
    bool IsTaxable,
    decimal UmaExemptCap,
    string DefaultAccountingAccount
);

public record PayrollEngineDeductionCatalogDto(
    int Id,
    int CompanyId,
    string Code,
    string SatKey,
    string Name,
    PayrollDeductionTypeSat Category,
    string DefaultAccountingAccount,
    bool IsActive
);

public record CreatePayrollEngineDeductionRequest(
    string Code,
    string SatKey,
    string Name,
    PayrollDeductionTypeSat Category,
    string DefaultAccountingAccount
);

public record PayrollEngineGrossNetSimulationRequest(
    decimal TargetAmount,
    bool IsNetTarget,
    PayrollPeriodType PeriodType,
    int YearsSeniority
);

public record PayrollEngineGrossNetSimulationResponse(
    decimal GrossSalary,
    decimal Sbc,
    decimal IsrWithheld,
    decimal EmploymentSubsidy,
    decimal EmployeeImss,
    decimal NetSalary,
    decimal EmployerImss,
    decimal StateTax,
    decimal TotalEmployerCost
);

public record StampPayrollEngineReceiptResponse(
    int ReceiptId,
    string ReceiptFolio,
    string FiscalUuid,
    DateTime StampedDateTimeUtc,
    string PacProvider,
    string DigitalSealCfd,
    string DigitalSealSat,
    string OriginalChainSha256
);

public record PayrollEngineDashboardSummaryDto(
    int CompanyId,
    int ActivePeriodsCount,
    int TotalEmployeesInPayroll,
    decimal TotalGrossPerceptionsDisbursed,
    decimal TotalIsrWithheld,
    decimal TotalImssEmployerEmployee,
    decimal TotalNetDisbursed,
    int StampedReceiptsCount,
    int PendingApprovalReceiptsCount
);
