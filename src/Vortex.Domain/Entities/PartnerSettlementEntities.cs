using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class SpecializedPartnerSettlement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int PartnerId { get; set; }
    public string PartnerName { get; set; } = string.Empty;
    public string PartnerRfc { get; set; } = string.Empty;
    public int TractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public DateTime PeriodStartUtc { get; set; }
    public DateTime PeriodEndUtc { get; set; }

    public decimal TotalFreightRevenue { get; set; }
    public decimal FuelDeductionsAmount { get; set; }
    public decimal TollDeductionsAmount { get; set; }
    public decimal MaintenanceDeductionsAmount { get; set; }
    public decimal OtherExpensesAmount { get; set; }
    public decimal ManagementFeePercentage { get; set; }
    public decimal ManagementFeeAmount { get; set; }
    public decimal NetPayableAmount { get; set; }

    public string SettlementStatus { get; set; } = "BORRADOR"; 
    public bool IsAuthorized { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public string? DeauthorizedBy { get; set; }
    public DateTime? DeauthorizedAtUtc { get; set; }
    public string? DeauthorizationReason { get; set; }

    public string AuditDigestSha256 { get; set; } = string.Empty;
    public string VoucherToken { get; set; } = string.Empty;
    public int? TreasuryLayoutBatchId { get; set; }
    public string? BankDisbursementFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<SpecializedPartnerTripItem> TripDetails { get; set; } = new List<SpecializedPartnerTripItem>();
    public virtual ICollection<SpecializedPartnerExpenseItem> DeductibleExpenses { get; set; } = new List<SpecializedPartnerExpenseItem>();
}

public class SpecializedPartnerTripItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SpecializedPartnerSettlementId { get; set; }
    public virtual SpecializedPartnerSettlement? PartnerSettlement { get; set; }

    public int TripAssignmentId { get; set; }
    public string WaybillNumber { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateTime TripCompletedDateUtc { get; set; }
    public decimal TotalDistanceKm { get; set; }

    public decimal FreightAmount { get; set; }
    public decimal FuelExpenseAmount { get; set; }
    public decimal TollExpenseAmount { get; set; }
    public decimal OperatorWageAmount { get; set; }
    public decimal NetContributionAmount { get; set; }

    public bool IsExcludedFromSettlement { get; set; }
    public string? ExclusionReason { get; set; }
    public string? ExcludedBy { get; set; }
    public DateTime? ExcludedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SpecializedPartnerExpenseItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SpecializedPartnerSettlementId { get; set; }
    public virtual SpecializedPartnerSettlement? PartnerSettlement { get; set; }

    public string ExpenseConceptCode { get; set; } = string.Empty; 
    public string ConceptDescription { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }
    public string DeductionType { get; set; } = "CARGO"; 
    public string? ReceiptFolio { get; set; }
    public string? InvoiceUuid { get; set; }
    public bool IsAuthorized { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AllyCarrierSettlement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int AllyCarrierId { get; set; }
    public string CarrierName { get; set; } = string.Empty;
    public string CarrierRfc { get; set; } = string.Empty;
    public DateTime PeriodStartUtc { get; set; }
    public DateTime PeriodEndUtc { get; set; }

    public int TotalTripsCompleted { get; set; }
    public decimal TotalAgreedFreight { get; set; }
    public decimal RetentionTaxPercentage { get; set; } = 4.0m; 
    public decimal RetentionTaxAmount { get; set; }
    public decimal AdvanceDeductionsAmount { get; set; }
    public decimal ManeuverExpensesAmount { get; set; }
    public decimal NetDisbursementAmount { get; set; }

    public string SettlementStatus { get; set; } = "PENDIENTE"; 
    public bool IsAuthorized { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? ApprovalToken { get; set; }
    public bool BankBatchDispersed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardMovementSettlement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int YardFacilityId { get; set; }
    public string YardFacilityName { get; set; } = string.Empty;
    public DateTime MovementDateUtc { get; set; }

    public string TractorCode { get; set; } = string.Empty;
    public string TrailerCode { get; set; } = string.Empty;
    public string MovementTypeCode { get; set; } = string.Empty; 
    public int ShunterOperatorId { get; set; }
    public string ShunterOperatorName { get; set; } = string.Empty;

    public decimal RatePerMovement { get; set; }
    public int MovementsCount { get; set; } = 1;
    public decimal TotalAmountPayable { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public string SettlementStatus { get; set; } = "PAGADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TieDownCrewSettlement : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int CrewLeaderId { get; set; }
    public string CrewLeaderName { get; set; } = string.Empty;
    public DateTime ServiceDateUtc { get; set; }

    public string TractorCode { get; set; } = string.Empty;
    public string TrailerCode { get; set; } = string.Empty;
    public string WaybillNumber { get; set; } = string.Empty;
    public string TieDownType { get; set; } = "ESTANDAR"; 
    public decimal RateAmount { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public string SettlementStatus { get; set; } = "PAGADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PartnerSettlementAuditLog : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SpecializedPartnerSettlementId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty; 
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string Comments { get; set; } = string.Empty;
    public string IntegrityHash { get; set; } = string.Empty;
    public string DigitalSeal { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
