using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TowingEquipmentType
{
	DryVan53 = 1,
	ReeferVan53,
	Flatbed,
	Tanker,
	DollySingleAxle,
	DollyTandemAxle,
	Lowboy,
	ChassisContainer
}

public enum ReeferBrandType
{
	None,
	Carrier,
	ThermoKing,
	Other
}

public enum TowingEquipmentStatus
{
	ActiveAvailable = 1,
	AssignedInTransit,
	InMaintenanceWorkshop,
	OutOfServiceDamage,
	Decommissioned
}

public enum MaintenanceOrderStatus
{
	DraftScheduled = 1,
	InProgressWorkshop,
	PendingSpareParts,
	CompletedQualityCheck,
	ClosedBilled,
	Cancelled
}

public enum MaintenanceOrderType
{
	PreventiveScheduled = 1,
	CorrectiveBreakdown,
	ReeferCalibration,
	TireReplacement,
	BodyworkAndStructural,
	Nom068Certification
}

public enum InspectionTypeCategory
{
	PreTripYardExit = 1,
	PostTripYardEntry,
	CtpatSecurity17Point,
	Nom068PhysicalMechanical,
	PeriodicWorkshop
}

public class TowingEquipment : Entity<int>, IAuditableEntity, ISoftDeletable
{
	public int CompanyId { get; set; }

	public string EquipmentCode { get; set; } = string.Empty;

	public TowingEquipmentType EquipmentType { get; set; } = TowingEquipmentType.DryVan53;

	public string Brand { get; set; } = string.Empty;

	public string ModelYear { get; set; } = string.Empty;

	public string SerialNumber { get; set; } = string.Empty;

	public string LicensePlate { get; set; } = string.Empty;

	public string SctPermitNumber { get; set; } = string.Empty;

	public int AxleCount { get; set; } = 2;

	public int TireCount { get; set; } = 8;

	public string SuspensionType { get; set; } = "Neumática";

	public decimal MinimumTireTreadDepthMm { get; set; } = 5.0m;

	public bool HasReeferUnit { get; set; } = false;

	public ReeferBrandType ReeferBrand { get; set; } = ReeferBrandType.None;

	public string ReeferModel { get; set; } = string.Empty;

	public string ReeferSerialNumber { get; set; } = string.Empty;

	public int ReeferEngineHours { get; set; } = 0;

	public decimal TargetSetPointTemperatureCelsius { get; set; } = 0.0m;

	public DateTime? LastReeferCalibrationDateUtc { get; set; }

	public int CurrentKilometers { get; set; } = 0;

	public int NextScheduledMaintenanceKm { get; set; } = 30000;

	public int NextScheduledReeferServiceHours { get; set; } = 1000;

	public DateTime? LastMaintenanceDateUtc { get; set; }

	public DateTime? LastInspectionDateUtc { get; set; }

	public string CurrentLocationYard { get; set; } = "Patio Central";

	public string OwnershipType { get; set; } = "Flota Propia";

	public int? OwnerPartnerId { get; set; }

	public string? OwnerPartnerName { get; set; }

	public bool IsAvailableForDispatch { get; set; } = true;

	public TowingEquipmentStatus Status { get; set; } = TowingEquipmentStatus.ActiveAvailable;

	public string SecurityDigitalSealSha256 { get; set; } = string.Empty;

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	public string CreatedBy { get; set; } = "SYSTEM";

	public DateTime? UpdatedAtUtc { get; set; }

	public string? UpdatedBy { get; set; }

	public bool IsDeleted { get; set; } = false;

	public DateTime? DeletedAtUtc { get; set; }

	public string? DeletedBy { get; set; }
}

public class DollyCouplingAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
	public int CompanyId { get; set; }

	public int DollyId { get; set; }

	public string DollyCode { get; set; } = string.Empty;

	public int LeadTrailerId { get; set; }

	public string LeadTrailerCode { get; set; } = string.Empty;

	public int TrailingTrailerId { get; set; }

	public string TrailingTrailerCode { get; set; } = string.Empty;

	public int? AssignedTractorId { get; set; }

	public string? AssignedTractorCode { get; set; }

	public int? AssignedOperatorId { get; set; }

	public string? AssignedOperatorName { get; set; }

	public DateTime CouplingDateUtc { get; set; } = DateTime.UtcNow;

	public DateTime? DecouplingDateUtc { get; set; }

	public string YardLocation { get; set; } = "Patio Maniobras";

	public bool FifthWheelPinLockVerified { get; set; } = true;

	public bool SafetyChainsInspectionPassed { get; set; } = true;

	public bool AirBrakeHoseInspectionPassed { get; set; } = true;

	public bool ElectricalConnector7PinOk { get; set; } = true;

	public bool IsActiveCoupling { get; set; } = true;

	public string Notes { get; set; } = string.Empty;

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	public string CreatedBy { get; set; } = "SYSTEM";

	public DateTime? UpdatedAtUtc { get; set; }

	public string? UpdatedBy { get; set; }

	public bool IsDeleted { get; set; } = false;

	public DateTime? DeletedAtUtc { get; set; }

	public string? DeletedBy { get; set; }
}
