using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TripOperationalIncident : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string IncidentFolio { get; set; } = string.Empty; 

    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? TrailerId { get; set; }
    public string? TrailerEconomicNumber { get; set; }
    public int OperatorId { get; set; }
    public string OperatorFullName { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    public DateTime IncidentDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ReportedDateUtc { get; set; } = DateTime.UtcNow;
    public string IncidentLocation { get; set; } = string.Empty; 
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public int IncidentTypeId { get; set; }
    public string IncidentTypeCode { get; set; } = string.Empty; 
    public string SeverityLevel { get; set; } = "MEDIA"; 

    public int EstimatedDelayMinutes { get; set; } 
    public decimal EstimatedEconomicCost { get; set; } 
    public string Description { get; set; } = string.Empty;
    public string ImmediateActionTaken { get; set; } = string.Empty;

    public string Status { get; set; } = "ABIERTA"; 
    public bool IsResolved { get; set; } = false;
    public DateTime? ResolvedDateUtc { get; set; }
    public string? ResolutionSummary { get; set; }
    public string? RootCauseCategory { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerIncidentNotification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string NotificationFolio { get; set; } = string.Empty; 
    public int IncidentId { get; set; }
    public string IncidentFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerContactName { get; set; } = string.Empty;
    public string CustomerContactEmail { get; set; } = string.Empty;

    public DateTime NotificationDateUtc { get; set; } = DateTime.UtcNow;
    public string NotificationMethod { get; set; } = "CORREO_AUTOMATICO"; 

    public DateTime OriginalDeliveryEtaUtc { get; set; }
    public DateTime RescheduledDeliveryEtaUtc { get; set; }
    public int DelayImpactMinutes { get; set; }
    public string JustificationReason { get; set; } = string.Empty;

    public string ClientAcknowledgmentStatus { get; set; } = "PENDIENTE_ACUSE"; 
    public string? ClientAcknowledgmentNotes { get; set; }
    public DateTime? AcknowledgedDateUtc { get; set; }
    public string? AcknowledgedByContact { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerServiceLevelAgreementIncident : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty; 
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string IncidentTypeCode { get; set; } = string.Empty; 

    public int AllowedGracePeriodMinutes { get; set; } = 60; 
    public decimal PenaltyPerHourExcessAmount { get; set; } = 500.00m; 
    public decimal MaxPenaltyCapAmount { get; set; } = 10000.00m; 
    public bool RequiresPoliceReportForForceMajeure { get; set; } = false; 
    public bool AllowDeductionFromFreightInvoice { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripIncidentTypeCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TypeCode { get; set; } = string.Empty; 
    public string TypeName { get; set; } = string.Empty;
    public string Category { get; set; } = "MECANICA"; 
    public string DefaultSeverityLevel { get; set; } = "MEDIA"; 
    public bool RequiresImmediateCustomerAlert { get; set; } = true;
    public bool RequiresSupervisorIntervention { get; set; } = false;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
