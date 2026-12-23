using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record InspectionDamageRowWave07Dto(
    int ItemId,
    int InspectionRecordId,
    string Folio,
    string Category,
    string PointDescription,
    string DefectSeverity,
    string? CorrectiveAction);

public record SaveOrDeleteInspectionDamageWave07Request(
    int? ItemId,
    int InspectionRecordId,
    string Category,
    string PointDescription,
    string DefectSeverity,
    string? CorrectiveAction,
    bool Delete = false);

public record OrderAttachmentRowWave07Dto(
    int AttachmentId,
    int FreightOrderId,
    string DocumentTypeName,
    string FileName,
    string? StorageUrl);

public record ManageOrderAttachmentWave07Request(
    int? AttachmentId,
    int FreightOrderId,
    string DocumentTypeName,
    string FileName,
    string StorageUrl,
    bool Delete = false);

public record LinkOrdersToInvoiceWave07Request(
    IReadOnlyList<int> FreightOrderIds,
    string InvoiceFolio,
    bool IsUsaInvoice = false);

public record AssignTrailerToOrderWave07Request(
    int FreightOrderId,
    string TrailerCode);

public record MaintenanceSupplierRowWave07Dto(
    int BeneficiaryId,
    string BeneficiaryCode,
    string Rfc,
    string BusinessName,
    string? BankClabe);

public record UpsertVendorExternalInvoiceWave07Request(
    int? InvoiceId,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    string InvoiceSeries,
    string InvoiceFolio,
    decimal Subtotal,
    decimal TaxIva,
    decimal TotalAmount,
    bool IsWithoutXml,
    bool Delete = false);

public record VendorCxpApplicationRowWave07Dto(
    int InvoiceId,
    string VendorName,
    string InvoiceFolio,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal CurrentBalance,
    string Status);
