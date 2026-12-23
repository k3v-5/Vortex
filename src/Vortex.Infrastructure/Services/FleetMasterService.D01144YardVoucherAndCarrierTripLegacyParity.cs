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

public partial class FleetMasterService
{
    public async Task<Result<List<YardManeuverVoucherLinkLegacyDto>>> ListYardManeuverVoucherLinksLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        int? orderId = null,
        string? containerNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<List<YardManeuverVoucherLinkLegacyDto>>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var query = _context.YardManeuverVoucherInvoiceLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId);

        if (orderId is > 0)
            query = query.Where(x => x.OrderId == orderId.Value);

        if (!string.IsNullOrWhiteSpace(containerNumber))
        {
            var term = containerNumber.Trim().ToLowerInvariant();
            query = query.Where(x => x.ContainerNumber.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<YardManeuverVoucherLinkLegacyDto>>.Success(rows.Select(MapYardVoucherDto).ToList());
    }

    public async Task<Result<List<YardManeuverVoucherLinkLegacyDto>>> LinkYardManeuverVouchersToInvoiceLegacyAsync(
        LinkYardManeuverVouchersToInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkYardManeuverVouchersToInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<YardManeuverVoucherLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<YardManeuverVoucherLinkLegacyDto>>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var existingForInvoice = await _context.YardManeuverVoucherInvoiceLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = existingForInvoice.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<List<YardManeuverVoucherLinkLegacyDto>>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var voucherIds = request.Vouchers.Select(v => v.YardVoucherId).Distinct().ToList();
        var duplicate = await _context.YardManeuverVoucherInvoiceLinkRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && voucherIds.Contains(x.YardVoucherId), ct);
        if (duplicate)
            return Result<List<YardManeuverVoucherLinkLegacyDto>>.Failure("Uno o más vales de maniobras de patio ya están conciliados con una factura.", "DUPLICATE_LINK");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var created = new List<YardManeuverVoucherInvoiceLinkRecord>();

        foreach (var item in request.Vouchers)
        {
            var rec = new YardManeuverVoucherInvoiceLinkRecord
            {
                CompanyId = request.CompanyId,
                VendorInvoiceId = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceFolio = invoice.InvoiceNumber,
                YardVoucherId = item.YardVoucherId,
                OrderId = item.OrderId,
                ContainerNumber = item.ContainerNumber?.Trim() ?? string.Empty,
                VendorName = string.IsNullOrWhiteSpace(item.VendorName) ? invoice.VendorLegalName : item.VendorName.Trim(),
                VoucherDateUtc = item.VoucherDateUtc,
                VoucherTotalAmount = item.VoucherTotalAmount,
                Status = "CONCILIADO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.YardManeuverVoucherInvoiceLinkRecords.Add(rec);
            created.Add(rec);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<YardManeuverVoucherLinkLegacyDto>>.Success(created.Select(MapYardVoucherDto).ToList());
    }

    public async Task<Result<int>> UnlinkYardManeuverVouchersFromInvoiceLegacyAsync(
        UnlinkYardManeuverVouchersFromInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkYardManeuverVouchersFromInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var links = await _context.YardManeuverVoucherInvoiceLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = links.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var targetSet = request.YardVoucherIds.Distinct().ToHashSet();
        var toDelete = links.Where(x => targetSet.Contains(x.YardVoucherId)).ToList();
        if (toDelete.Count == 0)
            return Result<int>.Failure("No se encontraron vales de maniobras de patio vinculados para quitar.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var item in toDelete)
        {
            item.Status = "DESVINCULADO";
            item.IsDeleted = true;
            item.DeletedAtUtc = nowUtc;
            item.DeletedBy = actor;
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(toDelete.Count);
    }

    public async Task<Result<int>> SendYardManeuverVoucherInvoiceToCxPLegacyAsync(
        SendYardManeuverVoucherInvoiceToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendYardManeuverVoucherInvoiceToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<int>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var linked = await _context.YardManeuverVoucherInvoiceLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "DUPLICATE_CXP");

        if (linked.Count == 0)
            return Result<int>.Failure("Debe conciliar al menos un vale de maniobras antes de enviar a CXP.", "NO_LINKED_VOUCHERS");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var item in linked)
        {
            item.LinkedCxPId = invoice.Id;
            item.Status = "ENVIADO_CXP";
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }

        invoice.IsThreeWayMatched = true;
        invoice.MatchingNotes = $"Vales de maniobras de patio enviados a CXP por {actor} ({linked.Count} vales).";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(linked.Count);
    }

    public async Task<Result<List<PermitCarrierTripLinkLegacyDto>>> ListPermitCarrierTripLinksLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        int? orderId = null,
        string? containerNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<List<PermitCarrierTripLinkLegacyDto>>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var query = _context.PermitCarrierTripInvoiceLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId);

        if (orderId is > 0)
            query = query.Where(x => x.OrderId == orderId.Value);

        if (!string.IsNullOrWhiteSpace(containerNumber))
        {
            var term = containerNumber.Trim().ToLowerInvariant();
            query = query.Where(x => x.ContainerNumber.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PermitCarrierTripLinkLegacyDto>>.Success(rows.Select(MapPermitCarrierTripDto).ToList());
    }

    public async Task<Result<List<PermitCarrierTripLinkLegacyDto>>> LinkPermitCarrierTripsToInvoiceLegacyAsync(
        LinkPermitCarrierTripsToInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkPermitCarrierTripsToInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<PermitCarrierTripLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<PermitCarrierTripLinkLegacyDto>>.Failure("Factura de proveedor permisionario no encontrada.", "NOT_FOUND");

        var tripIds = request.Trips.Select(t => t.TripBitacoraId).Distinct().ToList();
        var duplicate = await _context.PermitCarrierTripInvoiceLinkRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && tripIds.Contains(x.TripBitacoraId), ct);
        if (duplicate)
            return Result<List<PermitCarrierTripLinkLegacyDto>>.Failure("Uno o más viajes permisionarios ya están conciliados con una factura.", "DUPLICATE_LINK");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var created = new List<PermitCarrierTripInvoiceLinkRecord>();

        foreach (var item in request.Trips)
        {
            var rec = new PermitCarrierTripInvoiceLinkRecord
            {
                CompanyId = request.CompanyId,
                VendorInvoiceId = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceFolio = invoice.InvoiceNumber,
                TripBitacoraId = item.TripBitacoraId,
                OrderId = item.OrderId,
                ContainerNumber = item.ContainerNumber?.Trim() ?? string.Empty,
                CarrierVendorName = string.IsNullOrWhiteSpace(item.CarrierVendorName) ? invoice.VendorLegalName : item.CarrierVendorName.Trim(),
                TripDateUtc = item.TripDateUtc,
                TripTotalAmount = item.TripTotalAmount,
                Status = "CONCILIADO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.PermitCarrierTripInvoiceLinkRecords.Add(rec);
            created.Add(rec);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<PermitCarrierTripLinkLegacyDto>>.Success(created.Select(MapPermitCarrierTripDto).ToList());
    }

    public async Task<Result<int>> UnlinkPermitCarrierTripsFromInvoiceLegacyAsync(
        UnlinkPermitCarrierTripsFromInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkPermitCarrierTripsFromInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var targetSet = request.TripBitacoraIds.Distinct().ToHashSet();
        var links = await _context.PermitCarrierTripInvoiceLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId && targetSet.Contains(x.TripBitacoraId))
            .ToListAsync(ct);

        if (links.Count == 0)
            return Result<int>.Failure("No se encontraron viajes permisionarios vinculados para quitar.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var item in links)
        {
            item.Status = "DESVINCULADO";
            item.IsDeleted = true;
            item.DeletedAtUtc = nowUtc;
            item.DeletedBy = actor;
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(links.Count);
    }

    private static YardManeuverVoucherLinkLegacyDto MapYardVoucherDto(YardManeuverVoucherInvoiceLinkRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.VendorId, x.InvoiceFolio, x.YardVoucherId,
        x.OrderId, x.ContainerNumber, x.VendorName, x.VoucherDateUtc, x.VoucherTotalAmount, x.LinkedCxPId, x.Status);

    private static PermitCarrierTripLinkLegacyDto MapPermitCarrierTripDto(PermitCarrierTripInvoiceLinkRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.VendorId, x.InvoiceFolio, x.TripBitacoraId,
        x.OrderId, x.ContainerNumber, x.CarrierVendorName, x.TripDateUtc, x.TripTotalAmount, x.Status);
}
