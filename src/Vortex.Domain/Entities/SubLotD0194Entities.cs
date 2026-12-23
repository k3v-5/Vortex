using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("AccountExecutiveLegacyExtensions", Schema = "Commercial")]
public class AccountExecutiveLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AccountExecutiveRelationshipId { get; set; }
    public AccountExecutiveRelationship? AccountExecutiveRelationship { get; set; }
    public int EmployeeId { get; set; }

    [MaxLength(150)]
    public string EmployeeFullName { get; set; } = string.Empty;

    public int SystemUserId { get; set; }
    public int? RouteStretchId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal AllowedHours { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TripIncidentLegacyExtensions", Schema = "TripIncidents")]
public class TripIncidentLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripOperationalIncidentId { get; set; }
    public TripOperationalIncident? TripOperationalIncident { get; set; }
    public int ReportedByEmployeeId { get; set; }

    [MaxLength(150)]
    public string ReportedByName { get; set; } = string.Empty;

    public int SystemGroupId { get; set; }

    [MaxLength(150)]
    public string SystemGroupName { get; set; } = string.Empty;

    public int FailureTaskId { get; set; }

    [MaxLength(150)]
    public string FailureTaskName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string OperatorComments { get; set; } = string.Empty;

    [MaxLength(500)]
    public string HrComments { get; set; } = string.Empty;

    public int OperationsCauseTypeId { get; set; }

    [MaxLength(150)]
    public string OperationsCauseTypeName { get; set; } = string.Empty;

    public int AgreementId { get; set; }
    public int TrafficIncidentTypeId { get; set; }
    public int TripLogBitacoraId { get; set; }

    [MaxLength(80)]
    public string AssetType { get; set; } = string.Empty;

    [MaxLength(150)]
    public string MonitorNote { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string ClosingComments { get; set; } = string.Empty;

    public DateTime? ClosedAtUtc { get; set; }

    [MaxLength(100)]
    public string? ClosedByUser { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TripIncidentDocumentAttachments", Schema = "TripIncidents")]
public class TripIncidentDocumentAttachment : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripOperationalIncidentId { get; set; }
    public TripOperationalIncident? TripOperationalIncident { get; set; }

    [MaxLength(200)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string FileExtension { get; set; } = string.Empty;

    [MaxLength(120)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    [MaxLength(128)]
    public string ContentSha256 { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("IncidentAgreementCatalogs", Schema = "TripIncidents")]
public class IncidentAgreementCatalog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("ClientIncidentReportRecords", Schema = "TripIncidents")]
public class ClientIncidentReportRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ReporterEmployeeId { get; set; }

    [MaxLength(150)]
    public string ReporterName { get; set; } = string.Empty;

    public DateTime IncidentDateUtc { get; set; } = DateTime.UtcNow;
    public int Hour { get; set; }
    public int Minute { get; set; }
    public int EmployeeId { get; set; }

    [MaxLength(150)]
    public string EmployeeName { get; set; } = string.Empty;

    public int ClientId { get; set; }

    [MaxLength(150)]
    public string ClientName { get; set; } = string.Empty;

    public int UnitId { get; set; }

    [MaxLength(50)]
    public string UnitCode { get; set; } = string.Empty;

    [MaxLength(500)]
    public string OperatorComment { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string IncidentComment { get; set; } = string.Empty;

    public int ClientIncidentTypeId { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("GenericReportDefinitions", Schema = "Executive")]
public class GenericReportDefinition : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ReportTitle { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ProcedureName { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string ParametersList { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string SumEndFields { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string SumStartFields { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string CountEndFields { get; set; } = string.Empty;

    public bool SumRows { get; set; }

    [MaxLength(200)]
    public string ChartProcedureName { get; set; } = string.Empty;

    public bool ClientReleased { get; set; }
    public bool IsAsync { get; set; }

    [MaxLength(500)]
    public string HideColumns { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("FleetEquipmentPlacementLegacyExtensions", Schema = "TrafficAndTripTracking")]
public class FleetEquipmentPlacementLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FleetEquipmentPlacementId { get; set; }
    public FleetEquipmentPlacement? FleetEquipmentPlacement { get; set; }
    public int? DestinationLocationId { get; set; }
    public int UnitId { get; set; }
    public int OperatorId { get; set; }

    [MaxLength(150)]
    public string OperatorName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
