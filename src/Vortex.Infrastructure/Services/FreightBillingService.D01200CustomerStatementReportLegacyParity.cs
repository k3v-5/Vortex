using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightBillingService
{
    public async Task<Result<CustomerStatementReportResultLegacyDto>> QueryCustomerAccountStatementReportLegacyAsync(
        int companyId,
        int? customerId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? alias = null,
        bool includeInTransit = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CustomerStatementReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default range (brwReporteEstadosCuentaClientes.aspx.cs L38-39): Today-30d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-30)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _context.FreightInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.Status != FreightInvoiceStatus.Cancelled
                && x.CreatedAtUtc >= start
                && x.CreatedAtUtc <= end);

        if (customerId is > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        if (!includeInTransit)
            query = query.Where(x => x.Status == FreightInvoiceStatus.Stamped);

        if (!string.IsNullOrWhiteSpace(alias))
        {
            var term = alias.Trim();
            query = query.Where(x =>
                x.CustomerName.Contains(term) ||
                x.Folio.Contains(term) ||
                x.Serie.Contains(term) ||
                x.CustomerRfc.Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var items = rows.Select(x =>
        {
            var isUsd = string.Equals(x.Currency, "USD", StringComparison.OrdinalIgnoreCase);
            return new CustomerStatementInvoiceItemLegacyDto(
                x.Id,
                x.Serie,
                x.Folio,
                x.CustomerId,
                x.CustomerName,
                x.CustomerRfc,
                x.CreatedAtUtc,
                x.TimbradoAtUtc,
                x.Subtotal,
                x.VatAmount,
                x.RetentionVatAmount,
                isUsd ? decimal.Round(x.TotalAmount * x.ExchangeRate, 2, MidpointRounding.AwayFromZero) : x.TotalAmount,
                isUsd ? x.TotalAmount : 0m,
                x.Currency,
                x.Status.ToString(),
                x.FiscalUuid ?? string.Empty,
                !string.IsNullOrWhiteSpace(x.FiscalUuid));
        }).ToList();

        return Result<CustomerStatementReportResultLegacyDto>.Success(
            new CustomerStatementReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalMxn),
                items.Sum(i => i.TotalUsd),
                items));
    }

    public async Task<Result<CreateContraReceiptFromStatementResultLegacyDto>> CreateContraReceiptFromStatementLegacyAsync(
        CreateContraReceiptFromStatementLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new CreateContraReceiptFromStatementLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CreateContraReceiptFromStatementResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoiceIds = request.InvoiceIds.Where(id => id > 0).Distinct().ToList();
        var invoices = await _context.FreightInvoices
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && invoiceIds.Contains(x.Id))
            .ToListAsync(ct);

        if (invoices.Count == 0)
            return Result<CreateContraReceiptFromStatementResultLegacyDto>.Failure("No se encontraron facturas válidas.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        var cr = new CustomerContraReceipt
        {
            CompanyId = request.CompanyId,
            ContraReceiptFolio = $"CR-{nowUtc:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName.Trim(),
            ReceiptDateUtc = nowUtc,
            SentDateUtc = nowUtc,
            ReceivedByName = string.IsNullOrWhiteSpace(request.ReceivedBy) ? string.Empty : request.ReceivedBy.Trim(),
            Comments = string.IsNullOrWhiteSpace(request.Comments) ? "Automatico" : request.Comments.Trim(),
            Status = "ACTIVO",
            CreatedAtUtc = nowUtc,
            CreatedBy = actor,
            Invoices = invoices.Select(inv => new CustomerContraReceiptInvoice
            {
                CompanyId = request.CompanyId,
                FreightInvoiceId = inv.Id,
                InvoiceSeries = inv.Serie,
                InvoiceFolio = inv.Folio,
                Subtotal = inv.Subtotal,
                VatAmount = inv.VatAmount,
                RetentionVatAmount = inv.RetentionVatAmount,
                TotalAmount = inv.TotalAmount,
                Status = "ACTIVO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            }).ToList()
        };

        _context.CustomerContraReceipts.Add(cr);
        await _context.SaveChangesAsync(ct);

        var totalLinked = invoices.Sum(i => i.TotalAmount);
        return Result<CreateContraReceiptFromStatementResultLegacyDto>.Success(
            new CreateContraReceiptFromStatementResultLegacyDto(
                cr.Id,
                cr.ContraReceiptFolio,
                invoices.Count,
                totalLinked,
                $"Contra-recibo {cr.ContraReceiptFolio} generado con {invoices.Count} factura(s)."));
    }
}
