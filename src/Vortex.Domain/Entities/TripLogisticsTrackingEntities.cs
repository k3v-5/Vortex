using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TripMasterLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Series { get; set; } = "BIT";
    public int AssignmentOrderId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? Trailer1Id { get; set; }
    public string? Trailer1Number { get; set; }
    public int? DollyId { get; set; }
    public int? Trailer2Id { get; set; }
    public string? Trailer2Number { get; set; }
    public int PrimaryOperatorId { get; set; }
    public string PrimaryOperatorName { get; set; } = string.Empty;
    public int? TeamOperatorId { get; set; }
    public string? TeamOperatorName { get; set; }
    public bool IsTeamCrew { get; set; }
    public string TripType { get; set; } = "CARGADO"; 
    public string MovementType { get; set; } = "LOCAL"; 
    public string Corridor { get; set; } = string.Empty;
    public string OriginTerminal { get; set; } = string.Empty;
    public string DestinationTerminal { get; set; } = string.Empty;
    public DateTime ScheduledDepartureUtc { get; set; }
    public DateTime ScheduledArrivalUtc { get; set; }
    public decimal EstimatedTotalKm { get; set; }
    public decimal EstimatedFuelLiters { get; set; }
    public decimal OperatorAdvanceAmount { get; set; }
    public string Status { get; set; } = "PROGRAMADA"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripLogisticsTrackingRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripMasterLogId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string FolioBitacora { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string CurrentLocation { get; set; } = string.Empty;
    public decimal OdometerKm { get; set; }
    public string Status { get; set; } = "EN_TRANSITO"; 
    public string SubStatus { get; set; } = string.Empty;
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public int DelayMinutes { get; set; }
    public int? DelayCauseId { get; set; }
    public string DelayCauseDescription { get; set; } = string.Empty;
    public bool IsCriticalTracking { get; set; }
    public DateTime? NextReviewUtc { get; set; }
    public bool HasRestPeriod { get; set; }
    public DateTime? RestStartUtc { get; set; }
    public DateTime? RestEndUtc { get; set; }
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoLashingAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripMasterLogId { get; set; }
    public int AssignmentOrderId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public DateTime LashingDateUtc { get; set; } = DateTime.UtcNow;
    public string ShiftType { get; set; } = "DIURNO"; 
    public decimal DaytimeHours { get; set; }
    public decimal NighttimeHours { get; set; }
    public bool MealAllowanceIncluded { get; set; }
    public bool IsForeignLashing { get; set; }
    public bool IsHoliday { get; set; }
    public decimal LaborCost { get; set; }
    public string Status { get; set; } = "APLICADO"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripEmptyLegRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripMasterLogId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string ReasonConcept { get; set; } = "REPOSICION_EQUIPO"; 
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public decimal AuthorizedKm { get; set; }
    public decimal ActualKm { get; set; }
    public decimal AuthorizedFuelLiters { get; set; }
    public string AuthorizerUser { get; set; } = string.Empty;
    public bool IsAuthorized { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string JustificationNotes { get; set; } = string.Empty;
    public string Status { get; set; } = "AUTORIZADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripLogCancellationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripMasterLogId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string CancellationReason { get; set; } = "FALLA_MECANICA"; 
    public string DetailedComments { get; set; } = string.Empty;
    public DateTime CancellationDateUtc { get; set; } = DateTime.UtcNow;
    public decimal PenaltyAmount { get; set; }
    public bool IsCustomerPenalized { get; set; }
    public string Status { get; set; } = "APROBADA"; 
    public string DictamenNotes { get; set; } = string.Empty;
    public string DictaminedByUser { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripFuelConciliationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripMasterLogId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string FuelVoucherFolio { get; set; } = string.Empty;
    public string GasStationName { get; set; } = string.Empty;
    public DateTime FuelDateUtc { get; set; } = DateTime.UtcNow;
    public decimal Liters { get; set; }
    public decimal PricePerLiter { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OdometerAtRefuel { get; set; }
    public bool IsConciliated { get; set; } = true;
    public DateTime? ConciliatedAtUtc { get; set; } = DateTime.UtcNow;
    public string ConciliatedBy { get; set; } = "System";
    public string Status { get; set; } = "CONCILIADO"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripCustomerOrderLink : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripMasterLogId { get; set; }
    public int AssignmentOrderId { get; set; }
    public int CustomerOrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string DistributorCode { get; set; } = string.Empty;
    public int DeliverySequence { get; set; } = 1;
    public int PiecesCount { get; set; }
    public decimal GrossWeightKg { get; set; }
    public string DeliveryStatus { get; set; } = "PROGRAMADO"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripEventObservationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripMasterLogId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string EventType { get; set; } = "SEGUIMIENTO_RUTA"; 
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public int DelayMinutes { get; set; }
    public string DelayChargedTo { get; set; } = "NINGUNO"; 
    public string Notes { get; set; } = string.Empty;
    public string AttachmentUrl { get; set; } = string.Empty;
    public string CreatedByUser { get; set; } = "System";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripLogisticsLookupItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Category { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmptyTripDispatchLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TripReference { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int PrimaryOperatorId { get; set; }
    public string PrimaryOperatorName { get; set; } = string.Empty;
    public int? HelperOperatorId { get; set; }
    public string? HelperOperatorName { get; set; }
    public int? OriginLocalityId { get; set; }
    public string OriginLocalityName { get; set; } = string.Empty;
    public int? DestinationLocalityId { get; set; }
    public string DestinationLocalityName { get; set; } = string.Empty;
    public int? EmptyTripConceptId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public decimal DieselLiters { get; set; }
    public decimal TotalKm { get; set; }
    public decimal OperatorAdvance { get; set; }
    public decimal HelperAdvance { get; set; }
    public DateTime ScheduledDepartureUtc { get; set; }
    public DateTime? ActualDepartureUtc { get; set; }
    public bool IsCarCarrier { get; set; }
    public bool IsLiquidated { get; set; }
    public bool DocumentationGenerated { get; set; }
    public bool FuelVouchersGenerated { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
