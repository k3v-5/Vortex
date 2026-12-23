using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Encabezado normalizado de vales de combustible Diésel/Urea/Gas y modalidad externa o v2
/// (descomposición de e_ValeDiesel para abcValeDiesel.aspx, abcValeDiesel2.aspx y abcValeDieselExterno.aspx).
/// </summary>
public class FuelVoucherMasterRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string VoucherCode { get; set; } = string.Empty;
    public string Mode { get; set; } = "COMPLETO";
    public int? OperatingBaseId { get; set; }
    public OperatingBase? OperatingBase { get; set; }
    public int? AssignmentOrderId { get; set; }
    public AssignmentOrder? AssignmentOrder { get; set; }
    public string? TripFolio { get; set; }
    public int? UnitId { get; set; }
    public Unit? Unit { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string? ReeferUnitCode { get; set; }
    public int? DriverId { get; set; }
    public Employee? Driver { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string? FuelCategoryCode { get; set; }
    public int? FuelStationId { get; set; }
    public FuelGasStationDispensary? FuelStation { get; set; }
    public DateTime VoucherDateUtc { get; set; } = DateTime.UtcNow;
    public bool IsSelfConsumption { get; set; }
    public bool IsFullTank { get; set; }
    public bool IsExternalVoucher { get; set; }
    public bool IsCardVoucher { get; set; }
    public string Status { get; set; } = "PENDIENTE";
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Desglose 1:1 de diésel, impuestos (IEPS/IVA) y lecturas de odómetro/horómetro del vale de combustible.
/// </summary>
public class FuelVoucherDieselLine : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VoucherMasterId { get; set; }
    public FuelVoucherMasterRecord? VoucherMaster { get; set; }
    public int? DieselSupplierId { get; set; }
    public long? DieselWarehouseId { get; set; }
    public WarehouseStore? DieselWarehouse { get; set; }
    public decimal DieselLiters { get; set; }
    public decimal DieselGallons { get; set; }
    public decimal DieselUnitPrice { get; set; }
    public decimal DieselSubtotal { get; set; }
    public decimal DieselIepsRatePerLiter { get; set; }
    public decimal DieselIepsAmount { get; set; }
    public decimal DieselIvaPercent { get; set; } = 16.0m;
    public decimal DieselIvaAmount { get; set; }
    public decimal DieselTotalNet { get; set; }
    public decimal PreviousOdometerKm { get; set; }
    public decimal CurrentOdometerKm { get; set; }
    public decimal PreviousHorometer { get; set; }
    public decimal CurrentHorometer { get; set; }
    public bool IsInitialOdometerLoad { get; set; }
    public decimal YieldKmPerLiter { get; set; }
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
/// Desglose 1:1 de consumos auxiliares de Urea, Gas y autorización por tarjeta del vale.
/// </summary>
public class FuelVoucherAuxiliaryFuelsDetail : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VoucherMasterId { get; set; }
    public FuelVoucherMasterRecord? VoucherMaster { get; set; }
    public int? UreaSupplierId { get; set; }
    public long? UreaWarehouseId { get; set; }
    public WarehouseStore? UreaWarehouse { get; set; }
    public decimal UreaLiters { get; set; }
    public decimal UreaGallons { get; set; }
    public decimal UreaUnitPrice { get; set; }
    public decimal UreaSubtotal { get; set; }
    public decimal UreaIvaAmount { get; set; }
    public decimal UreaTotalNet { get; set; }
    public int? GasSupplierId { get; set; }
    public decimal GasLiters { get; set; }
    public decimal GasGallons { get; set; }
    public decimal GasUnitPrice { get; set; }
    public decimal GasSubtotal { get; set; }
    public decimal GasIvaAmount { get; set; }
    public decimal GasTotalNet { get; set; }
    public decimal GrandTotalNet { get; set; }
    public DateTime? CardAuthorizationDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite 1:1 de reseteo ECM/litros, configuración fiscal, autorización, cancelación, retiro de cargo a operador y retransmisión.
/// </summary>
public class FuelVoucherResetAndGovernanceSatellite : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VoucherMasterId { get; set; }
    public FuelVoucherMasterRecord? VoucherMaster { get; set; }
    public bool IsResetLitros { get; set; }
    public decimal ResetLiters { get; set; }
    public decimal ResetKm { get; set; }
    public decimal ResetYieldKmPerLiter { get; set; }
    public bool SplitIeps { get; set; }
    public bool PricesIncludeTax { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? CancelledBy { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public bool OperatorChargeRemoved { get; set; }
    public string? OperatorChargeRemovedBy { get; set; }
    public DateTime? OperatorChargeRemovedAtUtc { get; set; }
    public int RetransmittedCount { get; set; }
    public DateTime? LastRetransmittedAtUtc { get; set; }
    public DateTime? NotifiedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Satélite 1:1 de propietario permisionario, unidad/operador externo, facturación y liquidación (abcValeDieselExterno.aspx).
/// </summary>
public class FuelVoucherExternalPartnerDetail : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VoucherMasterId { get; set; }
    public FuelVoucherMasterRecord? VoucherMaster { get; set; }
    public int OwnerPartnerId { get; set; }
    public string OwnerPartnerName { get; set; } = string.Empty;
    public int? ExternalCustomerId { get; set; }
    public string? ExternalUnitCode { get; set; }
    public string? ExternalUnitPlates { get; set; }
    public string? ExternalDriverName { get; set; }
    public string? OriginWarehouseOrSupplier { get; set; }
    public bool IsReconciledToInvoice { get; set; }
    public string? InvoiceFolio { get; set; }
    public bool IsSettledInOwnerLiquidation { get; set; }
    public string? OwnerSettlementFolio { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
