using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class EquipmentMaintenanceOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
	public int CompanyId { get; set; }

	public string Folio { get; set; } = string.Empty;

	public int EquipmentId { get; set; }

	public string EquipmentCode { get; set; } = string.Empty;

	public TowingEquipmentType EquipmentType { get; set; }

	public MaintenanceOrderType OrderType { get; set; } = MaintenanceOrderType.PreventiveScheduled;

	public string Priority { get; set; } = "Normal";

	public string WorkshopType { get; set; } = "Interno";

	public string WorkshopLocation { get; set; } = "Taller Central";

	public int? ExternalVendorId { get; set; }

	public string? ExternalVendorName { get; set; }

	public string? ExternalInvoiceNumber { get; set; }

	public int OdometerKmAtService { get; set; } = 0;

	public int ReeferEngineHoursAtService { get; set; } = 0;

	public DateTime ScheduledDateUtc { get; set; } = DateTime.UtcNow;

	public DateTime? ServiceStartDateUtc { get; set; }

	public DateTime? ServiceCompletionDateUtc { get; set; }

	public DateTime? PromisedDeliveryDateUtc { get; set; }

	public decimal EstimatedCostMxn { get; set; } = 0.0m;

	public decimal ActualLaborCostMxn { get; set; } = 0.0m;

	public decimal ActualSparePartsCostMxn { get; set; } = 0.0m;

	public decimal ActualTiresCostMxn { get; set; } = 0.0m;

	public decimal TotalActualCostMxn { get; set; } = 0.0m;

	public string ReportedDefectDescription { get; set; } = string.Empty;

	public string WorkPerformedSummary { get; set; } = string.Empty;

	public string AssignedTechnicianName { get; set; } = string.Empty;

	public string SupervisorApprovedBy { get; set; } = string.Empty;

	public MaintenanceOrderStatus Status { get; set; } = MaintenanceOrderStatus.DraftScheduled;

	public string CertificationDigitalSealSha256 { get; set; } = string.Empty;

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	public string CreatedBy { get; set; } = "SYSTEM";

	public DateTime? UpdatedAtUtc { get; set; }

	public string? UpdatedBy { get; set; }

	public bool IsDeleted { get; set; } = false;

	public DateTime? DeletedAtUtc { get; set; }

	public string? DeletedBy { get; set; }
}

public class MaintenanceTaskItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
	public int CompanyId { get; set; }

	public int MaintenanceOrderId { get; set; }

	public string TaskCode { get; set; } = string.Empty;

	public string TaskName { get; set; } = string.Empty;

	public string TaskCategory { get; set; } = "General";

	public bool IsPreventive { get; set; } = true;

	public int StandardLaborMinutes { get; set; } = 60;

	public int ActualLaborMinutes { get; set; } = 60;

	public decimal CostLaborMxn { get; set; } = 0.0m;

	public decimal CostPartsMxn { get; set; } = 0.0m;

	public bool IsCompleted { get; set; } = false;

	public string TechnicianNotes { get; set; } = string.Empty;

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	public string CreatedBy { get; set; } = "SYSTEM";

	public DateTime? UpdatedAtUtc { get; set; }

	public string? UpdatedBy { get; set; }

	public bool IsDeleted { get; set; } = false;

	public DateTime? DeletedAtUtc { get; set; }

	public string? DeletedBy { get; set; }
}

public class ReeferTelemetryLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
	public int CompanyId { get; set; }

	public int EquipmentId { get; set; }

	public string EquipmentCode { get; set; } = string.Empty;

	public DateTime ReadingTimestampUtc { get; set; } = DateTime.UtcNow;

	public decimal CurrentTemperatureCelsius { get; set; }

	public decimal SetPointTemperatureCelsius { get; set; }

	public decimal SupplyAirTemperatureCelsius { get; set; }

	public decimal ReturnAirTemperatureCelsius { get; set; }

	public decimal AmbientTemperatureCelsius { get; set; }

	public string OperatingMode { get; set; } = "Cooling";

	public int EngineHoursTotal { get; set; }

	public decimal FuelLevelPercent { get; set; } = 100.0m;

	public string? AlarmCode { get; set; }

	public bool IsTemperatureDeviationExceeded { get; set; } = false;

	public decimal? GpsLatitude { get; set; }

	public decimal? GpsLongitude { get; set; }

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	public string CreatedBy { get; set; } = "SYSTEM";

	public DateTime? UpdatedAtUtc { get; set; }

	public string? UpdatedBy { get; set; }

	public bool IsDeleted { get; set; } = false;

	public DateTime? DeletedAtUtc { get; set; }

	public string? DeletedBy { get; set; }
}

public class EquipmentInspectionRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
	public int CompanyId { get; set; }

	public int EquipmentId { get; set; }

	public string EquipmentCode { get; set; } = string.Empty;

	public string InspectionFolio { get; set; } = string.Empty;

	public InspectionTypeCategory InspectionType { get; set; } = InspectionTypeCategory.PreTripYardExit;

	public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;

	public string InspectorName { get; set; } = string.Empty;

	public string YardLocation { get; set; } = "Patio Central";

	public bool TiresConditionOk { get; set; } = true;

	public decimal MinTreadDepthMeasuredMm { get; set; } = 6.0m;

	public bool BrakesConditionOk { get; set; } = true;

	public bool LightsElectricalOk { get; set; } = true;

	public bool FloorAndRoofIntegrityOk { get; set; } = true;

	public bool DoorsAndHingesOk { get; set; } = true;

	public bool ReeferOperationOk { get; set; } = true;

	public bool FifthWheelAndKingpinOk { get; set; } = true;

	public bool Ctpat17PointSecurityPassed { get; set; } = true;

	public int DefectsIdentifiedCount { get; set; } = 0;

	public bool CanDispatch { get; set; } = true;

	public string Remarks { get; set; } = string.Empty;

	public string DigitalSignatureSha256 { get; set; } = string.Empty;

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	public string CreatedBy { get; set; } = "SYSTEM";

	public DateTime? UpdatedAtUtc { get; set; }

	public string? UpdatedBy { get; set; }

	public bool IsDeleted { get; set; } = false;

	public DateTime? DeletedAtUtc { get; set; }

	public string? DeletedBy { get; set; }
}
