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
    public async Task<Result<PendingBillingB1QueryResultLegacyDto>> QueryPendingBillingB1OrdersLegacyAsync(
        int companyId,
        int? clientId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? status = "PENDIENTES",
        string? clientType = "TODOS",
        string? orderKind = "TODOS",
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PendingBillingB1QueryResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var effectiveEnd = (endDateUtc ?? DateTime.UtcNow).Date;
        var effectiveStart = (startDateUtc ?? effectiveEnd.AddDays(-7)).Date;
        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? "PENDIENTES" : status.Trim().ToUpperInvariant();
        var normalizedClientType = string.IsNullOrWhiteSpace(clientType) ? "TODOS" : clientType.Trim().ToUpperInvariant();
        var normalizedOrderKind = string.IsNullOrWhiteSpace(orderKind) ? "TODOS" : orderKind.Trim().ToUpperInvariant();

        var query = _dbContext.PendingBillingB1OrderLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId
                && x.OrderDateUtc >= effectiveStart
                && x.OrderDateUtc < effectiveEnd.AddDays(1));

        if (clientId.HasValue && clientId.Value > 0)
            query = query.Where(x => x.ClientId == clientId.Value);

        if (normalizedStatus != "TODOS")
            query = query.Where(x => x.Status == normalizedStatus);

        if (normalizedClientType != "TODOS")
            query = query.Where(x => x.ClientType == normalizedClientType);

        if (normalizedOrderKind != "TODOS")
            query = query.Where(x => x.OrderKind == normalizedOrderKind);

        var rows = await query.OrderByDescending(x => x.OrderDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var showButton = !string.Equals(normalizedStatus, "TIMBRADOS", StringComparison.OrdinalIgnoreCase);

        return Result<PendingBillingB1QueryResultLegacyDto>.Success(new PendingBillingB1QueryResultLegacyDto(
            effectiveStart,
            effectiveEnd,
            showButton,
            rows.Select(MapB1Dto).ToList()));
    }

    public async Task<Result<PendingBillingB1OrderLegacyDto>> SavePendingBillingB1OrderLegacyAsync(
        SavePendingBillingB1OrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePendingBillingB1OrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PendingBillingB1OrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        PendingBillingB1OrderLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.PendingBillingB1OrderLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, ct);
        }

        if (entity is null)
        {
            entity = new PendingBillingB1OrderLegacyRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim()
            };
            _dbContext.PendingBillingB1OrderLegacyRecords.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        }

        entity.CompanyIsLlc = request.CompanyIsLlc;
        entity.ShippingOrderId = request.ShippingOrderId;
        entity.OrderFolio = request.OrderFolio.Trim().ToUpperInvariant();
        entity.ClientId = request.ClientId;
        entity.ClientName = request.ClientName.Trim();
        entity.ClientType = string.IsNullOrWhiteSpace(request.ClientType) ? "TODOS" : request.ClientType.Trim().ToUpperInvariant();
        entity.OrderKind = string.IsNullOrWhiteSpace(request.OrderKind) ? "TODOS" : request.OrderKind.Trim().ToUpperInvariant();
        entity.OrderDateUtc = request.OrderDateUtc;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "PENDIENTES" : request.Status.Trim().ToUpperInvariant();
        entity.AlreadyInvoicedUsa = request.AlreadyInvoicedUsa;
        entity.HasPodDocument = request.HasPodDocument;
        entity.PodFileName = request.PodFileName?.Trim() ?? string.Empty;
        entity.TotalAmount = request.TotalAmount;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PendingBillingB1OrderLegacyDto>.Success(MapB1Dto(entity));
    }

    public async Task<Result<GenerateUsaInvoicesB1ResultLegacyDto>> GenerateUsaInvoicesB1LegacyAsync(
        GenerateUsaInvoicesB1LegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<GenerateUsaInvoicesB1ResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (request.RecordIds is null || request.RecordIds.Count == 0)
            return Result<GenerateUsaInvoicesB1ResultLegacyDto>.Failure("Debe de seleccionar al menos un pedido para facturar", "EMPTY_ORDER_SELECTION");

        var orders = await _dbContext.PendingBillingB1OrderLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId && request.RecordIds.Contains(x.Id))
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        if (orders.Count == 0)
            return Result<GenerateUsaInvoicesB1ResultLegacyDto>.Failure("No se encontraron pedidos B1 seleccionados.", "NOT_FOUND");

        if (orders.Any(o => !o.CompanyIsLlc))
            return Result<GenerateUsaInvoicesB1ResultLegacyDto>.Failure("La empresa actual no está configurada para emitir facturas americanas", "NON_LLC_COMPANY");

        if (orders.Any(o => o.AlreadyInvoicedUsa || string.Equals(o.Status, "TIMBRADOS", StringComparison.OrdinalIgnoreCase)))
            return Result<GenerateUsaInvoicesB1ResultLegacyDto>.Failure("No se procesó la solicitud. Seleccione solo pedidos que no han sido facturados.", "ALREADY_INVOICED_USA");

        var folios = new List<string>();
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        foreach (var order in orders)
        {
            order.AlreadyInvoicedUsa = true;
            order.Status = "TIMBRADOS";
            order.UsaInvoiceFolio = $"USA-{order.ShippingOrderId:D6}";
            order.UsaInvoicePdfStored = true;
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = actor;
            folios.Add(order.UsaInvoiceFolio);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<GenerateUsaInvoicesB1ResultLegacyDto>.Success(new GenerateUsaInvoicesB1ResultLegacyDto(
            orders.Count,
            folios,
            orders.Select(MapB1Dto).ToList()));
    }

    private static PendingBillingB1OrderLegacyDto MapB1Dto(PendingBillingB1OrderLegacyRecord x) => new(
        x.Id, x.CompanyId, x.CompanyIsLlc, x.ShippingOrderId, x.OrderFolio, x.ClientId, x.ClientName,
        x.ClientType, x.OrderKind, x.OrderDateUtc, x.Status, x.AlreadyInvoicedUsa, x.UsaInvoiceFolio,
        x.UsaInvoicePdfStored, x.HasPodDocument, x.PodFileName, x.TotalAmount);
}
