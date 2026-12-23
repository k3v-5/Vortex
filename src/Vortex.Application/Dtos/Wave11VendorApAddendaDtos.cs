using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AssociateVendorInvoiceTripWave11Request(
    int CompanyId,
    int VendorPayableInvoiceId,
    int TripId,
    string TripFolio,
    string AssociationType,
    decimal AllocatedAmount,
    bool HasXmlDocument = true,
    bool HasPdfDocument = true,
    bool RequireBothXmlAndPdf = false,
    string? TargetSubStatus = null,
    string PerformedBy = "SYSTEM");

public record UnlinkVendorInvoiceTripWave11Request(
    int CompanyId,
    int AssociationId,
    string PerformedBy = "SYSTEM");

public record VendorTripAssociationRowWave11Dto(
    int Id,
    int VendorPayableInvoiceId,
    int TripId,
    string TripFolio,
    string AssociationType,
    decimal AllocatedAmount,
    string Status);

public record UpdateCfdiSatCancellationDateWave11Request(
    long CompanyId,
    long CfdiDocumentId,
    DateTime SatCancelledDateUtc,
    string PerformedBy = "SYSTEM");

public record BatchGenerateAddendaWave11Request(
    int CompanyId,
    IReadOnlyList<int> FreightInvoiceIds,
    string AddendaFormat,
    string PurchaseOrderNumber = "",
    string CedisStoreCode = "",
    bool RegenerateExisting = false,
    bool DeleteAddenda = false,
    string PerformedBy = "SYSTEM");

public record BatchGenerateAddendaWave11Response(
    int ProcessedCount,
    string AddendaFormat,
    string Message);
