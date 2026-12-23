using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class WarrantyClaimLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ClaimKind { get; set; } = "PRODUCT";
    public int? FleetWarrantyClaimId { get; set; }
    public int? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int? UnitId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public int? ServiceOrderId { get; set; }
    public int? AgencyDealerId { get; set; }
    public string AgencyDealerName { get; set; } = string.Empty;
    public int? WarrantyVendorId { get; set; }
    public string WarrantyVendorName { get; set; } = string.Empty;
    public int? WarrantyFamilyId { get; set; }
    public string WarrantyFamilyName { get; set; } = string.Empty;
    public int? WarrantyTypeId { get; set; }
    public string WarrantyTypeName { get; set; } = string.Empty;
    public string FailureType { get; set; } = string.Empty;
    public int MileageKm { get; set; }
    public int? WarrantyMaxMileageKm { get; set; }
    public DateTime ClaimDateUtc { get; set; } = DateTime.UtcNow;
    public string Diagnosis { get; set; } = string.Empty;
    public string Resolution { get; set; } = string.Empty;
    public decimal RecoveredAmountMxn { get; set; }
    public string Status { get; set; } = "REGISTRADA";

    public ICollection<WarrantyClaimLegacyPartItem> PartItems { get; set; } = new List<WarrantyClaimLegacyPartItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WarrantyClaimLegacyPartItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WarrantyClaimLegacyExtensionId { get; set; }
    public WarrantyClaimLegacyExtension? WarrantyClaim { get; set; }

    public int ArticleId { get; set; }
    public string ArticleDescription { get; set; } = string.Empty;
    public int? UnitId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardExpenseConceptCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public string ConceptType { get; set; } = "GASTO";
    public bool IsIncome { get; set; }
    public string? AccountingAccountCode { get; set; }
    public bool IsOperatorAccountingAccount { get; set; }
    public int? OperatorAccountTypeId { get; set; }
    public string? OperatorAccountTypeName { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PettyCashExpenseCategoryLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PettyCashExpenseCategoryId { get; set; }
    public string? AccountingConceptName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseConceptCapCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal MaxSingleAmountMxn { get; set; }
    public decimal DailyOrPeriodConceptCapMxn { get; set; }
    public bool RequiresTripAssignment { get; set; } = true;
    public bool RequiresOperatorCharge { get; set; }
    public bool AllowsChargeToOperatorToggle { get; set; } = true;
    public bool AllowsArticulatedTeamSplit { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelExpenseProofLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TravelExpenseProofId { get; set; }
    public int OperatorId { get; set; }
    public int? AssignmentOrderId { get; set; }
    public string? TripBitacoraFolio { get; set; }
    public bool IsWithoutBitacoraAuthorized { get; set; }
    public bool ChargeToOperator { get; set; }
    public bool IsArticulatedTeamExpense { get; set; }
    public int? TeamPartnerOperatorId { get; set; }
    public string LegacyStatus { get; set; } = "PENDIENTE";
    public decimal PaidAmountMxn { get; set; }
    public string? PaymentFrequency { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
