using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum CommercialAccountType
{
    Client = 1,
    Vendor = 2,
    Both = 3
}

public enum CommercialHomologationStatus
{
    Pending = 1,
    InReview = 2,
    Approved = 3,
    Rejected = 4
}

public enum PortalUserRole
{
    Admin = 1,
    Billing = 2,
    Logistics = 3,
    Finance = 4
}

public enum IncidentSeverity
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public enum CommercialIncidentStatus
{
    Open = 1,
    UnderReview = 2,
    Resolved = 3,
    Rejected = 4
}

public enum EvidenceType
{
    SignedPod = 1,
    ScaleTicket = 2,
    DeliveryPhoto = 3,
    CustomsClearance = 4,
    VendorInvoiceXml = 5
}

public class B2bCommercialAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string AccountCode { get; set; } = string.Empty;
    public string LegalBusinessName { get; set; } = string.Empty;
    public string CommercialTradeName { get; set; } = string.Empty;
    public string TaxIdRfc { get; set; } = string.Empty;
    public string FiscalRegimeCode { get; set; } = "601";
    public string PostalCode { get; set; } = string.Empty;
    public string FiscalAddress { get; set; } = string.Empty;
    public CommercialAccountType AccountType { get; set; } = CommercialAccountType.Client;
    public CommercialHomologationStatus HomologationStatus { get; set; } = CommercialHomologationStatus.Approved;
    public decimal CreditLimitAmount { get; set; }
    public int CreditDaysAllowed { get; set; } = 30;
    public decimal CurrentBalanceDue { get; set; }
    public bool IsCreditBlocked { get; set; }
    public string? CreditBlockReason { get; set; }
    public bool HasPortalAccessEnabled { get; set; } = true;
    public string PrimaryContactName { get; set; } = string.Empty;
    public string PrimaryEmail { get; set; } = string.Empty;
    public string PrimaryPhone { get; set; } = string.Empty;
    public string? DefaultCurrency { get; set; } = "MXN";
    public string? Notes { get; set; }

    public virtual ICollection<B2bPortalUserAccess> PortalUsers { get; set; } = new List<B2bPortalUserAccess>();
    public virtual ICollection<B2bDeliveryEvidence> DeliveryEvidences { get; set; } = new List<B2bDeliveryEvidence>();
    public virtual ICollection<B2bCommercialIncident> CommercialIncidents { get; set; } = new List<B2bCommercialIncident>();
    public virtual ICollection<B2bCommercialStatementItem> StatementItems { get; set; } = new List<B2bCommercialStatementItem>();
    public virtual B2bClientBillingRequirement? BillingRequirement { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class B2bPortalUserAccess : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CommercialAccountId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHashSha256 { get; set; } = string.Empty;
    public PortalUserRole UserRole { get; set; } = PortalUserRole.Billing;
    public bool IsActive { get; set; } = true;
    public bool IsMfaRequired { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }
    public string? AssignedExecutiveEmployeeName { get; set; }
    public string? PhoneNumber { get; set; }

    public virtual B2bCommercialAccount? CommercialAccount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class B2bDeliveryEvidence : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CommercialAccountId { get; set; }
    public string EvidenceFolio { get; set; } = string.Empty;
    public string ShippingOrderFolio { get; set; } = string.Empty;
    public string? InvoiceFolio { get; set; }
    public EvidenceType EvidenceType { get; set; } = EvidenceType.SignedPod;
    public string FileName { get; set; } = string.Empty;
    public string StorageUrl { get; set; } = string.Empty;
    public string FileSha256Hash { get; set; } = string.Empty;
    public DateTime DeliveryTimestampUtc { get; set; }
    public string ReceiverPersonName { get; set; } = string.Empty;
    public string? DeliveryLocationAddress { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsVerified { get; set; } = true;
    public string? VerifiedBy { get; set; }
    public string? Notes { get; set; }

    public virtual B2bCommercialAccount? CommercialAccount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class B2bCommercialIncident : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CommercialAccountId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string IncidentCategory { get; set; } = "SERVICIO";
    public IncidentSeverity Severity { get; set; } = IncidentSeverity.Medium;
    public CommercialIncidentStatus Status { get; set; } = CommercialIncidentStatus.Open;
    public string? AssociatedOrderOrInvoiceFolio { get; set; }
    public string ReportedBy { get; set; } = string.Empty;
    public string IncidentDescription { get; set; } = string.Empty;
    public string? AssignedRepresentativeName { get; set; }
    public string? ResolutionNotes { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public decimal? FinancialImpactAmount { get; set; }

    public virtual B2bCommercialAccount? CommercialAccount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class B2bClientBillingRequirement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CommercialAccountId { get; set; }
    public bool RequiresPurchaseOrderRef { get; set; } = true;
    public bool RequiresDeliveryProofPod { get; set; } = true;
    public bool RequiresXmlAddenda { get; set; }
    public string? AddendaIdentifier { get; set; }
    public string DefaultCfdiUsageCode { get; set; } = "G03";
    public string DefaultPaymentMethodCode { get; set; } = "PPD";
    public string DefaultPaymentTypeCode { get; set; } = "99";
    public bool RequiresAdvanceCopyByEmail { get; set; } = true;
    public string NotificationEmails { get; set; } = string.Empty;
    public string? SpecificBillingInstructions { get; set; }

    public virtual B2bCommercialAccount? CommercialAccount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class B2bCommercialStatementItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CommercialAccountId { get; set; }
    public string DocumentFolio { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "FACTURA"; 
    public DateTime IssueDateUtc { get; set; }
    public DateTime DueDateUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OutstandingBalance { get; set; }
    public string Currency { get; set; } = "MXN";
    public int DaysOverdue { get; set; }
    public string Status { get; set; } = "PENDIENTE"; 
    public string? UuidFiscal { get; set; }

    public virtual B2bCommercialAccount? CommercialAccount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class B2bCommercialLookupItem
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Description { get; set; }
}
