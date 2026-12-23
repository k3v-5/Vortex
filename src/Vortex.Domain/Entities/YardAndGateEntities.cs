using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class YardLocation : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string YardType { get; set; } = "OPERATIVO";
    public int TotalCapacitySlots { get; set; }
    public int OccupiedSlots { get; set; }
    public int AvailableSlots { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<YardSpot> Spots { get; set; } = new List<YardSpot>();
    public ICollection<YardGateEvent> GateEvents { get; set; } = new List<YardGateEvent>();
    public ICollection<YardMovement> Movements { get; set; } = new List<YardMovement>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardSpot : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public YardLocation? YardLocation { get; set; }
    public string SpotCode { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public string SpotType { get; set; } = "REMOLQUE";
    public string Status { get; set; } = "DISPONIBLE"; 
    public string? OccupyingUnitCode { get; set; }
    public DateTime? OccupiedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardMovement : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public YardLocation? YardLocation { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string MovementType { get; set; } = "ACOMODO";
    public string TrailerOrContainerCode { get; set; } = string.Empty;
    public string OriginSpot { get; set; } = string.Empty;
    public string DestinationSpot { get; set; } = string.Empty;
    public string HostlerUnitCode { get; set; } = string.Empty;
    public string HostlerDriverName { get; set; } = string.Empty;
    public string Status { get; set; } = "COMPLETADO"; 
    public string Priority { get; set; } = "NORMAL";
    public string? Notes { get; set; }
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardGateEvent : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public YardLocation? YardLocation { get; set; }
    public string EventType { get; set; } = string.Empty; 
    public string Folio { get; set; } = string.Empty;
    public DateTime EventDateUtc { get; set; } = DateTime.UtcNow;
    public string TractorCode { get; set; } = string.Empty;
    public string? TractorPlate { get; set; }
    public string? Trailer1Code { get; set; }
    public string? Trailer2Code { get; set; }
    public string? DollyCode { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string? DriverLicense { get; set; }
    public string? CarrierCompany { get; set; }
    public decimal? Odometer { get; set; }
    public string? FuelLevel { get; set; }
    public string CargoStatus { get; set; } = "VACIO"; 
    public string? SealNumber1 { get; set; }
    public string? SealNumber2 { get; set; }
    public string? Purpose { get; set; }
    public string InspectionStatus { get; set; } = "PENDIENTE";
    public int? PhysicalInspectionId { get; set; }
    public int? CtpatInspectionId { get; set; }
    public string? Remarks { get; set; }
    public string GuardUserName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PhysicalInspectionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string TractorCode { get; set; } = string.Empty;
    public string? TrailerCode { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public decimal? Odometer { get; set; }
    public int TotalPointsInspected { get; set; }
    public int PassedPoints { get; set; }
    public int FailedPoints { get; set; }
    public bool HasCriticalFailures { get; set; }
    public string ResultStatus { get; set; } = "PENDIENTE"; 
    public bool PassedNom068 { get; set; }
    public string? Remarks { get; set; }
    public string? AuthorizedBy { get; set; }

    public ICollection<PhysicalInspectionItem> Items { get; set; } = new List<PhysicalInspectionItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PhysicalInspectionItem : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PhysicalInspectionRecordId { get; set; }
    public PhysicalInspectionRecord? PhysicalInspectionRecord { get; set; }
    public string Category { get; set; } = string.Empty; 
    public string PointDescription { get; set; } = string.Empty;
    public bool IsCritical { get; set; }
    public bool Passed { get; set; }
    public string? ObservedValue { get; set; }
    public string DefectSeverity { get; set; } = "NINGUNO"; 
    public string? CorrectiveAction { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CtpatInspectionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string TractorCode { get; set; } = string.Empty;
    public string TrailerOrContainerCode { get; set; } = string.Empty;
    public string? ContainerType { get; set; }
    public string? SealNumberIso17712 { get; set; }
    public bool VvttMethodVerified { get; set; } 
    public string DriverName { get; set; } = string.Empty;
    public string? DriverB1FastCard { get; set; }
    public string InspectorName { get; set; } = string.Empty;
    public string? DestinationCity { get; set; }
    public int TotalPointsEvaluated { get; set; }
    public int PointsCompliant { get; set; }
    public bool HasAnomaliesOrTampering { get; set; }
    public string Status { get; set; } = "PENDIENTE"; 
    public bool SecurityAlertDispatched { get; set; }
    public string? DigitalSignatureToken { get; set; }

    public ICollection<CtpatInspectionPoint> Points { get; set; } = new List<CtpatInspectionPoint>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CtpatInspectionPoint : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CtpatInspectionRecordId { get; set; }
    public CtpatInspectionRecord? CtpatInspectionRecord { get; set; }
    public int PointNumber { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public string InspectionCriteria { get; set; } = string.Empty;
    public bool IsCompliant { get; set; }
    public string? AnomalyDescription { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardStayDurationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public DateTime EnteredAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ExitedAtUtc { get; set; }
    public decimal ElapsedHours { get; set; }
    public decimal MaxAllowedHours { get; set; }
    public string AlertLevel { get; set; } = "NORMAL"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
