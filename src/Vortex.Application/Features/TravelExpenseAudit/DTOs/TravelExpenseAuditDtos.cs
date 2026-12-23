using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.TravelExpenseAudit.DTOs;

public record ExpenseVoucherAuditHeaderDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    int? AuthorizedById,
    string AuthorizedByName,
    DateTime RequestDate,
    DateTime? AuthorizationDate,
    DateTime? ReturnDate,
    DateTime? VerificationDate,
    string Purpose,
    string Destination,
    string VehicleCode,
    string TripFolio,
    decimal RequestedAmount,
    decimal DisbursedAmount,
    decimal VerifiedAmount,
    decimal BalanceRefundAmount,
    string Status,
    string Comments,
    string CancellationReason,
    bool IsConsolidated,
    int? ConsolidatedBatchId,
    int DetailsCount,
    int AttachmentsCount,
    DateTime CreatedAtUtc
);

public record ExpenseVoucherAuditDetailDto(
    int Id,
    int CompanyId,
    int ExpenseHeaderId,
    string DocumentType,
    string DocumentFolio,
    string DocumentSeries,
    string FiscalUuid,
    string SupplierRfc,
    string SupplierName,
    DateTime DocumentDate,
    string ExpenseCategory,
    bool IsTaxDeductible,
    decimal SubtotalAmount,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetainedAmount,
    decimal OtherTaxesAmount,
    decimal NetTotalAmount,
    decimal AuthorizedAmount,
    string ImmediateBossAuditor,
    DateTime? ImmediateBossAuditDate,
    string AccountingAuditor,
    DateTime? AccountingAuditDate,
    string Status,
    string Notes,
    int? XmlFileId,
    int? PdfFileId
);

public record ExpenseDigitalAttachmentDto(
    int Id,
    int CompanyId,
    int ExpenseHeaderId,
    int? VoucherDetailId,
    string FileName,
    string FileExtension,
    string ContentType,
    long FileSizeBytes,
    string StoragePath,
    string HashSha256,
    string AttachmentCategory,
    DateTime CreatedAtUtc
);

public record ExpenseConsolidatedBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int EmployeeId,
    string EmployeeFullName,
    int ConsolidatedRequestsCount,
    decimal TotalRequestedAmount,
    decimal TotalVerifiedAmount,
    decimal ConsolidatedNetBalance,
    string Status,
    string ConsolidationReason,
    string ProcessedBy,
    DateTime CreatedAtUtc
);

public record ExtraordinaryExpenseAuthorizationDto(
    int Id,
    int CompanyId,
    string IncidentFolio,
    string TripFolio,
    int EmployeeId,
    string EmployeeFullName,
    string ExpenseConcept,
    decimal AmountRequested,
    decimal AmountApproved,
    string Justification,
    string LocationHighway,
    string ApprovalStatus,
    string AuthorizedBy,
    DateTime? ApprovalDate,
    DateTime CreatedAtUtc
);

public record ExpenseVoucherSummaryKpisDto(
    int TotalActiveRequests,
    int PendingVerificationCount,
    int PendingAccountingAuditCount,
    decimal TotalDisbursedMonth,
    decimal TotalVerifiedMonth,
    decimal TotalRefundBalance,
    int ExtraordinaryPendingCount
);

public record CreateExpenseVoucherRequest(
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string Purpose,
    string Destination,
    string VehicleCode,
    string TripFolio,
    decimal RequestedAmount,
    DateTime? ReturnDate,
    string Comments
);

public record AddExpenseVoucherDetailRequest(
    int ExpenseHeaderId,
    string DocumentType,
    string DocumentFolio,
    string DocumentSeries,
    string FiscalUuid,
    string SupplierRfc,
    string SupplierName,
    DateTime DocumentDate,
    string ExpenseCategory,
    bool IsTaxDeductible,
    decimal SubtotalAmount,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetainedAmount,
    decimal OtherTaxesAmount,
    decimal NetTotalAmount,
    string Notes
);

public record AuditExpenseVoucherDetailRequest(
    bool IsApprovedByImmediateBoss,
    bool IsApprovedByAccounting,
    decimal AuthorizedAmount,
    string AuditorName,
    string Notes
);

public record UploadDigitalAttachmentRequest(
    int ExpenseHeaderId,
    int? VoucherDetailId,
    string FileName,
    string FileExtension,
    string ContentType,
    long FileSizeBytes,
    string AttachmentCategory,
    string Base64Content
);

public record ConsolidateExpenseRequestsPayload(
    int EmployeeId,
    List<int> ExpenseHeaderIds,
    string ConsolidationReason,
    string ProcessedBy
);

public record CreateExtraordinaryExpenseRequest(
    string IncidentFolio,
    string TripFolio,
    int EmployeeId,
    string EmployeeFullName,
    string ExpenseConcept,
    decimal AmountRequested,
    string Justification,
    string LocationHighway
);

public record AuthorizeExtraordinaryExpenseRequest(
    bool IsApproved,
    decimal ApprovedAmount,
    string AuthorizedBy,
    string Notes
);

public record FinalizeExpenseVerificationRequest(
    int ExpenseHeaderId,
    string FinalNotes,
    string ClosedBy
);
