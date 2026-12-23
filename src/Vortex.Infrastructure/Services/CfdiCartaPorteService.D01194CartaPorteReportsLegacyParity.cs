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

public partial class CfdiCartaPorteService
{
    public async Task<Result<IReadOnlyList<CartaPortePendingOrCancelledReportItemLegacyDto>>> QueryCancelledPendingCartaPorteLegacyAsync(
        int companyId,
        string? clientName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? sortMode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CartaPortePendingOrCancelledReportItemLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteCartaPorteFacturaCanceladaSinTimbrar.aspx.cs L36-37): Month-start .. Today+1
        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.CfdiCartaPorteDocuments
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.CompanyId == companyId
                && x.CreatedAtUtc >= start
                && x.CreatedAtUtc <= end
                && (x.StampingStatus == "BORRADOR" || x.StampingStatus == "CANCELADA"));

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var term = clientName.Trim();
            query = query.Where(x => x.ClientName.Contains(term));
        }

        query = sortMode?.Trim() switch
        {
            "1" => query.OrderBy(x => x.TripReferenceFolio),
            "2" => query.OrderByDescending(x => x.Id),
            "3" => query.OrderBy(x => x.Id),
            "4" => query.OrderByDescending(x => x.RelatedTripOrderId),
            "5" => query.OrderBy(x => x.RelatedTripOrderId),
            "8" => query.OrderBy(x => x.ClientName),
            "9" => query.OrderByDescending(x => x.ClientName),
            _ => query.OrderByDescending(x => x.Id)
        };

        var items = await query
            .Select(x => new CartaPortePendingOrCancelledReportItemLegacyDto(
                x.Id,
                x.Folio,
                x.Series,
                x.DocumentType,
                x.RelatedTripOrderId,
                x.TripReferenceFolio,
                x.ClientName,
                x.EconomicNumber,
                x.OperatorName,
                x.StampingStatus,
                x.TotalAmount,
                x.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CartaPortePendingOrCancelledReportItemLegacyDto>>.Success(items);
    }

    public async Task<Result<ReleaseCartaPorteFromInvoiceResultLegacyDto>> ReleaseCartaPorteFromInvoiceLegacyAsync(
        int companyId,
        int cartaPorteId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || cartaPorteId <= 0)
            return Result<ReleaseCartaPorteFromInvoiceResultLegacyDto>.Failure("CompanyId y CartaPorteId son obligatorios.", "VALIDATION_ERROR");

        var doc = await _context.CfdiCartaPorteDocuments
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == cartaPorteId, ct);

        if (doc == null)
            return Result<ReleaseCartaPorteFromInvoiceResultLegacyDto>.Failure($"CartaPorte #{cartaPorteId} no encontrada.", "NOT_FOUND");

        if (doc.StampingStatus == "TIMBRADA")
            return Result<ReleaseCartaPorteFromInvoiceResultLegacyDto>.Failure(
                "No es posible liberar una CartaPorte ya timbrada.",
                "ALREADY_STAMPED");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        doc.RelatedTripOrderId = null;
        doc.StampingStatus = "LIBERADA";
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);

        return Result<ReleaseCartaPorteFromInvoiceResultLegacyDto>.Success(
            new ReleaseCartaPorteFromInvoiceResultLegacyDto(
                doc.Id,
                doc.StampingStatus,
                "La CartaPorte se ha liberado correctamente"));
    }

    public async Task<Result<IReadOnlyList<OrderWithoutCartaPorteItemLegacyDto>>> QueryOrdersWithoutCartaPorteLegacyAsync(
        int companyId,
        bool rebillingMode = false,
        int? orderId = null,
        string? assignmentFolio = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<OrderWithoutCartaPorteItemLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var linkedOrderIds = await _context.CfdiCartaPorteDocuments
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.RelatedTripOrderId.HasValue && d.StampingStatus != "CANCELADA")
            .Select(d => d.RelatedTripOrderId!.Value)
            .Distinct()
            .ToListAsync(ct);

        var query = _context.AssignmentOrders
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId && !linkedOrderIds.Contains(o.Id));

        if (rebillingMode)
            query = query.Where(o => o.Status == "REFACTURACION" || o.Status == "LIBERADA");

        if (orderId is > 0)
            query = query.Where(o => o.Id == orderId.Value);

        if (!string.IsNullOrWhiteSpace(assignmentFolio))
        {
            var term = assignmentFolio.Trim();
            query = query.Where(o => o.Folio.Contains(term));
        }

        var items = await query
            .OrderByDescending(o => o.Id)
            .Select(o => new OrderWithoutCartaPorteItemLegacyDto(
                o.Id,
                o.Serie,
                o.Folio,
                o.Status,
                o.TripType,
                o.Origin,
                o.Destination,
                rebillingMode,
                o.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<IReadOnlyList<OrderWithoutCartaPorteItemLegacyDto>>.Success(items);
    }

    public async Task<Result<GenerateCartaPorteForOrderResultLegacyDto>> GenerateCartaPorteForOrderLegacyAsync(
        GenerateCartaPorteForOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new GenerateCartaPorteForOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<GenerateCartaPorteForOrderResultLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var order = await _context.AssignmentOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == request.CompanyId && o.Id == request.AssignmentOrderId, ct);

        if (order == null)
            return Result<GenerateCartaPorteForOrderResultLegacyDto>.Failure("Ocurrió un error al ligar el pedido, llame a soporte por favor", "NOT_FOUND");

        var existingActive = await _context.CfdiCartaPorteDocuments
            .AsNoTracking()
            .AnyAsync(d => !d.IsDeleted && d.CompanyId == request.CompanyId && d.RelatedTripOrderId == order.Id && d.StampingStatus != "CANCELADA", ct);

        if (existingActive)
            return Result<GenerateCartaPorteForOrderResultLegacyDto>.Failure(
                "El pedido ya cuenta con Carta Porte activa ligada.",
                "ALREADY_LINKED");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var folio = $"CP-TR-{order.Id}-{Guid.NewGuid().ToString("N")[..5].ToUpperInvariant()}";

        var doc = new CfdiCartaPorteDocument
        {
            CompanyId = request.CompanyId,
            Series = "CPT",
            Folio = folio,
            DocumentType = "Traslado",
            RelatedTripOrderId = order.Id,
            TripReferenceFolio = order.Folio,
            ClientName = request.ClientName?.Trim() ?? string.Empty,
            ClientTaxId = request.ClientTaxId?.Trim() ?? string.Empty,
            EconomicNumber = request.EconomicNumber?.Trim() ?? string.Empty,
            OperatorName = request.OperatorName?.Trim() ?? string.Empty,
            StampingStatus = "BORRADOR",
            Notes = request.IsRebillingMode ? "REFACTURACION" : "TRASLADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };
        _context.CfdiCartaPorteDocuments.Add(doc);
        await _context.SaveChangesAsync(ct);

        return Result<GenerateCartaPorteForOrderResultLegacyDto>.Success(
            new GenerateCartaPorteForOrderResultLegacyDto(
                doc.Id,
                order.Id,
                doc.Folio,
                "Carta porte generada al pedido correctamente"));
    }

    public async Task<Result<ConsolidatedCartaPorteReportResultLegacyDto>> QueryConsolidatedCartaPorteReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? cartaPorteFolio = null,
        string? clientName = null,
        string? economicNumber = null,
        string? operatorName = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ConsolidatedCartaPorteReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.CfdiCartaPorteDocuments
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId);

        if (startDateUtc.HasValue)
        {
            var start = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(d => d.CreatedAtUtc >= start);
        }

        if (endDateUtc.HasValue)
        {
            var end = DateTime.SpecifyKind(
                endDateUtc.Value.TimeOfDay == TimeSpan.Zero ? endDateUtc.Value.Date.AddDays(1).AddTicks(-1) : endDateUtc.Value,
                DateTimeKind.Utc);
            query = query.Where(d => d.CreatedAtUtc <= end);
        }

        if (!string.IsNullOrWhiteSpace(cartaPorteFolio))
        {
            var term = cartaPorteFolio.Trim();
            query = query.Where(d => d.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(clientName))
        {
            var term = clientName.Trim();
            query = query.Where(d => d.ClientName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(economicNumber))
        {
            var term = economicNumber.Trim();
            query = query.Where(d => d.EconomicNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var term = operatorName.Trim();
            query = query.Where(d => d.OperatorName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var normStatus = status.Trim().ToUpperInvariant();
            query = query.Where(d => d.StampingStatus == normStatus);
        }

        var rawList = await query.OrderByDescending(d => d.Id).ToListAsync(ct);

        var items = rawList.Select(d => new ConsolidatedCartaPorteReportItemLegacyDto(
            d.Id,
            d.Folio,
            d.DocumentType,
            d.ClientName,
            d.TripReferenceFolio,
            d.EconomicNumber,
            d.OperatorName,
            d.StampingStatus,
            d.SubtotalAmount,
            d.TotalAmount,
            d.StampingStatus switch
            {
                "TIMBRADA" => "#D4EDDA",
                "CANCELADA" => "#F8D7DA",
                _ => "#FFF3CD"
            },
            d.CreatedAtUtc)).ToList();

        return Result<ConsolidatedCartaPorteReportResultLegacyDto>.Success(
            new ConsolidatedCartaPorteReportResultLegacyDto(
                companyId,
                items.Sum(i => i.SubtotalAmount),
                items.Sum(i => i.TotalAmount),
                items.Count,
                items));
    }
}
