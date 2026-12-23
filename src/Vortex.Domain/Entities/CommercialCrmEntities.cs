using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CrmCompanyAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string TaxIdRfc { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string TradeName { get; set; } = string.Empty;
    public string IndustryGiro { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string MainPhoneNumber { get; set; } = string.Empty;
    public string MainEmail { get; set; } = string.Empty;
    public int? AssignedExecutiveId { get; set; }
    public string AccountStatus { get; set; } = "PROSPECT"; 
    public int CreditTermsDays { get; set; } = 30;
    public decimal CreditLimitAmount { get; set; } = 0m;
    public string OperationalNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CrmCompanyAddress : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CrmCompanyAccountId { get; set; }
    public string AddressType { get; set; } = "Fiscal"; 
    public string Street { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public bool IsPrimary { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CrmContactPerson : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CrmCompanyAccountId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string DecisionLevel { get; set; } = "INFLUENCER"; 
    public bool IsPrimaryContact { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CrmExecutiveAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string CorporateEmail { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal MonthlySalesQuota { get; set; } = 0m;
    public decimal CommissionPercentage { get; set; } = 1.5m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialFreightQuotation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string FolioNumber { get; set; } = string.Empty; 
    public int CrmCompanyAccountId { get; set; }
    public int? ExecutiveId { get; set; }
    public DateTime QuotationDate { get; set; } = DateTime.UtcNow;
    public DateTime ExpirationDate { get; set; } = DateTime.UtcNow.AddDays(15);
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public string VehicleConfiguration { get; set; } = "T3-S2"; 
    public bool IsHazMat { get; set; }
    public bool IsRefrigerated { get; set; }
    public bool RequiresCofepris { get; set; }

    public decimal BaseFreightCharge { get; set; }
    public decimal EstimatedDieselCost { get; set; }
    public decimal EstimatedTollsCost { get; set; }
    public decimal SpecialChargesAmount { get; set; }
    public decimal MarginPercentage { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal VatTaxRate { get; set; } = 0.16m;
    public decimal VatTaxAmount { get; set; }
    public decimal VatRetentionRate { get; set; } = 0.04m;
    public decimal VatRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string CurrencyCode { get; set; } = "MXN";
    public string QuotationStatus { get; set; } = "DRAFT"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? LegalTermsConditions { get; set; }
    public string? AuditTokenHash { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialQuotationItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CommercialFreightQuotationId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1m;
    public string UnitOfMeasure { get; set; } = "VIAJE";
    public decimal UnitPrice { get; set; }
    public decimal TotalLineAmount { get; set; }
    public bool IsTaxable { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialSalesAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty; 
    public int CrmCompanyAccountId { get; set; }
    public string AgreementTitle { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public decimal AgreedFreightRate { get; set; }
    public string RateType { get; set; } = "PER_TRIP"; 
    public bool RequiresCofeprisValidation { get; set; }
    public string? CofeprisSector { get; set; } 
    public string? SanitaryRegistrationNumber { get; set; }
    public string AgreementStatus { get; set; } = "DRAFT"; 
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? ApprovalComments { get; set; }
    public string? SecurityTokenSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CrmActivitySchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CrmCompanyAccountId { get; set; }
    public int? ExecutiveId { get; set; }
    public string ActivityType { get; set; } = "MEETING"; 
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }
    public string ActivityStatus { get; set; } = "SCHEDULED"; 
    public string? OutcomeNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
