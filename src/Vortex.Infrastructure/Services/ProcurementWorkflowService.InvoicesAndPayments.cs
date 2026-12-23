using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementWorkflowService
{
    public async Task<List<ProcurementVendorInvoiceDto>> GetVendorInvoicesAsync(
        int? purchaseOrderId = null,
        int? vendorId = null,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ProcurementVendorInvoices
            .Where(i => i.CompanyId == companyId);

        if (purchaseOrderId.HasValue && purchaseOrderId.Value > 0)
        {
            query = query.Where(i => i.PurchaseOrderId == purchaseOrderId.Value);
        }

        if (vendorId.HasValue && vendorId.Value > 0)
        {
            query = query.Where(i => i.VendorId == vendorId.Value);
        }

        var invoices = await query
            .OrderByDescending(i => i.Id)
            .ToListAsync(cancellationToken);

        return invoices.Select(i => new ProcurementVendorInvoiceDto(
            i.Id,
            i.CompanyId,
            i.PurchaseOrderId,
            i.PurchaseOrderFolio,
            i.VendorId,
            i.VendorName,
            i.VendorRfc,
            i.InvoiceSeries,
            i.InvoiceFolio,
            i.FiscalUuid,
            i.IssueDateUtc,
            i.DueDateUtc,
            i.Subtotal,
            i.TaxAmount,
            i.RetentionAmount,
            i.TotalAmount,
            i.Currency,
            i.Status,
            i.PdfUrl,
            i.XmlUrl,
            i.Notes,
            i.CreatedAtUtc
        )).ToList();
    }

    public async Task<ProcurementVendorInvoiceDto> CreateVendorInvoiceAsync(
        RegisterProcurementInvoiceRequest request,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var invoice = new ProcurementVendorInvoice
        {
            CompanyId = companyId,
            PurchaseOrderId = request.PurchaseOrderId,
            PurchaseOrderFolio = request.PurchaseOrderFolio?.Trim(),
            VendorId = request.VendorId,
            VendorName = request.VendorName.Trim(),
            VendorRfc = request.VendorRfc?.Trim() ?? string.Empty,
            InvoiceSeries = string.IsNullOrWhiteSpace(request.InvoiceSeries) ? "FAC" : request.InvoiceSeries.Trim(),
            InvoiceFolio = request.InvoiceFolio.Trim(),
            FiscalUuid = request.FiscalUuid?.Trim() ?? Guid.NewGuid().ToString().ToUpper(),
            IssueDateUtc = request.IssueDateUtc,
            DueDateUtc = request.DueDateUtc,
            Subtotal = request.Subtotal,
            TaxAmount = request.TaxAmount,
            RetentionAmount = request.RetentionAmount,
            TotalAmount = request.TotalAmount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim(),
            Status = "REGISTERED",
            PdfUrl = request.PdfUrl,
            XmlUrl = request.XmlUrl,
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "ACCOUNTS_PAYABLE"
        };

        _dbContext.ProcurementVendorInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Factura de compra registrada: Folio={Folio}, UUID={Uuid}, Total={Total}",
            invoice.InvoiceFolio, invoice.FiscalUuid, invoice.TotalAmount);

        return new ProcurementVendorInvoiceDto(
            invoice.Id,
            invoice.CompanyId,
            invoice.PurchaseOrderId,
            invoice.PurchaseOrderFolio,
            invoice.VendorId,
            invoice.VendorName,
            invoice.VendorRfc,
            invoice.InvoiceSeries,
            invoice.InvoiceFolio,
            invoice.FiscalUuid,
            invoice.IssueDateUtc,
            invoice.DueDateUtc,
            invoice.Subtotal,
            invoice.TaxAmount,
            invoice.RetentionAmount,
            invoice.TotalAmount,
            invoice.Currency,
            invoice.Status,
            invoice.PdfUrl,
            invoice.XmlUrl,
            invoice.Notes,
            invoice.CreatedAtUtc
        );
    }

    public async Task<List<ProcurementPurchasePaymentDto>> GetPurchasePaymentsAsync(
        int? invoiceId = null,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ProcurementPurchasePayments
            .Where(p => p.CompanyId == companyId);

        if (invoiceId.HasValue && invoiceId.Value > 0)
        {
            query = query.Where(p => p.InvoiceId == invoiceId.Value);
        }

        var payments = await query
            .OrderByDescending(p => p.Id)
            .ToListAsync(cancellationToken);

        return payments.Select(p => new ProcurementPurchasePaymentDto(
            p.Id,
            p.CompanyId,
            p.InvoiceId,
            p.InvoiceFolio,
            p.PurchaseOrderId,
            p.PaymentAmount,
            p.PaymentDateUtc,
            p.PaymentMethod,
            p.BankAccountId,
            p.BankAccountName,
            p.BankReference,
            p.Status,
            p.ConfirmedBy,
            p.ConfirmedAtUtc,
            p.Notes,
            p.CreatedAtUtc
        )).ToList();
    }

    public async Task<ProcurementPurchasePaymentDto> RegisterPurchasePaymentAsync(
        RegisterPurchasePaymentRequest request,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var payment = new ProcurementPurchasePayment
        {
            CompanyId = companyId,
            InvoiceId = request.InvoiceId,
            InvoiceFolio = request.InvoiceFolio.Trim(),
            PurchaseOrderId = request.PurchaseOrderId,
            PaymentAmount = request.PaymentAmount,
            PaymentDateUtc = request.PaymentDateUtc,
            PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "TRANSFERENCIA_SPEI" : request.PaymentMethod.Trim(),
            BankAccountId = request.BankAccountId,
            BankAccountName = request.BankAccountName?.Trim() ?? string.Empty,
            BankReference = request.BankReference?.Trim() ?? string.Empty,
            Status = "SCHEDULED",
            Notes = request.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "TREASURY"
        };

        _dbContext.ProcurementPurchasePayments.Add(payment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Pago de compra programado: Factura={Invoice}, Monto={Amount}, Ref={Ref}",
            payment.InvoiceFolio, payment.PaymentAmount, payment.BankReference);

        return new ProcurementPurchasePaymentDto(
            payment.Id,
            payment.CompanyId,
            payment.InvoiceId,
            payment.InvoiceFolio,
            payment.PurchaseOrderId,
            payment.PaymentAmount,
            payment.PaymentDateUtc,
            payment.PaymentMethod,
            payment.BankAccountId,
            payment.BankAccountName,
            payment.BankReference,
            payment.Status,
            payment.ConfirmedBy,
            payment.ConfirmedAtUtc,
            payment.Notes,
            payment.CreatedAtUtc
        );
    }

    public async Task<ProcurementPurchasePaymentDto> ConfirmPurchasePaymentAsync(
        int paymentId,
        string confirmedBy,
        int companyId = 1,
        CancellationToken cancellationToken = default)
    {
        var payment = await _dbContext.ProcurementPurchasePayments
            .FirstOrDefaultAsync(p => p.Id == paymentId && p.CompanyId == companyId, cancellationToken);

        if (payment == null)
            throw new KeyNotFoundException($"Pago de compra con ID {paymentId} no encontrado.");

        payment.Status = "CONFIRMED";
        payment.ConfirmedBy = confirmedBy.Trim();
        payment.ConfirmedAtUtc = DateTime.UtcNow;
        payment.UpdatedAtUtc = DateTime.UtcNow;
        payment.UpdatedBy = confirmedBy.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Pago de compra {Id} CONFIRMADO por {User} para factura {Invoice}",
            payment.Id, confirmedBy, payment.InvoiceFolio);

        return new ProcurementPurchasePaymentDto(
            payment.Id,
            payment.CompanyId,
            payment.InvoiceId,
            payment.InvoiceFolio,
            payment.PurchaseOrderId,
            payment.PaymentAmount,
            payment.PaymentDateUtc,
            payment.PaymentMethod,
            payment.BankAccountId,
            payment.BankAccountName,
            payment.BankReference,
            payment.Status,
            payment.ConfirmedBy,
            payment.ConfirmedAtUtc,
            payment.Notes,
            payment.CreatedAtUtc
        );
    }
}
