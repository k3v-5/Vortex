using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ExternalRepairWorkOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string WorkOrderFolio { get; set; } = string.Empty; 
    public int UnitTractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string TractorPlate { get; set; } = string.Empty;
    public int CurrentOdometerKm { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorContactPhone { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string ServiceCategory { get; set; } = "MECANICA_GENERAL"; 
    public string FailureDescription { get; set; } = string.Empty;
    public string FailureLocationHighway { get; set; } = string.Empty;
    public decimal AuthorizedBudgetMxn { get; set; }
    public decimal ActualCostMxn { get; set; }
    public string? InvoiceUuid { get; set; }
    public string Status { get; set; } = "GENERADA"; 
    public string AuthorizedByUsername { get; set; } = string.Empty;
    public DateTime? AuthorizedAtUtc { get; set; }
    public DateTime? ReceivedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public string? SelloDigitalSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ShopBayAppointmentCalendar : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AppointmentFolio { get; set; } = string.Empty; 
    public int UnitTractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string TractorPlate { get; set; } = string.Empty;
    public int WorkshopId { get; set; }
    public string WorkshopName { get; set; } = string.Empty;
    public DateTime ScheduledDateUtc { get; set; }
    public decimal EstimatedDurationHours { get; set; } = 4.0m;
    public string ReasonCategory { get; set; } = "PREVENTIVO_PROGRAMADO"; 
    public string OperationalComments { get; set; } = string.Empty;
    public bool IsConfirmed { get; set; } = false;
    public string? ConfirmedByUsername { get; set; }
    public DateTime? ConfirmedAtUtc { get; set; }
    public bool IsReceived { get; set; } = false;
    public DateTime? ReceivedAtUtc { get; set; }
    public int? AssociatedWorkOrderId { get; set; }
    public string Status { get; set; } = "PROGRAMADA"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreventativeMaintenanceSchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int UnitTractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string TractorPlate { get; set; } = string.Empty;
    public string MaintenancePlanName { get; set; } = "SERVICIO_TIPO_B_50K"; 
    public int ServiceIntervalKm { get; set; } = 50000;
    public int ServiceIntervalDays { get; set; } = 90;
    public int LastMaintenanceOdometerKm { get; set; }
    public DateTime LastMaintenanceDateUtc { get; set; }
    public int NextMaintenanceOdometerKm { get; set; }
    public DateTime NextMaintenanceDueDateUtc { get; set; }
    public int CurrentOdometerKm { get; set; }
    public int RemainingKm { get; set; }
    public int WarningKmThreshold { get; set; } = 3000;
    public bool IsOverdue { get; set; } = false;
    public string Status { get; set; } = "VIGENTE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MaintenanceTaskStandard : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TaskCode { get; set; } = string.Empty; 
    public string TaskName { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public string VehicleSystemCode { get; set; } = "MOTOR_Y_LUBRICACION"; 
    public int StandardHours { get; set; } = 2;
    public int StandardMinutes { get; set; } = 30;
    public bool IsPreventative { get; set; } = true;
    public int TriggerIntervalKm { get; set; } = 25000;
    public bool BlocksUnitDispatch { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MaintenanceTaskRequiredSupply : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TaskId { get; set; }
    public string PartItemCode { get; set; } = string.Empty; 
    public string PartDescription { get; set; } = string.Empty;
    public int WarehouseId { get; set; } = 1;
    public decimal StandardQuantity { get; set; } = 1.0m;
    public string UnitOfMeasure { get; set; } = "PIEZA"; 
    public decimal EstimatedUnitCostMxn { get; set; } = 450.0m;
    public bool IsMandatoryReplacement { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
