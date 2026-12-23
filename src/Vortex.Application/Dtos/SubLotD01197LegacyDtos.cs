using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1067: brwReporteConfrontaTrabajadoresFonacot.aspx
// ============================================================================

public record FonacotConfrontaItemLegacyDto(
    int RecordId,
    string SourceGrid,
    string CreditOrFolioNumber,
    string EmployeeNumber,
    string EmployeeName,
    string Rfc,
    decimal MonthlyOrErpAmount,
    decimal EbaOrRetainedAmount,
    decimal OutstandingOrVarianceAmount,
    string Status,
    string DiscrepancyNotes);

public record FonacotConfrontaReportResultLegacyDto(
    int CompanyId,
    int ImssRowsCount,
    int ExcelRowsCount,
    decimal TotalOutstandingBalance,
    decimal TotalVarianceAmount,
    IReadOnlyList<FonacotConfrontaItemLegacyDto> ImssGrid,
    IReadOnlyList<FonacotConfrontaItemLegacyDto> ExcelRows);

// ============================================================================
// L1069: brwReporteContraReciboCliente.aspx
// ============================================================================

public record CustomerContraReceiptOptionLegacyDto(
    int CustomerId,
    string CustomerName);

public record CustomerContraReceiptReportHeaderLegacyDto(
    int ContraReceiptId,
    string ContraReceiptFolio,
    int CustomerId,
    string CustomerName,
    DateTime ReceiptDateUtc,
    string ReceivedByName,
    int InvoicesCount,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    string Status);

public record CustomerContraReceiptExcelRowLegacyDto(
    int ContraReceiptId,
    string ContraReceiptFolio,
    string Factura,
    string Cliente,
    decimal Subtotal,
    decimal Iva,
    decimal Retencion,
    decimal Total,
    DateTime FechaRevisionUtc);

public record CustomerContraReceiptReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal GrandTotalAmount,
    IReadOnlyList<CustomerContraReceiptReportHeaderLegacyDto> Items,
    IReadOnlyList<CustomerContraReceiptExcelRowLegacyDto> ExcelRows);

public record DeleteCustomerContraReceiptResultLegacyDto(
    int ContraReceiptId,
    string Message);
