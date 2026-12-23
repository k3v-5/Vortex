using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum EdiBatchStatus
{
    Received = 1,
    ProcessedOk = 2,
    ProcessedWithErrors = 3,
    Rejected = 4
}

public enum EdiTransactionType
{
    Edi204MotorCarrierLoadTender = 204,
    Edi214ShipmentStatusMessage = 214,
    Edi210FreightInvoice = 210,
    Edi990ResponseToLoadTender = 990,
    SoisInterchangeFile = 900
}

public enum FreightOrderPlanStatus
{
    Draft = 1,
    InExecution = 2,
    Completed = 3,
    Cancelled = 4
}

public enum AdditionalChargeStatus
{
    Requested = 1,
    Approved = 2,
    Rejected = 3,
    Invoiced = 4
}

public class EdiTransactionBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string BatchFolio { get; set; } = string.Empty;
    public string TradingPartnerCode { get; set; } = string.Empty;
    public string TradingPartnerName { get; set; } = string.Empty;
    public EdiTransactionType TransactionType { get; set; } = EdiTransactionType.Edi204MotorCarrierLoadTender;
    public string OriginalFileName { get; set; } = string.Empty;
    public string StorageUrl { get; set; } = string.Empty;
    public string FileSha256Checksum { get; set; } = string.Empty;
    public int TotalRecordsCount { get; set; }
    public int SuccessfulOrdersGeneratedCount { get; set; }
    public int ErrorRecordsCount { get; set; }
    public EdiBatchStatus Status { get; set; } = EdiBatchStatus.Received;
    public string? ProcessingSummary { get; set; }
    public DateTime IngestionTimestampUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<EdiTransactionError> ErrorRecords { get; set; } = new List<EdiTransactionError>();
}

public class EdiTransactionError : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int EdiBatchId { get; set; }
    public int RecordLineNumber { get; set; }
    public string SegmentIdentifier { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
    public string ErrorDescription { get; set; } = string.Empty;
    public string? RawSegmentContent { get; set; }
    public bool IsResolved { get; set; }
    public string? ResolutionNotes { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual EdiTransactionBatch? Batch { get; set; }
}

public class FreightOrderPlanHeader : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string PlanFolio { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public int CommercialAccountId { get; set; }
    public string CommercialAccountName { get; set; } = string.Empty;
    public string OriginHubName { get; set; } = string.Empty;
    public string DestinationHubName { get; set; } = string.Empty;
    public DateTime ProgrammedStartDateUtc { get; set; }
    public DateTime ProgrammedEndDateUtc { get; set; }
    public int TotalTargetShipments { get; set; }
    public int GeneratedOrdersCount { get; set; }
    public decimal EstimatedTotalWeightTons { get; set; }
    public decimal EstimatedTotalFreightRevenue { get; set; }
    public FreightOrderPlanStatus Status { get; set; } = FreightOrderPlanStatus.Draft;
    public string? SpecialOperatingInstructions { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<FreightOrderPlanItem> Items { get; set; } = new List<FreightOrderPlanItem>();
}

public class FreightOrderPlanItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int PlanHeaderId { get; set; }
    public int SequenceOrder { get; set; }
    public string ProductDescription { get; set; } = string.Empty;
    public string ProductSkuCode { get; set; } = string.Empty;
    public decimal CargoWeightKg { get; set; }
    public int PackageCount { get; set; }
    public string PackagingType { get; set; } = "TARIMA";
    public DateTime RequiredDeliveryAppointmentUtc { get; set; }
    public string CustomerPurchaseOrderNumber { get; set; } = string.Empty;
    public string? GeneratedFreightOrderFolio { get; set; }
    public bool IsOrderGenerated { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual FreightOrderPlanHeader? PlanHeader { get; set; }
}

public class FreightOrderAdditionalChargeRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string Folio { get; set; } = string.Empty;
    public string FreightOrderFolio { get; set; } = string.Empty;
    public int CommercialAccountId { get; set; }
    public string CommercialAccountName { get; set; } = string.Empty;
    public string ChargeConceptCode { get; set; } = string.Empty;
    public string ChargeConceptName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string JustificationReason { get; set; } = string.Empty;
    public string RequestedBy { get; set; } = string.Empty;
    public AdditionalChargeStatus Status { get; set; } = AdditionalChargeStatus.Requested;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? ManagerComments { get; set; }
    public string? GeneratedInvoiceFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderDispatchAuditItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string FreightOrderFolio { get; set; } = string.Empty;
    public string AuditCategory { get; set; } = "SIN_ORDEN_COMPRA";
    public int CommercialAccountId { get; set; }
    public string CommercialAccountName { get; set; } = string.Empty;
    public string DispatchTractorUnitNumber { get; set; } = string.Empty;
    public string OperatorFullName { get; set; } = string.Empty;
    public decimal FreightTotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public DateTime DispatchTimestampUtc { get; set; } = DateTime.UtcNow;
    public string RiskLevel { get; set; } = "ALTO";
    public string DetectionFindings { get; set; } = string.Empty;
    public bool IsRegularized { get; set; }
    public string? RegularizationNotes { get; set; }
    public DateTime? RegularizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AdvancedFreightOrderLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; } = 1;
    public string Category { get; set; } = string.Empty;
    public string LookupCode { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? SecondaryDescription { get; set; }
    public decimal? NumericParameter { get; set; }
    public bool IsActive { get; set; } = true;
}
