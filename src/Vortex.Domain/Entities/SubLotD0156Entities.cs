using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class GeoPointGeofenceLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientId { get; set; }
    public int? RouteId { get; set; }
    public string GeofenceCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string GeoType { get; set; } = "CIRCLE";
    public double CenterLatitude { get; set; }
    public double CenterLongitude { get; set; }
    public int RadiusMeters { get; set; } = 500;
    public string Status { get; set; } = "ACTIVO";
    public bool IsActive { get; set; } = true;

    public virtual ICollection<GeoPointGeofenceVertexItem> Vertices { get; set; } = new List<GeoPointGeofenceVertexItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GeoPointGeofenceVertexItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int GeoPointGeofenceId { get; set; }
    public virtual GeoPointGeofenceLegacyRecord? GeoPointGeofence { get; set; }

    public int VertexOrder { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AttachmentTypeGroupCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public int SortOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeMedicalHistoryRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime ElaborationDateUtc { get; set; } = DateTime.UtcNow;
    public string ElaborationTime { get; set; } = "09:00";
    public string Sex { get; set; } = "Masculino";
    public string Religion { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public virtual ICollection<EmployeeMedicalHistoryDetailItem> Details { get; set; } = new List<EmployeeMedicalHistoryDetailItem>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeMedicalHistoryDetailItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MedicalHistoryId { get; set; }
    public virtual EmployeeMedicalHistoryRecord? MedicalHistory { get; set; }

    public int MedicalTypeId { get; set; }
    public int MedicalSubTypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string SubTypeName { get; set; } = string.Empty;
    public bool IsReviewed { get; set; }
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
