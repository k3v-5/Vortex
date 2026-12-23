using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwconvenioventa.aspx (L788) - Maestro consultable de convenios de venta y reglas de edición/clonación.
/// </summary>
public class CommercialSalesAgreementBrowseRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AgreementCode { get; set; } = string.Empty;
    public string AgreementName { get; set; } = string.Empty;
    public string BusinessUnitName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string? PositioningName { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public string TripType { get; set; } = string.Empty;
    public string CargoType { get; set; } = string.Empty;
    public string? DriverPayType { get; set; }
    public decimal FreightCost { get; set; }
    public int BillingKilometers { get; set; }
    public int OperationalKilometers { get; set; }
    public decimal BilledPercentage { get; set; }
    public bool HasCcpIngress { get; set; }
    public bool HasCcpTransfer { get; set; }
    public bool DoNotStampEmptyDispatch { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string? DeletionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwconvenioventavehiculos.aspx (L789) - Tarifario comercial de rutas y vehículos por kilómetro/viaje.
/// </summary>
public class VehicleRouteTariffConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string VehicleCategory { get; set; } = string.Empty;
    public string TripType { get; set; } = string.Empty;
    public string CargoType { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? CorridorName { get; set; }
    public string? ZoneName { get; set; }
    public decimal PricePerKm { get; set; }
    public decimal TripRate { get; set; }
    public decimal VehicleUnitRate { get; set; }
    public decimal DriverPayPerKm { get; set; }
    public decimal DriverFixedPay { get; set; }
    public decimal DriverPercentagePay { get; set; }
    public decimal OtherCharge { get; set; }
    public bool IsReturnLeg { get; set; }
    public DateTime EffectiveFromUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwCotizador.aspx (L790) - Simulación operativa de rentabilidad, diésel, casetas y sueldo del cotizador.
/// </summary>
public class FreightCostQuotationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string? UnitNumber { get; set; }
    public string? Trailer1Number { get; set; }
    public string? Trailer2Number { get; set; }
    public string RouteSummary { get; set; } = string.Empty;
    public decimal FreightAmount { get; set; }
    public decimal SettlementFreightAmount { get; set; }
    public decimal OperatorPayPercent { get; set; }
    public decimal Kilometers { get; set; }
    public decimal TractorYieldKmPerLiter { get; set; }
    public decimal DieselPricePerLiter { get; set; }
    public decimal Thermo1Liters { get; set; }
    public decimal Thermo2Liters { get; set; }
    public decimal SegmentTollsAmount { get; set; }
    public decimal CashTollsAmount { get; set; }
    public decimal OperatorExpensesAmount { get; set; }
    public decimal UreaAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwCotizador.aspx (L790) - Tramos origen-destino agregados a una cotización operativa.
/// </summary>
public class FreightCostQuotationSegmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int QuotationId { get; set; }
    public int OriginLocationId { get; set; }
    public string OriginName { get; set; } = string.Empty;
    public int DestinationLocationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwcotizadorcrm.aspx (L791) - Cotización comercial CRM por cliente, moneda y totales de conceptos.
/// </summary>
public class CrmSalesQuotationRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CrmClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientRfc { get; set; } = string.Empty;
    public DateTime QuoteDateUtc { get; set; } = DateTime.UtcNow;
    public string CurrencyCode { get; set; } = "PESOS";
    public decimal ExchangeRate { get; set; } = 1.0000m;
    public string Description { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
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
/// brwcotizadorcrm.aspx (L791) - Concepto facturable de una cotización comercial CRM.
/// </summary>
public class CrmSalesQuotationLineRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int QuotationId { get; set; }
    public int ConceptId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal IvaRatePercent { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal RetentionRatePercent { get; set; }
    public decimal RetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwCriticosdeAlmacen.aspx (L792) - Niveles críticos, punto de reorden y existencia por almacén.
/// </summary>
public class WarehouseCriticalStockItemRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string ManagerName { get; set; } = string.Empty;
    public string BaseName { get; set; } = string.Empty;
    public string ProductFamily { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal MinStock { get; set; }
    public decimal MaxStock { get; set; }
    public string? LocationCode { get; set; }
    public string? ShelfCode { get; set; }
    public string? BinCode { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwcuentasportalproveedores.aspx (L793) - Credenciales y acceso de proveedores al portal externo.
/// </summary>
public class VendorPortalAccountRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string PortalUsername { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
