using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catalogo de talleres operativos por base operativa (<c>abcTalleres.aspx</c> / <c>mtto_Taller</c>).
/// </summary>
public class WorkshopFacilityLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OperatingBaseId { get; set; }
    public virtual OperatingBase? OperatingBase { get; set; }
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
/// Catalogo de tareas de mantenimiento para maquinaria (<c>abcTareasMaquinaria.aspx</c> / <c>e_TareasMaquinaria</c>).
/// </summary>
public class MachineryTaskCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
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
/// Tarifas de cobro de rendimiento por ano modelo (<c>abcTarifaCobroRendimientoAnioModelo.aspx</c> / <c>e_TarifaCobroRendimiento_AnioModelo</c>).
/// </summary>
public class ModelYearFuelYieldTariff : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ModelYear { get; set; }
    public decimal InitialYieldKmPerLiter { get; set; }
    public decimal? FinalYieldKmPerLiter { get; set; }
    public decimal TariffAmount { get; set; }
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
/// Tarifario autorizado de costeo de combustible Honda (<c>abcTarifaCombustibleHonda.aspx</c> / <c>e_DieselCosteo</c>).
/// </summary>
public class HondaFuelTariffCosting : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public DateTime AuthorizedDateUtc { get; set; }
    public decimal NationalAverageDiesel { get; set; }
    public decimal YieldKmPerLiter { get; set; }
    public decimal DieselFactor { get; set; }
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
/// Tarifario de maniobras por proveedor, concepto y moneda (<c>abcTarifarioManiobras.aspx</c> / <c>e_TarifarioManiobras</c>).
/// </summary>
public class ManeuverTariffLegacySchedule : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProviderId { get; set; }
    public virtual BeneficiaryMaster? Provider { get; set; }
    public int ServiceTypeId { get; set; }
    public virtual BillingConceptCatalogItem? ServiceType { get; set; }
    public decimal Amount { get; set; }
    public int VatPercentage { get; set; }
    public decimal VatAmount { get; set; }
    public int VatRetentionPercentage { get; set; }
    public decimal VatRetentionAmount { get; set; }
    public string Currency { get; set; } = "PESOS";
    public decimal TotalAmount { get; set; }
    public bool ChargeToCustomer { get; set; }
    public bool PrintVoucher { get; set; }
    public bool OnCredit { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
