using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L650: brwautorizacionsolicitudesnuevoscargospedido.aspx
public record OrderAdditionalChargeAuthorizationDto(
    long Id,
    int CompanyId,
    long OrderId,
    string OrderFolio,
    string AdditionalChargeTypeCode,
    string AdditionalChargeDescription,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    string CurrencyCode,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string RequestedBy,
    DateTime RequestedAtUtc,
    string? Comments
);

public record OrderAdditionalChargeAuthorizationSearchRequest(
    int CompanyId,
    string? Status = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizeOrderAdditionalChargeRequest(
    long Id,
    int CompanyId,
    string Decision, // "AUTORIZAR" | "RECHAZAR"
    decimal AuthorizedAmount,
    string? Comments = null
);

public record OrderAdditionalChargeAuthorizationActionResult(
    bool Success,
    string Message,
    string Status,
    decimal AuthorizedAmount
);

// L651: brwAutorizaCotizaciones.aspx
public record CommercialQuoteAuthorizationDto(
    long Id,
    int CompanyId,
    string QuoteFolio,
    long CustomerId,
    string CustomerName,
    string OriginLocation,
    string DestinationLocation,
    decimal TotalFreightRate,
    decimal DiscountPercentage,
    decimal NetFreightRate,
    string CurrencyCode,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string RequestedBy,
    DateTime RequestedAtUtc,
    string? Remarks
);

public record CommercialQuoteAuthorizationSearchRequest(
    int CompanyId,
    string? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizeCommercialQuoteRequest(
    long Id,
    int CompanyId,
    string Decision, // "AUTORIZAR" | "RECHAZAR"
    string? Remarks = null
);

public record BatchAuthorizeCommercialQuotesRequest(
    int CompanyId,
    List<long> QuoteIds,
    string Decision,
    string? Remarks = null
);

public record CommercialQuoteAuthorizationActionResult(
    bool Success,
    string Message,
    int ProcessedCount
);

// L652: brwAutorizaGasto.aspx
public record TripComplementaryExpenseAuthorizationDto(
    long Id,
    int CompanyId,
    string ExpenseTypeCode,
    string ExpenseConcept,
    string TripFolio,
    string DispatchOrderFolio,
    string UnitNumber,
    long OperatorEmployeeId,
    string OperatorName,
    decimal Amount,
    string CurrencyCode,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string RequestedBy,
    DateTime RequestedAtUtc,
    string? Remarks
);

public record TripComplementaryExpenseAuthorizationSearchRequest(
    int CompanyId,
    string? Status = null,
    string? ExpenseType = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizeTripComplementaryExpenseRequest(
    long Id,
    int CompanyId,
    string Action, // "AUTORIZAR" | "RECHAZAR" | "CANCELAR"
    string? Remarks = null
);

public record TripComplementaryExpenseActionResult(
    bool Success,
    string Message,
    string CurrentStatus
);

// L653: brwAutorizaGastoDescargaECM.aspx
public record EcmDownloadExpenseAuthorizationDto(
    long Id,
    int CompanyId,
    string UnitNumber,
    DateTime DownloadDate,
    long OperatorEmployeeId,
    string OperatorName,
    decimal OriginalExpenseAmount,
    decimal DeductibleExpenseAmount,
    string CurrencyCode,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string RequestedBy,
    DateTime RequestedAtUtc,
    string? Observations
);

public record EcmDownloadExpenseAuthorizationSearchRequest(
    int CompanyId,
    string? Status = null,
    string? UnitNumber = null,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizeEcmDownloadExpenseRequest(
    long Id,
    int CompanyId,
    string Decision, // "AUTORIZAR" | "RECHAZAR"
    decimal DeductibleAmount,
    string? Observations = null
);

public record EcmDownloadExpenseActionResult(
    bool Success,
    string Message,
    string CurrentStatus
);

// L654: brwAutorizaGastoViaticos.aspx
public record PerDiemViaticosAuthorizationDto(
    long Id,
    int CompanyId,
    long EmployeeId,
    string EmployeeName,
    string TravelPurpose,
    DateTime DepartureDate,
    DateTime ReturnDate,
    string TransportMode,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    string CurrencyCode,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string RequestedBy,
    DateTime RequestedAtUtc,
    string? Comments
);

public record PerDiemViaticosAuthorizationSearchRequest(
    int CompanyId,
    string? Status = null,
    string? EmployeeTerm = null,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizePerDiemViaticosRequest(
    long Id,
    int CompanyId,
    string Decision, // "AUTORIZAR" | "RECHAZAR" | "CANCELAR"
    decimal AuthorizedAmount,
    string? Comments = null
);

public record PerDiemViaticosActionResult(
    bool Success,
    string Message,
    string CurrentStatus
);

// L655: brwAutorizaOrdendeCompra.aspx
public record ProcurementPurchaseOrderAuthorizationDto(
    long Id,
    int CompanyId,
    string PurchaseOrderFolio,
    long VendorId,
    string VendorName,
    string DestinationWarehouse,
    string PaymentTerms,
    string InvoiceSeries,
    string InvoiceNumber,
    decimal TotalAmount,
    string CurrencyCode,
    DateTime? PromiseDeliveryDate,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string RequestedBy,
    DateTime RequestedAtUtc,
    string? Remarks
);

public record ProcurementPurchaseOrderAuthorizationSearchRequest(
    int CompanyId,
    string? Status = null,
    string? VendorTerm = null,
    int Page = 1,
    int PageSize = 25
);

public record AuthorizeProcurementPurchaseOrderRequest(
    long Id,
    int CompanyId,
    string Decision, // "AUTORIZAR" | "CANCELAR"
    string? Remarks = null
);

public record ProcurementPurchaseOrderActionResult(
    bool Success,
    string Message,
    string CurrentStatus
);
