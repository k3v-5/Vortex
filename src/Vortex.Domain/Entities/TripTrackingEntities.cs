using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TripTrackingStatus
{
    Programado = 1,
    EnTransito = 2,
    EnPausaPernocta = 3,
    EnDestinoDescarga = 4,
    Concluido = 5,
    AlertaCritica = 6,
    Cancelado = 7
}

public enum CheckpointStatus
{
    Pendiente = 1,
    Arribado = 2,
    EnOperacion = 3,
    Completado = 4,
    Omitido = 5
}

public enum TrackingIncidentSeverity
{
    Informativa = 1,
    Baja = 2,
    Media = 3,
    Alta = 4,
    Critica = 5
}

public enum TrackingIncidentType
{
    RetrasoCargaDescarga = 1,
    FallaMecanicaTracto = 2,
    PonchaduraNeumatico = 3,
    RetenCarreteroPolicial = 4,
    ClimaAdversoOBloqueo = 5,
    DesvioRutaNoAutorizado = 6,
    PernoctaEnParadero = 7,
    BotonPanicoActivado = 8,
    AperturaPuertasNoAutorizada = 9,
    AccidenteSiniestroVial = 10
}

public class TripTrackingControlMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string VehiclePlate { get; set; } = string.Empty;
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public string TrailerPlate { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public decimal CoveredDistanceKm { get; set; }
    public decimal RemainingDistanceKm { get; set; }
    public DateTime PlannedDepartureUtc { get; set; }
    public DateTime? ActualDepartureUtc { get; set; }
    public DateTime PlannedEtaUtc { get; set; }
    public DateTime? ActualArrivalUtc { get; set; }
    public int DelayMinutes { get; set; }
    public TripTrackingStatus Status { get; set; } = TripTrackingStatus.Programado;
    public decimal LastLatitude { get; set; }
    public decimal LastLongitude { get; set; }
    public decimal LastSpeedKph { get; set; }
    public decimal LastFuelLevelPercentage { get; set; }
    public string LastLocationDescription { get; set; } = string.Empty;
    public DateTime? LastPingUtc { get; set; }
    public string CurrentCheckpointName { get; set; } = string.Empty;
    public int SecurityRiskLevel { get; set; } = 1; 
    public bool PanicAlertActive { get; set; }
    public bool RouteDeviationDetected { get; set; }
    public string FirstControllerName { get; set; } = string.Empty;
    public string SecondSupervisorName { get; set; } = string.Empty;
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<TripTrackingRouteCheckpoint> Checkpoints { get; set; } = new List<TripTrackingRouteCheckpoint>();
    public virtual ICollection<TripTrackingIncidentLog> Incidents { get; set; } = new List<TripTrackingIncidentLog>();
    public virtual ICollection<TripTrackingGpsPosition> GpsPositions { get; set; } = new List<TripTrackingGpsPosition>();
}

public class TripTrackingRouteCheckpoint : Entity<int>, IAuditableEntity
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TripTrackingControlMasterId { get; set; }
    public virtual TripTrackingControlMaster? TripTrackingControlMaster { get; set; }
    public int SequenceOrder { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public decimal DistanceKmFromOrigin { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public DateTime PlannedArrivalUtc { get; set; }
    public DateTime? ActualArrivalUtc { get; set; }
    public DateTime PlannedDepartureUtc { get; set; }
    public DateTime? ActualDepartureUtc { get; set; }
    public int DwellTimeMinutes { get; set; }
    public CheckpointStatus Status { get; set; } = CheckpointStatus.Pendiente;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class TripTrackingIncidentLog : Entity<int>, IAuditableEntity
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TripTrackingControlMasterId { get; set; }
    public virtual TripTrackingControlMaster? TripTrackingControlMaster { get; set; }
    public TrackingIncidentType IncidentType { get; set; }
    public TrackingIncidentSeverity Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ReportedByUsername { get; set; } = string.Empty;
    public DateTime ReportedAtUtc { get; set; } = DateTime.UtcNow;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;
    public DateTime? ResolvedAtUtc { get; set; }
    public string ResolvedByUsername { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class TripTrackingGpsPosition : Entity<int>, IAuditableEntity
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TripTrackingControlMasterId { get; set; }
    public virtual TripTrackingControlMaster? TripTrackingControlMaster { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal SpeedKph { get; set; }
    public decimal HeadingDegrees { get; set; }
    public decimal OdometerKm { get; set; }
    public decimal FuelLevelPercentage { get; set; }
    public decimal BatteryVoltage { get; set; }
    public bool InGeofence { get; set; }
    public string GeofenceName { get; set; } = string.Empty;
    public bool PanicButtonPressed { get; set; }
    public bool DoorSensorOpen { get; set; }
    public bool JammerSignalDetected { get; set; }
    public string AddressReverseGeocoded { get; set; } = string.Empty;
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}
