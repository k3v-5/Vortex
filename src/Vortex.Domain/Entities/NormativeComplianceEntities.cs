using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class VehicleWeightAndDimensionAudit : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string AuditFolio { get; set; } = string.Empty; 
        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public int? Trailer1Id { get; set; }
        public string Trailer1EconomicNumber { get; set; } = string.Empty;
        public int? Trailer2Id { get; set; }
        public string Trailer2EconomicNumber { get; set; } = string.Empty;
        public int? DollyId { get; set; }
        public string DollyEconomicNumber { get; set; } = string.Empty;

        public string ConfigurationCode { get; set; } = "T3-S2"; 
        public string RoadClassification { get; set; } = "ET"; 

        public decimal MaximumAuthorizedWeightKg { get; set; } 
        public decimal ActualGrossWeightKg { get; set; } 
        public decimal TareWeightKg { get; set; } 
        public decimal PayloadWeightKg { get; set; } 
        public decimal OverweightKg { get; set; } 
        public decimal OverweightPercentage { get; set; }

        public decimal TotalLengthMeters { get; set; } 
        public decimal MaxAuthorizedLengthMeters { get; set; } 
        public decimal TotalWidthMeters { get; set; } 
        public decimal TotalHeightMeters { get; set; } 

        public bool HasConnectivityAuthorization { get; set; }
        public string ConnectivityAuthorizationFolio { get; set; } = string.Empty;
        public DateTime? ConnectivityAuthorizationExpiryDateUtc { get; set; }
        public string ScaleTicketFolio { get; set; } = string.Empty;
        public string OriginLocation { get; set; } = string.Empty;
        public string DestinationLocation { get; set; } = string.Empty;

        public string ComplianceStatus { get; set; } = "APROBADO_CONFORME"; 

        public string InspectorNotes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class PhysicalMechanicalInspection : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string InspectionFolio { get; set; } = string.Empty; 
        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public int? OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public string InspectorName { get; set; } = string.Empty;
        public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
        public decimal OdometerKm { get; set; }

        public string InspectionType { get; set; } = "PRE_VIAJE_PATIO"; 

        public string OverallResult { get; set; } = "APROBADO_CONFORME";

        public bool IsOutOfService { get; set; } 
        public string OutOfServiceReason { get; set; } = string.Empty;
        public int? MaintenanceOrderId { get; set; } 

        public string UvaDictamenFolio { get; set; } = string.Empty;
        public string UvaVerificationCenter { get; set; } = string.Empty;
        public string UvaHologramNumber { get; set; } = string.Empty;
        public DateTime? UvaValidityExpirationDateUtc { get; set; }

        public string Comments { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class PhysicalMechanicalInspectionItem : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int InspectionId { get; set; }
        public string SystemCategory { get; set; } = "FRENOS";

        public string ItemConcept { get; set; } = string.Empty; 
        public string ConditionStatus { get; set; } = "OK"; 
        public string DefectDescription { get; set; } = string.Empty;
        public string CorrectiveAction { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class DriverElectronicLogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string LogFolio { get; set; } = string.Empty; 
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public string TripAssignmentFolio { get; set; } = string.Empty;

        public string DutyStatus { get; set; } = "DRIVING";

        public DateTime StartTimeUtc { get; set; } = DateTime.UtcNow;
        public DateTime? EndTimeUtc { get; set; }
        public int DurationMinutes { get; set; }

        public int ContinuousDrivingMinutes { get; set; } 
        public int Accumulated24hDrivingMinutes { get; set; } 
        public int RestPeriodMinutes { get; set; } 
        public decimal WeeklyAccumulatedHours { get; set; } 

        public string LocationName { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public string ViolationType { get; set; } = "NINGUNA";

        public bool IsAlertActive { get; set; }
        public string SupervisorAcknowledgmentNotes { get; set; } = string.Empty;
        public string AcknowledgedBy { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class SctRegulatoryPermit : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string PermitFolio { get; set; } = string.Empty; 
        public string PermitType { get; set; } = "AUTOTRANSPORTE_FEDERAL_CARGA";

        public int? UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public int? TrailerId { get; set; }
        public string IssuedByAuthority { get; set; } = "SICT"; 
        public DateTime IssuedDateUtc { get; set; } = DateTime.UtcNow;
        public DateTime ExpirationDateUtc { get; set; }
        public string Status { get; set; } = "VIGENTE"; 
        public string DocumentUrl { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
