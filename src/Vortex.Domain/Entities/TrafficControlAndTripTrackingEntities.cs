using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("TripTrackingLogEntries", Schema = "TrafficAndTripTracking")]
public class TripTrackingLogEntry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TripFolio { get; set; } = string.Empty;

    public int AssignmentOrderId { get; set; }

    [Required]
    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string OperatorName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string CheckpointName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string EventType { get; set; } = "CHECKPOINT"; 

    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(10, 6)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(10, 6)")]
    public decimal? Longitude { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal OdometerKm { get; set; }

    [Column(TypeName = "decimal(6, 2)")]
    public decimal SpeedKmh { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal FuelLevelPercent { get; set; }

    [MaxLength(1000)]
    public string Comments { get; set; } = string.Empty;

    [MaxLength(30)]
    public string SeverityLevel { get; set; } = "NORMAL"; 

    [MaxLength(50)]
    public string ReportedBySource { get; set; } = "MONITOR_TRAFICO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("MasterTrafficMonitoringItems", Schema = "TrafficAndTripTracking")]
public class MasterTrafficMonitoringItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TripFolio { get; set; } = string.Empty;

    public int AssignmentOrderId { get; set; }

    [MaxLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string OriginCity { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DestinationCity { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [MaxLength(50)]
    public string TrailerCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string OperatorName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string OperatorPhone { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string CurrentStatus { get; set; } = "EN_TRANSITO"; 

    public DateTime DepartureTimeUtc { get; set; } = DateTime.UtcNow;

    public DateTime EtaUtc { get; set; } = DateTime.UtcNow.AddHours(12);

    public DateTime? ActualArrivalTimeUtc { get; set; }

    public int DelayMinutes { get; set; } = 0;

    public DateTime LastReportUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(250)]
    public string LastReportLocation { get; set; } = string.Empty;

    [Column(TypeName = "decimal(5, 2)")]
    public decimal ProgressPercent { get; set; } = 0m;

    public bool IsLoaded { get; set; } = true;

    public bool IsLate { get; set; } = false;

    public bool IsPanicTriggered { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TripReShipmentConfigurations", Schema = "TrafficAndTripTracking")]
public class TripReShipmentConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Folio { get; set; } = string.Empty;

    public int OriginalAssignmentOrderId { get; set; }

    [MaxLength(50)]
    public string OriginalTripFolio { get; set; } = string.Empty;

    public int? NewAssignmentOrderId { get; set; }

    [MaxLength(50)]
    public string? NewTripFolio { get; set; }

    [Required]
    [MaxLength(50)]
    public string OriginUnitCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string TargetUnitCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string TransferTerminal { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string TransferReason { get; set; } = "FALLA_MECANICA"; 

    [MaxLength(100)]
    public string AuthorizedBy { get; set; } = string.Empty;

    public DateTime ScheduledTransferUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedTransferUtc { get; set; }

    public int TransferredPalletsCount { get; set; } = 0;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal TransferredWeightTons { get; set; } = 0m;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "PROGRAMADO"; 

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TripOperationalAlerts", Schema = "TrafficAndTripTracking")]
public class TripOperationalAlert : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string AlertCode { get; set; } = string.Empty;

    [MaxLength(50)]
    public string TripFolio { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string AlertCategory { get; set; } = "RETRASO_VENTANA_CITA"; 

    [Required]
    [MaxLength(30)]
    public string AlertSeverity { get; set; } = "MEDIA"; 

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(250)]
    public string Location { get; set; } = string.Empty;

    public DateTime TriggeredAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? AcknowledgedAtUtc { get; set; }

    [MaxLength(100)]
    public string? AcknowledgedBy { get; set; }

    public DateTime? ResolvedAtUtc { get; set; }

    [MaxLength(100)]
    public string? ResolvedBy { get; set; }

    [MaxLength(1000)]
    public string? ResolutionNotes { get; set; }

    public bool IsResolved { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("FleetEquipmentPlacements", Schema = "TrafficAndTripTracking")]
public class FleetEquipmentPlacement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string PlacementFolio { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    [Required]
    [MaxLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    public int? OriginLocationId { get; set; }

    [MaxLength(150)]
    public string OriginLocationName { get; set; } = string.Empty;

    [MaxLength(150)]
    public string DestinationLocationName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [MaxLength(50)]
    public string TrailerCode { get; set; } = string.Empty;

    public DateTime PlacementDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime TargetLoadingDateUtc { get; set; } = DateTime.UtcNow.AddDays(1);

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "PROGRAMADO"; 

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TariffAmount { get; set; } = 0m;

    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TripProofOfDeliveryDocuments", Schema = "TrafficAndTripTracking")]
public class TripProofOfDeliveryDocument : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TripFolio { get; set; } = string.Empty;

    public int AssignmentOrderId { get; set; }

    [MaxLength(50)]
    public string WaybillFolio { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string DocumentType { get; set; } = "POD"; 

    [MaxLength(150)]
    public string ReceivedByName { get; set; } = string.Empty;

    public DateTime ReceivedDateUtc { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(500)]
    public string FileStorageUri { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; } = 0;

    public bool IsSignedPod { get; set; } = true;

    public bool HasStamp { get; set; } = true;

    [Required]
    [MaxLength(30)]
    public string ValidationStatus { get; set; } = "PENDIENTE_AUDITORIA"; 

    [MaxLength(100)]
    public string? AuditedBy { get; set; }

    public DateTime? AuditedAtUtc { get; set; }

    [MaxLength(500)]
    public string? AuditNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
