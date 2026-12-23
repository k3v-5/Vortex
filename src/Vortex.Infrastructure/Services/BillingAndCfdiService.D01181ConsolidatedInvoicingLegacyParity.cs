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

public partial class BillingAndCfdiService
{
    public async Task<Result<List<ConsolidatedOrderInvoiceDraftLegacyDto>>> QueryConsolidatedOrderInvoiceDraftsLegacyAsync(
        int companyId,
        int? clientId = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ConsolidatedOrderInvoiceDraftLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (clientId.HasValue && clientId.Value > 0)
            query = query.Where(x => x.ClientId == clientId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var drafts = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var draftIds = drafts.Select(x => x.Id).ToList();
        var lines = await _dbContext.ConsolidatedOrderInvoiceConceptLegacyRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && draftIds.Contains(l.DraftId))
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        var grouped = lines.GroupBy(l => l.DraftId).ToDictionary(g => g.Key, g => g.ToList());
        var result = drafts.Select(d => MapConsolidatedDraftDto(d, grouped.GetValueOrDefault(d.Id) ?? new())).ToList();
        return Result<List<ConsolidatedOrderInvoiceDraftLegacyDto>>.Success(result);
    }

    public async Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> SaveConsolidatedOrderInvoiceDraftLegacyAsync(
        SaveConsolidatedOrderInvoiceDraftLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveConsolidatedOrderInvoiceDraftLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        ConsolidatedOrderInvoiceDraftLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, ct);
        }

        if (entity is null)
        {
            entity = new ConsolidatedOrderInvoiceDraftLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim()
            };
            _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        }

        entity.ShippingOrderIdsCsv = request.ShippingOrderIdsCsv?.Trim() ?? string.Empty;
        entity.PrimaryShippingOrderId = request.PrimaryShippingOrderId;
        entity.ClientId = request.ClientId;
        entity.ClientName = request.ClientName.Trim();
        entity.BookingRef = request.BookingRef?.Trim() ?? string.Empty;
        entity.Series = request.Series?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.RequireSeriesSelection = request.RequireSeriesSelection;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Success(await BuildDraftDtoAsync(entity, ct));
    }

    public async Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> AddConsolidatedInvoiceConceptLegacyAsync(
        AddConsolidatedInvoiceConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddConsolidatedInvoiceConceptLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var draft = await _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.DraftId && x.CompanyId == request.CompanyId, ct);
        if (draft is null)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Borrador de factura no encontrado.", "NOT_FOUND");

        var line = await UpsertConceptOrTaxLineAsync(request.CompanyId, request.DraftId, request.ConceptRecordId, "CONCEPTO", request.PerformedBy, ct);
        var baseAmount = Math.Round(request.UnitPrice * request.Quantity, 4);
        var ivaAmount = Math.Round(baseAmount * (request.IvaRatePct / 100m), 4);
        var retIvaAmount = Math.Round(baseAmount * (request.RetIvaRatePct / 100m), 4);
        var retIsrAmount = Math.Round(baseAmount * (request.RetIsrRatePct / 100m), 4);
        var lineTotal = Math.Round(baseAmount + ivaAmount - retIvaAmount - retIsrAmount - request.DiscountAmount, 4);

        line.ProductServiceKey = request.ProductServiceKey.Trim();
        line.UnitMeasureCode = string.IsNullOrWhiteSpace(request.UnitMeasureCode) ? "E48" : request.UnitMeasureCode.Trim();
        line.Description = request.Description.Trim().ToUpperInvariant();
        line.TaxObjectCode = string.IsNullOrWhiteSpace(request.TaxObjectCode) ? "02" : request.TaxObjectCode.Trim();
        line.Quantity = request.Quantity;
        line.UnitPrice = request.UnitPrice;
        line.IvaRatePct = request.IvaRatePct;
        line.RetIvaRatePct = request.RetIvaRatePct;
        line.RetIsrRatePct = request.RetIsrRatePct;
        line.DiscountAmount = request.DiscountAmount;
        line.BaseAmount = baseAmount;
        line.IvaAmount = ivaAmount;
        line.RetIvaAmount = retIvaAmount;
        line.RetIsrAmount = retIsrAmount;
        line.LineTotalAmount = lineTotal;

        await _dbContext.SaveChangesAsync(ct);
        await RecalculateConsolidatedDraftTotalsAsync(draft, ct);
        return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Success(await BuildDraftDtoAsync(draft, ct));
    }

    public async Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> AddConsolidatedInvoiceLocalTaxLegacyAsync(
        AddConsolidatedInvoiceLocalTaxLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddConsolidatedInvoiceLocalTaxLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var draft = await _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.DraftId && x.CompanyId == request.CompanyId, ct);
        if (draft is null)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Borrador de factura no encontrado.", "NOT_FOUND");

        var line = await UpsertConceptOrTaxLineAsync(request.CompanyId, request.DraftId, request.LocalTaxRecordId, "IMPUESTO_LOCAL", request.PerformedBy, ct);
        line.LocalTaxName = request.LocalTaxName.Trim();
        line.Description = request.LocalTaxName.Trim().ToUpperInvariant();
        line.IsLocalTransferredTax = request.IsTransferred;
        line.LineTotalAmount = request.Amount;

        await _dbContext.SaveChangesAsync(ct);
        await RecalculateConsolidatedDraftTotalsAsync(draft, ct);
        return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Success(await BuildDraftDtoAsync(draft, ct));
    }

    public async Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> DeleteConsolidatedInvoiceLineLegacyAsync(
        int companyId,
        int draftId,
        int lineId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        var draft = await _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == draftId && x.CompanyId == companyId, ct);
        if (draft is null)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Borrador de factura no encontrado.", "NOT_FOUND");

        var line = await _dbContext.ConsolidatedOrderInvoiceConceptLegacyRecords
            .FirstOrDefaultAsync(l => l.Id == lineId && l.DraftId == draftId && l.CompanyId == companyId, ct);
        if (line is null)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Línea no encontrada.", "NOT_FOUND");

        line.IsDeleted = true;
        line.DeletedAtUtc = DateTime.UtcNow;
        line.DeletedBy = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);
        await RecalculateConsolidatedDraftTotalsAsync(draft, ct);
        return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Success(await BuildDraftDtoAsync(draft, ct));
    }

    public async Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> RemoveOrderFromConsolidatedDraftLegacyAsync(
        int companyId,
        int draftId,
        int shippingOrderId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        var draft = await _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == draftId && x.CompanyId == companyId, ct);
        if (draft is null)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Borrador no encontrado.", "NOT_FOUND");

        var remaining = (draft.ShippingOrderIdsCsv ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => int.TryParse(s, out var parsed) && parsed != shippingOrderId)
            .ToList();

        draft.ShippingOrderIdsCsv = string.Join(",", remaining);
        draft.PrimaryShippingOrderId = remaining.Count > 0 && int.TryParse(remaining[0], out var first) ? first : 0;
        draft.UpdatedAtUtc = DateTime.UtcNow;
        draft.UpdatedBy = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Success(await BuildDraftDtoAsync(draft, ct));
    }

    public async Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> UpdateConsolidatedOrdersBookingRefLegacyAsync(
        UpdateConsolidatedOrdersBookingRefLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.ShippingOrderIds is null || request.ShippingOrderIds.Count == 0)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("No hay pedidos anexados", "EMPTY_BOOKING_ORDERS");

        var draft = await _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.DraftId && x.CompanyId == request.CompanyId, ct);
        if (draft is null)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Borrador no encontrado.", "NOT_FOUND");

        draft.BookingRef = request.BookingRef?.Trim() ?? string.Empty;
        draft.UpdatedAtUtc = DateTime.UtcNow;
        draft.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Success(await BuildDraftDtoAsync(draft, ct));
    }

    public async Task<Result<ConsolidatedOrderInvoiceDraftLegacyDto>> GenerateConsolidatedOrderInvoiceLegacyAsync(
        GenerateConsolidatedOrderInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.SelectedShippingOrderIds is null || request.SelectedShippingOrderIds.Count == 0)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("No se selecciono el pedido a facturar", "MISSING_ORDER_SELECTION");

        var series = request.Series?.Trim().ToUpperInvariant() ?? string.Empty;
        if (request.RequireSeriesSelection && string.IsNullOrWhiteSpace(series))
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Debe seleccionar una Serie para generar la factura.", "MISSING_SERIES");

        var draft = await _dbContext.ConsolidatedOrderInvoiceDraftLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.DraftId && x.CompanyId == request.CompanyId, ct);
        if (draft is null)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("Borrador no encontrado.", "NOT_FOUND");

        var conceptCount = await _dbContext.ConsolidatedOrderInvoiceConceptLegacyRecords
            .CountAsync(l => l.CompanyId == request.CompanyId && l.DraftId == request.DraftId && l.LineType == "CONCEPTO", ct);
        if (conceptCount == 0)
            return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Failure("No se agregaron conceptos", "EMPTY_CONCEPTS");

        await RecalculateConsolidatedDraftTotalsAsync(draft, ct);
        draft.Series = series;
        draft.PrimaryShippingOrderId = request.SelectedShippingOrderIds[0];
        draft.ShippingOrderIdsCsv = string.Join(",", request.SelectedShippingOrderIds);
        draft.Status = "FACTURADO";
        draft.GeneratedInvoiceFolio = string.IsNullOrWhiteSpace(series) ? $"FAC-{draft.Id:D6}" : $"{series}-{draft.Id:D6}";
        draft.UpdatedAtUtc = DateTime.UtcNow;
        draft.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<ConsolidatedOrderInvoiceDraftLegacyDto>.Success(await BuildDraftDtoAsync(draft, ct));
    }

    private async Task<ConsolidatedOrderInvoiceConceptLegacyRecord> UpsertConceptOrTaxLineAsync(
        int companyId, int draftId, int? lineId, string lineType, string? user, CancellationToken ct)
    {
        if (lineId.HasValue && lineId.Value > 0)
        {
            var existing = await _dbContext.ConsolidatedOrderInvoiceConceptLegacyRecords
                .FirstOrDefaultAsync(l => l.Id == lineId.Value && l.DraftId == draftId && l.CompanyId == companyId && l.LineType == lineType, ct);
            if (existing is not null)
            {
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
                return existing;
            }
        }

        var line = new ConsolidatedOrderInvoiceConceptLegacyRecord
        {
            CompanyId = companyId,
            DraftId = draftId,
            LineType = lineType,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim()
        };
        _dbContext.ConsolidatedOrderInvoiceConceptLegacyRecords.Add(line);
        return line;
    }

    private async Task RecalculateConsolidatedDraftTotalsAsync(ConsolidatedOrderInvoiceDraftLegacyRecord draft, CancellationToken ct)
    {
        var lines = await _dbContext.ConsolidatedOrderInvoiceConceptLegacyRecords
            .Where(l => l.CompanyId == draft.CompanyId && l.DraftId == draft.Id)
            .ToListAsync(ct);

        var concepts = lines.Where(l => l.LineType == "CONCEPTO").ToList();
        var locals = lines.Where(l => l.LineType == "IMPUESTO_LOCAL").ToList();

        draft.SubtotalAmount = concepts.Sum(c => c.BaseAmount);
        draft.IvaAmount = concepts.Sum(c => c.IvaAmount);
        draft.RetIvaAmount = concepts.Sum(c => c.RetIvaAmount);
        draft.RetIsrAmount = concepts.Sum(c => c.RetIsrAmount);
        draft.DiscountAmount = concepts.Sum(c => c.DiscountAmount);
        draft.LocalTransferredTaxAmount = locals.Where(l => l.IsLocalTransferredTax).Sum(l => l.LineTotalAmount);
        draft.LocalRetainedTaxAmount = locals.Where(l => !l.IsLocalTransferredTax).Sum(l => l.LineTotalAmount);
        draft.TotalAmount = draft.SubtotalAmount + draft.IvaAmount - draft.RetIvaAmount - draft.RetIsrAmount - draft.DiscountAmount
            - draft.LocalRetainedTaxAmount + draft.LocalTransferredTaxAmount;
        await _dbContext.SaveChangesAsync(ct);
    }

    private async Task<ConsolidatedOrderInvoiceDraftLegacyDto> BuildDraftDtoAsync(ConsolidatedOrderInvoiceDraftLegacyRecord draft, CancellationToken ct)
    {
        var lines = await _dbContext.ConsolidatedOrderInvoiceConceptLegacyRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == draft.CompanyId && l.DraftId == draft.Id)
            .OrderBy(l => l.Id)
            .ToListAsync(ct);
        return MapConsolidatedDraftDto(draft, lines);
    }

    private static ConsolidatedOrderInvoiceDraftLegacyDto MapConsolidatedDraftDto(
        ConsolidatedOrderInvoiceDraftLegacyRecord d,
        List<ConsolidatedOrderInvoiceConceptLegacyRecord> lines) => new(
            d.Id, d.CompanyId, d.ShippingOrderIdsCsv, d.PrimaryShippingOrderId, d.ClientId, d.ClientName,
            d.BookingRef, d.Series, d.RequireSeriesSelection, d.SubtotalAmount, d.IvaAmount,
            d.RetIvaAmount, d.RetIsrAmount, d.DiscountAmount, d.LocalTransferredTaxAmount,
            d.LocalRetainedTaxAmount, d.TotalAmount, d.Status, d.GeneratedInvoiceFolio,
            lines.Select(l => new ConsolidatedOrderInvoiceConceptLegacyDto(
                l.Id, l.LineType, l.ProductServiceKey, l.UnitMeasureCode, l.Description, l.TaxObjectCode,
                l.Quantity, l.UnitPrice, l.IvaRatePct, l.RetIvaRatePct, l.RetIsrRatePct, l.DiscountAmount,
                l.BaseAmount, l.IvaAmount, l.RetIvaAmount, l.RetIsrAmount, l.LineTotalAmount,
                l.IsLocalTransferredTax, l.LocalTaxName)).ToList());
}
