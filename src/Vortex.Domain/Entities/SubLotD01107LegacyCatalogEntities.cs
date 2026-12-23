using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo normalizado por empresa de tipos de grupo empresarial (paridad legacy abcTipoGrupoEmpresa).
/// </summary>
[Table("CompanyGroupTypeCatalogs", Schema = "Governance")]
public class CompanyGroupTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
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

/// <summary>
/// Catálogo normalizado por empresa de tipos de llanta (paridad legacy e_tipoLlanta / abcTipoLlanta).
/// </summary>
[Table("TireTypeCatalogs", Schema = "TireWarehouse")]
public class TireTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }

    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Model { get; set; } = string.Empty;

    [MaxLength(10)]
    public string ConstructionType { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Size { get; set; } = string.Empty;

    public int? MaxLoad { get; set; }

    [MaxLength(10)]
    public string MaxSpeed { get; set; } = string.Empty;

    public int InitialDepth32nds { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal EstimatedUsefulLifeKm { get; set; }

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
