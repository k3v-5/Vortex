using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Satélite 1:1 de parámetros patronales y cálculo de quincena/riesgo de trabajo por empresa (<c>abcParametrosEmpresa.aspx</c>).
/// </summary>
public class CompanyPayrollRiskProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ImssEmployerRegistration { get; set; } = string.Empty;
    public int? WorkRiskClassId { get; set; }
    public string WorkRiskClassName { get; set; } = string.Empty;
    public decimal FortnightEndCalculationDays { get; set; }
    public decimal WorkRiskFactor { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo normalizado de clases y primas de riesgo de trabajo IMSS (<c>stp_RiesgoTrabajo_List</c>).
/// </summary>
public class WorkRiskClassCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal DefaultPrimeFactor { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de parámetros operativos de ruta por empresa (<c>abcParametrosRuta.aspx</c> / <c>e_ParametrosRuta</c>).
/// </summary>
public class CompanyRouteParameterRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string RouteType { get; set; } = string.Empty;
    public string AssetType { get; set; } = string.Empty;
    public bool IsHazardousMaterial { get; set; }
    public string SctConfigurationCode { get; set; } = string.Empty;
    public string SatProductServiceCode { get; set; } = string.Empty;
    public decimal FuelEfficiencyKmPerLiter { get; set; }
    public bool IsRefrigerated { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Bitácora técnica de comandos AVL / SMS emitidos al ejecutar paro o reactivación de motor (<c>usp_Fleet_ParoDeMotorV2_List</c>).
/// </summary>
public class RemoteEngineCutDispatchLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ProtocolId { get; set; }
    public string Imei { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string DevicePhone { get; set; } = string.Empty;
    public string ActionType { get; set; } = "Activar";
    public string CommandText { get; set; } = string.Empty;
    public string Voltage { get; set; } = string.Empty;
    public string GpsSignal { get; set; } = string.Empty;
    public int SpeedKmH { get; set; }
    public string Latitude { get; set; } = string.Empty;
    public string Longitude { get; set; } = string.Empty;
    public DateTime PositionTimestampUtc { get; set; } = DateTime.UtcNow;
    public string AuthorizedBy { get; set; } = string.Empty;
    public string DispatchStatus { get; set; } = "ACTIVO";
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite 1:1 de visibilidad operativa de patios sobre <c>YardFacility</c> (<c>abcPatios.aspx</c>).
/// </summary>
public class YardFacilityLegacyVisibility : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int YardFacilityId { get; set; }
    public bool ShowInHistory { get; set; }
    public bool HideInTracking { get; set; }
    public bool ShowInOperatorApp { get; set; }
    public bool IsGrouping { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite 1:1 de metadatos operativos para modificación de pedidos (<c>abcPedidoModificado.aspx</c>).
/// </summary>
public class ShippingOrderModificationMetadata : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public string BusinessUnitCode { get; set; } = string.Empty;
    public string TripType { get; set; } = string.Empty;
    public string ContainerSizeCode { get; set; } = string.Empty;
    public string WeightUnitCode { get; set; } = "KGM";
    public string MeasureUnitCode { get; set; } = "KGM";
    public string OriginFacilityCode { get; set; } = string.Empty;
    public string DestinationFacilityCode { get; set; } = string.Empty;
    public string TransportMode { get; set; } = "TERRESTRE";
    public bool RequiresAppointment { get; set; }
    public string ModificationNotes { get; set; } = string.Empty;
    public string LastModifiedAction { get; set; } = "UPDATE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Equipo requerido especificado por el cliente en modificación de pedido (<c>stp_PedidoModificado_Equipo_Requerido_*</c>).
/// </summary>
public class ShippingOrderRequiredEquipment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public string EquipmentTypeCode { get; set; } = string.Empty;
    public string EquipmentDescription { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public bool RequiresTemperatureControl { get; set; }
    public decimal? TemperatureMinCelsius { get; set; }
    public decimal? TemperatureMaxCelsius { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
