using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo normalizado por empresa de tipos de uso de llantas (paridad legacy e_TipoDeUsoLlanta / abcTipoDeUso).
/// </summary>
[Table("TireUsageTypeCatalogs", Schema = "TireWarehouse")]
public class TireUsageTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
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
