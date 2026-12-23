using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Normalized payment type catalog record for legacy e_TipoPagos (abctiposdepago.aspx / stp_ListarTiposDePagos).
/// </summary>
public class LegacyPaymentTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Clave { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string NombreCorto { get; set; } = string.Empty;
    public string CodigoSat { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Normalized payroll week type catalog record for legacy e_TiposSemanas (abcTiposSemanas.aspx / stp_TiposSemanas_*).
/// </summary>
public class PayrollWeekTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Normalized workshop/fleet service type catalog record for legacy e_TiposServicios (abcTiposServicios.aspx / stp_TiposServicios_*).
/// </summary>
public class ServiceTypeCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Corridor { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Normalized fleet vehicle type catalog record for legacy e_TiposVehiculos (abcTiposVehiculos.aspx / stp_TiposVehiculos_*).
/// Nullable CompanyId marks immutable global system rows (idEmpresa IS NULL in legacy).
/// </summary>
public class VehicleTypeCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int? CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SubType { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
