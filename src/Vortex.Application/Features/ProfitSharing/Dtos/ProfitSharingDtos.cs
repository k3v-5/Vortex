using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ProfitSharing.Dtos;

public record ProfitSharingDashboardKpisDto(
    int TotalEmployeesCalculated,
    decimal TotalGrossPtuDistributed,
    decimal TotalPtuExemptAmount,
    decimal TotalIncomeTaxWithheld,
    decimal TotalNetPtuDispersed,
    int PendingAuthorizationsCount,
    int PendingMarbetesCount,
    decimal TotalAccruedProvisionsYtd
);

public record ProfitSharingReceiptDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    string Series,
    int Folio,
    string FolioNumber,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string DepartmentName,
    string JobPosition,
    DateTime HireDate,
    DateTime? TerminationDate,
    bool IsActiveEmployee,
    decimal DailyWage,
    decimal MonthlyWage,
    decimal DaysWorkedInYear,
    decimal SalariesEarnedInYear,
    decimal PtuAmountByDays,
    decimal PtuAmountBySalaries,
    decimal RawPtuAmount,
    decimal ThreeMonthsSalaryCap,
    decimal ThreeYearsAveragePtuCap,
    decimal AppliedPtuCap,
    bool WasCapApplied,
    decimal GrossPtuPayable,
    decimal ExemptAmount,
    decimal TaxableAmount,
    decimal WithheldIncomeTax,
    decimal OtherDeductions,
    decimal NetPtuToPay,
    decimal FiscalPaymentAmount,
    decimal NonFiscalPaymentAmount,
    string Status,
    string SubStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? AuthorizationTokenHmac,
    string? BankLayoutFolio,
    DateTime? DispersedAtUtc,
    string? MarbeteFolio,
    bool HasSignedPhysicalReceipt,
    string? FiscalUuid,
    DateTime? StampedAtUtc,
    List<ProfitSharingReceiptItemDto> Items
);

public record ProfitSharingReceiptItemDto(
    int Id,
    int ReceiptId,
    string ConceptCode,
    string ConceptDescription,
    string ItemType,
    decimal Amount,
    decimal TaxableAmount,
    decimal ExemptAmount,
    string SatConceptCode,
    bool IsManualAdjustment,
    string? AdjustmentReason
);

public record CalculatePtuPreviewRequest(
    int CompanyId,
    int FiscalYear,
    decimal TotalPtuPoolToDistribute,
    decimal TotalDaysWorkedAllEmployees,
    decimal TotalSalariesEarnedAllEmployees,
    int EmployeeId,
    decimal DailyWage,
    decimal DaysWorked,
    decimal SalariesEarned,
    decimal ThreeYearsAveragePtu,
    decimal UmaValue
);

public record CalculatePtuPreviewResult(
    decimal PtuByDays,
    decimal PtuBySalaries,
    decimal RawPtuAmount,
    decimal ThreeMonthsCap,
    decimal AppliedCap,
    bool CapApplied,
    decimal GrossPayable,
    decimal ExemptAmount,
    decimal TaxableAmount,
    decimal EstimatedIncomeTax,
    decimal NetToPay
);

public record CreateProfitSharingReceiptRequest(
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string DepartmentName,
    string JobPosition,
    DateTime HireDate,
    decimal DailyWage,
    decimal DaysWorkedInYear,
    decimal SalariesEarnedInYear,
    decimal ThreeYearsAveragePtu,
    decimal PtuByDaysFactor,
    decimal PtuBySalariesFactor,
    decimal UmaValue
);

public record AuthorizePtuReceiptRequest(
    int ReceiptId,
    string AuthorizedBy,
    string Notes,
    string? MixedCommissionActFolio
);

public record EditPtuConceptRequest(
    int ReceiptId,
    string ConceptCode,
    string ConceptDescription,
    string ItemType,
    decimal Amount,
    string AdjustmentReason
);

public record ProfitSharingMarbeteDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    string MarbeteFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    decimal AmountPaid,
    string PaymentMethod,
    string PhysicalReceiptBatchCode,
    string BoxArchiveLocation,
    bool IsSigned,
    DateTime? SignedAtUtc,
    string? SignedByWitness,
    string? DigitalFingerprintSha256,
    string Notes
);

public record RegisterMarbeteCaptureRequest(
    int CompanyId,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    decimal AmountPaid,
    string PaymentMethod,
    string PhysicalReceiptBatchCode,
    string BoxArchiveLocation,
    string? SignedByWitness,
    string Notes
);

public record PayrollProvisionDto(
    int Id,
    int CompanyId,
    string ProvisionCode,
    string ProvisionName,
    string Category,
    string CalculationFormula,
    decimal PercentageRate,
    decimal FixedMonthlyAmount,
    string PaymentPeriodicity,
    bool IsActive,
    string DebitAccountingAccount,
    string CreditAccountingAccount,
    int DisplayOrder
);

public record CreatePayrollProvisionRequest(
    int CompanyId,
    string ProvisionCode,
    string ProvisionName,
    string Category,
    string CalculationFormula,
    decimal PercentageRate,
    decimal FixedMonthlyAmount,
    string PaymentPeriodicity,
    string DebitAccountingAccount,
    string CreditAccountingAccount
);

public record PayrollProvisionEntryDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int Month,
    string EntryFolio,
    int ProvisionId,
    string ProvisionCode,
    string CostCenterCode,
    string DepartmentName,
    decimal BasePayrollAmount,
    decimal ProvisionRateApplied,
    decimal ProvisionAmountCalculated,
    decimal AccumulatedYearToDateAmount,
    string Status,
    string? PostedBy,
    DateTime? PostedAtUtc
);

public record PostProvisionMonthlyBatchRequest(
    int CompanyId,
    int FiscalYear,
    int Month,
    string PostedBy
);

public record PayrollEmployerLiabilityDto(
    int Id,
    int CompanyId,
    string LiabilityCode,
    string ConceptName,
    string LiabilityType,
    decimal RatePercentage,
    bool IsFiscal,
    string DebitAccount,
    string CreditAccount,
    string SatCode,
    bool IsActive,
    int DisplayOrder
);

public record UpsertEmployerLiabilityRequest(
    int CompanyId,
    string LiabilityCode,
    string ConceptName,
    string LiabilityType,
    decimal RatePercentage,
    bool IsFiscal,
    string DebitAccount,
    string CreditAccount,
    string SatCode
);

public record DispersePtuTreasuryLayoutRequest(
    int CompanyId,
    int FiscalYear,
    string BankCode, 
    string DispersedBy
);

public record DispersePtuTreasuryLayoutResult(
    string LayoutFolio,
    int TotalReceiptsDispersed,
    decimal TotalAmountDispersed,
    string BankCode,
    string FileContentBase64,
    string FileName,
    string HmacToken
);
