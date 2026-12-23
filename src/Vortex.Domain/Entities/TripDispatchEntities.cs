using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TripDispatchStatus
{
    PendienteDocumentacion = 1,
    ListoParaDespacho = 2,
    DespachadoEnRuta = 3,
    RetenidoEnCaseta = 4,
    Cancelado = 5
}

public enum DispatchDocumentType
{
    CartaPorteFiscal = 1,
    PolizaSeguroMercancia = 2,
    LicenciaFederalOperador = 3,
    InspeccionFisicoMecanica = 4,
    ChecklistSalidaPatio = 5,
    PedimentoAduanal = 6,
    HojaSeguridadMaterialPeligroso = 7
}

public enum YardDepartureType
{
    SalidaNormalDespachada = 1,
    SalidaExpressPatio = 2,
    SalidaVacioReposicion = 3,
    SalidaPruebaTaller = 4
}

public class TripDispatchAuthorization : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightOrderId { get; set; }
    public string FreightOrderFolio { get; set; } = string.Empty;
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string DispatchFolio { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string TractorUnitCode { get; set; } = string.Empty;
    public string Trailer1Code { get; set; } = string.Empty;
    public string? Trailer2Code { get; set; }
    public string RouteOrigin { get; set; } = string.Empty;
    public string RouteDestination { get; set; } = string.Empty;
    public DateTime ScheduledDepartureTimeUtc { get; set; }
    public DateTime? ActualDepartureTimeUtc { get; set; }
    public TripDispatchStatus Status { get; set; } = TripDispatchStatus.PendienteDocumentacion;
    public bool CartaPorteInvoiced { get; set; }
    public string? CartaPorteFiscalUuid { get; set; }
    public string? SecuritySealNumber1 { get; set; }
    public string? SecuritySealNumber2 { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? Notes { get; set; }
    public string? DigitalSignatureSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DispatchDocumentRequirement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public DispatchDocumentType DocumentType { get; set; }
    public string DocumentName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public bool AppliesToHazmatOnly { get; set; }
    public bool AppliesToCrossBorderOnly { get; set; }
    public string FileExtensionAllowed { get; set; } = "PDF,XML,JPG";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripRouteStretchLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DispatchAuthorizationId { get; set; }
    public string DispatchFolio { get; set; } = string.Empty;
    public int StretchOrder { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public string DestinationLocationName { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public decimal EstimatedHours { get; set; }
    public bool IsTollHighway { get; set; }
    public bool IsCriticalRiskRoute { get; set; }
    public DateTime? CheckpointArrivalUtc { get; set; }
    public string? CheckpointComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripDispatchException : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DispatchAuthorizationId { get; set; }
    public string DispatchFolio { get; set; } = string.Empty;
    public string ExceptionReasonCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DelayMinutes { get; set; }
    public string ReportedByUser { get; set; } = string.Empty;
    public DateTime ReportedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IsResolved { get; set; }
    public string? ResolutionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardExpressDeparture : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DepartureFolio { get; set; } = string.Empty;
    public int DispatchAuthorizationId { get; set; }
    public string DispatchFolio { get; set; } = string.Empty;
    public YardDepartureType DepartureType { get; set; } = YardDepartureType.SalidaNormalDespachada;
    public string TractorUnitCode { get; set; } = string.Empty;
    public string TrailerCode { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public decimal DepartureOdometerKm { get; set; }
    public string SecuritySealNumber { get; set; } = string.Empty;
    public string GateOfficerUser { get; set; } = string.Empty;
    public DateTime DepartureTimestampUtc { get; set; } = DateTime.UtcNow;
    public string YardGateLocationCode { get; set; } = "GATE-01";
    public string? DepartureHashSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
