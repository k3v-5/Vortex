using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class SatDownloadRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RequestSatId { get; set; } = string.Empty; 
    public string RequestType { get; set; } = "METADATA"; 
    public string Direction { get; set; } = "RECIBIDOS"; 
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public string IssuerRfc { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string Status { get; set; } = "EN_PROCESO"; 
    public int SatStatusCode { get; set; } = 1; 
    public string? SatStatusMessage { get; set; }
    public int PackagesCount { get; set; }
    public string? PackageIds { get; set; } 
    public string? StoragePath { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<SatMetadataRecord> MetadataRecords { get; set; } = new List<SatMetadataRecord>();
}

public class SatMetadataRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? DownloadRequestId { get; set; }
    public string Uuid { get; set; } = string.Empty; 
    public string IssuerRfc { get; set; } = string.Empty;
    public string IssuerName { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public string PacRfc { get; set; } = string.Empty;
    public DateTime IssueDateUtc { get; set; }
    public DateTime CertificationDateUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public string VoucherType { get; set; } = "I"; 
    public string SatStatus { get; set; } = "VIGENTE"; 
    public DateTime? CancellationDateUtc { get; set; }
    public string? CancellationStatus { get; set; } 
    public string Currency { get; set; } = "MXN";
    public string? Series { get; set; }
    public string? Folio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual SatDownloadRequest? DownloadRequest { get; set; }
}

public class SatBlacklistRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public string Rfc { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string ListType { get; set; } = "ART_69B_EFOS"; 
    public string TaxpayerSituation { get; set; } = "PRESUNTO"; 
    public string? OfficialNoticeNumberPresumed { get; set; }
    public DateTime? NoticeDatePresumedUtc { get; set; }
    public string? OfficialNoticeNumberDefinitive { get; set; }
    public DateTime? NoticeDateDefinitiveUtc { get; set; }
    public DateTime DofPublicationDateUtc { get; set; }
    public DateTime SatPortalPublicationDateUtc { get; set; }
    public string? DofPublicationUrl { get; set; }
    public string? LegalClearanceFileNumber { get; set; } 
    public bool IsActiveRisk { get; set; } = true; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FiscalReconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string Direction { get; set; } = "RECIBIDOS"; 
    public DateTime ExecutionDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "CONCLUIDA"; 

    public int TotalSatRecords { get; set; }
    public int TotalErpRecords { get; set; }
    public int MatchedRecordsCount { get; set; }
    public int DiscrepanciesCount { get; set; }
    public int CriticalRiskCount { get; set; } 
    public decimal TotalAmountSat { get; set; }
    public decimal TotalAmountErp { get; set; }
    public decimal NetDiscrepancyAmount { get; set; }

    public string OverallRiskLevel { get; set; } = "BAJO"; 
    public string? PolicyEvaluationRemarks { get; set; }
    public string? ExecutedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<FiscalReconciliationItem> Items { get; set; } = new List<FiscalReconciliationItem>();
}

public class FiscalReconciliationItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int FiscalReconciliationId { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public string IssuerRfc { get; set; } = string.Empty;
    public string IssuerName { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public string VoucherType { get; set; } = "I"; 

    public decimal SatAmount { get; set; }
    public decimal ErpAmount { get; set; }
    public decimal DifferenceAmount => Math.Abs(SatAmount - ErpAmount);

    public string SatStatus { get; set; } = "VIGENTE"; 
    public string ErpStatus { get; set; } = "VIGENTE"; 
    public DateTime? SatCancellationDateUtc { get; set; }

    public string DiscrepancyType { get; set; } = "CONCILIADO_OK";

    public string RiskLevel { get; set; } = "BAJO"; 
    public string? BlacklistSituation { get; set; } 
    public string RemediationRecommendation { get; set; } = "Ninguna acción requerida.";
    public bool IsResolved { get; set; }
    public string? ResolutionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual FiscalReconciliation? FiscalReconciliation { get; set; }
}

public class FiscalRiskAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TaxId { get; set; } = string.Empty; 
    public string BusinessName { get; set; } = string.Empty;
    public string RiskScore { get; set; } = "BAJO"; 
    public bool IsBlockedForOperations { get; set; }
    public string BlockingReason { get; set; } = string.Empty;
    public int TotalSatCancelledInvoicesActiveInErp { get; set; }
    public decimal FiscalExposureAmount { get; set; } 
    public string BlacklistStatus { get; set; } = "SIN_INCIDENCIA"; 
    public DateTime AuditDateUtc { get; set; } = DateTime.UtcNow;
    public string? AuditorNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
