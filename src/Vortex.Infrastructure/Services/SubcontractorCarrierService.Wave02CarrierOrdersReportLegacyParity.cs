using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.SubcontractorCarriers.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SubcontractorCarrierService
{
    public async Task<Result<CarrierOrdersReportWave02Dto>> QueryCarrierOrdersReportWave02Async(
        int companyId,
        int? carrierId = null,
        string? orderFolio = null,
        string? status = null,
        string? currency = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CarrierOrdersReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var carriersMap = await _context.SubcontractorCarriers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId)
            .ToDictionaryAsync(c => c.Id, ct);

        var query = _context.SubcontractorTripAgreements
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId);

        if (carrierId is > 0)
            query = query.Where(a => a.SubcontractorCarrierId == carrierId.Value);

        if (!string.IsNullOrWhiteSpace(orderFolio))
        {
            var term = orderFolio.Trim();
            query = query.Where(a => a.OrderFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(currency))
        {
            var curr = currency.Trim().ToUpperInvariant();
            query = query.Where(a => a.Currency.ToUpper() == curr);
        }

        var raw = await query.OrderByDescending(a => a.Id).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim();
            raw = raw.Where(a => string.Equals(a.Status.ToString(), st, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var items = raw.Select(a =>
        {
            carriersMap.TryGetValue(a.SubcontractorCarrierId, out var c);
            return new CarrierOrderReportItemWave02Dto(
                a.Id,
                a.OrderId,
                a.OrderFolio,
                a.SubcontractorCarrierId,
                c?.Code ?? string.Empty,
                c?.LegalName ?? string.Empty,
                a.RouteDescription,
                a.FreightSubtotal,
                a.VatAmount,
                a.VatRetentionAmount,
                a.TotalAgreedAmount,
                a.Currency,
                a.Status.ToString(),
                a.ProviderInvoiceUuid);
        }).ToList();

        return Result<CarrierOrdersReportWave02Dto>.Success(
            new CarrierOrdersReportWave02Dto(
                companyId,
                items.Count,
                items.Sum(i => i.FreightSubtotal),
                items.Sum(i => i.TotalAgreedAmount),
                items));
    }

    public async Task<Result<CarrierOrderActionWave02Response>> RelateOrderCarrierWave02Async(
        int companyId,
        RelateOrderCarrierWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CarrierOrderActionWave02Response>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        if (request.SubcontractorCarrierId <= 0)
            return Result<CarrierOrderActionWave02Response>.Failure("Para relacionar, debe de seleccionar primero un transportista.", "VALIDATION_ERROR");

        if (request.OrderAmount <= 0m)
            return Result<CarrierOrderActionWave02Response>.Failure("Para relacionar, debe de agregar un importe mayor a cero.", "VALIDATION_ERROR");

        var carrier = await _context.SubcontractorCarriers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == request.SubcontractorCarrierId, ct);

        if (carrier is null)
            return Result<CarrierOrderActionWave02Response>.Failure("No se pudo guardar, intente de nuevo mas tarde o contacte a soporte.", "NOT_FOUND");

        var order = await _context.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == request.OrderId, ct);

        if (order is null)
            return Result<CarrierOrderActionWave02Response>.Failure("No se pudo guardar, intente de nuevo mas tarde o contacte a soporte.", "NOT_FOUND");

        var vat = Math.Round(request.OrderAmount * 0.16m, 2);
        var ret = Math.Round(request.OrderAmount * 0.04m, 2);
        var total = request.OrderAmount + vat - ret;
        var curr = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        var agreement = await _context.SubcontractorTripAgreements
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.OrderId == order.Id && a.SubcontractorCarrierId == carrier.Id, ct);

                var hash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{companyId}|{order.Id}|{carrier.Id}|{total}|{now:O}");

        if (agreement is null)
        {
            agreement = new SubcontractorTripAgreement
            {
                CompanyId = companyId,
                SubcontractorCarrierId = carrier.Id,
                OrderId = order.Id,
                OrderFolio = order.Folio,
                RouteDescription = request.RouteDescription ?? $"{order.OriginLocationName} - {order.DestinationLocationName}",
                FreightSubtotal = request.OrderAmount,
                VatRate = 16m,
                VatAmount = vat,
                VatRetentionRate = 4m,
                VatRetentionAmount = ret,
                TotalAgreedAmount = total,
                Currency = curr,
                Status = SubcontractorAgreementStatus.Draft,
                SecurityHashSha256 = hash,
                CreatedBy = user,
                CreatedAtUtc = now
            };
            _context.SubcontractorTripAgreements.Add(agreement);
        }
        else
        {
            agreement.FreightSubtotal = request.OrderAmount;
            agreement.VatAmount = vat;
            agreement.VatRetentionAmount = ret;
            agreement.TotalAgreedAmount = total;
            agreement.Currency = curr;
            agreement.SecurityHashSha256 = hash;
            agreement.UpdatedBy = user;
            agreement.UpdatedAtUtc = now;
        }

        await _context.SaveChangesAsync(ct);

        return Result<CarrierOrderActionWave02Response>.Success(
            new CarrierOrderActionWave02Response(agreement.Id, order.Id, carrier.Id, agreement.Status.ToString(), agreement.TotalAgreedAmount, "Pedido relacionado correctamente."));
    }

    public async Task<Result<CarrierOrderActionWave02Response>> AuthorizeCarrierOrderWave02Async(
        int companyId,
        int agreementId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        var agreement = await _context.SubcontractorTripAgreements
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == agreementId, ct);

        if (agreement is null || agreement.Status == SubcontractorAgreementStatus.Cancelled)
            return Result<CarrierOrderActionWave02Response>.Failure("No se pudo guardar, intente de nuevo mas tarde o contacte a soporte.", "VALIDATION_ERROR");

        agreement.Status = SubcontractorAgreementStatus.Authorized;
        agreement.UpdatedBy = string.IsNullOrWhiteSpace(performedBy) ? "system" : performedBy.Trim();
        agreement.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<CarrierOrderActionWave02Response>.Success(
            new CarrierOrderActionWave02Response(agreement.Id, agreement.OrderId, agreement.SubcontractorCarrierId, agreement.Status.ToString(), agreement.TotalAgreedAmount, "Tarifa autorizada correctamente."));
    }

    public async Task<Result<CarrierOrderActionWave02Response>> CancelCarrierOrderWave02Async(
        int companyId,
        int agreementId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        var agreement = await _context.SubcontractorTripAgreements
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == agreementId, ct);

        if (agreement is null || agreement.Status == SubcontractorAgreementStatus.Paid)
            return Result<CarrierOrderActionWave02Response>.Failure("No se pudo cancelar, intente de nuevo mas tarde o contacte a soporte.", "VALIDATION_ERROR");

        agreement.Status = SubcontractorAgreementStatus.Cancelled;
        agreement.UpdatedBy = string.IsNullOrWhiteSpace(performedBy) ? "system" : performedBy.Trim();
        agreement.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<CarrierOrderActionWave02Response>.Success(
            new CarrierOrderActionWave02Response(agreement.Id, agreement.OrderId, agreement.SubcontractorCarrierId, agreement.Status.ToString(), agreement.TotalAgreedAmount, "Tarifa cancelada correctamente."));
    }
}
