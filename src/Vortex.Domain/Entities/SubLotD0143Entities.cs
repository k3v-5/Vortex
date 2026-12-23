using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy e_CostoCombustible parity entity (abcDiesel.aspx / stp_Diesel_Insert_v3 / stp_Diesel_Delet).
/// </summary>
public class FuelDieselCostPriceRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public DateTime PriceDate { get; set; } = DateTime.UtcNow;
    public string FuelType { get; set; } = "DIESEL";
    public decimal InteriorCost { get; set; }
    public decimal BorderCost { get; set; }
    public int? SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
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
/// Legacy e_DispositivosMedicion parity entity (abcDispositivosMedicion.aspx / stp_DispositivosMedicion_Guarda).
/// </summary>
public class MeasurementDeviceCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = string.Empty;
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
/// Legacy e_descargaECM parity entity (abcDescargaECM.aspx / stp_ECMDatos_Guarda_v4 / stp_ECMDatos_Elimina_v1).
/// </summary>
public class EcmTelematicsDownloadRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public int DriverId { get; set; }
    public int? SecondDriverId { get; set; }
    public DateTime EcmDateTime { get; set; } = DateTime.UtcNow;
    public decimal TotalPercentage { get; set; }
    public decimal Tolerance { get; set; }
    public decimal ConsumptionLitersLow { get; set; }
    public decimal LitersToChargeLow { get; set; }
    public decimal TotalLow { get; set; }
    public decimal DieselTracking { get; set; }
    public decimal DieselPump { get; set; }
    public decimal LitersToChargeContra { get; set; }
    public decimal TotalContra { get; set; }
    public decimal KmsTracking { get; set; }
    public decimal DieselLiters { get; set; }
    public decimal FuelEfficiency { get; set; }
    public decimal DieselPrice { get; set; }
    public bool WithoutPreviousReset { get; set; }
    public int TotalKms { get; set; }
    public decimal UreaLiters { get; set; }
    public decimal UreaEfficiency { get; set; }
    public int UserBaseId { get; set; }
    public decimal FormulatedBonus { get; set; }
    public int? SettlementId { get; set; }
    public int? SecondDriverSettlementId { get; set; }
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
/// Legacy r_Cargas_DescargasECM parity entity (abcDescargaECM.aspx / stp_relacionCargasDescargasECM_insert).
/// </summary>
public class EcmFuelChargeLinkRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DieselChargeId { get; set; }
    public int EcmDownloadId { get; set; }
    public int UnitId { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
