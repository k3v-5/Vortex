namespace Vortex.Application.Dtos;

public record CreateVendorPortalAccountRequest(
    int CompanyId,
    int VendorId,
    string UserName,
    string Password,
    string ContactName,
    string ContactEmail,
    string ContactPhone,
    bool CanScheduleDocks = true,
    bool CanSubmitInvoices = true
);

public record UploadComplianceDocumentRequest(
    int CompanyId,
    int VendorId,
    string DocumentType,
    string DocumentFolio,
    string FileName,
    string FileExtension,
    string FileUrl,
    DateTime IssueDate,
    DateTime? ExpiryDate
);

public record VerifyComplianceDocumentRequest(
    int DocumentId,
    string VerificationStatus, 
    string? RejectionReason,
    string VerifiedBy
);

public record ScheduleDockAppointmentRequest(
    int CompanyId,
    int YardLocationId,
    int VendorId,
    int? VendorPortalAccountId,
    string AppointmentType, 
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    string AssignedDockDoor,
    string VehiclePlates,
    string DriverName,
    string DriverPhone,
    string CargoDescription,
    int PalletsOrPackagesCount,
    int? PurchaseOrderId,
    int? AssignmentOrderId,
    string Remarks
);

public record CheckInDockAppointmentRequest(
    int AppointmentId,
    DateTime ActualArrivalUtc,
    string CheckInBy
);

public record SubmitPreInvoiceRequest(
    int CompanyId,
    int VendorId,
    int? VendorPortalAccountId,
    int? PurchaseOrderId,
    int? AssignmentOrderId,
    string Uuid,
    string Serie,
    string FolioFactura,
    DateTime InvoiceDateUtc,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetainedTaxAmount,
    decimal Total,
    string Currency,
    string XmlContent,
    string PdfUrl,
    string? PodEvidenceUrl
);

public record AddSubmissionObservationRequest(
    int SubmissionId,
    string Subject,
    string Comment,
    bool IsInternalOnly,
    string CreatedByRole
);

public record VendorPortalAccountDto(
    int Id,
    int CompanyId,
    int VendorId,
    string UserName,
    string ContactName,
    string ContactEmail,
    string ContactPhone,
    bool IsActive,
    bool CanScheduleDocks,
    bool CanSubmitInvoices,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc
);

public record VendorComplianceDocumentDto(
    int Id,
    int CompanyId,
    int VendorId,
    string DocumentType,
    string DocumentFolio,
    string FileName,
    string FileExtension,
    string FileUrl,
    DateTime IssueDate,
    DateTime? ExpiryDate,
    string VerificationStatus,
    string? RejectionReason,
    string? VerifiedBy,
    DateTime? VerifiedAtUtc
);

public record DockAppointmentDto(
    int Id,
    int CompanyId,
    int YardLocationId,
    int VendorId,
    string Folio,
    string AppointmentType,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    DateTime? ActualArrivalUtc,
    DateTime? ActualDepartureUtc,
    string AssignedDockDoor,
    string VehiclePlates,
    string DriverName,
    string DriverPhone,
    string CargoDescription,
    int PalletsOrPackagesCount,
    int? PurchaseOrderId,
    int? AssignmentOrderId,
    string Status,
    string Remarks,
    string? CheckInBy
);

public record VendorPreInvoiceSubmissionDto(
    int Id,
    int CompanyId,
    int VendorId,
    string Folio,
    int? PurchaseOrderId,
    int? AssignmentOrderId,
    string Uuid,
    string Serie,
    string FolioFactura,
    DateTime InvoiceDateUtc,
    decimal Subtotal,
    decimal TaxAmount,
    decimal RetainedTaxAmount,
    decimal Total,
    string Currency,
    string PdfUrl,
    string? PodEvidenceUrl,
    string Status,
    string ValidationMessage,
    string? VerifiedBy,
    DateTime? VerifiedAtUtc,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    IReadOnlyList<VendorSubmissionObservationDto> Observations
);

public record VendorSubmissionObservationDto(
    int Id,
    int SubmissionId,
    string Subject,
    string Comment,
    bool IsInternalOnly,
    string CreatedByRole,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record VendorEvidenceTypeDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    bool IsMandatoryForPayment,
    string AllowedExtensions,
    bool IsActive
);

public record VendorPortalDashboardSummaryDto(
    int ActiveAccounts,
    int PendingDocumentsToVerify,
    int ScheduledAppointmentsToday,
    int PendingPreInvoices,
    int ApprovedPreInvoicesMonth,
    decimal TotalApprovedAmountMonth
);
