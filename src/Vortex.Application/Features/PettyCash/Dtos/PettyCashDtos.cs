using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.PettyCash.Dtos;

public record PettyCashFundDto(
    int Id,
    int CompanyId,
    string FundCode,
    string FundName,
    string TerminalOrHub,
    int CustodianEmployeeId,
    string CustodianEmployeeName,
    decimal AssignedAmount,
    decimal CurrentBalance,
    string Currency,
    string BankAccountCode,
    string AccountingAccountCode,
    string Status,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record PettyCashMovementDto(
    int Id,
    int CompanyId,
    int FundId,
    string FundName,
    string MovementFolio,
    string MovementType,
    DateTime MovementDate,
    int? RequestingEmployeeId,
    string RequestingEmployeeName,
    decimal SubtotalAmount,
    decimal TaxesAmount,
    decimal TotalAmount,
    string BeneficiaryOrPayee,
    string ConceptReason,
    string ReferenceFolio,
    string ApprovalStatus,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    string? Notes,
    int VoucherCount,
    DateTime CreatedAtUtc
);

public record PettyCashVoucherDetailDto(
    int Id,
    int CompanyId,
    int MovementId,
    int ExpenseConceptId,
    string ExpenseConceptCode,
    string ExpenseConceptName,
    string FiscalUuid,
    string InvoiceFolio,
    string SupplierTaxId,
    string SupplierName,
    decimal Subtotal,
    decimal Taxes,
    decimal Total,
    bool IsDeductibleSat,
    string? AttachmentFileName,
    string? Notes
);

public record ExtraordinaryTripExpenseDto(
    int Id,
    int CompanyId,
    int? TripAssignmentId,
    string TripFolio,
    int DriverEmployeeId,
    string DriverName,
    string VehicleEconomicNumber,
    DateTime ExpenseDate,
    string ExpenseCategory,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string Justification,
    string HighwayLocationOrZone,
    bool IsMassiveLoad,
    string FiscalUuid,
    string ReceiptFolio,
    string Status,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    string? RejectionReason,
    DateTime CreatedAtUtc
);

public record PettyCashSummaryDto(
    int TotalActiveFunds,
    decimal TotalAssignedCapitalMxn,
    decimal TotalAvailableBalanceMxn,
    int PendingReplenishmentsCount,
    int MonthlyMovementsCount,
    decimal MonthlyDisbursementsMxn,
    int ExtraordinaryExpensesCount,
    decimal ExtraordinaryExpensesMxn,
    decimal FiscalCfdiComplianceRate
);

public record PettyCashFundDetailDto(
    PettyCashFundDto Fund,
    List<PettyCashMovementDto> RecentMovements,
    bool RequiresReplenishment,
    decimal MaxCashLimitAllowedMxn
);

public record CreateOrUpdatePettyCashFundPayload(
    string FundCode,
    string FundName,
    string TerminalOrHub,
    int CustodianEmployeeId,
    string CustodianEmployeeName,
    decimal AssignedAmount,
    string Currency,
    string BankAccountCode,
    string AccountingAccountCode
);

public record CreatePettyCashMovementPayload(
    int FundId,
    string MovementType, 
    DateTime MovementDate,
    int? RequestingEmployeeId,
    string RequestingEmployeeName,
    decimal SubtotalAmount,
    decimal TaxesAmount,
    decimal TotalAmount,
    string BeneficiaryOrPayee,
    string ConceptReason,
    string ReferenceFolio,
    string? Notes
);

public record AddVoucherDetailPayload(
    int MovementId,
    int ExpenseConceptId,
    string ExpenseConceptCode,
    string ExpenseConceptName,
    string FiscalUuid,
    string InvoiceFolio,
    string SupplierTaxId,
    string SupplierName,
    decimal Subtotal,
    decimal Taxes,
    decimal Total,
    bool IsDeductibleSat,
    string? AttachmentFileName,
    string? Notes
);

public record RegisterExtraordinaryExpensePayload(
    int? TripAssignmentId,
    string TripFolio,
    int DriverEmployeeId,
    string DriverName,
    string VehicleEconomicNumber,
    DateTime ExpenseDate,
    string ExpenseCategory,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string Justification,
    string HighwayLocationOrZone,
    bool IsMassiveLoad,
    string FiscalUuid,
    string ReceiptFolio
);

public record AuthorizeMovementOrExpensePayload(
    int TargetId,
    string TargetType, 
    bool IsApproved,
    string? ReasonOrNotes
);

public record InterFundTransferPayload(
    int SourceFundId,
    int TargetFundId,
    decimal TransferAmount,
    string Reason
);
