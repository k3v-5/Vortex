using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum SubcontractorCarrierStatus
{
    Active = 1,
    Suspended = 2,
    Blacklisted = 3,
    PendingDocumentation = 4
}

public enum SubcontractorAgreementStatus
{
    Draft = 1,
    Authorized = 2,
    InTransit = 3,
    Delivered = 4,
    Billed = 5,
    Paid = 6,
    Cancelled = 7
}

public enum SubcontractorAdvanceStatus
{
    Requested = 1,
    Approved = 2,
    Dispersed = 3,
    Reconciled = 4,
    Cancelled = 5
}

public class SubcontractorCarrier : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string LegalName { get; set; } = string.Empty; 
    public string TradeName { get; set; } = string.Empty; 
    public string Rfc { get; set; } = string.Empty;
    public string TaxRegime { get; set; } = "601"; 
    public string PostalCode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string ExteriorNumber { get; set; } = string.Empty;
    public string? InteriorNumber { get; set; }
    public string Neighborhood { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = "MEX";
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SctPermitType { get; set; } = string.Empty; 
    public string SctPermitNumber { get; set; } = string.Empty;
    public decimal DefaultCommissionPercentage { get; set; } 
    public bool AllowsAdvances { get; set; } = true;
    public bool AllowsFuelVouchers { get; set; } = true;
    public SubcontractorCarrierStatus Status { get; set; } = SubcontractorCarrierStatus.Active;
    public string SecurityHashSha256 { get; set; } = string.Empty;

    public ICollection<SubcontractorBankAccount> BankAccounts { get; set; } = new List<SubcontractorBankAccount>();
    public ICollection<SubcontractorTripAgreement> TripAgreements { get; set; } = new List<SubcontractorTripAgreement>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SubcontractorBankAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int SubcontractorCarrierId { get; set; }
    public SubcontractorCarrier? Carrier { get; set; }
    public string BankName { get; set; } = string.Empty; 
    public string BankCode { get; set; } = string.Empty; 
    public string AccountNumber { get; set; } = string.Empty;
    public string Clabe { get; set; } = string.Empty; 
    public string Currency { get; set; } = "MXN";
    public string BeneficiaryName { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public bool IsDefault { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SubcontractorVehicleAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int SubcontractorCarrierId { get; set; }
    public SubcontractorCarrier? Carrier { get; set; }
    public int AssignmentOrderId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string UnitPlate { get; set; } = string.Empty;
    public string UnitYear { get; set; } = string.Empty;
    public string VehicleConfiguration { get; set; } = "T3S2"; 
    public string InsuranceCompany { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;
    public DateTime InsuranceExpirationUtc { get; set; }
    public string OperatorFullName { get; set; } = string.Empty;
    public string OperatorRfc { get; set; } = string.Empty;
    public string OperatorLicenseNumber { get; set; } = string.Empty;
    public string? Trailer1Plate { get; set; }
    public string? Trailer1Subtype { get; set; }
    public string? Trailer2Plate { get; set; }
    public string? Trailer2Subtype { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SubcontractorTripAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SubcontractorCarrierId { get; set; }
    public SubcontractorCarrier? Carrier { get; set; }
    public int OrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string RouteDescription { get; set; } = string.Empty;
    public decimal FreightSubtotal { get; set; }
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatAmount { get; set; }
    public decimal VatRetentionRate { get; set; } = 0.04m; 
    public decimal VatRetentionAmount { get; set; }
    public decimal TotalAgreedAmount { get; set; } 
    public decimal AdvancesPaidAmount { get; set; }
    public decimal PendingBalanceAmount => TotalAgreedAmount - AdvancesPaidAmount;
    public string Currency { get; set; } = "MXN";
    public SubcontractorAgreementStatus Status { get; set; } = SubcontractorAgreementStatus.Draft;
    public string? ProviderInvoiceUuid { get; set; } 
    public decimal? ProviderInvoiceAmount { get; set; }
    public bool IsReconciled { get; set; }
    public DateTime? ReconciledAtUtc { get; set; }
    public string? ReconciledByUser { get; set; }
    public string SecurityHashSha256 { get; set; } = string.Empty;

    public ICollection<SubcontractorTripAdvance> Advances { get; set; } = new List<SubcontractorTripAdvance>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SubcontractorTripAdvance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int SubcontractorTripAgreementId { get; set; }
    public SubcontractorTripAgreement? Agreement { get; set; }
    public decimal Amount { get; set; }
    public string Concept { get; set; } = "Anticipo de combustible y casetas";
    public string DisbursementMethod { get; set; } = "SPEI"; 
    public string BankReference { get; set; } = string.Empty;
    public SubcontractorAdvanceStatus Status { get; set; } = SubcontractorAdvanceStatus.Requested;
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string SecurityHashSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SubcontractorLogisticsTracking : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int SubcontractorCarrierId { get; set; }
    public int OrderId { get; set; }
    public string CheckpointLocation { get; set; } = string.Empty;
    public string EventDescription { get; set; } = string.Empty;
    public string SystemNotes { get; set; } = string.Empty;
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
