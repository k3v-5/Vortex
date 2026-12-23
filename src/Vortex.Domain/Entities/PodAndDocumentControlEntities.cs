using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum DocumentPackageStatus
{
    PENDIENTE,
    EN_REVISION,
    APROBADO_PARA_FACTURAR,
    RECHAZADO,
    INCOMPLETO,
    LIBERADO_MESA_CONTROL
}

public enum DeliveryProofType
{
    CARTA_PORTE_FIRMADA,
    REMISION_SELLADA_CLIENTE,
    TICKET_BASCULA,
    FOTO_DESCARGA,
    ACTA_MERMA_DISCREPANCIA,
    HOJA_INSPECCION,
    OTRO
}

public enum DocumentValidationStatus
{
    PENDIENTE,
    VALIDADO,
    RECHAZADO,
    CON_DISCREPANCIA
}

public class TripDocumentPackage
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty; 
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string TractorNumber { get; set; } = string.Empty;
    public DocumentPackageStatus Status { get; set; } = DocumentPackageStatus.PENDIENTE;
    public DateTime? DeliveryDateUtc { get; set; }
    public int TotalRequiredDocuments { get; set; }
    public int UploadedDocumentsCount { get; set; }
    public int ValidatedDocumentsCount { get; set; }
    public string? RejectionReason { get; set; }
    public bool IsReleasedForBilling { get; set; }
    public DateTime? ReleasedAtUtc { get; set; }
    public string? ReleasedBy { get; set; }
    public string? BillingFolio { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<DeliveryProofDocument> ProofDocuments { get; set; } = new List<DeliveryProofDocument>();
    public ICollection<DocumentAuditRecord> AuditRecords { get; set; } = new List<DocumentAuditRecord>();
}

public class DeliveryProofDocument
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripDocumentPackageId { get; set; }
    public TripDocumentPackage? TripDocumentPackage { get; set; }
    public DeliveryProofType DocumentType { get; set; } = DeliveryProofType.CARTA_PORTE_FIRMADA;
    public string CustomDocumentTypeName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string StorageUri { get; set; } = string.Empty;
    public string Sha256Checksum { get; set; } = string.Empty;
    public DocumentValidationStatus Status { get; set; } = DocumentValidationStatus.PENDIENTE;
    public bool HasCustomerStamp { get; set; }
    public bool HasCustomerSignature { get; set; }
    public bool HasPhysicalDocumentReceived { get; set; }
    public DateTime? PhysicalReceptionDateUtc { get; set; }
    public string? DiscrepancyNotes { get; set; }
    public DateTime? ValidatedAtUtc { get; set; }
    public string? ValidatedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ClientDocumentRequirement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string? AgreementFolio { get; set; }
    public DeliveryProofType DocumentType { get; set; } = DeliveryProofType.CARTA_PORTE_FIRMADA;
    public string RequirementName { get; set; } = string.Empty;
    public bool IsMandatoryForBilling { get; set; } = true;
    public bool RequiresOriginalPhysicalCopy { get; set; }
    public int PhysicalCopiesCount { get; set; } = 1;
    public int MaxDeliveryWindowHours { get; set; } = 72;
    public bool RequiresCustomerSeal { get; set; } = true;
    public bool RequiresSignature { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DocumentAttachmentGroup
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AppliesTo { get; set; } = "VIAJES"; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DocumentAuditRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripDocumentPackageId { get; set; }
    public TripDocumentPackage? TripDocumentPackage { get; set; }
    public int? DeliveryProofDocumentId { get; set; }
    public string Action { get; set; } = string.Empty; 
    public string PerformedBy { get; set; } = "system";
    public string Comments { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PodControlLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
