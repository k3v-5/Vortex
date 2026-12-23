using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Registro normalizado de horas de termógrafo, litros diésel y seguimiento operativo de bitácora thermo
/// (<c>abcvalesdieselthermo.aspx</c> -> <c>stp_DieselThermos_Select_v3</c>, <c>stp_DieselThermos_Guarda_v2</c>,
/// <c>stp_seguimiento_Asignacion_Thermo_v3</c>, <c>stp_CargasDieselthermo_Liquidacion</c>).
/// </summary>
public class ReeferDieselLogRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AssignmentOrderId { get; set; }
    public AssignmentOrder? AssignmentOrder { get; set; }
    public int? TrailerId { get; set; }
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public int? ReeferUnitAssetId { get; set; }
    public ReeferUnitAsset? ReeferUnitAsset { get; set; }
    public string TripStatus { get; set; } = "EN_RUTA";
    public decimal InitialEngineHours { get; set; }
    public decimal FinalEngineHours { get; set; }
    public decimal LastSettlementEngineHours { get; set; }
    public decimal LoadedLiters { get; set; }
    public decimal HoursDelta { get; set; }
    public decimal LitersPerHourRate { get; set; }
    public decimal FuelUnitPrice { get; set; }
    public decimal TotalFuelAmount { get; set; }
    public int? SettlementId { get; set; }
    public bool IsSettled { get; set; }
    public DateTime? LoadingStartedAtUtc { get; set; }
    public DateTime? UnloadingStartedAtUtc { get; set; }
    public DateTime? RouteEndedAtUtc { get; set; }
    public decimal? ActualTemperatureCelsius { get; set; }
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
/// Catálogo normalizado de métodos y formas de pago aplicables a venta interna de refacciones
/// (<c>abcVentaInternaRefacciones.aspx</c> -> <c>e_MetodoPago_VentaInterna</c>).
/// </summary>
public class InternalSalePaymentMethodCatalog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string MethodKind { get; set; } = "METODO_PAGO";
    public string Code { get; set; } = string.Empty;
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
/// Encabezado normalizado de venta interna de refacciones a trabajadores o propietarios/permisionarios
/// (<c>abcVentaInternaRefacciones.aspx</c> -> <c>e_VentaInternaRefacciones</c>).
/// </summary>
public class InternalSparePartsSale : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime RequestDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime SaleDateUtc { get; set; } = DateTime.UtcNow;
    public string RequisitionStatus { get; set; } = "PENDIENTE";
    public int WarehouseId { get; set; }
    public WarehouseLocation? Warehouse { get; set; }
    public int? EmployeeId { get; set; }
    public int? OwnerPartnerId { get; set; }
    public int? LoanAgreementId { get; set; }
    public int? PartnerDeductionId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentForm { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public decimal SubtotalAmount { get; set; }
    public decimal TotalNetAmount { get; set; }
    public bool IsSettledInPayroll { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public string? ClosedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Partida individual de venta interna de refacciones con porcentaje agregado e importe neto
/// (<c>abcVentaInternaRefacciones.aspx</c> -> <c>e_VentaInternaRefacciones_Detalle</c>).
/// </summary>
public class InternalSparePartsSaleDetail : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int InternalSparePartsSaleId { get; set; }
    public InternalSparePartsSale? Sale { get; set; }
    public int WarehouseId { get; set; }
    public int PartItemId { get; set; }
    public WarehousePartItem? PartItem { get; set; }
    public string PartCode { get; set; } = string.Empty;
    public string PartDescription { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal MarkupPercentage { get; set; }
    public decimal NetAmount { get; set; }
    public bool RequiresSerialNumber { get; set; }
    public string SerialNumbersCsv { get; set; } = string.Empty;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Registro documental generado al cierre de venta interna de refacciones
/// (<c>abcVentaInternaRefacciones.aspx</c> -> <c>e_VentaInternaRefacciones_Doctos</c>).
/// </summary>
public class InternalSparePartsSaleDocument : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int InternalSparePartsSaleId { get; set; }
    public InternalSparePartsSale? Sale { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public string Sha256Hash { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
