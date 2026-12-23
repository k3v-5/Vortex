using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<IReadOnlyList<InboundReceiptPoMatchCandidateLegacyDto>>> QueryPendingInboundReceiptsForPoMatchLegacyAsync(
        int companyId,
        long? supplierId = null,
        string? poFolio = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<InboundReceiptPoMatchCandidateLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        long cid = companyId;
        var query = _dbContext.WarehouseInboundReceipts
            .AsNoTracking()
            .Where(r => r.CompanyId == cid && !r.IsDeleted);

        if (supplierId.HasValue && supplierId.Value > 0)
            query = query.Where(r => r.SupplierId == supplierId.Value);
        if (!string.IsNullOrWhiteSpace(poFolio))
        {
            var term = poFolio.Trim().ToUpperInvariant();
            query = query.Where(r => r.PurchaseOrderFolio.ToUpper().Contains(term) || r.ReceiptFolio.ToUpper().Contains(term));
        }

        var rows = await query
            .OrderByDescending(r => r.ReceiptDateUtc)
            .Select(r => new InboundReceiptPoMatchCandidateLegacyDto(
                r.Id, r.PurchaseOrderId, r.ReceiptFolio, r.PurchaseOrderFolio, r.SupplierId,
                r.SupplierName, r.ReceiptDateUtc, r.SubtotalAmount, r.TotalAmount, r.Status.ToString()))
            .ToListAsync(ct);

        return Result<IReadOnlyList<InboundReceiptPoMatchCandidateLegacyDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>> ListInvoiceMatchedReceiptsLegacyAsync(
        int companyId,
        int invoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || invoiceId <= 0)
            return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Failure("CompanyId e InvoiceId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _dbContext.VendorPayablePurchaseOrderMatches
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && m.VendorPayableInvoiceId == invoiceId && !m.IsDeleted)
            .OrderBy(m => m.Id)
            .Select(m => new InvoiceMatchedReceiptItemLegacyDto(
                m.Id, m.VendorPayableInvoiceId, m.PurchaseOrderId, m.PurchaseOrderFolio,
                m.WarehouseReceptionId, m.WarehouseReceptionFolio, m.MatchedAmount, m.VarianceAmount, m.MatchStatus))
            .ToListAsync(ct);

        return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>> BatchMatchInboundReceiptsToInvoiceLegacyAsync(
        int companyId,
        BatchMatchInboundReceiptsLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.InvoiceId <= 0)
            return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Failure("CompanyId e InvoiceId son obligatorios.", "VALIDATION_ERROR");
        if (request.InboundReceiptIds is null || request.InboundReceiptIds.Count == 0)
            return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Failure("Debe seleccionar al menos una entrada.", "EMPTY_SELECTION");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (invoice is null)
            return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Failure("Factura CXP no encontrada.", "NOT_FOUND");

        long cid = companyId;
        var ids = request.InboundReceiptIds.Distinct().ToList();
        var receipts = await _dbContext.WarehouseInboundReceipts
            .Where(r => r.CompanyId == cid && !r.IsDeleted && ids.Contains(r.Id))
            .ToListAsync(ct);
        if (receipts.Count == 0)
            return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Failure("Entradas de almacén no encontradas.", "NOT_FOUND");

        var sumSubtotal = receipts.Sum(r => r.SubtotalAmount);
        if (!request.SkipAmountValidation)
        {
            var diff = Math.Abs(Math.Round(sumSubtotal, 0, MidpointRounding.AwayFromZero) - Math.Round(invoice.Subtotal, 0, MidpointRounding.AwayFromZero));
            if (diff > 1m)
                return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Failure(
                    "Los importes no coinciden, favor de verificar.",
                    "AMOUNT_MISMATCH");
        }

        var actor = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        var now = DateTime.UtcNow;
        var created = new List<VendorPayablePurchaseOrderMatch>();

        foreach (var r in receipts)
        {
            var variance = Math.Abs(invoice.Subtotal - r.SubtotalAmount);
            var match = new VendorPayablePurchaseOrderMatch
            {
                CompanyId = companyId,
                VendorPayableInvoiceId = invoice.Id,
                PurchaseOrderId = (int)(r.PurchaseOrderId ?? 0),
                PurchaseOrderFolio = string.IsNullOrWhiteSpace(r.PurchaseOrderFolio) ? r.ReceiptFolio : r.PurchaseOrderFolio,
                WarehouseReceptionId = (int)r.Id,
                WarehouseReceptionFolio = r.ReceiptFolio,
                MatchedAmount = r.SubtotalAmount,
                VarianceAmount = variance,
                TolerancePercentage = invoice.Subtotal > 0m ? Math.Round((variance / invoice.Subtotal) * 100m, 2) : 0m,
                MatchStatus = variance <= 1m ? "EXACT_MATCH" : "WITHIN_TOLERANCE",
                DiscrepancyReason = request.Notes,
                AuthorizedBy = actor,
                AuthorizedAtUtc = now,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.VendorPayablePurchaseOrderMatches.Add(match);
            created.Add(match);
        }

        invoice.Status = "MATCHED";
        invoice.UpdatedAtUtc = now;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<IReadOnlyList<InvoiceMatchedReceiptItemLegacyDto>>.Success(
            created.Select(m => new InvoiceMatchedReceiptItemLegacyDto(
                m.Id, m.VendorPayableInvoiceId, m.PurchaseOrderId, m.PurchaseOrderFolio,
                m.WarehouseReceptionId, m.WarehouseReceptionFolio, m.MatchedAmount, m.VarianceAmount, m.MatchStatus)).ToList());
    }

    public async Task<Result<string>> UnlinkInboundReceiptMatchLegacyAsync(
        int companyId,
        int matchId,
        string username,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || matchId <= 0)
            return Result<string>.Failure("CompanyId y MatchId son obligatorios.", "VALIDATION_ERROR");

        var match = await _dbContext.VendorPayablePurchaseOrderMatches
            .FirstOrDefaultAsync(m => m.Id == matchId && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (match is null)
            return Result<string>.Failure("Relación OC-Factura no encontrada.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim();
        match.IsDeleted = true;
        match.DeletedAtUtc = now;
        match.DeletedBy = actor;
        match.MatchStatus = "DESLIGADO";
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Entrada de almacén desligada correctamente.");
    }
}
