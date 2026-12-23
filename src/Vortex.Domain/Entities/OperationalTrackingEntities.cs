using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum OperationalTripStatus
{
    PROGRAMADO,
    EN_TRANSITO,
    CARGANDO,
    DESCARGANDO,
    DETENIDO,
    FINALIZADO,
    TRUNCADO
}

public enum CheckpointEventType
{
    SALIDA_ORIGEN,
    CHECKPOINT_RUTA,
    CARGANDO,
    DESCARGANDO,
    PARADA_COMBUSTIBLE,
    PARADA_DESCANSO,
    PARADA_REVISION_MECANICA,
    LLEGADA_DESTINO,
    FIN_RUTA,
    INCIDENCIA_OPERATIVA,
    DESVIO_RUTA,
    RUTA_TRUNCADA
}

public enum TrackingObservationSeverity
{
    INFO,
    ADVERTENCIA,
    CRITICO
}

public class TripLog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int TractorUnitId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public int? TrailerUnitId { get; set; }
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;

    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public decimal RouteDistanceKm { get; set; }

    public DateTime ScheduledDepartureUtc { get; set; }
    public DateTime? ActualDepartureUtc { get; set; }
    public DateTime ScheduledArrivalUtc { get; set; }
    public DateTime? ActualArrivalUtc { get; set; }

    public OperationalTripStatus CurrentStatus { get; set; } = OperationalTripStatus.PROGRAMADO;
    public string CurrentLocationName { get; set; } = string.Empty;
    public decimal? LastLatitude { get; set; }
    public decimal? LastLongitude { get; set; }

    public int InitialOdometer { get; set; }
    public int CurrentOdometer { get; set; }
    public int? FinalOdometer { get; set; }

    public bool IsRefrigerated { get; set; }
    public decimal? TargetTemperatureCelsius { get; set; }
    public decimal? CurrentTemperatureCelsius { get; set; }
    public decimal? ThermoFuelLevelPercent { get; set; }
    public string ThermoStatusAlarmCode { get; set; } = string.Empty;

    public bool IsLoadingCompleted { get; set; }
    public bool IsUnloadingCompleted { get; set; }
    public bool IsRouteFinished { get; set; }
    public DateTime? RouteFinishedAtUtc { get; set; }
    public string RouteFinishedBy { get; set; } = string.Empty;

    public bool IsTruncated { get; set; }
    public string TruncatedReason { get; set; } = string.Empty;
    public DateTime? TruncatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual ICollection<TripLogCheckpoint> Checkpoints { get; set; } = new List<TripLogCheckpoint>();
    public virtual ICollection<TripLogObservation> Observations { get; set; } = new List<TripLogObservation>();
    public virtual ICollection<TripRouteDeviation> RouteDeviations { get; set; } = new List<TripRouteDeviation>();
    public virtual ICollection<TripTemperatureReading> TemperatureReadings { get; set; } = new List<TripTemperatureReading>();
}

public class TripLogCheckpoint
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripLogId { get; set; }
    public CheckpointEventType EventType { get; set; }
    public string EventDescription { get; set; } = string.Empty;

    public string LocationName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public int Odometer { get; set; }
    public DateTime EventTimestampUtc { get; set; }

    public decimal? TemperatureCelsius { get; set; }
    public decimal? ThermoFuelLevelPercent { get; set; }
    public string ThermoAlarmCode { get; set; } = string.Empty;

    public string StatusIndicator { get; set; } = "OK"; 
    public string Notes { get; set; } = string.Empty;
    public string ReportedBy { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual TripLog? TripLog { get; set; }
}

public class TripLogObservation
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripLogId { get; set; }
    public string Category { get; set; } = "TRAFICO"; 
    public TrackingObservationSeverity Severity { get; set; } = TrackingObservationSeverity.INFO;
    public string Title { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;

    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;
    public string RecordedBy { get; set; } = string.Empty;

    public bool IsResolved { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual TripLog? TripLog { get; set; }
}

public class TripRouteDeviation
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripLogId { get; set; }
    public string OriginalRouteName { get; set; } = string.Empty;
    public string DeviatedRouteName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public decimal AdditionalDistanceKm { get; set; }
    public decimal AdditionalTollCost { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime DeviatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual TripLog? TripLog { get; set; }
}

public class TripTruncatedReason
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripLogId { get; set; }
    public string ReasonCategory { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public string SalvageAction { get; set; } = string.Empty; 
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime TruncatedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class TripTemperatureReading
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripLogId { get; set; }
    public string SensorChannel { get; set; } = "FRONT"; 
    public decimal TemperatureCelsius { get; set; }
    public decimal? HumidityPercent { get; set; }
    public decimal SetpointCelsius { get; set; }
    public bool IsWithinTolerance { get; set; }
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public virtual TripLog? TripLog { get; set; }
}

public class TripTrackingLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ItemType { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}
