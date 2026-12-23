using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.SubcontractorCarriers.Dtos;

public sealed record CarrierOrderReportItemWave02Dto(
    int AgreementId,
    int OrderId,
    string OrderFolio,
    int SubcontractorCarrierId,
    string CarrierCode,
    string CarrierLegalName,
    string RouteDescription,
    decimal FreightSubtotal,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal TotalAgreedAmount,
    string Currency,
    string Status,
    string? ProviderInvoiceUuid);

public sealed record CarrierOrdersReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalFreightSubtotal,
    decimal TotalAgreedAmount,
    IReadOnlyList<CarrierOrderReportItemWave02Dto> Items);

public sealed record RelateOrderCarrierWave02Request(
    int OrderId,
    int SubcontractorCarrierId,
    decimal OrderAmount,
    string? Currency = "MXN",
    string? RouteDescription = null,
    string? PerformedBy = null);

public sealed record CarrierOrderActionWave02Response(
    int AgreementId,
    int OrderId,
    int SubcontractorCarrierId,
    string Status,
    decimal TotalAgreedAmount,
    string Message);
