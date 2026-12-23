using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class VendorPortalAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int VendorId { get; set; } 
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool CanScheduleDocks { get; set; } = true;
    public bool CanSubmitInvoices { get; set; } = true;
    public DateTime? LastLoginAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<DockAppointment> DockAppointments { get; set; } = new List<DockAppointment>();
    public virtual ICollection<VendorPreInvoiceSubmission> PreInvoices { get; set; } = new List<VendorPreInvoiceSubmission>();
}

public class VendorComplianceDocument : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int VendorId { get; set; }
    public string DocumentType { get; set; } = "OPINION_32D"; 
    public string DocumentFolio { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = ".pdf";
    public string FileUrl { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiryDate { get; set; }
    public string VerificationStatus { get; set; } = "PENDIENTE"; 
    public string? RejectionReason { get; set; }
    public string? VerifiedBy { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DockAppointment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int YardLocationId { get; set; } 
    public int VendorId { get; set; }
    public int? VendorPortalAccountId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public string AppointmentType { get; set; } = "ENTREGA_PROVEEDOR"; 
    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }
    public DateTime? ActualArrivalUtc { get; set; }
    public DateTime? ActualDepartureUtc { get; set; }
    public string AssignedDockDoor { get; set; } = "RAMPA-01";
    public string VehiclePlates { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string DriverPhone { get; set; } = string.Empty;
    public string CargoDescription { get; set; } = string.Empty;
    public int PalletsOrPackagesCount { get; set; }
    public int? PurchaseOrderId { get; set; } 
    public int? AssignmentOrderId { get; set; } 
    public string Status { get; set; } = "PROGRAMADA"; 
    public string Remarks { get; set; } = string.Empty;
    public string? CheckInBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual VendorPortalAccount? VendorPortalAccount { get; set; }
}

public class VendorPreInvoiceSubmission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int VendorId { get; set; }
    public int? VendorPortalAccountId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int? PurchaseOrderId { get; set; }
    public int? AssignmentOrderId { get; set; } 
    public string Uuid { get; set; } = string.Empty; 
    public string Serie { get; set; } = string.Empty;
    public string FolioFactura { get; set; } = string.Empty;
    public DateTime InvoiceDateUtc { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal RetainedTaxAmount { get; set; }
    public decimal Total { get; set; }
    public string Currency { get; set; } = "MXN";
    public string XmlContent { get; set; } = string.Empty;
    public string PdfUrl { get; set; } = string.Empty;
    public string? PodEvidenceUrl { get; set; } 
    public string Status { get; set; } = "CARGADA"; 
    public string ValidationMessage { get; set; } = string.Empty;
    public string? VerifiedBy { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual VendorPortalAccount? VendorPortalAccount { get; set; }
    public virtual ICollection<VendorSubmissionObservation> Observations { get; set; } = new List<VendorSubmissionObservation>();
}

public class VendorSubmissionObservation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int SubmissionId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public bool IsInternalOnly { get; set; }
    public string CreatedByRole { get; set; } = "AUDITOR_CXP"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual VendorPreInvoiceSubmission? Submission { get; set; }
}

public class VendorEvidenceType : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public bool IsMandatoryForPayment { get; set; } = true;
    public string AllowedExtensions { get; set; } = ".pdf,.jpg,.png";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
