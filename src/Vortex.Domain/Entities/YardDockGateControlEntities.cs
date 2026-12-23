using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum GateMovementType
{
    ENTRADA,
    SALIDA
}

public enum DockBayStatus
{
    DISPONIBLE,
    ASIGNADO,
    EN_MANIOBRA,
    MANTENIMIENTO,
    BLOQUEADO
}

public enum DockType
{
    RAMPA_HIDRAULICA,
    MUELLE_ALTO,
    ANDEN_DESCARGA,
    CAJON_ESTACIONAMIENTO,
    BAHIA_TRANSFER
}

public enum SealInspectionStatus
{
    INTACTO,
    VIOLADO,
    REEMPLAZADO,
    FALTANTE,
    NO_APLICA
}

public enum ManeuverStatus
{
    PENDIENTE,
    EN_CURSO,
    COMPLETADA,
    CANCELADA
}

public enum DemurrageSemaphore
{
    VERDE,
    AMARILLO,
    ROJO
}

public enum InspectionApprovalStatus
{
    APROBADO,
    APROBADO_CON_OBSERVACIONES,
    RECHAZADO
}

public class YardDockFacility
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public int TotalCapacity { get; set; }
    public int OccupiedSlots { get; set; }
    public int AvailableSlots { get; set; }
    public int ActiveDocksCount { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<YardDockBay> DockBays { get; set; } = new List<YardDockBay>();
}

public class YardDockBay
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardDockFacilityId { get; set; }
    public YardDockFacility? YardDockFacility { get; set; }
    public string BayNumber { get; set; } = string.Empty;
    public string Section { get; set; } = string.Empty;
    public DockType DockType { get; set; } = DockType.RAMPA_HIDRAULICA;
    public DockBayStatus Status { get; set; } = DockBayStatus.DISPONIBLE;
    public string? CurrentUnitNumber { get; set; }
    public string? CurrentTrailerNumber { get; set; }
    public int? CurrentAssignmentOrderId { get; set; }
    public DateTime? OccupiedSinceUtc { get; set; }
    public DateTime? ScheduledReleaseUtc { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GateAccessLog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int YardDockFacilityId { get; set; }
    public YardDockFacility? YardDockFacility { get; set; }
    public GateMovementType MovementType { get; set; } = GateMovementType.ENTRADA;
    public DateTime AccessTimestampUtc { get; set; } = DateTime.UtcNow;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string UnitPlate { get; set; } = string.Empty;
    public string? Trailer1Number { get; set; }
    public string? Trailer1Plate { get; set; }
    public string? Trailer2Number { get; set; }
    public string? Trailer2Plate { get; set; }
    public string? DollyNumber { get; set; }
    public int OperatorEmployeeId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public int GuardEmployeeId { get; set; }
    public string GuardName { get; set; } = string.Empty;
    public decimal OdometerKm { get; set; }
    public decimal FuelLevelPercentage { get; set; }
    public string? TripFolio { get; set; }
    public int? AssignmentOrderId { get; set; }
    public string PhysicalConditionNotes { get; set; } = string.Empty;
    public bool HasDiscrepancies { get; set; }
    public string? DiscrepancyDetails { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<SecuritySealInspection> SealInspections { get; set; } = new List<SecuritySealInspection>();
}

public class SecuritySealInspection
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int GateAccessLogId { get; set; }
    public GateAccessLog? GateAccessLog { get; set; }
    public int? AssignmentOrderId { get; set; }
    public string TrailerNumber { get; set; } = string.Empty;
    public string SealNumber1 { get; set; } = string.Empty;
    public string? SealNumber2 { get; set; }
    public string? SealNumber3 { get; set; }
    public SealInspectionStatus SealStatus { get; set; } = SealInspectionStatus.INTACTO;
    public string FiscalAuthorityOrigin { get; set; } = "SAT_ADUANA"; 
    public string InspectorName { get; set; } = string.Empty;
    public string? PhotoEvidenceUrl { get; set; }
    public bool IsAuditedByMesaControl { get; set; }
    public string? AuditedBy { get; set; }
    public DateTime? AuditedAtUtc { get; set; }
    public string? DiscrepancyNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardManeuverAssignment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int YardDockFacilityId { get; set; }
    public YardDockFacility? YardDockFacility { get; set; }
    public int? YardDockBayId { get; set; }
    public YardDockBay? YardDockBay { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string? TrailerNumber { get; set; }
    public string ManeuverType { get; set; } = "ACOMODO"; 
    public string AssignedCrewTeamName { get; set; } = string.Empty;
    public string ManeuverOperatorName { get; set; } = string.Empty;
    public DateTime ScheduledStartUtc { get; set; }
    public DateTime? ActualStartUtc { get; set; }
    public DateTime? ActualEndUtc { get; set; }
    public int DurationMinutes { get; set; }
    public ManeuverStatus Status { get; set; } = ManeuverStatus.PENDIENTE;
    public int DemurrageMinutes { get; set; }
    public bool IsDemurrageImputableToClient { get; set; }
    public decimal CostAmount { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DockDemurrageRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardDockBayId { get; set; }
    public YardDockBay? YardDockBay { get; set; }
    public int? AssignmentOrderId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public DateTime ArrivalAtDockUtc { get; set; }
    public DateTime? OperationsStartUtc { get; set; }
    public DateTime? OperationsEndUtc { get; set; }
    public DateTime? DepartureFromDockUtc { get; set; }
    public int AllowedFreeMinutes { get; set; } = 120;
    public int TotalMinutesAtDock { get; set; }
    public int ExcessDemurrageMinutes { get; set; }
    public DemurrageSemaphore ColorSemaphore { get; set; } = DemurrageSemaphore.VERDE;
    public string DemurrageStatus { get; set; } = "EN_TIEMPO"; 
    public decimal CustomerChargeAmount { get; set; }
    public string? Justification { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EquipmentToolInspection
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? GateAccessLogId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string? TrailerNumber { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public bool HasTarpaulins { get; set; }
    public int TarpaulinsCount { get; set; }
    public bool HasChains { get; set; }
    public int ChainsCount { get; set; }
    public bool HasBinders { get; set; }
    public int BindersCount { get; set; }
    public bool HasExtinguisher { get; set; }
    public bool HasReflectiveTriangles { get; set; }
    public bool HasToolkit { get; set; }
    public InspectionApprovalStatus InspectionResult { get; set; } = InspectionApprovalStatus.APROBADO;
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardDockLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CatalogType { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ExtraData { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
