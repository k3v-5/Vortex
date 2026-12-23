using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("GeographicLocalityLegacyRecords", Schema = "Logistics")]
public class GeographicLocalityLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string LocalityName { get; set; } = string.Empty;
    public string? Street { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public int? MunicipalityId { get; set; }
    public string? MunicipalityName { get; set; }
    public string? Neighborhood { get; set; }
    public int CountryId { get; set; } = 1; // 1 = Mexico
    public string? CountryName { get; set; } = "MEXICO";
    public string PostalCode { get; set; } = string.Empty;
    public string? LocalityCode { get; set; }
    public bool BorderCrossing { get; set; }
    public int? ReturnBaseId { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("LocalityPostalCodeItemRecords", Schema = "Logistics")]
public class LocalityPostalCodeItemRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int LocalityId { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public int? MunicipalityId { get; set; }
    public string? MunicipalityName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("LocalityAgreementUsageRecords", Schema = "Logistics")]
public class LocalityAgreementUsageRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int LocalityId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public int RecordId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("MaintenanceCatalogLegacyRecords", Schema = "Workshop")]
public class MaintenanceCatalogLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? AccountingAccountId { get; set; }
    public string? AccountingAccountName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("TireBrandCatalogLegacyRecords", Schema = "TireWarehouse")]
public class TireBrandCatalogLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
