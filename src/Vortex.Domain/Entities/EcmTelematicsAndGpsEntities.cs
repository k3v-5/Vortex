using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class EcmDownloadAuditRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string DownloadFolio { get; set; } = string.Empty;
    public DateTime DownloadDateUtc { get; set; } = DateTime.UtcNow;
    public string EngineBrand { get; set; } = "CUMMINS_INSITE"; 

    public decimal EcmOdometrosKm { get; set; }
    public decimal GpsOdometrosKm { get; set; }
    public decimal EngineTotalHours { get; set; }
    public decimal IdleHours { get; set; }
    public decimal TotalFuelConsumedLiters { get; set; }
    public decimal IdleFuelConsumedLiters { get; set; }
    public decimal FuelPumpDispensedLiters { get; set; }

    public decimal OdometerDeviationPercentage { get; set; }
    public decimal FuelEfficiencyKmPerLiter { get; set; }
    public decimal AllowedTolerancePercentage { get; set; } = 3.5m;
    public decimal ExcessFuelConsumedLiters { get; set; }
    public decimal UnitCostPerLiter { get; set; } = 24.50m;
    public decimal DeductionAmountToDriver { get; set; }

    public string AuditStatus { get; set; } = "PendingReview"; 
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }

    public decimal ExtractionCost { get; set; }
    public string ExtractionCostStatus { get; set; } = "PendingAuth"; 
    public string? Notes { get; set; }

    public List<EcmCriticalEngineEvent> Events { get; set; } = new();
    public List<EcmDownloadAttachment> Attachments { get; set; } = new();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EcmCriticalEngineEvent : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public int? DownloadRecordId { get; set; }

    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string EventType { get; set; } = "HardBraking"; 
    public decimal MetricValue { get; set; }
    public string MetricUnit { get; set; } = "km/h"; 
    public decimal ThresholdLimit { get; set; }
    public int DurationSeconds { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string GeographicReference { get; set; } = string.Empty;
    public string Severity { get; set; } = "Medium"; 

    public bool IsResolved { get; set; } = false;
    public string? ResolutionComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GpsExternalDeviceHardware : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string ProviderName { get; set; } = "SAMSARA"; 
    public string DeviceType { get; set; } = "TractorModem"; 
    public string SerialNumber { get; set; } = string.Empty;
    public string Imei { get; set; } = string.Empty;
    public string SimCardIccid { get; set; } = string.Empty;
    public string Carrier { get; set; } = "Telcel";
    public string? PhoneNumber { get; set; }

    public DateTime InstallationDateUtc { get; set; } = DateTime.UtcNow;
    public decimal MonthlyServiceCost { get; set; }
    public string HardwareStatus { get; set; } = "Active"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GpsDeviceReplacementRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int OriginalHardwareId { get; set; }
    public string ReplacementFolio { get; set; } = string.Empty;

    public string FailureReason { get; set; } = "AccidentDamage"; 
    public DateTime IncidentDateUtc { get; set; } = DateTime.UtcNow;
    public decimal EstimatedReplacementCost { get; set; }

    public bool ChargeToDriver { get; set; } = false;
    public int? ResponsibleDriverId { get; set; }
    public string? ResponsibleDriverFullName { get; set; }
    public string WorkshopDiagnosisNotes { get; set; } = string.Empty;

    public string ApprovalStatus { get; set; } = "PendingReview"; 
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? SecurityHmacToken { get; set; }

    public string? NewSerialNumber { get; set; }
    public string? NewImei { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EcmDownloadAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DownloadRecordId { get; set; }
    public string DocumentType { get; set; } = "DDEC_Report"; 
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = ".pdf";
    public long SizeBytes { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public string UploadedBy { get; set; } = "SYSTEM";
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TelemetryEcmAuditLog : Entity<int>
{
    public int CompanyId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = "SYSTEM";
    public DateTime PerformedAtUtc { get; set; } = DateTime.UtcNow;
    public string Details { get; set; } = string.Empty;
    public string IpAddress { get; set; } = "127.0.0.1";
}
