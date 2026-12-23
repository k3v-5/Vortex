using System;
using System.Globalization;
using Vortex.Application.Common.Documents;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Documents;

public sealed class VortexPdfDocumentService : IPdfDocumentService
{
    public Result<byte[]> GenerateCfdiInvoicePdf(CfdiPdfDocumentRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.EmitterRfc))
            return Result<byte[]>.Failure("Los datos del CFDI y RFC emisor son obligatorios para generar el PDF.", "PDF_INVALID_REQUEST");

        var pdf = new PdfWriterEngine();
        DrawCfdiHeader(pdf, request);

        pdf.DrawFilledRect(PdfWriterEngine.MarginLeft, pdf.CurrentY - 14, PdfWriterEngine.ContentWidth, 18, 0.91, 0.93, 0.96);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 4, pdf.CurrentY - 9, "ClaveProd", 8, true);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 62, pdf.CurrentY - 9, "Cant.", 8, true);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 98, pdf.CurrentY - 9, "Unidad", 8, true);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 145, pdf.CurrentY - 9, "Descripción", 8, true);
        pdf.DrawRightText(505, pdf.CurrentY - 9, "P. Unitario", 8, true);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY - 9, "Importe", 8, true);
        pdf.Advance(24);

        foreach (var item in request.Items)
        {
            pdf.EnsureSpace(20, () => DrawCfdiHeader(pdf, request));
            pdf.DrawText(PdfWriterEngine.MarginLeft + 4, pdf.CurrentY, Truncate(item.ClaveProdServ, 10), 8);
            pdf.DrawText(PdfWriterEngine.MarginLeft + 62, pdf.CurrentY, item.Quantity.ToString("N2", CultureInfo.InvariantCulture), 8);
            pdf.DrawText(PdfWriterEngine.MarginLeft + 98, pdf.CurrentY, Truncate(item.Unit, 9), 8);
            pdf.DrawText(PdfWriterEngine.MarginLeft + 145, pdf.CurrentY, Truncate(item.Description, 46), 8);
            pdf.DrawRightText(505, pdf.CurrentY, Money(item.UnitPrice), 8);
            pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY, Money(item.Subtotal), 8);
            pdf.DrawLine(PdfWriterEngine.MarginLeft, pdf.CurrentY - 4, PdfWriterEngine.MarginRight, pdf.CurrentY - 4, 0.3, 0.88);
            pdf.Advance(14);
        }

        pdf.EnsureSpace(90);
        pdf.Advance(6);
        pdf.DrawRightText(485, pdf.CurrentY, "Subtotal:", 9, true);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY, $"{Money(request.Subtotal)} {request.Currency}", 9);
        pdf.Advance(13);
        pdf.DrawRightText(485, pdf.CurrentY, "IVA Trasladado:", 9, true);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY, Money(request.TaxIvaAmount), 9);
        pdf.Advance(13);
        if (request.RetentionIvaAmount > 0m)
        {
            pdf.DrawRightText(485, pdf.CurrentY, "Retención IVA 4%:", 9, true);
            pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY, $"-{Money(request.RetentionIvaAmount)}", 9);
            pdf.Advance(13);
        }
        pdf.DrawRightText(485, pdf.CurrentY, "TOTAL:", 10, true);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY, $"{Money(request.Total)} {request.Currency}", 10, true);
        pdf.Advance(18);

        if (!string.IsNullOrWhiteSpace(request.Uuid))
        {
            pdf.EnsureSpace(120);
            pdf.DrawLine(PdfWriterEngine.MarginLeft, pdf.CurrentY, PdfWriterEngine.MarginRight, pdf.CurrentY, 0.8, 0.35);
            pdf.Advance(12);
            pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, "TIMBRE FISCAL DIGITAL SAT", 9, true);
            pdf.Advance(12);
            pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY,
                $"Folio Fiscal (UUID): {request.Uuid}   |   Certificado SAT: {request.SatCertificateNumber ?? "N/D"}   |   Timbrado: {request.StampedAtUtc:yyyy-MM-dd HH:mm:ss} UTC", 8);
            pdf.Advance(12);
            if (!string.IsNullOrWhiteSpace(request.CfdiDigitalStamp))
                pdf.DrawWrappedText(PdfWriterEngine.MarginLeft, PdfWriterEngine.ContentWidth, $"Sello Digital CFDI: {request.CfdiDigitalStamp}", 7, 9);
            if (!string.IsNullOrWhiteSpace(request.SatDigitalStamp))
                pdf.DrawWrappedText(PdfWriterEngine.MarginLeft, PdfWriterEngine.ContentWidth, $"Sello Digital SAT: {request.SatDigitalStamp}", 7, 9);
            if (!string.IsNullOrWhiteSpace(request.SatOriginalString))
                pdf.DrawWrappedText(PdfWriterEngine.MarginLeft, PdfWriterEngine.ContentWidth, $"Cadena Original SAT: {request.SatOriginalString}", 7, 9);
            if (!string.IsNullOrWhiteSpace(request.QrVerificationUrl))
                pdf.DrawWrappedText(PdfWriterEngine.MarginLeft, PdfWriterEngine.ContentWidth, $"Verificación QR SAT: {request.QrVerificationUrl}", 7, 9);
        }

        return Result<byte[]>.Success(pdf.BuildBytes());
    }

    public Result<byte[]> GeneratePayrollReceiptPdf(PayrollReceiptPdfRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.EmployerRfc) || string.IsNullOrWhiteSpace(request.EmployeeName))
            return Result<byte[]>.Failure("Los datos del patrón y empleado son obligatorios.", "PDF_INVALID_REQUEST");

        var pdf = new PdfWriterEngine();
        pdf.DrawFilledRect(PdfWriterEngine.MarginLeft, pdf.CurrentY - 22, PdfWriterEngine.ContentWidth, 26, 0.11, 0.22, 0.34);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 8, pdf.CurrentY - 12, $"RECIBO DE NÓMINA CFDI · {request.Folio}", 11, true, 0.98);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 8, pdf.CurrentY - 12, $"Pago: {request.PaymentDateUtc:yyyy-MM-dd}", 9, false, 0.95);
        pdf.Advance(36);

        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"Patrón: {request.EmployerName} ({request.EmployerRfc})", 9, true);
        pdf.Advance(12);
        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"Colaborador [{request.EmployeeNumber}]: {request.EmployeeName} · RFC {request.EmployeeRfc} · NSS {request.EmployeeNss}", 8.5);
        pdf.Advance(12);
        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"CURP: {request.EmployeeCurp}   |   Periodo: {request.PeriodLabel}", 8.5);
        pdf.Advance(18);

        pdf.DrawFilledRect(PdfWriterEngine.MarginLeft, pdf.CurrentY - 14, PdfWriterEngine.ContentWidth, 18, 0.91, 0.93, 0.96);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 4, pdf.CurrentY - 9, "Tipo / Clave", 8, true);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 100, pdf.CurrentY - 9, "Concepto", 8, true);
        pdf.DrawRightText(485, pdf.CurrentY - 9, "Gravado", 8, true);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY - 9, "Exento", 8, true);
        pdf.Advance(22);

        foreach (var c in request.Concepts)
        {
            pdf.EnsureSpace(18);
            pdf.DrawText(PdfWriterEngine.MarginLeft + 4, pdf.CurrentY, $"{c.Type} {c.Code}", 8);
            pdf.DrawText(PdfWriterEngine.MarginLeft + 100, pdf.CurrentY, Truncate(c.Description, 46), 8);
            pdf.DrawRightText(485, pdf.CurrentY, Money(c.TaxedAmount), 8);
            pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY, Money(c.ExemptAmount), 8);
            pdf.Advance(13);
        }

        pdf.Advance(10);
        pdf.DrawLine(PdfWriterEngine.MarginLeft, pdf.CurrentY + 4, PdfWriterEngine.MarginRight, pdf.CurrentY + 4);
        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY - 10, $"Percepciones: {Money(request.TotalPerceptions)}", 9, true);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 185, pdf.CurrentY - 10, $"Deducciones: {Money(request.TotalDeductions)}", 9, true);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 4, pdf.CurrentY - 10, $"NETO A PAGAR: {Money(request.NetPay)} MXN", 10, true);
        if (!string.IsNullOrWhiteSpace(request.Uuid))
        {
            pdf.Advance(26);
            pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"UUID Timbre Nómina: {request.Uuid}", 8);
        }

        return Result<byte[]>.Success(pdf.BuildBytes());
    }

    public Result<byte[]> GenerateTabularReportPdf(TabularReportPdfRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Title))
            return Result<byte[]>.Failure("El título del reporte tabular es obligatorio.", "PDF_INVALID_REQUEST");

        var pdf = new PdfWriterEngine();
        pdf.DrawFilledRect(PdfWriterEngine.MarginLeft, pdf.CurrentY - 22, PdfWriterEngine.ContentWidth, 26, 0.11, 0.22, 0.34);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 8, pdf.CurrentY - 12, Truncate(request.Title, 58), 11, true, 0.98);
        pdf.Advance(32);
        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"{request.CompanyName} · {request.Subtitle}", 8.5, false, 0.3);
        pdf.Advance(16);

        int colCount = Math.Max(1, request.Headers.Count);
        double colWidth = PdfWriterEngine.ContentWidth / colCount;
        pdf.DrawFilledRect(PdfWriterEngine.MarginLeft, pdf.CurrentY - 14, PdfWriterEngine.ContentWidth, 18, 0.91, 0.93, 0.96);
        for (int i = 0; i < request.Headers.Count; i++)
        {
            pdf.DrawText(PdfWriterEngine.MarginLeft + (i * colWidth) + 3, pdf.CurrentY - 9, Truncate(request.Headers[i], 22), 8, true);
        }
        pdf.Advance(22);

        foreach (var row in request.Rows)
        {
            pdf.EnsureSpace(16);
            for (int i = 0; i < Math.Min(colCount, row.Count); i++)
            {
                pdf.DrawText(PdfWriterEngine.MarginLeft + (i * colWidth) + 3, pdf.CurrentY, Truncate(row[i], 24), 8);
            }
            pdf.Advance(13);
        }

        if (!string.IsNullOrWhiteSpace(request.FooterNote))
        {
            pdf.Advance(10);
            pdf.DrawWrappedText(PdfWriterEngine.MarginLeft, PdfWriterEngine.ContentWidth, request.FooterNote, 7.5, 10);
        }

        return Result<byte[]>.Success(pdf.BuildBytes());
    }

    private static void DrawCfdiHeader(PdfWriterEngine pdf, CfdiPdfDocumentRequest req)
    {
        pdf.DrawFilledRect(PdfWriterEngine.MarginLeft, pdf.CurrentY - 24, PdfWriterEngine.ContentWidth, 28, 0.11, 0.22, 0.34);
        pdf.DrawText(PdfWriterEngine.MarginLeft + 8, pdf.CurrentY - 13, $"COMPROBANTE FISCAL CFDI 4.0 · SERIE {req.Serie} FOLIO {req.Folio}", 10.5, true, 0.98);
        pdf.DrawRightText(PdfWriterEngine.MarginRight - 8, pdf.CurrentY - 13, $"Fecha: {req.IssueDateUtc:yyyy-MM-dd HH:mm} UTC", 8.5, false, 0.94);
        pdf.Advance(36);

        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"Emisor: {req.EmitterName}  |  RFC: {req.EmitterRfc}  |  Régimen: {req.EmitterTaxRegime}  |  C.P.: {req.ExpeditionPlace}", 8.5, true);
        pdf.Advance(12);
        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"Receptor: {req.ReceiverName}  |  RFC: {req.ReceiverRfc}  |  Régimen: {req.ReceiverTaxRegime}  |  Uso CFDI: {req.CfdiUse}", 8.5);
        pdf.Advance(12);
        pdf.DrawText(PdfWriterEngine.MarginLeft, pdf.CurrentY, $"Forma Pago: {req.PaymentForm}  |  Método Pago: {req.PaymentMethod}  |  Moneda: {req.Currency}", 8.5);
        pdf.Advance(18);
    }

    private static string Money(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);

    private static string Truncate(string? value, int maxLen)
        => string.IsNullOrEmpty(value) ? string.Empty : (value.Length <= maxLen ? value : value[..(maxLen - 1)] + ".");
}
