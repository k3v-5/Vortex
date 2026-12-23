using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("TrafficExpenseUserAuthorizationExtensions", Schema = "TripAdvances")]
public class TrafficExpenseUserAuthorizationExtension : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TrafficExpenseAuthorizationRecordId { get; set; }

    [MaxLength(30)]
    public string AuthorizationToken { get; set; } = string.Empty;

    public DateTime? DepositDateUtc { get; set; }

    [MaxLength(100)]
    public string DepositFolio { get; set; } = string.Empty;

    public int? LayoutNumber { get; set; }
    public bool IsTravelConcept { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("SettlementModificationAuthorizationRequests", Schema = "Settlements")]
public class SettlementModificationAuthorizationRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SettlementId { get; set; }
    public int OperatorId { get; set; }

    [MaxLength(200)]
    public string OperatorFullName { get; set; } = string.Empty;

    public int ConceptId { get; set; }

    [MaxLength(200)]
    public string ConceptDescription { get; set; } = string.Empty;

    public bool IsSelected { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal ModifiedAmount { get; set; }

    [MaxLength(300)]
    public string Comments { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Status { get; set; } = "PENDIENTE";

    public int? AuthorizedByUserId { get; set; }

    [MaxLength(100)]
    public string? AuthorizedByUserName { get; set; }

    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("PartnerSettlementAuthorizationRecords", Schema = "Treasury")]
public class PartnerSettlementAuthorizationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BaseId { get; set; }

    [MaxLength(100)]
    public string BaseName { get; set; } = string.Empty;

    public int PartnerId { get; set; }

    [MaxLength(200)]
    public string PartnerName { get; set; } = string.Empty;

    public DateTime SettlementDateUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(30)]
    public string Status { get; set; } = "PENDIENTE";

    public decimal PartnerBalance { get; set; }

    [MaxLength(300)]
    public string Concept { get; set; } = string.Empty;

    [MaxLength(500)]
    public string TripBitacoras { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? AuthorizedBy { get; set; }

    public DateTime? AuthorizedAtUtc { get; set; }

    [MaxLength(100)]
    public string? DeauthorizedBy { get; set; }

    public DateTime? DeauthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TripBitacoraPrintableItems", Schema = "Operations")]
public class TripBitacoraPrintableItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AssignmentOrderId { get; set; }

    [MaxLength(50)]
    public string BitacoraFolio { get; set; } = string.Empty;

    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [MaxLength(200)]
    public string OperatorName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string HelperName { get; set; } = string.Empty;

    public DateTime? TripStartDateUtc { get; set; }
    public DateTime? TripEndDateUtc { get; set; }
    public decimal DieselLiters { get; set; }

    [MaxLength(40)]
    public string ItemCategory { get; set; } = "TRAMO";

    public int SequenceOrder { get; set; }

    [MaxLength(250)]
    public string RouteOrConcept { get; set; } = string.Empty;

    [MaxLength(30)]
    public string MovementType { get; set; } = string.Empty;

    [MaxLength(30)]
    public string MovementTypeCode { get; set; } = string.Empty;

    public decimal Kilometers { get; set; }
    public decimal Amount { get; set; }

    [MaxLength(30)]
    public string ItemStatus { get; set; } = "ACTIVO";

    [MaxLength(200)]
    public string ServiceOrderCustomer { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
