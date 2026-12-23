using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SearchVendorInvoicesWave10Request(
    int CompanyId,
    string? VendorRfc,
    string? UuidFiscal,
    string? InvoiceFolio);

public record VendorInvoiceRowWave10Dto(
    int Id,
    string VendorRfc,
    string VendorName,
    string InvoiceFolio,
    string? UuidFiscal,
    decimal Subtotal,
    decimal TaxIva,
    decimal TotalAmount,
    string Status);

public record ComputeVendorInvoiceTaxesWave10Request(
    int CompanyId,
    int VendorPayableInvoiceId,
    decimal Subtotal,
    decimal IvaRate = 0.16m,
    decimal RetIvaRate = 0m,
    decimal RetIsrRate = 0m,
    string PerformedBy = "SYSTEM");

public record ComputeVendorInvoiceTaxesWave10Response(
    int VendorPayableInvoiceId,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TaxRetIsr,
    decimal TotalAmount,
    string Message);

public record AddInvoicesToCounterReceiptWave10Request(
    int CompanyId,
    int CounterReceiptId,
    IReadOnlyList<int> VendorInvoiceIds,
    string PerformedBy = "SYSTEM");

public record UpdateCounterReceiptReviewDateWave10Request(
    int CompanyId,
    int CounterReceiptId,
    DateTime NewScheduledPaymentDateUtc,
    int? RemoveInvoiceItemId = null,
    string PerformedBy = "SYSTEM");

public record ApplyInvoicesToFactoringWave10Request(
    int CompanyId,
    int FactoringContractId,
    IReadOnlyList<int> InvoiceIds,
    decimal AdvancePercentage = 0.85m,
    string PerformedBy = "SYSTEM");

public record CustomerVendorNettingWave10Dto(
    int Id,
    string NettingFolio,
    string CustomerName,
    string CustomerRfc,
    decimal NettingAmount,
    DateTime NettingDate);
