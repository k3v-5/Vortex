using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class MaintenanceWorkshop : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string WorkshopCode { get; set; } = string.Empty; 
        public string WorkshopName { get; set; } = string.Empty;
        public string WorkshopType { get; set; } = "PROPIO_PATIO"; 
        public string YardLocation { get; set; } = string.Empty; 
        public string Address { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string ManagerName { get; set; } = string.Empty;
        public int CapacityBays { get; set; } = 4; 
        public decimal HourlyLaborRate { get; set; } = 450.0m; 
        public bool IsActive { get; set; } = true;
        public string Status { get; set; } = "ACTIVO";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class DiagnosticTroubleCode : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int SpnCode { get; set; } 
        public int FmiCode { get; set; } 
        public string DtcFormattedCode { get; set; } = string.Empty; 
        public string SystemCategory { get; set; } = "MOTOR"; 
        public string Description { get; set; } = string.Empty;
        public string DashLamp { get; set; } = "AMBER_WARNING"; 
        public string RecommendedAction { get; set; } = string.Empty;
        public bool DerateRisk { get; set; } = false; 
        public int MaxOperatingHoursBeforeLockout { get; set; } = 24; 
        public string Status { get; set; } = "ACTIVO";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class EcmTelematicsIngestion : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int UnitId { get; set; }
        public string UnitEconomicNumber { get; set; } = string.Empty;
        public DateTime IngestionTimestampUtc { get; set; } = DateTime.UtcNow;
        public decimal OdometerKm { get; set; }
        public decimal EngineHours { get; set; }
        public decimal FuelConsumedTotalLiters { get; set; }
        public decimal InstantFuelEconomyKmPerLiter { get; set; }
        public decimal DefLevelPercentage { get; set; } 
        public decimal DefConsumedTotalLiters { get; set; }
        public decimal EngineCoolantTempCelsius { get; set; }
        public decimal EngineOilPressurePsi { get; set; }
        public int ActiveDtcCount { get; set; } = 0;
        public string TelematicsProvider { get; set; } = "SAMSARA"; 
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public bool IsIgnitionOn { get; set; } = true;
        public string Status { get; set; } = "NORMAL"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class WorkshopMaintenanceIncident : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string IncidentFolio { get; set; } = string.Empty; 
        public int UnitId { get; set; }
        public string UnitEconomicNumber { get; set; } = string.Empty;
        public int? OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public DateTime IncidentDateUtc { get; set; } = DateTime.UtcNow;
        public int? DtcId { get; set; }
        public string SpnFmiCode { get; set; } = string.Empty;
        public string SystemCategory { get; set; } = "MOTOR";
        public string SeverityLevel { get; set; } = "MEDIA"; 
        public string DashLamp { get; set; } = "AMBER_WARNING"; 
        public string IncidentDescription { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public bool BlockDispatch { get; set; } = false; 
        public bool BlockOrderCreation { get; set; } = false; 
        public int? WorkshopId { get; set; }
        public string WorkshopName { get; set; } = string.Empty;
        public string AssignedWorkOrderFolio { get; set; } = string.Empty;
        public decimal EstimatedLaborCost { get; set; }
        public decimal EstimatedPartsCost { get; set; }
        public decimal EstimatedTowingCost { get; set; }
        public decimal EstimatedTotalCost { get; set; }
        public bool IsDriverChargeable { get; set; } = false;
        public decimal DriverChargeAmount { get; set; }
        public string Status { get; set; } = "ABIERTO"; 
        public string ResolutionNotes { get; set; } = string.Empty;
        public DateTime? ResolvedAtUtc { get; set; }
        public string? ResolvedBy { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class PredictiveMaintenancePlan : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string PlanCode { get; set; } = string.Empty; 
        public string PlanName { get; set; } = string.Empty;
        public string VehicleModelFamily { get; set; } = string.Empty; 
        public string ServiceType { get; set; } = "SERVICIO_A"; 
        public decimal IntervalKm { get; set; } = 25000.0m;
        public decimal IntervalHours { get; set; } = 500.0m;
        public decimal AdvanceWarningKm { get; set; } = 2000.0m;
        public decimal AdvanceWarningHours { get; set; } = 40.0m;
        public decimal GraceExcessKmAllowed { get; set; } = 1000.0m;
        public decimal EstimatedDurationHours { get; set; } = 6.0m;
        public string ChecklistSummary { get; set; } = string.Empty;
        public string Status { get; set; } = "ACTIVO";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
