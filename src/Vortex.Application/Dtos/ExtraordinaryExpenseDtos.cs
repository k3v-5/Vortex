using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record ExtraordinaryExpenseDto(
    int Id,
    int CompanyId,
    string Folio,
    int? ReceiptId,
    int ConceptId,
    string ConceptName,
    int DriverEmployeeId,
    string DriverFullName,
    string? TractorUnitCode,
    string? TripFolio,
    decimal Amount,
    DateTime ExpenseDateUtc,
    string Notes,
    int ExpenseType,
    ExtraordinaryExpenseStatus Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? RejectionReason,
    bool ReceiptGenerated,
    string? DigitalSignatureSha256,
    string? ProofTicketReference,
    string? ProofInvoiceUuid,
    DateTime CreatedAtUtc
);

public record CreateExtraordinaryExpenseDto(
    int CompanyId,
    int ConceptId,
    string ConceptName,
    int DriverEmployeeId,
    string DriverFullName,
    string? TractorUnitCode,
    string? TripFolio,
    decimal Amount,
    DateTime ExpenseDateUtc,
    string Notes,
    int ExpenseType = 1,
    string? ProofTicketReference = null,
    string? ProofInvoiceUuid = null
);

public record AuthorizeExtraordinaryExpenseDto(
    int ExpenseId,
    string AuthorizerUser,
    string? Notes,
    bool Approved
);

public record BatchAuthorizeExpensesDto(
    List<int> ExpenseIds,
    string AuthorizerUser,
    string? Notes
);

public record ManeuverVoucherDto(
    int Id,
    int CompanyId,
    string Folio,
    int VendorId,
    string VendorName,
    bool RelatedToTrip,
    int? TripAssignmentOrderId,
    string TripFolio,
    int? TractorUnitId,
    string TractorUnitCode,
    int DriverEmployeeId,
    string DriverFullName,
    int? RequestingDriverId,
    string? RequestingDriverFullName,
    DateTime VoucherDateUtc,
    decimal Amount,
    ExtraordinaryManeuverVoucherStatus Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string Comments,
    string BaseLocationCode,
    string? DigitalSignatureSha256,
    DateTime CreatedAtUtc
);

public record CreateManeuverVoucherDto(
    int CompanyId,
    int VendorId,
    string VendorName,
    bool RelatedToTrip,
    int? TripAssignmentOrderId,
    string TripFolio,
    int? TractorUnitId,
    string TractorUnitCode,
    int DriverEmployeeId,
    string DriverFullName,
    int? RequestingDriverId,
    string? RequestingDriverFullName,
    DateTime VoucherDateUtc,
    decimal Amount,
    string Comments,
    string BaseLocationCode = "MTY"
);

public record AuthorizeExtraordinaryManeuverVoucherDto(
    int VoucherId,
    string AuthorizerUser,
    bool Approved,
    string? Comments
);

public record ExpenseSettlementReceiptDto(
    int Id,
    int CompanyId,
    string ReceiptFolio,
    int DriverEmployeeId,
    string DriverFullName,
    DateTime SettlementDateUtc,
    decimal TotalExpensesPerception,
    decimal TotalDeductions,
    decimal NetSettlementAmount,
    string Status,
    string GeneratedByUser,
    string? ReceiptHashSha256,
    string? Comments,
    List<ExtraordinaryExpenseDto> ExpenseItems,
    DateTime CreatedAtUtc
);

public record GenerateExpenseReceiptDto(
    int CompanyId,
    int DriverEmployeeId,
    string DriverFullName,
    List<int> ExpenseIds,
    string GeneratedByUser,
    string? Comments
);

public record ManeuverInvoiceReconciliationDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    string InvoiceFolio,
    string? InvoiceFiscalUuid,
    int VendorId,
    string VendorName,
    int ManeuverVoucherId,
    string ManeuverVoucherFolio,
    decimal InvoiceTotalAmount,
    decimal VoucherAmount,
    decimal ReconciledAmount,
    decimal VarianceAmount,
    DateTime ReconciliationDateUtc,
    ManeuverReconciliationStatus Status,
    string ReconciledByUser,
    string? Notes,
    string? ReconciliationHashSha256,
    DateTime CreatedAtUtc
);

public record CreateManeuverReconciliationDto(
    int CompanyId,
    int VendorInvoiceId,
    string InvoiceFolio,
    string? InvoiceFiscalUuid,
    int VendorId,
    string VendorName,
    int ManeuverVoucherId,
    string ManeuverVoucherFolio,
    decimal InvoiceTotalAmount,
    decimal VoucherAmount,
    decimal ReconciledAmount,
    string ReconciledByUser,
    string? Notes
);

public record ExpenseConceptCatalogDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Category,
    bool RequiresProofFile,
    decimal DefaultMaxLimit,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record SaveExpenseConceptCatalogDto(
    int CompanyId,
    string Code,
    string Name,
    string Category,
    bool RequiresProofFile,
    decimal DefaultMaxLimit,
    bool IsActive
);

public record ExtraordinaryExpensesSummaryDto(
    int TotalExpensesCount,
    decimal TotalExpensesAmount,
    int PendingApprovalCount,
    decimal PendingApprovalAmount,
    int ManeuverVouchersCount,
    decimal ManeuverVouchersTotalAmount,
    int ReconciledInvoicesCount,
    decimal ReconciledAmount
);
