using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CustomerPortalAccount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginUtc { get; set; }
    public string AllowedModules { get; set; } = "TRACKING,POD,INVOICES,ALERTS";
    public bool RestrictToOwnBranches { get; set; } = true;
    public string AllowedBranchCodes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightShipmentTracking : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string ShipmentFolio { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public string CurrentStatus { get; set; } = "EN_TRANSITO"; 
    public string VehicleUnitEconomic { get; set; } = string.Empty;
    public string TrailerEconomic { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public DateTime ScheduledPickupUtc { get; set; }
    public DateTime? ActualPickupUtc { get; set; }
    public DateTime EstimatedDeliveryUtc { get; set; }
    public DateTime? ActualDeliveryUtc { get; set; }
    public decimal TotalDistanceKm { get; set; }
    public decimal ProgressPercent { get; set; }
    public decimal? LastKnownLatitude { get; set; }
    public decimal? LastKnownLongitude { get; set; }
    public decimal? CurrentTemperatureCelsius { get; set; }
    public bool IsHazmat { get; set; }
    public bool IsTemperatureControlled { get; set; }
    public string DestinationAddress { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GpsAssetPosition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string VehicleUnitEconomic { get; set; } = string.Empty;
    public string TrailerEconomic { get; set; } = string.Empty;
    public int? ShipmentId { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal SpeedKmh { get; set; }
    public decimal HeadingDegrees { get; set; }
    public DateTime TimestampUtc { get; set; }
    public int BatteryPercent { get; set; } = 100;
    public bool IgnitionOn { get; set; } = true;
    public string NearestLocationName { get; set; } = string.Empty;
    public string GeocodedAddress { get; set; } = string.Empty;
    public string TelematicsProvider { get; set; } = "AVL_TRANSTEK"; 
    public decimal? TemperatureSensorsAvg { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightCheckpointEvent : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int ShipmentId { get; set; }
    public string ShipmentFolio { get; set; } = string.Empty;
    public string EventCode { get; set; } = string.Empty; 
    public string EventDescription { get; set; } = string.Empty;
    public DateTime EventTimeUtc { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string RecordedBy { get; set; } = "OPERADOR";
    public bool IsDeviation { get; set; }
    public string Comments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DeliveryProofEvidence : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int ShipmentId { get; set; }
    public string ShipmentFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string DocumentType { get; set; } = "POD_FIRMADO"; 
    public string OriginalFileName { get; set; } = string.Empty;
    public string StorageRelativePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileSha256Hash { get; set; } = string.Empty;
    public string ReceivedByPersonName { get; set; } = string.Empty;
    public string ReceiverComments { get; set; } = string.Empty;
    public DateTime EvidenceCapturedUtc { get; set; }
    public bool IsValidatedByAudit { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SuatSecurityAlert : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int ShipmentId { get; set; }
    public string ShipmentFolio { get; set; } = string.Empty;
    public string VehicleUnitEconomic { get; set; } = string.Empty;
    public string AlertType { get; set; } = "DESVIO_GEOCERCA"; 
    public string Severity { get; set; } = "ALTA"; 
    public DateTime TriggeredAtUtc { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string LocationDescription { get; set; } = string.Empty;
    public bool IsResolved { get; set; } = false;
    public DateTime? ResolvedAtUtc { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;
    public string ResolvedBy { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerAccountStatementItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal BalancePending { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "PENDIENTE"; 
    public int OverdueDays { get; set; } = 0;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerPaymentReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CustomerId { get; set; }
    public string PaymentFolio { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public string PaymentMethodSat { get; set; } = "03"; 
    public string BankName { get; set; } = string.Empty;
    public string TransactionReference { get; set; } = string.Empty;
    public string AssociatedInvoices { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerGeofenceLocation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int CustomerId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string LocationType { get; set; } = "PLANTA_ORIGEN"; 
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal RadiusMeters { get; set; } = 500;
    public string FullAddress { get; set; } = string.Empty;
    public bool NotifyOnEntry { get; set; } = true;
    public bool NotifyOnExit { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerPortalAuditSession : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int PortalAccountId { get; set; }
    public int CustomerId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string ActionType { get; set; } = "CONSULTA_RASTREO"; 
    public string ResourceAccessed { get; set; } = string.Empty;
    public string ClientIpAddress { get; set; } = "127.0.0.1";
    public string UserAgent { get; set; } = string.Empty;
    public DateTime SessionTimestampUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
