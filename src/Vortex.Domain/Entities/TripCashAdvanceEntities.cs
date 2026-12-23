using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TripCashAdvanceDisbursement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AdvanceNumber { get; set; } = string.Empty; 
    public int AssignmentOrderId { get; set; } 
    public string TripReference { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int? SecondaryOperatorId { get; set; }
    public string? SecondaryOperatorName { get; set; }

    public int ConceptId { get; set; }
    public string ConceptName { get; set; } = "ANTICIPO_GASTOS_VIAJE";
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public string DisbursementMethod { get; set; } = "SPEI"; 
    public string RecipientAccount { get; set; } = string.Empty;
    public string RecipientBank { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE"; 

    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public int? TreasuryDisbursementBatchId { get; set; }
    public string? BankReference { get; set; }
    public DateTime? BankDisbursedAtUtc { get; set; }
    public string? VoucherToken { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TreasuryDisbursementBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty; 
    public string BankCode { get; set; } = "BBVA"; 
    public string OriginAccountNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int ItemCount { get; set; }
    public string Status { get; set; } = "GENERADO"; 

    public string GenerationToken { get; set; } = string.Empty;
    public string GeneratedBy { get; set; } = "TESORERIA";
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; set; }
    public string? BankResponseFolio { get; set; }
    public string? LayoutPayload { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorSubcontractorAdvance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AdvanceNumber { get; set; } = string.Empty; 
    public int VendorId { get; set; }
    public string VendorBusinessName { get; set; } = string.Empty;
    public int? AssignmentOrderId { get; set; }
    public string? TripFolio { get; set; }

    public string BankName { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public string Clabe { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public string AuthorizationStatus { get; set; } = "PENDIENTE"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizationToken { get; set; }
    public string? RejectionReason { get; set; }
    public string? BankDisbursementReference { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TeamDriverAdvanceSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string SettlementNumber { get; set; } = string.Empty; 
    public int AssignmentOrderId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public int ConceptId { get; set; }
    public string ConceptName { get; set; } = "ANTICIPO_TEAM";

    public int PrimaryDriverId { get; set; }
    public string PrimaryDriverName { get; set; } = string.Empty;
    public int SecondaryDriverId { get; set; }
    public string SecondaryDriverName { get; set; } = string.Empty;

    public decimal TotalAdvanceAmount { get; set; }
    public decimal PrimaryDriverSplitPercentage { get; set; } = 50.0m;
    public decimal SecondaryDriverSplitPercentage { get; set; } = 50.0m;
    public decimal PrimaryDriverDeductionAmount { get; set; }
    public decimal SecondaryDriverDeductionAmount { get; set; }

    public string Status { get; set; } = "PENDIENTE"; 
    public DateTime? SettledAtUtc { get; set; }
    public string? SettledBy { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RouteFixedCashAdvancePolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string PolicyCode { get; set; } = string.Empty; 
    public int RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;

    public int? VehicleTypeId { get; set; }
    public string VehicleTypeName { get; set; } = "TRACTOCAMION";
    public string CargoType { get; set; } = "GENERAL"; 
    public decimal FixedAdvanceAmount { get; set; }
    public decimal MaxAdvanceAllowed { get; set; }
    public string Currency { get; set; } = "MXN";
    public bool IsActive { get; set; } = true;

    public int ExpenseConceptId { get; set; }
    public bool LoadedCondition { get; set; }
    public bool EmptyCondition { get; set; }
    public string AppliesTo { get; set; } = "AMBOS";
    public string CalculationBasis { get; set; } = "POR_VIAJE";
    public int? DistributorId { get; set; }
    public int? RequesterId { get; set; }
    public int? LocationId { get; set; }
    public bool IsAuthorized { get; set; }
    public int? AuthorizerUserId { get; set; }

    public DateTime EffectiveStartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EffectiveEndDate { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CashAdvanceAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string EntityName { get; set; } = string.Empty; 
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty; 
    public string Details { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "SYSTEM";
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
