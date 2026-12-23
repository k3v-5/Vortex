using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class MechanicalSystemCatalog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SystemCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public string SubsystemCategory { get; set; } = "MECANICO"; 
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<PreventivePlanTask> PlanTasks { get; set; } = new List<PreventivePlanTask>();
    public ICollection<WorkshopNoticeOfFault> FaultNotices { get; set; } = new List<WorkshopNoticeOfFault>();
}

public class PreventiveServiceClassification
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ClassificationCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public decimal EstimatedDurationHours { get; set; } = 4.0m;
    public decimal StandardLaborCost { get; set; } = 1800.0m;
    public bool RequiresDockPit { get; set; } = true; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<PreventiveMaintenancePlan> MaintenancePlans { get; set; } = new List<PreventiveMaintenancePlan>();
}

public class PreventiveMaintenancePlan
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ClassificationId { get; set; }
    public PreventiveServiceClassification? Classification { get; set; }

    public string PlanCode { get; set; } = string.Empty; 
    public string PlanTitle { get; set; } = string.Empty;
    public string TargetVehicleType { get; set; } = "TRACTOCAMION"; 
    public int IntervalKilometers { get; set; } = 25000;
    public int IntervalDays { get; set; } = 90;
    public int ToleranceKilometers { get; set; } = 2500;
    public int ToleranceDays { get; set; } = 10;
    public decimal EstimatedTotalCost { get; set; } = 7500.0m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<PreventivePlanTask> Tasks { get; set; } = new List<PreventivePlanTask>();
    public ICollection<VehiclePreventiveAssignment> VehicleAssignments { get; set; } = new List<VehiclePreventiveAssignment>();
}

public class PreventivePlanTask
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PlanId { get; set; }
    public PreventiveMaintenancePlan? Plan { get; set; }

    public int SystemId { get; set; }
    public MechanicalSystemCatalog? MechanicalSystem { get; set; }

    public string TaskCode { get; set; } = string.Empty;
    public string TaskName { get; set; } = string.Empty; 
    public string ActionType { get; set; } = "REPLACE"; 
    public decimal StandardHours { get; set; } = 1.0m;
    public bool IsCriticalSafetyItem { get; set; } = false; 
    public int DisplaySequence { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehiclePreventiveAssignment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PlanId { get; set; }
    public PreventiveMaintenancePlan? Plan { get; set; }

    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty; 
    public string VehicleModel { get; set; } = string.Empty; 
    public int StartingOdometerKms { get; set; }
    public DateTime AssignedDateUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public string? DeactivationReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreventiveServiceForecast
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public PreventiveMaintenancePlan? Plan { get; set; }

    public int LastServiceOdometerKms { get; set; }
    public DateTime LastServiceDateUtc { get; set; }
    public int CurrentOdometerKms { get; set; }
    public DateTime CurrentOdometerDateUtc { get; set; }

    public int NextServiceTargetKms { get; set; }
    public DateTime NextServiceTargetDateUtc { get; set; }
    public int RemainingKilometers { get; set; }
    public int RemainingDays { get; set; }

    public string AlertStatus { get; set; } = "OK"; 
    public string UrgencyLevel { get; set; } = "NORMAL"; 
    public bool IsServiceScheduled { get; set; } = false;
    public int? ScheduledAppointmentId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreventiveWorkshopAppointment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AppointmentFolio { get; set; } = string.Empty; 
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int PlanId { get; set; }
    public PreventiveMaintenancePlan? Plan { get; set; }

    public string WorkshopFacilityName { get; set; } = "Taller Central Monterrey";
    public string AssignedBaySlot { get; set; } = "FOSA-02";
    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }
    public string AssignedLeadMechanic { get; set; } = string.Empty;
    public string AppointmentStatus { get; set; } = "CONFIRMED"; 
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopNoticeOfFault
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string NoticeFolio { get; set; } = string.Empty; 
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int? OperatorWorkerId { get; set; }
    public string OperatorName { get; set; } = string.Empty;

    public int? SystemId { get; set; }
    public MechanicalSystemCatalog? MechanicalSystem { get; set; }

    public string Severity { get; set; } = "MEDIA"; 
    public string ReportedLocationDesc { get; set; } = string.Empty; 
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string DiagnosticTroubleCodes { get; set; } = string.Empty; 
    public string OperatorComments { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDIENTE"; 
    public bool RequiresRoadRescue { get; set; } = false; 
    public int? ResultingWorkOrderId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MaintenanceBillableOrder
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string WorkOrderFolio { get; set; } = string.Empty; 
    public int VehicleId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public bool IsExternalClientVehicle { get; set; } = true;
    public int? ClientBeneficiaryId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientTaxId { get; set; } = string.Empty; 

    public decimal QuotedLaborHours { get; set; } = 8.0m;
    public decimal LaborHourlyRate { get; set; } = 650.0m;
    public decimal LaborSubtotal { get; set; }
    public decimal PartsSubtotal { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal TaxIvaAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string BillingStatus { get; set; } = "PENDIENTE"; 
    public string? SatFiscalUuid { get; set; }
    public DateTime? BilledDateUtc { get; set; }
    public string? AuthorizationTokenHmac { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<MaintenanceAssociatedPart> AssociatedParts { get; set; } = new List<MaintenanceAssociatedPart>();
}

public class MaintenanceAssociatedPart
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BillableOrderId { get; set; }
    public MaintenanceBillableOrder? BillableOrder { get; set; }

    public string PartNumber { get; set; } = string.Empty; 
    public string PartDescription { get; set; } = string.Empty; 
    public string Brand { get; set; } = "Fleetguard Cummins";
    public decimal Quantity { get; set; } = 1.0m;
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal UnitCost { get; set; } = 850.0m;
    public decimal UnitPriceCharged { get; set; } = 1150.0m;
    public decimal LineSubtotal { get; set; } = 1150.0m;
    public string WarehouseLocationCode { get; set; } = "ALM-MTY-PASILLO-04";
    public bool IsOemCertified { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
