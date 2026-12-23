using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record UnlinkedInvoiceOrderItemWave02Dto(
    int OrderId,
    string Folio,
    int CustomerId,
    string CustomerName,
    string AssignmentOrderFolio,
    DateTime OrderDateUtc,
    decimal FreightRateAmount,
    decimal TotalAmount,
    string Status,
    int CartaPorteCount);

public sealed record UnlinkedInvoiceOrdersReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalFreightAmount,
    IReadOnlyList<UnlinkedInvoiceOrderItemWave02Dto> Items);

public sealed record LinkOrderToInvoiceWave02Request(
    int OrderId,
    int InvoiceId,
    string? PerformedBy = null);

public sealed record LinkOrderToInvoiceWave02Response(
    int OrderId,
    string OrderFolio,
    string InvoiceFolio,
    string Message);

public sealed record ReleaseOrderCartaPorteWave02Request(
    int OrderId,
    int? CartaPorteComprobanteId = null,
    string? PerformedBy = null);

public sealed record ReleaseOrderCartaPorteWave02Response(
    int OrderId,
    int ReleasedCount,
    string Message);

public sealed record DispatchedOrderWithoutPoItemWave02Dto(
    int OrderId,
    string Folio,
    int CustomerId,
    string CustomerName,
    string AssignmentOrderFolio,
    DateTime OrderDateUtc,
    string OriginLocationName,
    string DestinationLocationName,
    decimal TotalAmount,
    string Status);

public sealed record DispatchedOrdersWithoutPoReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<DispatchedOrderWithoutPoItemWave02Dto> Items);

public sealed record OrderWithoutInvoicedAmountItemWave02Dto(
    int OrderId,
    string Folio,
    int CustomerId,
    string CustomerName,
    string AssignmentOrderFolio,
    string InvoiceFolio,
    DateTime OrderDateUtc,
    decimal FreightRateAmount,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Status);

public sealed record OrdersWithoutInvoicedAmountsReportWave02Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<OrderWithoutInvoicedAmountItemWave02Dto> Items);

public sealed record UpdateOrderInvoicedAmountWave02Request(
    int OrderId,
    decimal FreightRateAmount,
    string? PerformedBy = null);

public sealed record UpdateOrderInvoicedAmountWave02Response(
    int OrderId,
    string OrderFolio,
    decimal FreightRateAmount,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string Message);
