using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FreightBilling.Dtos;

public record CustomerContraReceiptInvoiceItemDto(
    int Id,
    int FreightInvoiceId,
    string InvoiceSeries,
    string InvoiceFolio,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount
);

public record CustomerContraReceiptLegacyDto(
    int Id,
    int CompanyId,
    string ContraReceiptFolio,
    DateTime ReceiptDateUtc,
    DateTime? SentDateUtc,
    DateTime? ExpectedPaymentDateUtc,
    string ReceivedByName,
    int CustomerId,
    string CustomerName,
    string Comments,
    string Status,
    decimal TotalAmount,
    IReadOnlyList<CustomerContraReceiptInvoiceItemDto> LinkedInvoices,
    IReadOnlyList<CustomerContraReceiptInvoiceItemDto> AvailableInvoices
);

public record SaveCustomerContraReceiptLegacyRequest(
    int CompanyId,
    int? Id,
    DateTime ReceiptDateUtc,
    DateTime? SentDateUtc,
    DateTime? ExpectedPaymentDateUtc,
    string ReceivedByName,
    int CustomerId,
    string CustomerName,
    string Comments,
    List<int>? FreightInvoiceIds,
    string User
);

public record CustomerContraReceiptOperationResultDto(
    CustomerContraReceiptLegacyDto? ContraReceipt,
    string Message
);
