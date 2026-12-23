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
    public async Task<Result<BillingOperationsReportResultLegacyDto>> QueryBillingOperationsReportLegacyAsync(
        int companyId,
        int? invoiceId = null,
        int? customerId = null,
        string? serie = null,
        string? folio = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? createdByUser = null,
        bool? hasRevisionDate = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<BillingOperationsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.FreightInvoices
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != FreightInvoiceStatus.Cancelled);

        if (invoiceId is > 0)
            query = query.Where(x => x.Id == invoiceId.Value);

        if (customerId is > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(x => x.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(x => x.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(createdByUser))
        {
            var term = createdByUser.Trim();
            query = query.Where(x => x.CreatedBy.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAtUtc >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(x => x.CreatedAtUtc <= end);
        }

        var invoices = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        var invIds = invoices.Select(i => i.Id).ToList();
        var crLinks = invIds.Count == 0
            ? new Dictionary<int, (DateTime ReceiptDateUtc, DateTime? SentDateUtc, string CrFolio, string RefCode)>()
            : (await (
                from link in _context.CustomerContraReceiptInvoices.AsNoTracking()
                join cr in _context.CustomerContraReceipts.AsNoTracking() on link.CustomerContraReceiptId equals cr.Id
                where !link.IsDeleted && !cr.IsDeleted && link.CompanyId == companyId && invIds.Contains(link.FreightInvoiceId)
                orderby cr.Id descending
                select new
                {
                    link.FreightInvoiceId,
                    cr.ReceiptDateUtc,
                    cr.SentDateUtc,
                    cr.ContraReceiptFolio,
                    cr.Comments
                }
            ).ToListAsync(ct))
            .GroupBy(x => x.FreightInvoiceId)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var top = g.First();
                    return (top.ReceiptDateUtc, top.SentDateUtc, CrFolio: top.ContraReceiptFolio, RefCode: top.Comments);
                });

        var items = invoices.Select(x =>
        {
            var hasCr = crLinks.TryGetValue(x.Id, out var meta);
            var hasRev = hasCr && meta.ReceiptDateUtc != DateTime.MinValue;
            return new BillingOperationsReportItemLegacyDto(
                x.Id,
                x.Serie,
                x.Folio,
                x.CustomerId,
                x.CustomerName,
                x.Subtotal,
                x.VatAmount,
                x.RetentionVatAmount,
                x.TotalAmount,
                x.Status.ToString(),
                x.CreatedAtUtc,
                hasRev,
                hasRev ? meta.ReceiptDateUtc : null,
                hasCr ? meta.SentDateUtc : null,
                hasCr ? meta.CrFolio : string.Empty,
                hasCr ? meta.RefCode : string.Empty);
        }).ToList();

        if (hasRevisionDate.HasValue)
            items = items.Where(i => i.HasRevisionDate == hasRevisionDate.Value).ToList();

        return Result<BillingOperationsReportResultLegacyDto>.Success(
            new BillingOperationsReportResultLegacyDto(
                companyId,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items.Count(i => i.HasRevisionDate),
                items.Count(i => !i.HasRevisionDate),
                items));
    }

    public async Task<Result<BillingControlActionResultLegacyDto>> UpdateBillingInvoiceControlMetadataLegacyAsync(
        UpdateBillingInvoiceControlMetadataLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new UpdateBillingInvoiceControlMetadataLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BillingControlActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoiceIds = request.InvoiceIds.Where(id => id > 0).Distinct().ToList();
        var invoices = await _context.FreightInvoices
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && invoiceIds.Contains(x.Id))
            .ToListAsync(ct);

        if (invoices.Count == 0)
            return Result<BillingControlActionResultLegacyDto>.Failure("No se encontraron facturas válidas.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var action = request.ActionType.Trim().ToUpperInvariant();
        var targetDate = request.TargetDateUtc.HasValue
            ? DateTime.SpecifyKind(request.TargetDateUtc.Value, DateTimeKind.Utc)
            : nowUtc;

        var existingLinks = await _context.CustomerContraReceiptInvoices
            .Include(l => l.CustomerContraReceipt)
            .Where(l => !l.IsDeleted && l.CompanyId == request.CompanyId && invoiceIds.Contains(l.FreightInvoiceId))
            .ToListAsync(ct);

        int affected = 0;
        foreach (var inv in invoices)
        {
            var link = existingLinks.FirstOrDefault(l => l.FreightInvoiceId == inv.Id && l.CustomerContraReceipt != null && !l.CustomerContraReceipt.IsDeleted);
            if (link?.CustomerContraReceipt == null)
            {
                if (action.StartsWith("CLEAR_", StringComparison.Ordinal))
                    continue;

                var ctrl = new CustomerContraReceipt
                {
                    CompanyId = request.CompanyId,
                    ContraReceiptFolio = $"CTRL-{inv.Id}-{nowUtc:yyyyMMdd}",
                    CustomerId = inv.CustomerId,
                    CustomerName = inv.CustomerName,
                    ReceiptDateUtc = action == "SET_REVISION_DATE" ? targetDate : DateTime.MinValue,
                    SentDateUtc = action == "SET_COLLECTION_DATE" ? targetDate : null,
                    Comments = action == "SET_REFERENCE_CODE" ? (request.ReferenceCode ?? string.Empty).Trim() : "CONTROL_REVISION",
                    Status = "CONTROL_REVISION",
                    CreatedAtUtc = nowUtc,
                    CreatedBy = actor,
                    Invoices = new List<CustomerContraReceiptInvoice>
                    {
                        new()
                        {
                            CompanyId = request.CompanyId,
                            FreightInvoiceId = inv.Id,
                            InvoiceSeries = inv.Serie,
                            InvoiceFolio = inv.Folio,
                            Subtotal = inv.Subtotal,
                            VatAmount = inv.VatAmount,
                            RetentionVatAmount = inv.RetentionVatAmount,
                            TotalAmount = inv.TotalAmount,
                            Status = "CONTROL_REVISION",
                            CreatedAtUtc = nowUtc,
                            CreatedBy = actor
                        }
                    }
                };
                _context.CustomerContraReceipts.Add(ctrl);
                affected++;
                continue;
            }

            var cr = link.CustomerContraReceipt;
            switch (action)
            {
                case "SET_REVISION_DATE":
                    cr.ReceiptDateUtc = targetDate;
                    break;
                case "CLEAR_REVISION_DATE":
                    cr.ReceiptDateUtc = DateTime.MinValue;
                    break;
                case "SET_COLLECTION_DATE":
                    cr.SentDateUtc = targetDate;
                    break;
                case "CLEAR_COLLECTION_DATE":
                    cr.SentDateUtc = null;
                    break;
                case "SET_REFERENCE_CODE":
                    cr.Comments = (request.ReferenceCode ?? string.Empty).Trim();
                    break;
                case "CLEAR_REFERENCE_CODE":
                    cr.Comments = string.Empty;
                    break;
            }
            cr.UpdatedAtUtc = nowUtc;
            cr.UpdatedBy = actor;
            affected++;
        }

        await _context.SaveChangesAsync(ct);
        return Result<BillingControlActionResultLegacyDto>.Success(
            new BillingControlActionResultLegacyDto(affected, null, string.Empty, "Control de facturación actualizado correctamente."));
    }

    public async Task<Result<BillingControlActionResultLegacyDto>> GenerateBatchContraReceiptFromBillingReportLegacyAsync(
        GenerateBatchContraReceiptFromBillingLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new GenerateBatchContraReceiptFromBillingLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BillingControlActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoiceIds = request.InvoiceIds.Where(id => id > 0).Distinct().ToList();
        var invoices = await _context.FreightInvoices
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && invoiceIds.Contains(x.Id))
            .ToListAsync(ct);

        if (invoices.Count == 0)
            return Result<BillingControlActionResultLegacyDto>.Failure("No se encontraron facturas válidas.", "NOT_FOUND");

        if (request.RequireRevisionDate)
        {
            var revIds = await (
                from link in _context.CustomerContraReceiptInvoices.AsNoTracking()
                join cr in _context.CustomerContraReceipts.AsNoTracking() on link.CustomerContraReceiptId equals cr.Id
                where !link.IsDeleted && !cr.IsDeleted && link.CompanyId == request.CompanyId
                    && invoiceIds.Contains(link.FreightInvoiceId) && cr.ReceiptDateUtc != DateTime.MinValue
                select link.FreightInvoiceId
            ).Distinct().ToListAsync(ct);

            var missing = invoiceIds.Where(id => !revIds.Contains(id)).ToList();
            if (missing.Count > 0)
            {
                return Result<BillingControlActionResultLegacyDto>.Failure(
                    $"Para generar ContraRecibo las facturas {string.Join(",", missing)} deben tener fecha de revisión.",
                    "MISSING_REVISION_DATE");
            }
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();

        var crEntity = new CustomerContraReceipt
        {
            CompanyId = request.CompanyId,
            ContraReceiptFolio = $"CRM-{nowUtc:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            CustomerId = request.CustomerId,
            CustomerName = string.IsNullOrWhiteSpace(request.CustomerName) ? invoices[0].CustomerName : request.CustomerName.Trim(),
            ReceiptDateUtc = nowUtc,
            SentDateUtc = nowUtc,
            Comments = "Automatico",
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

        _context.CustomerContraReceipts.Add(crEntity);
        await _context.SaveChangesAsync(ct);

        return Result<BillingControlActionResultLegacyDto>.Success(
            new BillingControlActionResultLegacyDto(
                invoices.Count,
                crEntity.Id,
                crEntity.ContraReceiptFolio,
                "Contra Recibo Generado."));
    }
}
