using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FuelDiesel.DTOs;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService
{
    private const string CanEditDieselPriceParamKey = "puedeEditarPrecioCargaDiesel";

    public async Task<Result<FuelLoadingEventDto>> UpdateFuelLoadLitersOrPriceLegacyAsync(
        UpdateFuelLoadLitersOrPriceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpdateFuelLoadLitersOrPriceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FuelLoadingEventDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var fuelLoad = await _context.FuelLoadingEvents
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == request.FuelLoadingEventId, ct);
        if (fuelLoad == null)
            return Result<FuelLoadingEventDto>.Failure("Carga de combustible no encontrada.", "NOT_FOUND");

        if (request.NewUnitPrice.HasValue)
        {
            var canEditPrice = await ResolveFuelBoolParamAsync(companyId, CanEditDieselPriceParamKey, ct);
            if (!canEditPrice)
                return Result<FuelLoadingEventDto>.Failure(
                    "La empresa no tiene habilitado el parámetro puedeEditarPrecioCargaDiesel para modificar el precio unitario.",
                    "PRICE_EDIT_DISABLED");

            fuelLoad.CostPerLiter = request.NewUnitPrice.Value;
        }

        fuelLoad.LitersLoaded = request.NewLiters;
        fuelLoad.TotalCost = Math.Round(fuelLoad.LitersLoaded * fuelLoad.CostPerLiter, 4);
        fuelLoad.UpdatedAtUtc = DateTime.UtcNow;
        fuelLoad.UpdatedBy = request.User.Trim();

        var activeCxPLinks = await _context.FuelLoadCxPLinkLegacyRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.FuelLoadingEventId == fuelLoad.Id)
            .ToListAsync(ct);
        foreach (var link in activeCxPLinks)
        {
            link.Liters = fuelLoad.LitersLoaded;
            link.UnitPrice = fuelLoad.CostPerLiter;
            link.LineAmount = fuelLoad.TotalCost;
            link.UpdatedAtUtc = fuelLoad.UpdatedAtUtc;
            link.UpdatedBy = fuelLoad.UpdatedBy;
        }

        var activeInvoiceLinks = await _context.FuelInvoiceChargeReconciliationRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.FuelLoadingEventId == fuelLoad.Id && x.LinkedCxPId == null)
            .ToListAsync(ct);
        foreach (var invLink in activeInvoiceLinks)
        {
            invLink.Liters = fuelLoad.LitersLoaded;
            invLink.UnitPrice = fuelLoad.CostPerLiter;
            invLink.LineAmount = fuelLoad.TotalCost;
            invLink.UpdatedAtUtc = fuelLoad.UpdatedAtUtc;
            invLink.UpdatedBy = fuelLoad.UpdatedBy;
        }

        await _context.SaveChangesAsync(ct);
        return Result<FuelLoadingEventDto>.Success(MapFuelLoadingEventDto(fuelLoad));
    }

    public async Task<Result<List<FuelLoadCxPLinkLegacyDto>>> ListFuelLoadsLinkedToCxPLegacyAsync(
        int companyId,
        int cxPInvoiceId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        if (cxPInvoiceId <= 0)
            return Result<List<FuelLoadCxPLinkLegacyDto>>.Failure("CxPInvoiceId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _context.FuelLoadCxPLinkLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId && x.CxPInvoiceId == cxPInvoiceId)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<FuelLoadCxPLinkLegacyDto>>.Success(rows.Select(MapFuelLoadCxPLinkDto).ToList());
    }

    public async Task<Result<List<FuelLoadCxPLinkLegacyDto>>> LinkFuelLoadsToCxPLegacyAsync(
        LinkFuelLoadsToCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new LinkFuelLoadsToCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<FuelLoadCxPLinkLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var cxpInvoice = await _context.VendorInvoices
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == request.CxPInvoiceId, ct);
        if (cxpInvoice == null)
            return Result<List<FuelLoadCxPLinkLegacyDto>>.Failure("Registro CxP de proveedor no encontrado.", "NOT_FOUND");

        var ids = request.FuelLoadingEventIds.Distinct().ToList();
        var loads = await _context.FuelLoadingEvents
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && ids.Contains(l.Id))
            .ToListAsync(ct);
        if (loads.Count != ids.Count)
            return Result<List<FuelLoadCxPLinkLegacyDto>>.Failure("Una o más cargas de diésel no fueron encontradas.", "NOT_FOUND");

        var alreadyLinked = await _context.FuelLoadCxPLinkLegacyRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == companyId && ids.Contains(x.FuelLoadingEventId), ct);
        if (alreadyLinked)
            return Result<List<FuelLoadCxPLinkLegacyDto>>.Failure("Una o más cargas de diésel ya están conciliadas con una CXP.", "DUPLICATE_LINK");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;
        var created = new List<FuelLoadCxPLinkLegacyRecord>();

        foreach (var load in loads)
        {
            var record = new FuelLoadCxPLinkLegacyRecord
            {
                CompanyId = companyId,
                CxPInvoiceId = cxpInvoice.Id,
                CxPFolio = cxpInvoice.InvoiceNumber,
                VendorId = cxpInvoice.VendorId,
                VendorName = string.IsNullOrWhiteSpace(cxpInvoice.VendorLegalName) ? cxpInvoice.VendorTradeName : cxpInvoice.VendorLegalName,
                FuelLoadingEventId = load.Id,
                VoucherId = load.VoucherId,
                EconomicNumber = load.VehicleCode,
                Liters = load.LitersLoaded,
                UnitPrice = load.CostPerLiter,
                LineAmount = load.TotalCost,
                Status = "CONCILIADO_CXP",
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            load.Status = "CONCILIADO_CXP";
            load.UpdatedAtUtc = nowUtc;
            load.UpdatedBy = actor;
            _context.FuelLoadCxPLinkLegacyRecords.Add(record);
            created.Add(record);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<FuelLoadCxPLinkLegacyDto>>.Success(created.Select(MapFuelLoadCxPLinkDto).ToList());
    }

    public async Task<Result<int>> UnlinkFuelLoadsFromCxPLegacyAsync(
        UnlinkFuelLoadsFromCxPLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UnlinkFuelLoadsFromCxPLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var companyId = request.CompanyId > 0 ? request.CompanyId : CurrentCompanyId;
        var ids = request.FuelLoadingEventIds.Distinct().ToHashSet();
        var links = await _context.FuelLoadCxPLinkLegacyRecords
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.CxPInvoiceId == request.CxPInvoiceId && ids.Contains(x.FuelLoadingEventId))
            .ToListAsync(ct);

        if (links.Count == 0)
            return Result<int>.Failure("No se encontraron cargas vinculadas a esta CXP para desvincular.", "NOT_FOUND");

        var loadIds = links.Select(x => x.FuelLoadingEventId).ToList();
        var loads = await _context.FuelLoadingEvents
            .Where(l => !l.IsDeleted && l.CompanyId == companyId && loadIds.Contains(l.Id))
            .ToListAsync(ct);

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var link in links)
        {
            link.Status = "DESVINCULADO";
            link.IsDeleted = true;
            link.DeletedAtUtc = nowUtc;
            link.DeletedBy = actor;
            link.UpdatedAtUtc = nowUtc;
            link.UpdatedBy = actor;
        }

        foreach (var load in loads)
        {
            load.Status = "PENDIENTE_CONCILIAR";
            load.UpdatedAtUtc = nowUtc;
            load.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(links.Count);
    }

    private async Task<bool> ResolveFuelBoolParamAsync(int companyId, string key, CancellationToken ct)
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

    private static FuelLoadingEventDto MapFuelLoadingEventDto(FuelLoadingEvent x) => new(
        x.Id, x.CompanyId, x.VoucherId, x.LoadingFolio, x.VehicleCode, x.DriverId, x.DriverFullName,
        x.TripFolio, x.FuelCardNumber, x.TicketNumber, x.AuthorizationCode, x.GasStationId,
        x.GasStationName, x.FuelDateUtc, x.LitersLoaded, x.CostPerLiter, x.TotalCost,
        x.OdometerAtLoading, x.PreviousOdometer, x.KilometersTraveled, x.EfficiencyKmL,
        x.Status, x.IsFullTank, x.Notes ?? string.Empty, x.CreatedAtUtc);

    private static FuelLoadCxPLinkLegacyDto MapFuelLoadCxPLinkDto(FuelLoadCxPLinkLegacyRecord x) => new(
        x.Id, x.CompanyId, x.CxPInvoiceId, x.CxPFolio, x.VendorId, x.VendorName,
        x.FuelLoadingEventId, x.VoucherId, x.EconomicNumber, x.Liters, x.UnitPrice, x.LineAmount, x.Status);
}
