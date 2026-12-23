using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("PersonnelRequisitionLegacyExtensions", Schema = "Governance")]
public class PersonnelRequisitionLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PersonnelRequisitionId { get; set; }
    public PersonnelRequisition? PersonnelRequisition { get; set; }

    public int JobPositionTypeId { get; set; }
    public int DirectBossEmployeeId { get; set; }
    public int DurationMonths { get; set; }

    [MaxLength(500)]
    public string CandidateReason { get; set; } = string.Empty;

    public bool IsTemporary { get; set; }
    public bool IsFixedTerm { get; set; }
    public bool IsHonorarium { get; set; }
    public bool IsReplacement { get; set; }
    public bool IsPermanent { get; set; } = true;
    public bool IsNewlyCreated { get; set; }
    public bool IsCandidateHired { get; set; }
    public bool IsRequisitionCancelled { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("CfdiRetentionLegacyExtensions", Schema = "BillingCfdi")]
public class CfdiRetentionLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public long CfdiRetentionPaymentId { get; set; }
    public CfdiRetentionPayment? CfdiRetentionPayment { get; set; }

    public int ShareholderId { get; set; }

    [MaxLength(200)]
    public string ShareholderName { get; set; } = string.Empty;

    public bool FromCufin { get; set; }
    public DateTime? PdfGeneratedUtc { get; set; }

    [MaxLength(128)]
    public string PdfSha256 { get; set; } = string.Empty;

    public DateTime? CancelledAtUtc { get; set; }

    [MaxLength(100)]
    public string? CancelledBy { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("CfdiRetentionPaymentDetails", Schema = "BillingCfdi")]
public class CfdiRetentionPaymentDetail : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public long CfdiRetentionPaymentId { get; set; }
    public CfdiRetentionPayment? CfdiRetentionPayment { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal BaseAmount { get; set; }

    [MaxLength(10)]
    public string TaxTypeCode { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal WithheldAmount { get; set; }

    [MaxLength(10)]
    public string PaymentTypeCode { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("CfdiRetentionDividendComplements", Schema = "BillingCfdi")]
public class CfdiRetentionDividendComplement : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public long CfdiRetentionPaymentId { get; set; }
    public CfdiRetentionPayment? CfdiRetentionPayment { get; set; }

    [MaxLength(10)]
    public string DividendTypeCode { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MexicanWithheldIsrAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ForeignWithheldIsrAmount { get; set; }

    [MaxLength(30)]
    public string DistributionSocietyTypeCode { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal NationalCreditedIsrAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal NationalAccumulableDividendAmount { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("ReturnOrderLegacyExtensions", Schema = "SpecializedDispatch")]
public class ReturnOrderLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ReturnTripOrderId { get; set; }
    public ReturnTripOrder? ReturnTripOrder { get; set; }

    public int? TrackingObservationId { get; set; }
    public int? DestinationClientId { get; set; }

    [MaxLength(300)]
    public string DestinationAddress { get; set; } = string.Empty;

    [MaxLength(150)]
    public string DestinationAlias { get; set; } = string.Empty;

    public int ReturnTypeId { get; set; }
    public int ReturnDays { get; set; }

    [MaxLength(30)]
    public string ItemCategory { get; set; } = "0";

    public bool IsChargeable { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ReturnedQuantity { get; set; }

    public int? ReturnOrderId { get; set; }

    [MaxLength(150)]
    public string ReceiverName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string ReporterName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string ClientAddress { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal AgreementAmount { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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
