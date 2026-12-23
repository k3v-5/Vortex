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
    public async Task<Result<List<ManeuverInvoiceLinkLegacyDto>>> ListManeuverInvoiceLinksLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<List<ManeuverInvoiceLinkLegacyDto>>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _context.ManeuverInvoiceReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<ManeuverInvoiceLinkLegacyDto>>.Success(rows.Select(MapManeuverLinkDto).ToList());
    }

    public async Task<Result<List<ManeuverInvoiceLinkLegacyDto>>> LinkManeuverVouchersToInvoiceLegacyAsync(
        LinkManeuverVouchersToInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkManeuverVouchersToInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<ManeuverInvoiceLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<ManeuverInvoiceLinkLegacyDto>>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var existingForInvoice = await _context.ManeuverInvoiceReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = existingForInvoice.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<List<ManeuverInvoiceLinkLegacyDto>>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var voucherIds = request.Vouchers.Select(v => v.ManeuverVoucherId).Distinct().ToList();
        var duplicate = await _context.ManeuverInvoiceReconciliationRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && voucherIds.Contains(x.ManeuverVoucherId), ct);
        if (duplicate)
            return Result<List<ManeuverInvoiceLinkLegacyDto>>.Failure("Uno o más vales de maniobra ya están conciliados con una factura.", "DUPLICATE_LINK");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var created = new List<ManeuverInvoiceReconciliationRecord>();

        foreach (var item in request.Vouchers)
        {
            var rec = new ManeuverInvoiceReconciliationRecord
            {
                CompanyId = request.CompanyId,
                VendorInvoiceId = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceFolio = invoice.InvoiceNumber,
                FiscalUuid = invoice.Uuid,
                ManeuverVoucherId = item.ManeuverVoucherId,
                EconomicNumber = item.EconomicNumber?.Trim() ?? string.Empty,
                VendorName = string.IsNullOrWhiteSpace(item.VendorName) ? invoice.VendorLegalName : item.VendorName.Trim(),
                ManeuverDateUtc = item.ManeuverDateUtc,
                ManeuverAmount = item.ManeuverAmount,
                Status = "CONCILIADO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.ManeuverInvoiceReconciliationRecords.Add(rec);
            created.Add(rec);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<ManeuverInvoiceLinkLegacyDto>>.Success(created.Select(MapManeuverLinkDto).ToList());
    }

    public async Task<Result<int>> UnlinkManeuverVouchersFromInvoiceLegacyAsync(
        UnlinkManeuverVouchersFromInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkManeuverVouchersFromInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var links = await _context.ManeuverInvoiceReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = links.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var targetSet = request.ManeuverVoucherIds.Distinct().ToHashSet();
        var toDelete = links.Where(x => targetSet.Contains(x.ManeuverVoucherId)).ToList();
        if (toDelete.Count == 0)
            return Result<int>.Failure("No se encontraron vales de maniobra vinculados para quitar.", "NOT_FOUND");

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

    public async Task<Result<int>> SendManeuverInvoiceToCxPLegacyAsync(
        SendManeuverInvoiceToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendManeuverInvoiceToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<int>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var linked = await _context.ManeuverInvoiceReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "DUPLICATE_CXP");

        if (linked.Count == 0)
            return Result<int>.Failure("Debe conciliar al menos un vale de maniobra antes de enviar a CXP.", "NO_LINKED_VOUCHERS");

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
        invoice.MatchingNotes = $"Maniobras enviadas a CXP por {actor} ({linked.Count} vales).";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(linked.Count);
    }

    private static ManeuverInvoiceLinkLegacyDto MapManeuverLinkDto(ManeuverInvoiceReconciliationRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.VendorId, x.InvoiceFolio, x.FiscalUuid,
        x.ManeuverVoucherId, x.EconomicNumber, x.VendorName, x.ManeuverDateUtc, x.ManeuverAmount, x.LinkedCxPId, x.Status);
}
