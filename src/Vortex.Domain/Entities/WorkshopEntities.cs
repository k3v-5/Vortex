using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum MaintenanceType
{
    Preventivo = 1,
    Correctivo = 2,
    Predictivo = 3,
    EmergenciaRuta = 4
}

public enum WorkshopTaskStatus
{
    Pendiente = 1,
    EnProceso = 2,
    Pausado = 3,
    Terminado = 4,
    Cancelado = 5
}

public enum ExternalWorkOrderStatus
{
    Borrador = 1,
    Cotizado = 2,
    Autorizado = 3,
    EnReparacion = 4,
    RecibidoConforme = 5,
    FacturadoCxP = 6,
    Rechazado = 7
}

public enum WorkshopAppointmentStatus
{
    Programada = 1,
    Confirmada = 2,
    UnidadEnPatio = 3,
    OrdenGenerada = 4,
    Cancelada = 5,
    NoSePresento = 6
}

public class MaintenanceRoutinePlan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RoutineCode { get; set; } = string.Empty;
    public string RoutineName { get; set; } = string.Empty;
    public string VehicleTargetType { get; set; } = "Tractocamion"; 
    public int EveryKilometers { get; set; }
    public int EveryEngineHours { get; set; }
    public int EveryDays { get; set; }
    public int WarningNoticeKm1 { get; set; }
    public int WarningNoticeKm2 { get; set; }
    public decimal EstimatedStandardCost { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public bool BlocksVehicleOnOverdue { get; set; } = true;
    public string Notes { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<WorkshopStandardTask> Tasks { get; set; } = new List<WorkshopStandardTask>();
}

public class WorkshopStandardTask : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? MaintenanceRoutinePlanId { get; set; }
    public MaintenanceRoutinePlan? MaintenanceRoutinePlan { get; set; }
    public string TaskCode { get; set; } = string.Empty;
    public string TaskName { get; set; } = string.Empty;
    public string SpecialtyCategory { get; set; } = "MecanicaGeneral"; 
    public string Description { get; set; } = string.Empty;
    public int StandardMinutes { get; set; }
    public decimal StandardLaborRatePerHour { get; set; }
    public bool RequiresSpareParts { get; set; }
    public bool IsMandatorySecurityPoint { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<WorkshopTaskSparePartRequirement> RequiredParts { get; set; } = new List<WorkshopTaskSparePartRequirement>();
}

public class WorkshopTaskSparePartRequirement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int WorkshopStandardTaskId { get; set; }
    public WorkshopStandardTask? WorkshopStandardTask { get; set; }
    public int ProductPartId { get; set; }
    public string PartCode { get; set; } = string.Empty;
    public string PartDescription { get; set; } = string.Empty;
    public decimal QuantityRequired { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public decimal EstimatedUnitCost { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopAppointment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AppointmentFolio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = "Tractocamion";
    public int WorkshopFacilityId { get; set; }
    public string WorkshopName { get; set; } = string.Empty;
    public DateTime ScheduledDateTimeUtc { get; set; }
    public MaintenanceType ServiceType { get; set; } = MaintenanceType.Preventivo;
    public int? RoutinePlanId { get; set; }
    public string BayAssigned { get; set; } = "Bahia-1";
    public string OperatorName { get; set; } = string.Empty;
    public string ReasonForVisit { get; set; } = string.Empty;
    public WorkshopAppointmentStatus Status { get; set; } = WorkshopAppointmentStatus.Programada;
    public int? GeneratedWorkOrderId { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExternalWorkshopOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ExternalOrderFolio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public int CurrentOdometerKm { get; set; }
    public int VendorSupplierId { get; set; }
    public string VendorSupplierName { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorContactPhone { get; set; } = string.Empty;
    public string BreakdownLocation { get; set; } = string.Empty;
    public string FailureDescription { get; set; } = string.Empty;
    public decimal QuotedAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public DateTime ServiceDateUtc { get; set; }
    public DateTime? PromisedDeliveryDateUtc { get; set; }
    public DateTime? ActualReceivedDateUtc { get; set; }
    public string ReceivingTechnician { get; set; } = string.Empty;
    public string AuthorizedByUser { get; set; } = string.Empty;
    public string? SecondAuthorizedByUser { get; set; }
    public string AuthorizationDigitalSealSha256 { get; set; } = string.Empty;
    public ExternalWorkOrderStatus Status { get; set; } = ExternalWorkOrderStatus.Borrador;
    public string? AssociatedCxPInvoiceUuid { get; set; }
    public decimal InvoicedAmountFinal { get; set; }
    public string InspectionChecklistResult { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopMechanicTimeLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int WorkOrderId { get; set; }
    public string WorkOrderFolio { get; set; } = string.Empty;
    public int WorkshopStandardTaskId { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public int MechanicEmployeeId { get; set; }
    public string MechanicEmployeeNumber { get; set; } = string.Empty;
    public string MechanicName { get; set; } = string.Empty;
    public string? AssistantMechanicName { get; set; }
    public DateTime StartDateTimeUtc { get; set; }
    public DateTime? EndDateTimeUtc { get; set; }
    public int ActualMinutesElapsed { get; set; }
    public int StandardMinutesAllocated { get; set; }
    public decimal EfficiencyPercentage { get; set; }
    public WorkshopTaskStatus TaskStatus { get; set; } = WorkshopTaskStatus.EnProceso;
    public string DiagnosticNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopTechnicianHelperAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int LeadTechnicianId { get; set; }
    public string LeadTechnicianName { get; set; } = string.Empty;
    public int HelperTechnicianId { get; set; }
    public string HelperTechnicianName { get; set; } = string.Empty;
    public int? BaseFacilityId { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
