using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Accounting.Dtos;

public record ErpAccountingKpisDto(
    int TotalSapConceptsCount,
    int OpenPeriodsCount,
    int InProcessVouchersCount,
    decimal TotalVoucherDebitMxn,
    decimal TotalVoucherCreditMxn,
    decimal TotalBudgetAllocatedMxn,
    decimal TotalBudgetExecutedMxn,
    int PendingTransfersCount,
    decimal TotalTransferredAmountMxn,
    int ClosedCutoffsCount,
    decimal TotalOverdueBalanceMxn,
    int ActiveExpenseCardsCount
);

public record SapAccountConceptDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    string SapAccountCode,
    string AccountType,
    string CostCenterSapCode,
    string TaxIndicatorSap,
    bool IsActive,
    string Description,
    DateTime CreatedAtUtc
);

public record AccountingPeriodDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int PeriodMonth,
    string PeriodName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool IsClosed,
    bool AllowAdjustmentEntries,
    string? ClosedBy,
    DateTime? ClosedDateUtc,
    DateTime CreatedAtUtc
);

public record InProcessAccountingVoucherDto(
    int Id,
    int CompanyId,
    string VoucherFolio,
    string VoucherType,
    int PeriodId,
    DateTime VoucherDateUtc,
    string ConceptDescription,
    decimal TotalDebitMxn,
    decimal TotalCreditMxn,
    bool IsBalanced,
    string Status,
    string? CreatedBy,
    DateTime CreatedAtUtc
);

public record CorporateBudgetPlanningDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int AccountId,
    string AccountCode,
    string CostCenterCode,
    decimal AllocatedBudgetMxn,
    decimal ExecutedBudgetMxn,
    decimal RemainingBudgetMxn,
    decimal VariancePercentage,
    string Notes,
    DateTime CreatedAtUtc
);

public record InterAccountFundTransferDto(
    int Id,
    int CompanyId,
    string TransferFolio,
    int SourceBankAccountId,
    string SourceAccountNumber,
    int DestinationBankAccountId,
    string DestinationAccountNumber,
    decimal TransferAmountMxn,
    string CurrencyCode,
    decimal ExchangeRate,
    DateTime TransferDateUtc,
    string BankingReference,
    string Status,
    string AuthorizationUser,
    string Remarks,
    DateTime CreatedAtUtc
);

public record FinancialBillingCutoffDto(
    int Id,
    int CompanyId,
    string CutoffFolio,
    DateTime CutoffDateUtc,
    string CutoffType,
    int PeriodYear,
    int TotalOrdersCount,
    decimal TotalBilledMxn,
    decimal TotalCollectedMxn,
    decimal PendingBalanceMxn,
    string Status,
    string ApprovedBy,
    DateTime CreatedAtUtc
);

public record LogisticsAgingBalanceItemDto(
    int Id,
    int CompanyId,
    int ClientId,
    string ClientName,
    int InvoiceId,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime InvoiceDateUtc,
    DateTime DueDateUtc,
    decimal TotalAmountMxn,
    decimal CurrentBalanceMxn,
    int DaysOverdue,
    string AgingBucket,
    DateTime? LastPaymentDateUtc,
    DateTime CreatedAtUtc
);

public record CorporateExpenseCardDto(
    int Id,
    int CompanyId,
    string CardNumberMasked,
    string BankOrVendorName,
    string CardType,
    decimal CreditLimitMxn,
    decimal CurrentBalanceMxn,
    int? AssignedEmployeeId,
    string AssignedEmployeeName,
    DateTime ExpirationDateUtc,
    string Status,
    DateTime CreatedAtUtc
);

public record ExpenseCardAssignmentDto(
    int Id,
    int CompanyId,
    int CardId,
    string CardNumberMasked,
    int EmployeeId,
    string EmployeeName,
    DateTime AssignmentDateUtc,
    DateTime? ReleaseDateUtc,
    string AssignedBy,
    decimal DailySpendingLimitMxn,
    bool IsPrimaryCard,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateSapAccountConceptRequest(
    string ConceptCode,
    string ConceptName,
    string SapAccountCode,
    string AccountType,
    string CostCenterSapCode,
    string TaxIndicatorSap,
    string Description
);

public record CreateAccountingPeriodRequest(
    int FiscalYear,
    int PeriodMonth,
    string PeriodName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    bool AllowAdjustmentEntries
);

public record CloseAccountingPeriodRequest(
    int PeriodId,
    string ClosedBy
);

public record CreateInProcessVoucherRequest(
    string VoucherFolio,
    string VoucherType,
    int PeriodId,
    DateTime VoucherDateUtc,
    string ConceptDescription,
    decimal TotalDebitMxn,
    decimal TotalCreditMxn,
    string CreatedBy
);

public record PostAccountingVoucherRequest(
    int VoucherId,
    string ApprovedBy
);

public record CreateCorporateBudgetRequest(
    int FiscalYear,
    int AccountId,
    string AccountCode,
    string CostCenterCode,
    decimal AllocatedBudgetMxn,
    string Notes
);

public record ExecuteInterAccountTransferRequest(
    string TransferFolio,
    int SourceBankAccountId,
    string SourceAccountNumber,
    int DestinationBankAccountId,
    string DestinationAccountNumber,
    decimal TransferAmountMxn,
    string CurrencyCode,
    string BankingReference,
    string AuthorizationUser,
    string Remarks
);

public record CreateFinancialBillingCutoffRequest(
    string CutoffFolio,
    DateTime CutoffDateUtc,
    string CutoffType,
    int PeriodYear,
    int TotalOrdersCount,
    decimal TotalBilledMxn,
    decimal TotalCollectedMxn,
    string ApprovedBy
);

public record RegisterLogisticsAgingBalanceRequest(
    int ClientId,
    string ClientName,
    int InvoiceId,
    string InvoiceFolio,
    string FiscalUuid,
    DateTime InvoiceDateUtc,
    DateTime DueDateUtc,
    decimal TotalAmountMxn,
    decimal CurrentBalanceMxn
);

public record CreateCorporateExpenseCardRequest(
    string CardNumberMasked,
    string BankOrVendorName,
    string CardType,
    decimal CreditLimitMxn,
    DateTime ExpirationDateUtc
);

public record AssignExpenseCardRequest(
    int CardId,
    int EmployeeId,
    string EmployeeName,
    string AssignedBy,
    decimal DailySpendingLimitMxn,
    string Notes
);

public record SaveLegacySapConceptRequest(
    int? Id,
    string AccountType,
    string ConceptCode,
    string ConceptName,
    string? SapAccountCode,
    string? CostCenterSapCode,
    string? TaxIndicatorSap,
    string? Description,
    string? User
);

public record LegacySapConceptResultDto(
    int Id,
    string ConceptCode,
    string ConceptName,
    string AccountType,
    string Message
);
