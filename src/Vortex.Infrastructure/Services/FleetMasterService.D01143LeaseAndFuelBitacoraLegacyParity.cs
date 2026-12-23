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

public partial class FleetMasterService
{
    private const string LeaseMarginParamKey = "MARGEN_CONCILIACION_ARRENDAMIENTO_FACTURA";

    public async Task<Result<LeaseInvoiceReconciliationMarginLegacyDto>> GetLeaseInvoiceMarginSummaryLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == vendorInvoiceId, ct);
        if (invoice == null)
            return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var linked = await _context.LeaseInvoiceUnitReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId)
            .ToListAsync(ct);

        var tolerance = await ResolveFleetDecimalParamAsync(companyId, LeaseMarginParamKey, ct);
        return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Success(BuildLeaseMarginDto(invoice, linked, tolerance));
    }

    public async Task<Result<List<LeaseInvoiceUnitLinkLegacyDto>>> ListLeaseInvoiceLinkedUnitsLegacyAsync(
        int companyId,
        int vendorInvoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || vendorInvoiceId <= 0)
            return Result<List<LeaseInvoiceUnitLinkLegacyDto>>.Failure("CompanyId y VendorInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _context.LeaseInvoiceUnitReconciliationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.VendorInvoiceId == vendorInvoiceId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<LeaseInvoiceUnitLinkLegacyDto>>.Success(rows.Select(MapLeaseUnitLinkDto).ToList());
    }

    public async Task<Result<LeaseInvoiceUnitLinkLegacyDto>> LinkLeaseUnitToInvoiceLegacyAsync(
        LinkLeaseUnitToInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkLeaseUnitToInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LeaseInvoiceUnitLinkLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<LeaseInvoiceUnitLinkLegacyDto>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var existingLinks = await _context.LeaseInvoiceUnitReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = existingLinks.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<LeaseInvoiceUnitLinkLegacyDto>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        if (existingLinks.Any(x => x.UnitId == request.UnitId))
            return Result<LeaseInvoiceUnitLinkLegacyDto>.Failure("La unidad seleccionada ya está conciliada con esta factura.", "DUPLICATE_LINK");

        var unit = await _context.Units
            .AsNoTracking()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == request.CompanyId && u.Id == request.UnitId, ct);
        if (unit == null)
            return Result<LeaseInvoiceUnitLinkLegacyDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var actor = request.User.Trim();
        var record = new LeaseInvoiceUnitReconciliationRecord
        {
            CompanyId = request.CompanyId,
            VendorInvoiceId = invoice.Id,
            VendorId = invoice.VendorId,
            InvoiceFolio = invoice.InvoiceNumber,
            FiscalUuid = invoice.Uuid,
            UnitId = unit.Id,
            EconomicNumber = unit.EconomicNumber,
            UnitSubtype = unit.UnitType,
            LeaseAmount = request.LeaseAmount,
            InvoiceTotalAmount = invoice.TotalAmount,
            Status = "CONCILIADO",
            Notes = request.Notes?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _context.LeaseInvoiceUnitReconciliationRecords.Add(record);
        await _context.SaveChangesAsync(ct);
        return Result<LeaseInvoiceUnitLinkLegacyDto>.Success(MapLeaseUnitLinkDto(record));
    }

    public async Task<Result<int>> UnlinkLeaseUnitsFromInvoiceLegacyAsync(
        UnlinkLeaseUnitsFromInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkLeaseUnitsFromInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var links = await _context.LeaseInvoiceUnitReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = links.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<int>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "CXP_LOCKED");

        var targetIds = request.UnitIds.Distinct().ToHashSet();
        var toDelete = links.Where(x => targetIds.Contains(x.UnitId)).ToList();
        if (toDelete.Count == 0)
            return Result<int>.Failure("No se encontraron unidades vinculadas para eliminar.", "NOT_FOUND");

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

    public async Task<Result<LeaseInvoiceReconciliationMarginLegacyDto>> SendLeaseInvoiceToCxPLegacyAsync(
        SendLeaseInvoiceToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SendLeaseInvoiceToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var invoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId, ct);
        if (invoice == null)
            return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Failure("Factura de proveedor no encontrada.", "NOT_FOUND");

        var linked = await _context.LeaseInvoiceUnitReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.VendorInvoiceId == request.VendorInvoiceId)
            .ToListAsync(ct);

        var existingCxP = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        if (existingCxP is > 0)
            return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Failure($"Factura ya relacionada en una CXP:{existingCxP}. Favor de Revisar.", "DUPLICATE_CXP");

        if (linked.Count == 0)
            return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Failure("Debe conciliar al menos una unidad antes de enviar a CXP.", "NO_LINKED_UNITS");

        var tolerance = await ResolveFleetDecimalParamAsync(request.CompanyId, LeaseMarginParamKey, ct);
        var eval = BuildLeaseMarginDto(invoice, linked, tolerance);
        if (!eval.CanSendToCxP)
            return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Failure(eval.ValidationMessage, "MARGIN_EXCEEDED");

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
        invoice.MatchingNotes = $"Conciliación de arrendamiento enviada a CXP por {actor} ({linked.Count} unidades).";
        invoice.UpdatedAtUtc = nowUtc;
        invoice.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<LeaseInvoiceReconciliationMarginLegacyDto>.Success(BuildLeaseMarginDto(invoice, linked, tolerance));
    }

    public async Task<Result<List<FuelLoadTripBitacoraLinkLegacyDto>>> ListFuelLoadTripBitacoraLinksLegacyAsync(
        int companyId,
        int fuelLoadingEventId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || fuelLoadingEventId <= 0)
            return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Failure("CompanyId y FuelLoadingEventId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _context.FuelLoadTripBitacoraLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.FuelLoadingEventId == fuelLoadingEventId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Success(rows.Select(MapFuelBitacoraLinkDto).ToList());
    }

    public async Task<Result<List<FuelLoadTripBitacoraLinkLegacyDto>>> LinkFuelLoadToTripBitacorasLegacyAsync(
        LinkFuelLoadToTripBitacorasLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkFuelLoadToTripBitacorasLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var fuelLoad = await _context.FuelLoadingEvents
            .FirstOrDefaultAsync(f => !f.IsDeleted && f.CompanyId == request.CompanyId && f.Id == request.FuelLoadingEventId, ct);
        if (fuelLoad == null)
            return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Failure("Carga de combustible no encontrada.", "NOT_FOUND");

        if (request.IsFuelLoadSettled || string.Equals(fuelLoad.Status, "LIQUIDADO", StringComparison.OrdinalIgnoreCase))
            return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Failure("No se pueden relacionar bitácoras porque la carga ya está liquidada.", "SETTLED_LOCK");

        var existingLinks = await _context.FuelLoadTripBitacoraLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.FuelLoadingEventId == request.FuelLoadingEventId)
            .ToListAsync(ct);

        if (existingLinks.Any(x => x.IsSettled))
            return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Failure("No se puede modificar una carga con bitácoras liquidadas.", "SETTLED_LOCK");

        var distinctOrderIds = request.TripAssignmentIds.Distinct().ToList();
        var orders = await _context.AssignmentOrders
            .AsNoTracking()
            .Include(o => o.Resources)
            .Where(o => !o.IsDeleted && o.CompanyId == request.CompanyId && distinctOrderIds.Contains(o.Id))
            .ToListAsync(ct);

        if (orders.Count != distinctOrderIds.Count)
            return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Failure("Una o más bitácoras de viaje no fueron encontradas.", "NOT_FOUND");

        if (existingLinks.Any(e => distinctOrderIds.Contains(e.TripAssignmentId)))
            return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Failure("Una o más bitácoras ya se encuentran relacionadas a esta carga.", "DUPLICATE_LINK");

        var kmDelta = fuelLoad.KilometersTraveled
            ?? (fuelLoad.PreviousOdometer.HasValue ? Math.Max(0m, fuelLoad.OdometerAtLoading - fuelLoad.PreviousOdometer.Value) : 0m);
        var yieldKmL = fuelLoad.LitersLoaded > 0m ? Math.Round(kmDelta / fuelLoad.LitersLoaded, 4) : 0m;
        var unit = await _context.Units
            .AsNoTracking()
            .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == request.CompanyId && u.EconomicNumber == fuelLoad.VehicleCode, ct);

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var created = new List<FuelLoadTripBitacoraLinkRecord>();

        foreach (var order in orders)
        {
            var entity = new FuelLoadTripBitacoraLinkRecord
            {
                CompanyId = request.CompanyId,
                FuelLoadingEventId = fuelLoad.Id,
                FuelLoadingFolio = fuelLoad.LoadingFolio,
                UnitId = order.Resources?.UnitId ?? unit?.Id ?? 0,
                EconomicNumber = fuelLoad.VehicleCode,
                TripAssignmentId = order.Id,
                TripBitacoraFolio = order.Folio,
                OperatorName = fuelLoad.DriverFullName,
                FuelDateUtc = fuelLoad.FuelDateUtc,
                LitersLoaded = fuelLoad.LitersLoaded,
                KilometersDelta = kmDelta,
                CalculatedYieldKmL = yieldKmL,
                IsSettled = false,
                Status = "RELACIONADO",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.FuelLoadTripBitacoraLinkRecords.Add(entity);
            created.Add(entity);
        }

        fuelLoad.TripFolio = orders[0].Folio;
        fuelLoad.EfficiencyKmL = yieldKmL;
        fuelLoad.UpdatedAtUtc = nowUtc;
        fuelLoad.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<List<FuelLoadTripBitacoraLinkLegacyDto>>.Success(created.Select(MapFuelBitacoraLinkDto).ToList());
    }

    public async Task<Result<int>> UnlinkFuelLoadTripBitacorasLegacyAsync(
        UnlinkFuelLoadTripBitacorasLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkFuelLoadTripBitacorasLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var targetIds = request.LinkRecordIds.Distinct().ToHashSet();
        var links = await _context.FuelLoadTripBitacoraLinkRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.FuelLoadingEventId == request.FuelLoadingEventId && targetIds.Contains(x.Id))
            .ToListAsync(ct);

        if (links.Count == 0)
            return Result<int>.Failure("No se encontraron relaciones de bitácora para eliminar.", "NOT_FOUND");

        if (links.Any(x => x.IsSettled))
            return Result<int>.Failure("No se pueden eliminar bitácoras que ya fueron liquidadas.", "SETTLED_LOCK");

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

    private async Task<decimal> ResolveFleetDecimalParamAsync(int companyId, string key, CancellationToken ct)
    {
        var setting = await _context.CompanyParameterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(p => !p.IsDeleted && p.CompanyId == companyId && p.ParameterKey == key, ct);
        if (setting != null && decimal.TryParse(setting.ParameterValue?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) && parsed >= 0m)
            return parsed;
        return 0m;
    }

    private static LeaseInvoiceReconciliationMarginLegacyDto BuildLeaseMarginDto(
        VendorInvoice invoice,
        List<LeaseInvoiceUnitReconciliationRecord> linked,
        decimal tolerance)
    {
        var linkedTotal = linked.Sum(x => x.LeaseAmount);
        var variance = invoice.TotalAmount - linkedTotal;
        var linkedCxPId = linked.FirstOrDefault(x => x.LinkedCxPId is > 0)?.LinkedCxPId;
        var canEdit = linkedCxPId == null;
        var canSend = linked.Count > 0 && linkedCxPId == null && Math.Abs(variance) <= tolerance;
        var msg = linkedCxPId is > 0
            ? $"Factura ya relacionada en una CXP:{linkedCxPId}. Favor de Revisar."
            : linked.Count == 0
                ? "Sin unidades arrendadas conciliadas."
                : Math.Abs(variance) <= tolerance
                    ? "Monto dentro del margen autorizado para envío a CXP."
                    : $"El monto conciliado ({linkedTotal:N2}) excede la tolerancia ({tolerance:N2}) contra la factura ({invoice.TotalAmount:N2}).";

        return new LeaseInvoiceReconciliationMarginLegacyDto(
            invoice.Id, invoice.InvoiceNumber, invoice.TotalAmount, linkedTotal, tolerance, variance, canSend, msg, linkedCxPId, canEdit);
    }

    private static LeaseInvoiceUnitLinkLegacyDto MapLeaseUnitLinkDto(LeaseInvoiceUnitReconciliationRecord x) => new(
        x.Id, x.CompanyId, x.VendorInvoiceId, x.VendorId, x.InvoiceFolio, x.FiscalUuid,
        x.UnitId, x.EconomicNumber, x.UnitSubtype, x.LeaseAmount, x.InvoiceTotalAmount, x.LinkedCxPId, x.Status);

    private static FuelLoadTripBitacoraLinkLegacyDto MapFuelBitacoraLinkDto(FuelLoadTripBitacoraLinkRecord x) => new(
        x.Id, x.CompanyId, x.FuelLoadingEventId, x.FuelLoadingFolio, x.UnitId, x.EconomicNumber,
        x.TripAssignmentId, x.TripBitacoraFolio, x.OperatorName, x.FuelDateUtc,
        x.LitersLoaded, x.KilometersDelta, x.CalculatedYieldKmL, x.IsSettled, x.Status);
}
