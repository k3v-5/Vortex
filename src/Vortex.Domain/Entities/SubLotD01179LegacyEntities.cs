using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Reporte analítico de partidas de requisiciones de almacén y estatus de surtimiento (brwPartidasRequisiciones.aspx).
/// </summary>
public class RequisitionLineReportLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RequisitionNumber { get; set; }
    public DateTime RequisitionDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string RequesterName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int StatusCode { get; set; } = 1;
    public string StatusDescription { get; set; } = "Pendiente de Surtir";
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal RequestedQuantity { get; set; }
    public decimal SuppliedQuantity { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Pedidos embarcados pendientes o timbrados de facturación v1/v2 (BrwPedidoPendientesAsignar[_v2].aspx, BrwPedidosImportesPendientesFacturar.aspx).
/// </summary>
public class PendingBillingOrderLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string CustomerInternalFolio { get; set; } = string.Empty;
    public bool ShowCustomerInternalFolio { get; set; }
    public string CartaPorteFolio { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow.Date;
    public string EconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string ContainerRef { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public bool IsLeaseOrder { get; set; }
    public bool IsBillable { get; set; } = true;
    public decimal SubtotalAmount { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal RetAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string BillingStatus { get; set; } = "PENDIENTES";
    public int? GeneratedInvoiceId { get; set; }
    public string InvoiceSeries { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Conceptos adicionales e importes de pedido habilitados para facturación granular (BrwPedidosImportesPendientesFacturar.aspx).
/// </summary>
public class PendingBillingOrderOtherChargeRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OrderRecordId { get; set; }
    public int ShippingOrderId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = "MXN";
    public decimal Amount { get; set; }
    public bool IsInvoiced { get; set; }
    public int? GeneratedInvoiceId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Cola operativa de programación, validaciones pre-despacho y generación de Carta Porte v1/v2 (brwPedidosPendientesAsignar[_v2].aspx).
/// </summary>
public class PendingDispatchOrderLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public string TripType { get; set; } = "EXPO";
    public int TeamId { get; set; }
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string UnitStateFlag { get; set; } = "DISPONIBLE";
    public string DriverStateFlag { get; set; } = "OK";
    public bool HasTrailer1 { get; set; } = true;
    public bool HasAgreement { get; set; } = true;
    public bool HasTollSegments { get; set; } = true;
    public bool HasTollsCostRows { get; set; } = true;
    public string PreviousTripLastDestination { get; set; } = string.Empty;
    public bool MissingCartaPorteInfo { get; set; }
    public int? AssignedDispatchId { get; set; }
    public string DispatchStatus { get; set; } = "PENDIENTE";
    public int? CrossingDriverId { get; set; }
    public string SpecialInstructions { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
