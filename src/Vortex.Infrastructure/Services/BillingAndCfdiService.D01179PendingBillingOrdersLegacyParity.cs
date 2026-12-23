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
    public async Task<Result<List<PendingBillingOrderLegacyDto>>> QueryPendingBillingOrdersLegacyAsync(
        int companyId,
        int? clientId,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        string? cartaPorteFolio = null,
        string? containerRef = null,
        string? billingStatusMode = "PENDIENTES",
        bool onlyBillable = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PendingBillingOrderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (!startDateUtc.HasValue || !endDateUtc.HasValue)
            return Result<List<PendingBillingOrderLegacyDto>>.Failure("Para consultar, es requerido capturar un periodo.", "MISSING_PERIOD");

        if (!clientId.HasValue || clientId.Value <= 0)
            return Result<List<PendingBillingOrderLegacyDto>>.Failure("Para consultar, es requerido capturar un cliente.", "MISSING_CLIENT");

        var start = startDateUtc.Value.Date;
        var endExclusive = endDateUtc.Value.Date.AddDays(1);
        var mode = string.IsNullOrWhiteSpace(billingStatusMode) ? "PENDIENTES" : billingStatusMode.Trim().ToUpperInvariant();

        var query = _dbContext.PendingBillingOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId
                && r.ClientId == clientId.Value
                && r.OrderDateUtc >= start
                && r.OrderDateUtc < endExclusive);

        if (onlyBillable && mode != "TIMBRADOS")
            query = query.Where(r => r.IsBillable);

        if (mode == "PENDIENTES" || mode == "PENDIENTESOTROSIMPORTES")
            query = query.Where(r => r.BillingStatus != "TIMBRADOS");
        else if (mode == "TIMBRADOS")
            query = query.Where(r => r.BillingStatus == "TIMBRADOS");

        if (!string.IsNullOrWhiteSpace(cartaPorteFolio))
        {
            var cp = cartaPorteFolio.Trim().ToUpperInvariant();
            query = query.Where(r => r.CartaPorteFolio != null && r.CartaPorteFolio.ToUpper().Contains(cp));
        }

        if (!string.IsNullOrWhiteSpace(containerRef))
        {
            var c = containerRef.Trim().ToUpperInvariant();
            query = query.Where(r => r.ContainerRef != null && r.ContainerRef.ToUpper().Contains(c));
        }

        var rows = await query
            .OrderByDescending(r => r.OrderDateUtc)
            .ThenByDescending(r => r.ShippingOrderId)
            .ToListAsync(ct);

        return Result<List<PendingBillingOrderLegacyDto>>.Success(
            rows.Select(MapPendingBillingOrderToDto).ToList());
    }

    public async Task<Result<List<PendingBillingOrderLegacyDto>>> ExportPendingBillingOrdersLegacyAsync(
        int companyId,
        int? clientId,
        DateTime? startDateUtc,
        DateTime? endDateUtc,
        string? cartaPorteFolio = null,
        string? containerRef = null,
        string? billingStatusMode = "PENDIENTES",
        bool onlyBillable = true,
        CancellationToken ct = default)
    {
        var query = await QueryPendingBillingOrdersLegacyAsync(
            companyId, clientId, startDateUtc, endDateUtc, cartaPorteFolio, containerRef, billingStatusMode, onlyBillable, ct);
        if (!query.IsSuccess)
            return query;

        if (query.Value!.Count == 0)
            return Result<List<PendingBillingOrderLegacyDto>>.Failure("Realice una consulta", "EMPTY_EXCEL_RESULT");

        return query;
    }

    public async Task<Result<List<PendingBillingOrderOtherChargeLegacyDto>>> QueryPendingBillingOrderOtherChargesLegacyAsync(
        int companyId,
        int orderRecordId,
        bool pendingOnly = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || orderRecordId <= 0)
            return Result<List<PendingBillingOrderOtherChargeLegacyDto>>.Failure("CompanyId y OrderRecordId son obligatorios.", "VALIDATION_ERROR");

        var query = _dbContext.PendingBillingOrderOtherChargeRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.OrderRecordId == orderRecordId);

        if (pendingOnly)
            query = query.Where(r => !r.IsInvoiced);

        var rows = await query.OrderBy(r => r.Id).ToListAsync(ct);
        return Result<List<PendingBillingOrderOtherChargeLegacyDto>>.Success(
            rows.Select(MapOtherChargeToDto).ToList());
    }

    public async Task<Result<PendingBillingOrderLegacyDto>> SavePendingBillingOrderLegacyAsync(
        SavePendingBillingOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SavePendingBillingOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PendingBillingOrderLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var existing = await _dbContext.PendingBillingOrderLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.ShippingOrderId == request.ShippingOrderId, ct);

        if (existing is null)
        {
            existing = new PendingBillingOrderLegacyRecord
            {
                CompanyId = request.CompanyId,
                ShippingOrderId = request.ShippingOrderId,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.PendingBillingOrderLegacyRecords.Add(existing);
        }

        existing.ClientId = request.ClientId;
        existing.ClientName = request.ClientName.Trim();
        existing.CustomerInternalFolio = (request.CustomerInternalFolio ?? string.Empty).Trim();
        existing.ShowCustomerInternalFolio = request.ShowCustomerInternalFolio;
        existing.CartaPorteFolio = (request.CartaPorteFolio ?? string.Empty).Trim();
        existing.OrderDateUtc = request.OrderDateUtc.Date;
        existing.EconomicNumber = (request.EconomicNumber ?? string.Empty).Trim();
        existing.OperatorName = (request.OperatorName ?? string.Empty).Trim();
        existing.ContainerRef = (request.ContainerRef ?? string.Empty).Trim();
        existing.CurrencyCode = (request.CurrencyCode ?? string.Empty).Trim().ToUpperInvariant();
        existing.IsLeaseOrder = request.IsLeaseOrder;
        existing.IsBillable = request.IsBillable;
        existing.SubtotalAmount = request.SubtotalAmount;
        existing.IvaAmount = request.IvaAmount;
        existing.RetAmount = request.RetAmount;
        existing.TotalAmount = request.SubtotalAmount + request.IvaAmount - request.RetAmount;
        existing.BillingStatus = string.IsNullOrWhiteSpace(request.BillingStatus) ? "PENDIENTES" : request.BillingStatus.Trim().ToUpperInvariant();
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PendingBillingOrderLegacyDto>.Success(MapPendingBillingOrderToDto(existing));
    }

    public async Task<Result<PendingBillingOrderOtherChargeLegacyDto>> SavePendingBillingOrderOtherChargeLegacyAsync(
        SavePendingBillingOrderOtherChargeLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SavePendingBillingOrderOtherChargeLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<PendingBillingOrderOtherChargeLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var order = await _dbContext.PendingBillingOrderLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.OrderRecordId, ct);
        if (order is null)
            return Result<PendingBillingOrderOtherChargeLegacyDto>.Failure("Pedido pendiente de facturar no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new PendingBillingOrderOtherChargeRecord
        {
            CompanyId = request.CompanyId,
            OrderRecordId = order.Id,
            ShippingOrderId = order.ShippingOrderId,
            ConceptCode = request.ConceptCode.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? order.CurrencyCode : request.CurrencyCode.Trim().ToUpperInvariant(),
            Amount = request.Amount,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _dbContext.PendingBillingOrderOtherChargeRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PendingBillingOrderOtherChargeLegacyDto>.Success(MapOtherChargeToDto(entity));
    }

    public async Task<Result<BillPendingShippingOrdersResultLegacyDto>> BillPendingShippingOrdersLegacyAsync(
        BillPendingShippingOrdersLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (request.ClientId <= 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                "Para mandar a facturar es necesario seleccionar un CLIENTE, por favor seleccione un cliente e intentelo nuevamente.",
                "MISSING_CLIENT");

        var distinctIds = request.OrderRecordIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (distinctIds.Count == 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                "Debe de seleccionar al menos un pedido para facturar",
                "EMPTY_ORDER_SELECTION");

        var orders = await _dbContext.PendingBillingOrderLegacyRecords
            .Where(r => r.CompanyId == request.CompanyId && distinctIds.Contains(r.Id))
            .OrderBy(r => r.ShippingOrderId)
            .ToListAsync(ct);

        if (orders.Count == 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure("Pedidos no encontrados.", "NOT_FOUND");

        if (orders.Any(o => o.BillingStatus == "TIMBRADOS"))
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure("Al menos un pedido seleccionado ya esta timbrado.", "ALREADY_TIMBRADO");

        if (request.EnforceV2CurrencyAndTypeChecks)
        {
            var currencies = orders
                .Select(o => o.CurrencyCode.Trim().ToUpperInvariant())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .ToList();

            if (currencies.Count == 0 || orders.Any(o => string.IsNullOrWhiteSpace(o.CurrencyCode) || o.SubtotalAmount <= 0m))
                return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                    "Los pedidos seleccionados no tienen importes o la moneda configurada no es correcta.",
                    "MISSING_CURRENCY");

            if (currencies.Count > 1)
                return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                    "Para mandar a facturar es necesario seleccionar pedidos con un solo tipo de moneda.",
                    "MIXED_CURRENCIES");

            if (orders.Select(o => o.IsLeaseOrder).Distinct().Count() > 1)
                return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                    "Los pedidos tienen que ser del mismo tipo",
                    "MIXED_ORDER_TYPES");
        }

        var mode = string.IsNullOrWhiteSpace(request.BillingMode) ? "unoauno" : request.BillingMode.Trim().ToLowerInvariant();
        if (mode != "unoauno" && mode != "todos" && mode != "agrupar")
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure("Modo de facturacion no valido.", "VALIDATION_ERROR");

        var nextInvoiceId = (await _dbContext.PendingBillingOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == request.CompanyId && r.GeneratedInvoiceId != null)
            .MaxAsync(r => (int?)r.GeneratedInvoiceId, ct) ?? 2000) + 1;

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var series = (request.InvoiceSeries ?? string.Empty).Trim().ToUpperInvariant();
        var generatedIds = new List<int>();

        if (mode == "unoauno")
        {
            foreach (var order in orders)
            {
                var invId = nextInvoiceId++;
                generatedIds.Add(invId);
                order.GeneratedInvoiceId = invId;
                order.InvoiceSeries = series;
                order.BillingStatus = "TIMBRADOS";
                order.UpdatedBy = actor;
                order.UpdatedAtUtc = now;
            }
        }
        else
        {
            generatedIds.Add(nextInvoiceId);
            foreach (var order in orders)
            {
                order.GeneratedInvoiceId = nextInvoiceId;
                order.InvoiceSeries = series;
                order.BillingStatus = "TIMBRADOS";
                order.UpdatedBy = actor;
                order.UpdatedAtUtc = now;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<BillPendingShippingOrdersResultLegacyDto>.Success(
            new BillPendingShippingOrdersResultLegacyDto("Se mandaron a facturar los pedidos.", orders.Count, generatedIds));
    }

    public async Task<Result<BillPendingShippingOrdersResultLegacyDto>> BillPendingShippingOtherChargesLegacyAsync(
        BillPendingShippingOtherChargesLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (request.ClientId <= 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                "Para mandar a facturar es necesario seleccionar un CLIENTE, por favor seleccione un cliente e intentelo nuevamente.",
                "MISSING_CLIENT");

        var orderIds = request.OrderRecordIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        var chargeIds = request.OtherChargeRecordIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (orderIds.Count == 0 || chargeIds.Count == 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                "Debe de seleccionar al menos un pedido para facturar",
                "EMPTY_OTHER_CHARGES_SELECTION");

        var parentOrders = await _dbContext.PendingBillingOrderLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == request.CompanyId && orderIds.Contains(r.Id))
            .ToListAsync(ct);

        if (parentOrders.Select(o => o.IsLeaseOrder).Distinct().Count() > 1)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure(
                "Los pedidos tienen que ser del mismo tipo",
                "MIXED_ORDER_TYPES");

        var charges = await _dbContext.PendingBillingOrderOtherChargeRecords
            .Where(c => c.CompanyId == request.CompanyId && chargeIds.Contains(c.Id) && !c.IsInvoiced)
            .ToListAsync(ct);

        if (charges.Count == 0)
            return Result<BillPendingShippingOrdersResultLegacyDto>.Failure("No se encontraron importes pendientes por facturar.", "NOT_FOUND");

        var nextInvoiceId = (await _dbContext.PendingBillingOrderOtherChargeRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == request.CompanyId && c.GeneratedInvoiceId != null)
            .MaxAsync(c => (int?)c.GeneratedInvoiceId, ct) ?? 3000) + 1;

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var ch in charges)
        {
            ch.IsInvoiced = true;
            ch.GeneratedInvoiceId = nextInvoiceId;
            ch.UpdatedBy = actor;
            ch.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<BillPendingShippingOrdersResultLegacyDto>.Success(
            new BillPendingShippingOrdersResultLegacyDto("Se mandaron a facturar los pedidos.", charges.Count, new List<int> { nextInvoiceId }));
    }

    private static PendingBillingOrderLegacyDto MapPendingBillingOrderToDto(PendingBillingOrderLegacyRecord r) => new(
        r.Id, r.CompanyId, r.ShippingOrderId, r.ClientId, r.ClientName, r.CustomerInternalFolio,
        r.ShowCustomerInternalFolio, r.CartaPorteFolio, r.OrderDateUtc, r.EconomicNumber, r.OperatorName,
        r.ContainerRef, r.CurrencyCode, r.IsLeaseOrder, r.IsBillable, r.SubtotalAmount, r.IvaAmount,
        r.RetAmount, r.TotalAmount, r.BillingStatus, r.GeneratedInvoiceId, r.InvoiceSeries,
        CanSelectForBilling: !string.Equals(r.BillingStatus, "TIMBRADOS", StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(r.ContainerRef));

    private static PendingBillingOrderOtherChargeLegacyDto MapOtherChargeToDto(PendingBillingOrderOtherChargeRecord r) => new(
        r.Id, r.CompanyId, r.OrderRecordId, r.ShippingOrderId, r.ConceptCode, r.Description,
        r.CurrencyCode, r.Amount, r.IsInvoiced, r.GeneratedInvoiceId);
}
