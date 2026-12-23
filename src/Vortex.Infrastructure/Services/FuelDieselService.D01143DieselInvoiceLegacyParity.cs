using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    private const string FuelInvoiceMarginEnabledKey = "esMargenConciliacionCargasDieselFactura";
    private const string FuelInvoiceMarginValueKey = "MARGEN_CONCILIACION_CARGAS_DIESEL_FACTURA";

    public async Task<Result<FuelInvoiceMarginEvaluationLegacyDto>> GetFuelInvoiceMarginEvaluationLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        if (vendorInvoiceId <= 0)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure("VendorInvoiceId es obligatorio.", "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == resolvedCompanyId && v.Id == vendorInvoiceId, ct);
        if (invoice == null)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure("Factura de combustible no encontrada.", "NOT_FOUND");

        var linked = await _context.FuelInvoiceChargeReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.VendorInvoiceId == vendorInvoiceId)
            .ToListAsync(ct);

        var marginEnabled = await ResolveFuelBoolParamAsync(resolvedCompanyId, FuelInvoiceMarginEnabledKey, ct);
        var marginTolerance = await ResolveFuelDecimalParamAsync(resolvedCompanyId, FuelInvoiceMarginValueKey, ct);
        return Result<FuelInvoiceMarginEvaluationLegacyDto>.Success(
            BuildFuelInvoiceMarginDto(invoice, linked, marginEnabled, marginTolerance));
    }

    public async Task<Result<FuelInvoiceMarginEvaluationLegacyDto>> UpdateFuelInvoiceCommissionLegacyAsync(
        UpdateFuelInvoiceCommissionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateFuelInvoiceCommissionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure("Factura de combustible no encontrada.", "NOT_FOUND");

        var linked = await _context.FuelInvoiceChargeReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        invoice.DiscountAmount = request.DiscountAmount;
        invoice.MatchingNotes = EncodeCommissionMetadata(request.CommissionAmount, request.CommissionVatAmount);
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        foreach (var item in linked)
        {
            item.InvoiceDiscount = request.DiscountAmount;
            item.InvoiceCommission = request.CommissionAmount;
            item.InvoiceCommissionVat = request.CommissionVatAmount;
            item.UpdatedAtUtc = nowUtc;
            item.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        var marginEnabled = await ResolveFuelBoolParamAsync(companyId, FuelInvoiceMarginEnabledKey, ct);
        var marginTolerance = await ResolveFuelDecimalParamAsync(companyId, FuelInvoiceMarginValueKey, ct);
        return Result<FuelInvoiceMarginEvaluationLegacyDto>.Success(
            BuildFuelInvoiceMarginDto(invoice, linked, marginEnabled, marginTolerance));
    }

    public async Task<Result<List<FuelInvoiceChargeLinkLegacyDto>>> ListFuelLoadsLinkedToVendorInvoiceLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        if (vendorInvoiceId <= 0)
            return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Failure("VendorInvoiceId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _context.FuelInvoiceChargeReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.VendorInvoiceId == vendorInvoiceId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Success(rows.Select(MapFuelInvoiceChargeDto).ToList());
    }

    public async Task<Result<List<FuelInvoiceChargeLinkLegacyDto>>> LinkFuelLoadsToVendorInvoiceLegacyAsync(
        LinkFuelLoadsToVendorInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkFuelLoadsToVendorInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var existingForInvoice = await _context.FuelInvoiceChargeReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = existingForInvoice.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var ids = request.FuelLoadingEventIds.Distinct().ToList();
        var loads = await _context.FuelLoadingEvents
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && ids.Contains(l.Id))
            .ToListAsync(ct);
        if (loads.Count != ids.Count)
            return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Failure("Una o más cargas de diésel no fueron encontradas.", "NOT_FOUND");

        var duplicateLoad = await _context.FuelInvoiceChargeReconciliationRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && ids.Contains(x.FuelLoadingEventId), ct);
        if (duplicateLoad)
            return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Failure("Una o más cargas de diésel ya están conciliadas con una factura.", "DUPLICATE_LINK");

        var (commission, commissionVat) = ResolveCommissionValues(invoice, existingForInvoice);
        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var created = new List<FuelInvoiceChargeReconciliationRecord>();

        foreach (var load in loads)
        {
            var rec = new FuelInvoiceChargeReconciliationRecord
            {
                CompanyId = companyId,
                VendorInvoiceId = invoice.Id,
                VendorId = invoice.VendorId,
                InvoiceFolio = invoice.InvoiceNumber,
                FiscalUuid = invoice.Uuid,
                FuelLoadingEventId = load.Id,
                VoucherId = load.VoucherId,
                EconomicNumber = load.VehicleCode,
                Liters = load.LitersLoaded,
                UnitPrice = load.CostPerLiter,
                LineAmount = load.TotalCost,
                InvoiceDiscount = invoice.DiscountAmount,
                InvoiceCommission = commission,
                InvoiceCommissionVat = commissionVat,
                Status = "CONCILIADO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            load.Status = "CONCILIADO_FACTURA";
            load.UpdatedAtUtc = nowUtc;
            load.UpdatedBy = actor;
            _context.FuelInvoiceChargeReconciliationRecords.Add(rec);
            created.Add(rec);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<FuelInvoiceChargeLinkLegacyDto>>.Success(created.Select(MapFuelInvoiceChargeDto).ToList());
    }

    public async Task<Result<int>> UnlinkFuelLoadsFromVendorInvoiceLegacyAsync(
        UnlinkFuelLoadsFromVendorInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkFuelLoadsFromVendorInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var allLinks = await _context.FuelInvoiceChargeReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = allLinks.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var targetIds = request.FuelLoadingEventIds.Distinct().ToHashSet();
        var toDelete = allLinks.Where(x => targetIds.Contains(x.FuelLoadingEventId)).ToList();
        if (toDelete.Count == 0)
            return Result<int>.Failure("No se encontraron cargas vinculadas para eliminar.", "NOT_FOUND");

        var loadIds = toDelete.Select(x => x.FuelLoadingEventId).ToList();
        var loads = await _context.FuelLoadingEvents
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && loadIds.Contains(l.Id))
            .ToListAsync(ct);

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
        foreach (var load in loads)
        {
            load.Status = "PENDIENTE_CONCILIAR";
            load.UpdatedAtUtc = nowUtc;
            load.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(toDelete.Count);
    }

    public async Task<Result<FuelInvoiceMarginEvaluationLegacyDto>> SendFuelInvoiceReconciliationToCxPLegacyAsync(
        SendFuelInvoiceReconciliationToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendFuelInvoiceReconciliationToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure("Factura de combustible no encontrada.", "NOT_FOUND");

        var linked = await _context.FuelInvoiceChargeReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "DUPLICATE_CXP");

        if (linked.Count == 0)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure("No existen cargas diésel conciliadas para enviar a CXP.", "NO_LINKED_LOADS");

        var marginEnabled = await ResolveFuelBoolParamAsync(companyId, FuelInvoiceMarginEnabledKey, ct);
        var marginTolerance = await ResolveFuelDecimalParamAsync(companyId, FuelInvoiceMarginValueKey, ct);
        var eval = BuildFuelInvoiceMarginDto(invoice, linked, marginEnabled, marginTolerance);
        if (!eval.CanSendToCxP)
            return Result<FuelInvoiceMarginEvaluationLegacyDto>.Failure(eval.ValidationMessage, "MARGIN_EXCEEDED");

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
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<FuelInvoiceMarginEvaluationLegacyDto>.Success(
            BuildFuelInvoiceMarginDto(invoice, linked, marginEnabled, marginTolerance));
    }

    private async Task<decimal> ResolveFuelDecimalParamAsync(int companyId, string key, CancellationToken ct)
    {
        var setting = await _context.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ParameterKey == key, ct);
        if (setting != null && decimal.TryParse(setting.ParameterValue?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) && parsed >= 0m)
            return parsed;
        return 0m;
    }

    private static string EncodeCommissionMetadata(decimal commission, decimal commissionVat)
        => string.Format(CultureInfo.InvariantCulture, "COMM={0:F4}|COMMVAT={1:F4}", commission, commissionVat);

    private static (decimal Commission, decimal CommissionVat) ResolveCommissionValues(
        VendorInvoice invoice,
        List<FuelInvoiceChargeReconciliationRecord> linked)
    {
        if (linked.Count > 0)
            return (linked[0].InvoiceCommission, linked[0].InvoiceCommissionVat);

        if (string.IsNullOrWhiteSpace(invoice.MatchingNotes))
            return (0m, 0m);

        decimal comm = 0m;
        decimal vat = 0m;
        foreach (var token in invoice.MatchingNotes.Split('|', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token.StartsWith("COMM=", StringComparison.OrdinalIgnoreCase))
                decimal.TryParse(token[5..], NumberStyles.Number, CultureInfo.InvariantCulture, out comm);
            else if (token.StartsWith("COMMVAT=", StringComparison.OrdinalIgnoreCase))
                decimal.TryParse(token[8..], NumberStyles.Number, CultureInfo.InvariantCulture, out vat);
        }
        return (comm, vat);
    }

    private static FuelInvoiceMarginEvaluationLegacyDto BuildFuelInvoiceMarginDto(
        VendorInvoice invoice,
        List<FuelInvoiceChargeReconciliationRecord> linked,
        bool marginRuleEnabled,
        decimal marginTolerance)
    {
        var (commission, commissionVat) = ResolveCommissionValues(invoice, linked);
        var discount = linked.Count > 0 ? linked[0].InvoiceDiscount : invoice.DiscountAmount;
        var expectedNet = invoice.TotalAmount - discount + commission + commissionVat;
        var linkedTotal = linked.Sum(x => x.LineAmount);
        var variance = expectedNet - linkedTotal;
        var linkedCxPId = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        var withinMargin = !marginRuleEnabled || Math.Abs(variance) <= marginTolerance;
        var canSend = linked.Count > 0 && linkedCxPId == null && withinMargin;
        var msg = linkedCxPId is > 0
            ? $"Factura ya relacionada en una CXP:{linkedCxPId}. Favor de Revisar."
            : linked.Count == 0
                ? "No existen cargas diésel relacionadas."
                : withinMargin
                    ? "Conciliación válida para envío a CXP."
                    : $"La diferencia ({variance:N2}) excede el margen configurado ({marginTolerance:N2}).";

        return new FuelInvoiceMarginEvaluationLegacyDto(
            invoice.Id, invoice.InvoiceNumber, invoice.TotalAmount, discount, commission, commissionVat,
            expectedNet, linkedTotal, variance, marginRuleEnabled, canSend, msg, linkedCxPId);
    }

    private static FuelInvoiceChargeLinkLegacyDto MapFuelInvoiceChargeDto(FuelInvoiceChargeReconciliationRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.VendorId, x.InvoiceFolio, x.FiscalUuid,
        x.FuelLoadingEventId, x.VoucherId, x.EconomicNumber, x.Liters, x.UnitPrice, x.LineAmount,
        x.InvoiceDiscount, x.InvoiceCommission, x.InvoiceCommissionVat, x.LinkedCxPId, x.Status);
}
