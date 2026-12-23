using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ── L956 brwPartidasRequisiciones.aspx ──

public sealed record RequisitionLineReportRowLegacyDto(
    int Id,
    int CompanyId,
    int RequisitionNumber,
    DateTime RequisitionDateUtc,
    string RequesterName,
    string DestinationName,
    string ProductCode,
    string ProductName,
    int StatusCode,
    string StatusDescription,
    int WarehouseId,
    string WarehouseName,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal RequestedQuantity,
    decimal SuppliedQuantity);

public sealed record SaveRequisitionLineReportLegacyRequest(
    int CompanyId,
    int RequisitionNumber,
    DateTime RequisitionDateUtc,
    string RequesterName,
    string DestinationName,
    string ProductCode,
    string ProductName,
    int StatusCode,
    int WarehouseId,
    string WarehouseName,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal RequestedQuantity,
    decimal SuppliedQuantity,
    string? User = null);

// ── L957, L958, L959 BrwPedidoPendientesAsignar[_v2] & BrwPedidosImportesPendientesFacturar ──

public sealed record PendingBillingOrderLegacyDto(
    int Id,
    int CompanyId,
    int ShippingOrderId,
    int ClientId,
    string ClientName,
    string CustomerInternalFolio,
    bool ShowCustomerInternalFolio,
    string CartaPorteFolio,
    DateTime OrderDateUtc,
    string EconomicNumber,
    string OperatorName,
    string ContainerRef,
    string CurrencyCode,
    bool IsLeaseOrder,
    bool IsBillable,
    decimal SubtotalAmount,
    decimal IvaAmount,
    decimal RetAmount,
    decimal TotalAmount,
    string BillingStatus,
    int? GeneratedInvoiceId,
    string InvoiceSeries,
    bool CanSelectForBilling);

public sealed record PendingBillingOrderOtherChargeLegacyDto(
    int Id,
    int CompanyId,
    int OrderRecordId,
    int ShippingOrderId,
    string ConceptCode,
    string Description,
    string CurrencyCode,
    decimal Amount,
    bool IsInvoiced,
    int? GeneratedInvoiceId);

public sealed record SavePendingBillingOrderLegacyRequest(
    int CompanyId,
    int ShippingOrderId,
    int ClientId,
    string ClientName,
    string CustomerInternalFolio,
    bool ShowCustomerInternalFolio,
    string CartaPorteFolio,
    DateTime OrderDateUtc,
    string EconomicNumber,
    string OperatorName,
    string ContainerRef,
    string CurrencyCode,
    bool IsLeaseOrder,
    bool IsBillable,
    decimal SubtotalAmount,
    decimal IvaAmount,
    decimal RetAmount,
    string BillingStatus = "PENDIENTES",
    string? User = null);

public sealed record SavePendingBillingOrderOtherChargeLegacyRequest(
    int CompanyId,
    int OrderRecordId,
    string ConceptCode,
    string Description,
    string CurrencyCode,
    decimal Amount,
    string? User = null);

public sealed record BillPendingShippingOrdersLegacyRequest(
    int CompanyId,
    int ClientId,
    List<int> OrderRecordIds,
    string BillingMode,
    bool SeparateConcepts = false,
    string InvoiceSeries = "",
    bool EnforceV2CurrencyAndTypeChecks = true,
    string? User = null);

public sealed record BillPendingShippingOtherChargesLegacyRequest(
    int CompanyId,
    int ClientId,
    List<int> OrderRecordIds,
    List<int> OtherChargeRecordIds,
    string? User = null);

public sealed record BillPendingShippingOrdersResultLegacyDto(
    string Message,
    int BilledCount,
    List<int> GeneratedInvoiceIds);

// ── L960 & L961 brwPedidosPendientesAsignar[_v2].aspx ──

public sealed record PendingDispatchOrderLegacyDto(
    int Id,
    int CompanyId,
    string OrderFolio,
    string ClientName,
    string OriginName,
    string DestinationName,
    string TripType,
    int TeamId,
    int UnitId,
    string UnitEconomicNumber,
    string UnitStateFlag,
    string DriverStateFlag,
    bool HasTrailer1,
    bool HasAgreement,
    bool HasTollSegments,
    bool HasTollsCostRows,
    string PreviousTripLastDestination,
    bool MissingCartaPorteInfo,
    int? AssignedDispatchId,
    string CartaPorteFolio,
    string DieselVoucherFolio,
    string DispatchStatus,
    int? CrossingDriverId,
    string SpecialInstructions,
    bool ShowCrossingDropdown);

public sealed record SavePendingDispatchOrderLegacyRequest(
    int CompanyId,
    string OrderFolio,
    string ClientName,
    string OriginName,
    string DestinationName,
    string TripType = "EXPO",
    int TeamId = 0,
    int UnitId = 0,
    string UnitEconomicNumber = "",
    string UnitStateFlag = "DISPONIBLE",
    string DriverStateFlag = "OK",
    bool HasTrailer1 = true,
    bool HasAgreement = true,
    bool HasTollSegments = true,
    bool HasTollsCostRows = true,
    string PreviousTripLastDestination = "",
    bool MissingCartaPorteInfo = false,
    string? User = null);

public sealed record DispatchOrderExecutionResultLegacyDto(
    int RecordId,
    int AssignedDispatchId,
    string DispatchStatus,
    string CartaPorteFolio,
    string DieselVoucherFolio,
    string Message);
