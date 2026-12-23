using System;
using System.Collections.Generic;
using Vortex.Common.Results;

namespace Vortex.Application.Common.Documents;

public sealed record CfdiPdfLineItem(
    string ClaveProdServ,
    decimal Quantity,
    string Unit,
    string Description,
    decimal UnitPrice,
    decimal Subtotal);

public sealed record CfdiPdfDocumentRequest(
    string Folio,
    string Serie,
    DateTime IssueDateUtc,
    string EmitterRfc,
    string EmitterName,
    string EmitterTaxRegime,
    string ExpeditionPlace,
    string ReceiverRfc,
    string ReceiverName,
    string ReceiverTaxRegime,
    string CfdiUse,
    string PaymentForm,
    string PaymentMethod,
    string Currency,
    decimal Subtotal,
    decimal TaxIvaAmount,
    decimal RetentionIvaAmount,
    decimal Total,
    IReadOnlyList<CfdiPdfLineItem> Items,
    string? Uuid = null,
    DateTime? StampedAtUtc = null,
    string? SatCertificateNumber = null,
    string? CfdiDigitalStamp = null,
    string? SatDigitalStamp = null,
    string? SatOriginalString = null,
    string? QrVerificationUrl = null);

public sealed record PayrollConceptLine(
    string Type,
    string Code,
    string Description,
    decimal TaxedAmount,
    decimal ExemptAmount);

public sealed record PayrollReceiptPdfRequest(
    string Folio,
    string PeriodLabel,
    DateTime PaymentDateUtc,
    string EmployerRfc,
    string EmployerName,
    string EmployeeNumber,
    string EmployeeName,
    string EmployeeRfc,
    string EmployeeCurp,
    string EmployeeNss,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetPay,
    IReadOnlyList<PayrollConceptLine> Concepts,
    string? Uuid = null);

public sealed record TabularReportPdfRequest(
    string Title,
    string Subtitle,
    string CompanyName,
    IReadOnlyList<string> Headers,
    IReadOnlyList<IReadOnlyList<string>> Rows,
    string? FooterNote = null);

public interface IPdfDocumentService
{
    Result<byte[]> GenerateCfdiInvoicePdf(CfdiPdfDocumentRequest request);
    Result<byte[]> GeneratePayrollReceiptPdf(PayrollReceiptPdfRequest request);
    Result<byte[]> GenerateTabularReportPdf(TabularReportPdfRequest request);
}
