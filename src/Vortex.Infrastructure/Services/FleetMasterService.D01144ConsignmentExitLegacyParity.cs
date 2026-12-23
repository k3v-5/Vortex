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
    private const string ConsignmentExitMarginEnabledKey = "esMargenConciliacionSalidaAlmacenConsigFactura";
    private const string ConsignmentExitMarginValueKey = "MARGEN_CONCILIACION_SALIDA_ALMACEN_CONSIGNA_FACTURA";

    public async Task<Result<ConsignmentExitInvoiceMarginLegacyDto>> GetConsignmentExitInvoiceMarginLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<ConsignmentExitInvoiceMarginLegacyDto>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == vendorInvoiceId, ct);
        if (invoice == null)
            return Result<ConsignmentExitInvoiceMarginLegacyDto>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var linked = await _context.ConsignmentWarehouseExitInvoiceLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId)
            .ToListAsync(ct);

        var marginEnabled = await ResolveFleetBoolParamAsync(companyId, ConsignmentExitMarginEnabledKey, ct);
        var tolerance = await ResolveFleetDecimalParamAsync(companyId, ConsignmentExitMarginValueKey, ct);
        return Result<ConsignmentExitInvoiceMarginLegacyDto>.Success(
            BuildConsignmentMarginDto(invoice, linked, marginEnabled, tolerance));
    }

    public async Task<Result<List<ConsignmentWarehouseExitLinkLegacyDto>>> ListConsignmentExitInvoiceLinksLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<List<ConsignmentWarehouseExitLinkLegacyDto>>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _context.ConsignmentWarehouseExitInvoiceLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<ConsignmentWarehouseExitLinkLegacyDto>>.Success(rows.Select(MapConsignmentExitDto).ToList());
    }

    public async Task<Result<List<ConsignmentWarehouseExitLinkLegacyDto>>> LinkConsignmentExitsToInvoiceLegacyAsync(
        LinkConsignmentExitsToInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkConsignmentExitsToInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<ConsignmentWarehouseExitLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<ConsignmentWarehouseExitLinkLegacyDto>>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var existingForInvoice = await _context.ConsignmentWarehouseExitInvoiceLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = existingForInvoice.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<List<ConsignmentWarehouseExitLinkLegacyDto>>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var exitIds = request.Exits.Select(e => e.WarehouseExitId).Distinct().ToList();
        var duplicate = await _context.ConsignmentWarehouseExitInvoiceLinkRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && exitIds.Contains(x.WarehouseExitId), ct);
        if (duplicate)
            return Result<List<ConsignmentWarehouseExitLinkLegacyDto>>.Failure("Una o más salidas de almacén ya están conciliadas con una factura.", "DUPLICATE_LINK");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var created = new List<ConsignmentWarehouseExitInvoiceLinkRecord>();

        foreach (var item in request.Exits)
        {
            var rec = new ConsignmentWarehouseExitInvoiceLinkRecord
            {
                CompanyId = request.CompanyId,
                VendorInvoiceId = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceFolio = invoice.InvoiceNumber,
                WarehouseExitId = item.WarehouseExitId,
                WarehouseId = item.WarehouseId,
                WarehouseName = item.WarehouseName?.Trim() ?? string.Empty,
                VendorName = string.IsNullOrWhiteSpace(item.VendorName) ? invoice.VendorLegalName : item.VendorName.Trim(),
                ExitDateUtc = item.ExitDateUtc,
                Quantity = item.Quantity,
                ExitAmount = item.ExitAmount,
                Status = "CONCILIADO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.ConsignmentWarehouseExitInvoiceLinkRecords.Add(rec);
            created.Add(rec);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<ConsignmentWarehouseExitLinkLegacyDto>>.Success(created.Select(MapConsignmentExitDto).ToList());
    }

    public async Task<Result<int>> UnlinkConsignmentExitsFromInvoiceLegacyAsync(
        UnlinkConsignmentExitsFromInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkConsignmentExitsFromInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var links = await _context.ConsignmentWarehouseExitInvoiceLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = links.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var targetSet = request.WarehouseExitIds.Distinct().ToHashSet();
        var toDelete = links.Where(x => targetSet.Contains(x.WarehouseExitId)).ToList();
        if (toDelete.Count == 0)
            return Result<int>.Failure("No se encontraron salidas de almacén vinculadas para quitar.", "NOT_FOUND");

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

    public async Task<Result<ConsignmentExitInvoiceMarginLegacyDto>> SendConsignmentExitInvoiceToCxPLegacyAsync(
        SendConsignmentExitInvoiceToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendConsignmentExitInvoiceToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ConsignmentExitInvoiceMarginLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<ConsignmentExitInvoiceMarginLegacyDto>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var linked = await _context.ConsignmentWarehouseExitInvoiceLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<ConsignmentExitInvoiceMarginLegacyDto>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "DUPLICATE_CXP");

        if (linked.Count == 0)
            return Result<ConsignmentExitInvoiceMarginLegacyDto>.Failure("Debe conciliar al menos una salida de almacén antes de enviar a CXP.", "NO_LINKED_EXITS");

        var marginEnabled = await ResolveFleetBoolParamAsync(request.CompanyId, ConsignmentExitMarginEnabledKey, ct);
        var tolerance = await ResolveFleetDecimalParamAsync(request.CompanyId, ConsignmentExitMarginValueKey, ct);
        var eval = BuildConsignmentMarginDto(invoice, linked, marginEnabled, tolerance);
        if (!eval.CanSendToCxP)
            return Result<ConsignmentExitInvoiceMarginLegacyDto>.Failure(eval.ValidationMessage, "SUBTOTAL_MISMATCH");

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
        invoice.MatchingNotes = $"Salidas consigna enviadas a CXP por {actor} ({linked.Count} salidas).";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<ConsignmentExitInvoiceMarginLegacyDto>.Success(
            BuildConsignmentMarginDto(invoice, linked, marginEnabled, tolerance));
    }

    private async Task<bool> ResolveFleetBoolParamAsync(int companyId, string key, CancellationToken ct)
    {
        var setting = await _context.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ParameterKey == key, ct);
        if (setting == null || string.IsNullOrWhiteSpace(setting.ParameterValue))
            return false;

        var raw = setting.ParameterValue.Trim();
        return string.Equals(raw, "1", StringComparison.OrdinalIgnoreCase)
            || string.Equals(raw, "true", StringComparison.OrdinalIgnoreCase)
            || string.Equals(raw, "si", StringComparison.OrdinalIgnoreCase);
    }

    private static ConsignmentExitInvoiceMarginLegacyDto BuildConsignmentMarginDto(
        VendorInvoice invoice,
        List<ConsignmentWarehouseExitInvoiceLinkRecord> linked,
        bool marginRuleEnabled,
        decimal tolerance)
    {
        var linkedTotal = linked.Sum(x => x.ExitAmount);
        var variance = invoice.Subtotal - linkedTotal;
        var linkedCxPId = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        var canEdit = linkedCxPId == null;
        var withinMargin = marginRuleEnabled ? Math.Abs(variance) <= tolerance : Math.Abs(variance) <= 0.01m;
        var canSend = linked.Count > 0 && linkedCxPId == null && withinMargin;
        var msg = linkedCxPId is > 0
            ? $"Factura ya relacionada en una CXP:{linkedCxPId}. Favor de Revisar."
            : linked.Count == 0
                ? "Sin salidas de almacén conciliadas."
                : withinMargin
                    ? "Subtotal de factura conforme para envío a CXP."
                    : "El registro no fue actualizado! Revise que el subtotal de la factura coincida con la suma de los importes de las salidas.";

        return new ConsignmentExitInvoiceMarginLegacyDto(
            invoice.Id, invoice.InvoiceNumber, invoice.Subtotal, linkedTotal, tolerance, variance,
            marginRuleEnabled, canSend, msg, linkedCxPId, canEdit);
    }

    private static ConsignmentWarehouseExitLinkLegacyDto MapConsignmentExitDto(ConsignmentWarehouseExitInvoiceLinkRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.VendorId, x.InvoiceFolio, x.WarehouseExitId,
        x.WarehouseId, x.WarehouseName, x.VendorName, x.ExitDateUtc, x.Quantity, x.ExitAmount, x.LinkedCxPId, x.Status);
}
