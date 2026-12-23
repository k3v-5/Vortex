namespace Vortex.Application.Features.PayrollExecution.DTOs;

public record PayrollPeriodSummaryDto(
    int Id,
    int CompanyId,
    string Code,
    string PeriodType,
    int FiscalYear,
    int PeriodNumber,
    DateTime StartDate,
    DateTime EndDate,
    DateTime PaymentDate,
    string Status,
    int TotalEmployees,
    decimal TotalGrossPay,
    decimal TotalDeductions,
    decimal TotalNetPay
);

public record PayrollReceiptSummaryDto(
    int Id,
    int CompanyId,
    int PayrollPeriodId,
    string PeriodCode,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string JobTitle,
    string Department,
    string Folio,
    decimal DaysWorked,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPay,
    string Status,
    string? Uuid,
    DateTime? StampedAtUtc
);

public record PayrollReceiptDetailsDto(
    int Id,
    int CompanyId,
    int PayrollPeriodId,
    string PeriodCode,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string JobTitle,
    string Department,
    string Rfc,
    string Curp,
    string Nss,
    string Folio,
    DateTime ReceiptDate,
    decimal DaysWorked,
    decimal DailySalary,
    decimal IntegratedDailySalary,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPay,
    string Status,
    IReadOnlyList<PayrollReceiptItemDto> Items,
    PayrollReceiptStampDto? Stamp
);

public record PayrollReceiptItemDto(
    int Id,
    int PayrollReceiptId,
    string ItemType,
    string ConceptCode,
    string SatCode,
    string Description,
    decimal Amount,
    decimal TaxedAmount,
    decimal ExemptAmount
);

public record PayrollReceiptStampDto(
    int Id,
    int PayrollReceiptId,
    string Uuid,
    DateTime StampedAtUtc,
    string PacRfc,
    string EmisorRfc,
    string ReceptorRfc,
    string SatCertificateNumber,
    string Status
);

public record EmployeeLoanSummaryDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Folio,
    string LoanType,
    DateTime RequestDate,
    decimal PrincipalAmount,
    decimal InstallmentAmount,
    decimal TotalRepaid,
    decimal RemainingBalance,
    string Status
);

public record CreatePayrollPeriodRequest(
    int CompanyId,
    string Code,
    string PeriodType,
    int FiscalYear,
    int PeriodNumber,
    DateTime StartDate,
    DateTime EndDate,
    DateTime PaymentDate
);

public record CalculatePayrollReceiptRequest(
    int CompanyId,
    int PayrollPeriodId,
    int EmployeeId,
    decimal DaysWorked,
    decimal KilometersTraveled,
    int CompletedTrips,
    bool SafetyInspectionPassed,
    decimal RequestedLoanDeduction
);

public record AuthorizePayrollReceiptRequest(
    int Id,
    string AuthorizedBy
);

public record CreateEmployeeLoanRequest(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string LoanType,
    decimal PrincipalAmount,
    int TotalInstallments,
    string AuthorizedBy
);

public record PayrollExecutionDashboardSummaryDto(
    int OpenPeriodsCount,
    int TotalReceiptsCount,
    int StampedReceiptsCount,
    decimal TotalPayrollNetDisbursed,
    int ActiveLoansCount,
    decimal TotalActiveLoanBalance
);
