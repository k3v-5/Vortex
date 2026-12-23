using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorte31Service
{
    public async Task<Result<CartaPorteStampingReportWave02Dto>> QueryCartaPorteStampingReportWave02Async(
        int companyId,
        string? variant = "STANDARD",
        string? customerSearch = null,
        string? folio = null,
        string? bitacora = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool? onlyPending = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CartaPorteStampingReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var normVariant = string.IsNullOrWhiteSpace(variant) ? "STANDARD" : variant.Trim().ToUpperInvariant();
        var query = _dbContext.CartaPorteComprobantes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim();
            query = query.Where(c => c.CustomerLegalName.Contains(term) || c.CustomerRfc.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(c => c.Folio.Contains(term) || c.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bitacora))
        {
            var term = bitacora.Trim();
            query = query.Where(c => c.AssignmentOrderFolio.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(c => c.CreatedAtUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(c => c.CreatedAtUtc <= e);
        }

        if (onlyPending == true)
            query = query.Where(c => c.Status == CartaPorte31Status.Borrador || c.Status == CartaPorte31Status.ValidadoListoTimbrar);

        var rows = await query.OrderByDescending(c => c.CreatedAtUtc).ThenByDescending(c => c.Id).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim();
            rows = rows.Where(c => string.Equals(c.Status.ToString(), st, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var cpIds = rows.Select(c => c.Id).ToList();
        var goodsMap = cpIds.Count == 0
            ? new Dictionary<int, int>()
            : await _dbContext.CartaPorteGoodItems
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(g => !g.IsDeleted && cpIds.Contains(g.CartaPorteComprobanteId))
                .GroupBy(g => g.CartaPorteComprobanteId)
                .Select(g => new { Id = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Id, x => x.Count, ct);

        var items = rows.Select(c => new CartaPorteStampingItemWave02Dto(
            c.Id,
            c.Folio,
            c.Serie,
            c.Version,
            c.IdCCP,
            c.AssignmentOrderId,
            c.AssignmentOrderFolio,
            c.CustomerId,
            c.CustomerRfc,
            c.CustomerLegalName,
            c.TractorLicensePlate,
            c.SctPermitType,
            c.SctPermitNumber,
            c.TotalDistanceKm,
            c.TotalWeightKg,
            c.TotalAmount,
            goodsMap.TryGetValue(c.Id, out var cnt) ? cnt : 0,
            c.Status.ToString(),
            c.PacUuid,
            c.PacStampedAtUtc)).ToList();

        return Result<CartaPorteStampingReportWave02Dto>.Success(
            new CartaPorteStampingReportWave02Dto(companyId, normVariant, items.Count, items.Sum(i => i.TotalAmount), items));
    }

    public async Task<Result<StampCartaPorteOrdersWave02Response>> StampCartaPorteOrdersWave02Async(
        int companyId,
        StampCartaPorteOrdersWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.OrderIds is null || request.OrderIds.Count == 0)
            return Result<StampCartaPorteOrdersWave02Response>.Failure("¡Es necesario seleccionar un Pedido para Timbrar!", "VALIDATION_ERROR");

        var orders = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId && request.OrderIds.Contains(o.Id))
            .ToListAsync(ct);

        if (orders.Count == 0)
            return Result<StampCartaPorteOrdersWave02Response>.Failure("¡Es necesario seleccionar un Pedido para Timbrar!", "NOT_FOUND");

        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;
        var uuids = new List<string>(orders.Count);

        foreach (var order in orders)
        {
            var prodCount = await _dbContext.FreightOrderItemProducts
                .IgnoreQueryFilters()
                .AsNoTracking()
                .CountAsync(p => !p.IsDeleted && p.FreightOrderId == order.Id, ct);

            var cp = await _dbContext.CartaPorteComprobantes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => !c.IsDeleted
                    && c.CompanyId == companyId
                    && (c.AssignmentOrderFolio == order.Folio || (order.AssignmentOrderId.HasValue && c.AssignmentOrderId == order.AssignmentOrderId)), ct);

            var goodCount = cp is null
                ? 0
                : await _dbContext.CartaPorteGoodItems.IgnoreQueryFilters().AsNoTracking()
                    .CountAsync(g => !g.IsDeleted && g.CartaPorteComprobanteId == cp.Id, ct);

            if (prodCount == 0 && goodCount == 0)
                return Result<StampCartaPorteOrdersWave02Response>.Failure("El pedido no contiene productos asignados", "VALIDATION_ERROR");

            if (request.ExpectedInvoiceTotal.HasValue && Math.Abs(request.ExpectedInvoiceTotal.Value - order.TotalAmount) > 0.01m)
                return Result<StampCartaPorteOrdersWave02Response>.Failure("NO_PERMITE_TIMBRAR_FACTURA_SI_NO_COINCIDEN_LOS_IMPORTES_CON_EL_PEDIDO", "VALIDATION_ERROR");

            if (cp is null)
            {
                cp = new CartaPorte31Comprobante
                {
                    CompanyId = companyId,
                    Serie = "CCP",
                    Folio = $"CP-{order.Id}-{now:HHmmss}",
                    Version = string.IsNullOrWhiteSpace(request.CcpVersion) ? "3.1" : request.CcpVersion.Trim(),
                    IdCCP = Guid.NewGuid(),
                    TipoComprobante = "T",
                    AssignmentOrderId = order.AssignmentOrderId,
                    AssignmentOrderFolio = order.Folio,
                    CustomerId = order.CustomerId,
                    CustomerRfc = "XAXX010101000",
                    CustomerLegalName = order.CustomerName,
                    OriginLocationCode = "OR000001",
                    OriginLocationName = order.OriginLocationName,
                    DestinationLocationCode = "DE000001",
                    DestinationLocationName = order.DestinationLocationName,
                    TotalDistanceKm = order.EstimatedKm,
                    TotalWeightKg = order.TotalWeightKg,
                    Subtotal = order.FreightRateAmount,
                    TotalAmount = order.TotalAmount,
                    Currency = order.Currency,
                    CreatedBy = user,
                    CreatedAtUtc = now
                };
                _dbContext.CartaPorteComprobantes.Add(cp);
            }

            var uuidBytes = SHA256.HashData(Encoding.UTF8.GetBytes($"{companyId}|{order.Id}|{cp.Folio}|{now:O}"));
            var uuid = new Guid(uuidBytes.Take(16).ToArray()).ToString("D").ToUpperInvariant();

            cp.Status = CartaPorte31Status.TimbradoSat;
            cp.Version = string.IsNullOrWhiteSpace(request.CcpVersion) ? "3.1" : request.CcpVersion.Trim();
            cp.PacUuid = uuid;
            cp.PacStampedAtUtc = now;
            cp.QrCodeData = $"https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id={uuid}";
            cp.StampingAttempts += 1;
            cp.UpdatedBy = user;
            cp.UpdatedAtUtc = now;

            uuids.Add(uuid);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<StampCartaPorteOrdersWave02Response>.Success(
            new StampCartaPorteOrdersWave02Response(uuids.Count, uuids, "Timbrado Correctamente."));
    }

    public async Task<Result<string>> CancelOrDeleteCartaPorteWave02Async(
        int companyId,
        int comprobanteId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        var cp = await _dbContext.CartaPorteComprobantes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == comprobanteId, ct);

        if (cp is null)
            return Result<string>.Failure("No se genero ninguna carta porte", "NOT_FOUND");

        var user = string.IsNullOrWhiteSpace(performedBy) ? "system" : performedBy.Trim();
        var now = DateTime.UtcNow;

        cp.Status = CartaPorte31Status.Cancelado;
        cp.CancelledAtUtc = now;
        cp.CancelledByUser = user;
        cp.UpdatedBy = user;
        cp.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<Result<BulkDownloadCartaPorteWave02Response>> BuildBulkDownloadCartaPorteWave02Async(
        int companyId,
        BulkDownloadCartaPorteWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.ComprobanteIds is null || request.ComprobanteIds.Count == 0)
            return Result<BulkDownloadCartaPorteWave02Response>.Failure("No fue seleccionado ningun archivo!.", "VALIDATION_ERROR");

        var rows = await _dbContext.CartaPorteComprobantes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId && request.ComprobanteIds.Contains(c.Id))
            .ToListAsync(ct);

        if (rows.Count == 0)
            return Result<BulkDownloadCartaPorteWave02Response>.Failure("No fue seleccionado ningun archivo!.", "VALIDATION_ERROR");

        var folios = rows.Select(r => r.Folio).ToList();
        var token = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{companyId}|{string.Join(",", folios)}"))).Substring(0, 24);
        var pdfCount = request.IncludePdf ? rows.Count : 0;
        var xmlCount = request.IncludeXml ? rows.Count : 0;

        return Result<BulkDownloadCartaPorteWave02Response>.Success(
            new BulkDownloadCartaPorteWave02Response(token, pdfCount, xmlCount, folios));
    }

    public async Task<Result<CartaPorteStampingItemWave02Dto>> UpdateCartaPorteCarrierInfoWave02Async(
        int companyId,
        int comprobanteId,
        UpdateCartaPorteCarrierInfoWave02Request request,
        CancellationToken ct = default)
    {
        var cp = await _dbContext.CartaPorteComprobantes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.CompanyId == companyId && c.Id == comprobanteId, ct);

        if (cp is null)
            return Result<CartaPorteStampingItemWave02Dto>.Failure("Carta Porte no encontrada.", "NOT_FOUND");

        cp.TractorLicensePlate = request.TractorLicensePlate.Trim();
        cp.SctPermitType = request.SctPermitType.Trim();
        cp.SctPermitNumber = request.SctPermitNumber.Trim();
        cp.VehicleConfigurationSat = request.VehicleConfigurationSat.Trim();
        cp.CivilLiabilityInsurer = request.CivilLiabilityInsurer.Trim();
        cp.CivilLiabilityPolicyNumber = request.CivilLiabilityPolicyNumber.Trim();
        cp.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        cp.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<CartaPorteStampingItemWave02Dto>.Success(
            new CartaPorteStampingItemWave02Dto(
                cp.Id,
                cp.Folio,
                cp.Serie,
                cp.Version,
                cp.IdCCP,
                cp.AssignmentOrderId,
                cp.AssignmentOrderFolio,
                cp.CustomerId,
                cp.CustomerRfc,
                cp.CustomerLegalName,
                cp.TractorLicensePlate,
                cp.SctPermitType,
                cp.SctPermitNumber,
                cp.TotalDistanceKm,
                cp.TotalWeightKg,
                cp.TotalAmount,
                0,
                cp.Status.ToString(),
                cp.PacUuid,
                cp.PacStampedAtUtc));
    }
}
