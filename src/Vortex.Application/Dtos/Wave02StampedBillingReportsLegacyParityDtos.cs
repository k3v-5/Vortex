using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record StampedBillingDocumentItemWave02Dto(
    long DocumentId,
    string Serie,
    string Folio,
    string TipoComprobante,
    string? UuidSat,
    string RfcReceptor,
    string RazonSocialReceptor,
    DateTime FechaEmision,
    DateTime? FechaTimbrado,
    decimal Subtotal,
    decimal Total,
    string EstadoTimbrado);

public sealed record StampedBillingDocumentsReportWave02Dto(
    long CompanyId,
    string DocumentKind,
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<StampedBillingDocumentItemWave02Dto> Items);

public sealed record CancelStampedInvoiceWave02Request(
    long DocumentId,
    string CancellationReason = "02",
    string? Justification = null,
    string? PerformedBy = null);

public sealed record CancelStampedInvoiceWave02Response(
    long DocumentId,
    string Folio,
    string Status,
    string Message);

public sealed record ExportStampedDocumentsPackageWave02Request(
    List<long> DocumentIds,
    string DeliveryMode = "ZIP",
    string? RecipientEmail = null,
    string? PerformedBy = null);

public sealed record ExportStampedDocumentsPackageWave02Response(
    string DeliveryMode,
    int DocumentCount,
    int PdfCount,
    int XmlCount,
    string PackageToken,
    IReadOnlyList<string> Folios);
