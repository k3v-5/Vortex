using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record PettyCashFundResponseDto(
    int Id,
    int CompanyId,
    string FundCode,
    string FundName,
    int CustodianEmployeeId,
    string CustodianFullName,
    decimal AssignedLimitAmount,
    decimal CurrentBalance,
    decimal PendingReplenishmentAmount,
    string Status,
    string GeneralLedgerAccount,
    int? BankAccountId,
    string? OperatingYardCode,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreatePettyCashFundDto(
    int CompanyId,
    string FundCode,
    string FundName,
    int CustodianEmployeeId,
    string CustodianFullName,
    decimal AssignedLimitAmount,
    string GeneralLedgerAccount,
    int? BankAccountId,
    string? OperatingYardCode,
    string? Notes
);

public record UpdatePettyCashFundDto(
    int Id,
    string FundName,
    int CustodianEmployeeId,
    string CustodianFullName,
    decimal AssignedLimitAmount,
    string Status,
    string GeneralLedgerAccount,
    int? BankAccountId,
    string? OperatingYardCode,
    string? Notes
);

public record PettyCashTransactionItemDto(
    int ItemNumber,
    string ConceptDescription,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    decimal VatRate,
    decimal VatAmount,
    decimal RetainedVatAmount,
    decimal RetainedIsrAmount,
    decimal TotalAmount,
    string? CfdiUuid,
    string FiscalExpenseAccount
);

public record PettyCashTransactionResponseDto(
    int Id,
    int CompanyId,
    int PettyCashFundId,
    string FundCode,
    string FundName,
    string TransactionFolio,
    DateTime TransactionDateUtc,
    string TransactionType,
    int? ExpenseCategoryId,
    string? ExpenseCategoryName,
    int? BeneficiaryEmployeeId,
    string BeneficiaryName,
    string? SupplierRfc,
    string? SupplierName,
    string ConceptDescription,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetainedTaxAmount,
    decimal TotalAmount,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? ProofTicketFolio,
    string? CfdiUuid,
    int? ReplenishmentId,
    bool RequiresWorkOrder,
    int? WorkOrderId,
    string? UnitEconomicNumber,
    string? Notes,
    IReadOnlyList<PettyCashTransactionItemDto> Items
);

public record RegisterPettyCashTransactionDto(
    int CompanyId,
    int PettyCashFundId,
    string TransactionType, 
    int? ExpenseCategoryId,
    int? BeneficiaryEmployeeId,
    string BeneficiaryName,
    string? SupplierRfc,
    string? SupplierName,
    string ConceptDescription,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetainedTaxAmount,
    decimal TotalAmount,
    string? ProofTicketFolio,
    string? CfdiUuid,
    bool RequiresWorkOrder,
    int? WorkOrderId,
    string? UnitEconomicNumber,
    string? Notes,
    List<PettyCashTransactionItemDto>? Items
);

public record AuthorizePettyCashTransactionDto(
    int TransactionId,
    string AuthorizedBy,
    string Action, 
    string? Notes
);

public record PettyCashReplenishmentResponseDto(
    int Id,
    int CompanyId,
    int PettyCashFundId,
    string FundCode,
    string FundName,
    string ReplenishmentFolio,
    DateTime RequestDateUtc,
    string RequestedBy,
    int TotalExpensesCount,
    decimal TotalReplenishmentAmount,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime? DisbursementDateUtc,
    string? BankDisbursementReference,
    string? BankLayoutToken,
    string? AccountingVoucherNumber,
    string? Notes
);

public record RequestPettyCashReplenishmentDto(
    int CompanyId,
    int PettyCashFundId,
    string RequestedBy,
    List<int> TransactionIdsToInclude,
    string? Notes
);

public record DisbursePettyCashReplenishmentDto(
    int ReplenishmentId,
    string AuthorizedBy,
    string BankDisbursementReference,
    string? AccountingVoucherNumber,
    string? Notes
);

public record PettyCashExpenseCategoryResponseDto(
    int Id,
    int CompanyId,
    string CategoryCode,
    string CategoryName,
    string GeneralLedgerAccount,
    bool RequiresCfdiProof,
    bool RequiresManagerAuthorization,
    decimal MaximumAmountAllowed,
    bool IsActive
);

public record CreatePettyCashExpenseCategoryDto(
    int CompanyId,
    string CategoryCode,
    string CategoryName,
    string GeneralLedgerAccount,
    bool RequiresCfdiProof,
    bool RequiresManagerAuthorization,
    decimal MaximumAmountAllowed
);

public record PettyCashAuditCountResponseDto(
    int Id,
    int CompanyId,
    int PettyCashFundId,
    string FundCode,
    string FundName,
    string AuditFolio,
    DateTime AuditDateUtc,
    string AuditorName,
    decimal CashCountedAmount,
    decimal PendingVouchersAmount,
    decimal PendingInvoicesAmount,
    decimal TotalPhysicalBalance,
    decimal BookBalance,
    decimal DifferenceAmount,
    string AuditResult,
    string? CustodianSignatureToken,
    string? AuditorSignatureToken,
    string? Notes
);

public record ExecutePettyCashAuditCountDto(
    int CompanyId,
    int PettyCashFundId,
    string AuditorName,
    decimal CashCountedAmount,
    decimal PendingVouchersAmount,
    decimal PendingInvoicesAmount,
    string? CustodianSignatureToken,
    string? AuditorSignatureToken,
    string? Notes
);

public record PettyCashDashboardSummaryDto(
    int TotalActiveFunds,
    decimal TotalAssignedLimitFunds,
    decimal TotalCurrentPhysicalCash,
    decimal TotalPendingReplenishments,
    int PendingVouchersCount,
    decimal PendingVouchersAmount,
    int TotalMonthlyExpensesCount,
    decimal TotalMonthlyExpensesAmount,
    int TotalAuditsExecutedThisMonth,
    decimal FundHealthIndexPercentage
);

public record PettyCashTransactionFilterDto(
    int? CompanyId,
    int? PettyCashFundId,
    string? Status,
    string? TransactionType,
    string? SearchTerm,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 20
);

public record VerifyExpenseProofDto(
    int TransactionId,
    int CompanyId,
    string VerifiedBy,
    string CfdiUuid,
    string SupplierRfc,
    string SupplierName,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetainedVatAmount,
    decimal RetainedIsrAmount,
    decimal TotalAmount,
    decimal ReturnedCashAmount,
    decimal AdditionalCashGivenAmount,
    string? Notes,
    List<PettyCashTransactionItemDto>? Items
);

public record ReviewComprobacionDto(
    int TransactionId,
    int CompanyId,
    string Reviewer,
    string Decision, 
    string? RejectionReason,
    string? Notes
);

public record GeneratePettyCashBankLayoutDto(
    int ReplenishmentId,
    int CompanyId,
    string BankCode, 
    string GeneratedBy,
    string? Notes
);

public record PettyCashBankLayoutResultDto(
    int ReplenishmentId,
    string LayoutToken,
    string BankCode,
    string LayoutContent,
    int RecordCount,
    decimal TotalDisbursed,
    DateTime GeneratedAtUtc
);

public record PettyCashAccountStatementDto(
    int FundId,
    string FundCode,
    string FundName,
    string CustodianName,
    decimal AssignedLimit,
    decimal CurrentBalance,
    decimal PendingVouchersTotal,
    decimal InReplenishmentTotal,
    decimal AvailableToSpend,
    IReadOnlyList<PettyCashTransactionResponseDto> RecentMovements
);

public record PettyCashEvidenceAttachmentDto(
    int Id,
    int PettyCashTransactionId,
    string FileName,
    string FileType,
    string FilePath,
    long FileSizeBytes,
    string? DocumentFolio,
    string? SystemComments,
    string? UserComments,
    string Status,
    DateTime CreatedAtUtc
);

public record UploadPettyCashEvidenceDto(
    int PettyCashTransactionId,
    int CompanyId,
    string FileName,
    string FileType,
    string FilePath,
    long FileSizeBytes,
    string? DocumentFolio,
    string? UserComments
);

public record SavePettyCashFundLegacyRequest(
    int? Id,
    int CompanyId,
    string FundCode,
    string FundName,
    int CustodianEmployeeId,
    int ResponsibleBeneficiaryId,
    string CustodianFullName,
    decimal AssignedLimitAmount,
    int? BankAccountId,
    string GeneralLedgerAccount,
    bool IsDebtorAccount,
    string Status,
    string PerformedBy
);

public record IncreasePettyCashFundAmountRequest(
    int FundId,
    int CompanyId,
    string AmountText,
    int? BankAccountId,
    string? BankAccountNumber,
    string PerformedBy
);

public record UndoPettyCashLayoutByTokenRequest(
    int CompanyId,
    string Token,
    string PerformedBy
);

public record CancelPettyCashDisbursementReferenceRequest(
    int ReplenishmentId,
    int CompanyId,
    string PerformedBy
);
