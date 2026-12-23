using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Entidad de paridad legacy para brwautorizacionsolicitudesnuevoscargospedido.aspx (Commercial.OrderAdditionalChargeAuthorizationRecords - dbo.e_SolicitudCargoAdicionalPedido).
/// </summary>
public class OrderAdditionalChargeAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long OrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string AdditionalChargeTypeCode { get; set; } = string.Empty;
    public string AdditionalChargeDescription { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADO, RECHAZADO
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Comments { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwAutorizaCotizaciones.aspx (Commercial.CommercialQuoteAuthorizationRecords - dbo.e_Cotizaciones, dbo.e_Cotizaciones_Autorizaciones).
/// </summary>
public class CommercialQuoteAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string QuoteFolio { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public decimal TotalFreightRate { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal NetFreightRate { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADA, RECHAZADA
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Remarks { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwAutorizaGasto.aspx (Treasury.TripComplementaryExpenseAuthorizationRecords - dbo.e_Complementos_Gastos).
/// </summary>
public class TripComplementaryExpenseAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string ExpenseTypeCode { get; set; } = string.Empty;
    public string ExpenseConcept { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public string DispatchOrderFolio { get; set; } = string.Empty;
    public string UnitNumber { get; set; } = string.Empty;
    public long OperatorEmployeeId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADO, RECHAZADO, CANCELADO, ELIMINADO
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Remarks { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwAutorizaGastoDescargaECM.aspx (Fleet.EcmDownloadExpenseAuthorizationRecords - dbo.e_GastosDescargaECM).
/// </summary>
public class EcmDownloadExpenseAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public DateTime DownloadDate { get; set; } = DateTime.UtcNow;
    public long OperatorEmployeeId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public decimal OriginalExpenseAmount { get; set; }
    public decimal DeductibleExpenseAmount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADO, RECHAZADO
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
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
/// Entidad de paridad legacy para brwAutorizaGastoViaticos.aspx (Treasury.PerDiemViaticosAuthorizationRecords - dbo.e_Viaticos_Solicita).
/// </summary>
public class PerDiemViaticosAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public long EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string TravelPurpose { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; } = DateTime.UtcNow;
    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
    public string TransportMode { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADO, CANCELADO, RECHAZADO
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Comments { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Entidad de paridad legacy para brwAutorizaOrdendeCompra.aspx (Procurement.ProcurementPurchaseOrderAuthorizationRecords - dbo.e_OrdendeCompra).
/// </summary>
public class ProcurementPurchaseOrderAuthorizationRecord
{
    public long Id { get; set; }
    public int CompanyId { get; set; }
    public string PurchaseOrderFolio { get; set; } = string.Empty;
    public long VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string DestinationWarehouse { get; set; } = string.Empty;
    public string PaymentTerms { get; set; } = string.Empty;
    public string InvoiceSeries { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public DateTime? PromiseDeliveryDate { get; set; }
    public string AuthorizationStatus { get; set; } = "PENDIENTE"; // PENDIENTE, AUTORIZADA, CANCELADA
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string RequestedBy { get; set; } = string.Empty;
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string? Remarks { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
