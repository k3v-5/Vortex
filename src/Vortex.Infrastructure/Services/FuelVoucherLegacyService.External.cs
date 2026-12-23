using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public sealed partial class FuelVoucherLegacyService
{
    public async Task<Result<FuelVoucherDetailDto>> SaveExternalAsync(
        SaveExternalFuelVoucherLegacyRequest request,
        CancellationToken ct = default)
    {
        var vr = await _saveExternalValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<FuelVoucherDetailDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var rules = await LoadCompanyRulesAsync(request.CompanyId, ct);
        var ruleCheck = await ValidateBusinessRulesAsync(
            request.CompanyId, request.Id, request.UnitId, null, null,
            request.IsSelfConsumption, request.IsFullTank, true,
            request.DieselWarehouseId, request.DieselSupplierId, request.UreaWarehouseId, request.UreaSupplierId, request.GasSupplierId,
            request.DieselLiters, request.DieselUnitPrice, request.CurrentOdometerKm, true, rules, ct);
        if (!ruleCheck.IsSuccess)
            return Result<FuelVoucherDetailDto>.Failure(ruleCheck.Error, ruleCheck.ErrorCode);

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var iepsRate = await ResolveActiveIepsRateInternalAsync(request.CompanyId, request.VoucherDateUtc.Date, "DIESEL", ct);

        var (master, err) = await UpsertMasterAndLinesAsync(
            request.CompanyId, request.Id, request.VoucherCode, "EXTERNO", rules.AutoConsecutiveFolio,
            request.OperatingBaseId, null, null, request.UnitId,
            request.ExternalUnitCode ?? string.Empty, null, request.DriverId,
            request.DriverName ?? request.ExternalDriverName ?? string.Empty,
            null, request.FuelStationId, request.VoucherDateUtc,
            request.IsSelfConsumption, request.IsFullTank, true, false, request.Observations,
            request.DieselSupplierId, request.DieselWarehouseId, request.DieselLiters, request.DieselUnitPrice,
            16.0m, iepsRate, 0m, request.CurrentOdometerKm, 0m, 0m, true,
            request.UreaSupplierId, request.UreaWarehouseId, request.UreaLiters, request.UreaUnitPrice,
            request.GasSupplierId, request.GasLiters, request.GasUnitPrice,
            false, 0m, 0m, false, false, actor, ct);

        if (err != null) return Result<FuelVoucherDetailDto>.Failure(err.Value.Message, err.Value.Code);

        var ext = await _db.FuelVoucherExternalPartnerDetails.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.VoucherMasterId == master!.Id && !x.IsDeleted, ct);
        if (ext == null)
        {
            ext = new FuelVoucherExternalPartnerDetail
            {
                CompanyId = request.CompanyId,
                VoucherMasterId = master!.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _db.FuelVoucherExternalPartnerDetails.Add(ext);
        }

        ext.OwnerPartnerId = request.OwnerPartnerId;
        ext.OwnerPartnerName = string.IsNullOrWhiteSpace(request.OwnerPartnerName)
            ? $"PROPIETARIO-{request.OwnerPartnerId}"
            : request.OwnerPartnerName.Trim();
        ext.ExternalCustomerId = request.ExternalCustomerId;
        ext.ExternalUnitCode = request.ExternalUnitCode?.Trim();
        ext.ExternalUnitPlates = request.ExternalUnitPlates?.Trim();
        ext.ExternalDriverName = request.ExternalDriverName?.Trim();
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master!, ct));
    }

    public async Task<Result<FuelVoucherDetailDto>> AuthorizeExternalAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default)
    {
        var master = await _db.FuelVoucherMasters.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && v.IsExternalVoucher && !v.IsDeleted, ct);
        if (master == null) return Result<FuelVoucherDetailDto>.Failure("Vale externo no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var gov = await EnsureGovernanceSatelliteAsync(master, actor, ct);
        if (gov.AuthorizedAtUtc.HasValue)
            return Result<FuelVoucherDetailDto>.Failure("El vale externo ya se encuentra autorizado.", "ALREADY_AUTHORIZED");

        gov.AuthorizedBy = actor;
        gov.AuthorizedAtUtc = DateTime.UtcNow;
        gov.UpdatedAtUtc = DateTime.UtcNow;
        gov.UpdatedBy = actor;
        master.Status = "AUTORIZADO";
        master.UpdatedAtUtc = DateTime.UtcNow;
        master.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master, ct));
    }

    public async Task<Result<bool>> DeleteExternalAsync(
        FuelVoucherActionRequest request,
        CancellationToken ct = default)
    {
        var master = await _db.FuelVoucherMasters.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && v.IsExternalVoucher && !v.IsDeleted, ct);
        if (master == null) return Result<bool>.Failure("Vale externo no encontrado.", "NOT_FOUND");

        var ext = await _db.FuelVoucherExternalPartnerDetails.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.VoucherMasterId == master.Id && !e.IsDeleted, ct);
        if (ext?.IsReconciledToInvoice == true)
            return Result<bool>.Failure("El vale ya fue conciliado a una factura y no puede eliminarse.", "VOUCHER_INVOICED");
        if (ext?.IsSettledInOwnerLiquidation == true)
            return Result<bool>.Failure("El vale ya ha sido liquidado y no puede eliminarse.", "VOUCHER_SETTLED");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        master.IsDeleted = true;
        master.Status = "ELIMINADO";
        master.DeletedAtUtc = DateTime.UtcNow;
        master.DeletedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private async Task<(FuelVoucherMasterRecord? Master, (string Code, string Message)? Error)> UpsertMasterAndLinesAsync(
        int companyId, int id, string? voucherCode, string mode, bool autoFolio,
        int? operatingBaseId, int? assignmentOrderId, string? tripFolio,
        int? unitId, string? unitEconomic, string? reeferUnit, int? driverId, string? driverName,
        string? categoryCode, int? fuelStationId, DateTime voucherDateUtc,
        bool isSelfConsumption, bool isFullTank, bool isExternal, bool isCard, string? observations,
        int? dieselSupplierId, long? dieselWarehouseId, decimal dieselLiters, decimal dieselUnitPrice,
        decimal dieselIvaPct, decimal dieselIepsRate, decimal prevOdo, decimal currOdo, decimal prevHoro, decimal currHoro, bool initOdo,
        int? ureaSupplierId, long? ureaWarehouseId, decimal ureaLiters, decimal ureaUnitPrice,
        int? gasSupplierId, decimal gasLiters, decimal gasUnitPrice,
        bool isResetLitros, decimal resetLiters, decimal resetKm, bool splitIeps, bool pricesIncludeTax,
        string actor, CancellationToken ct)
    {
        FuelVoucherMasterRecord master;
        if (id > 0)
        {
            var found = await _db.FuelVoucherMasters.IgnoreQueryFilters()
                .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == id && !v.IsDeleted, ct);
            if (found == null) return (null, ("NOT_FOUND", "Vale no encontrado."));
            var govExisting = await _db.FuelVoucherResetAndGovernances.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(g => g.CompanyId == companyId && g.VoucherMasterId == id && !g.IsDeleted, ct);
            if (govExisting?.AuthorizedAtUtc != null || govExisting?.CancelledAtUtc != null)
                return (null, ("VOUCHER_LOCKED", "El vale se encuentra autorizado o cancelado y no admite cambios."));
            master = found;
        }
        else
        {
            var code = string.IsNullOrWhiteSpace(voucherCode) && autoFolio
                ? $"VD-{companyId}-{DateTime.UtcNow:yyyyMM}-{(await _db.FuelVoucherMasters.IgnoreQueryFilters().CountAsync(x => x.CompanyId == companyId, ct) + 1):D5}"
                : (voucherCode?.Trim() ?? $"VD-{Guid.NewGuid().ToString("N")[..8].ToUpper()}");
            master = new FuelVoucherMasterRecord { CompanyId = companyId, VoucherCode = code, Mode = mode, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow };
            _db.FuelVoucherMasters.Add(master);
            await _db.SaveChangesAsync(ct);
        }

        master.OperatingBaseId = operatingBaseId;
        master.AssignmentOrderId = assignmentOrderId;
        master.TripFolio = tripFolio?.Trim();
        master.UnitId = unitId;
        master.UnitEconomicNumber = unitEconomic?.Trim() ?? string.Empty;
        master.ReeferUnitCode = reeferUnit?.Trim();
        master.DriverId = driverId;
        master.DriverName = driverName?.Trim() ?? string.Empty;
        master.FuelCategoryCode = categoryCode?.Trim();
        master.FuelStationId = fuelStationId;
        master.VoucherDateUtc = voucherDateUtc;
        master.IsSelfConsumption = isSelfConsumption;
        master.IsFullTank = isFullTank;
        master.IsExternalVoucher = isExternal;
        master.IsCardVoucher = isCard;
        master.Observations = observations?.Trim();
        master.UpdatedAtUtc = DateTime.UtcNow;
        master.UpdatedBy = actor;

        await UpsertLinesAndSatellitesAsync(master, dieselSupplierId, dieselWarehouseId, dieselLiters, dieselUnitPrice,
            dieselIvaPct, dieselIepsRate, prevOdo, currOdo, prevHoro, currHoro, initOdo,
            ureaSupplierId, ureaWarehouseId, ureaLiters, ureaUnitPrice, gasSupplierId, gasLiters, gasUnitPrice,
            isResetLitros, resetLiters, resetKm, splitIeps, pricesIncludeTax, actor, ct);
        await _db.SaveChangesAsync(ct);
        return (master, null);
    }

    private async Task UpsertLinesAndSatellitesAsync(
        FuelVoucherMasterRecord master, int? dieselSupplierId, long? dieselWarehouseId, decimal dieselLiters, decimal dieselUnitPrice,
        decimal dieselIvaPct, decimal dieselIepsRate, decimal prevOdo, decimal currOdo, decimal prevHoro, decimal currHoro, bool initOdo,
        int? ureaSupplierId, long? ureaWarehouseId, decimal ureaLiters, decimal ureaUnitPrice,
        int? gasSupplierId, decimal gasLiters, decimal gasUnitPrice,
        bool isResetLitros, decimal resetLiters, decimal resetKm, bool splitIeps, bool pricesIncludeTax,
        string actor, CancellationToken ct)
    {
        var line = await _db.FuelVoucherDieselLines.IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.CompanyId == master.CompanyId && l.VoucherMasterId == master.Id && !l.IsDeleted, ct)
            ?? new FuelVoucherDieselLine { CompanyId = master.CompanyId, VoucherMasterId = master.Id, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow };
        if (line.Id == 0) _db.FuelVoucherDieselLines.Add(line);

        decimal dSub = Math.Round(dieselLiters * dieselUnitPrice, 2);
        decimal dIeps = Math.Round(dieselLiters * dieselIepsRate, 2);
        decimal dIva = Math.Round(dSub * (dieselIvaPct / 100m), 2);
        line.DieselSupplierId = dieselSupplierId; line.DieselWarehouseId = dieselWarehouseId;
        line.DieselLiters = dieselLiters; line.DieselGallons = Math.Round(dieselLiters * LitersToGallons, 4);
        line.DieselUnitPrice = dieselUnitPrice; line.DieselSubtotal = dSub;
        line.DieselIepsRatePerLiter = dieselIepsRate; line.DieselIepsAmount = dIeps;
        line.DieselIvaPercent = dieselIvaPct; line.DieselIvaAmount = dIva; line.DieselTotalNet = dSub + dIeps + dIva;
        line.PreviousOdometerKm = prevOdo; line.CurrentOdometerKm = currOdo;
        line.PreviousHorometer = prevHoro; line.CurrentHorometer = currHoro; line.IsInitialOdometerLoad = initOdo;
        line.YieldKmPerLiter = dieselLiters > 0m && currOdo > prevOdo && prevOdo > 0m ? Math.Round((currOdo - prevOdo) / dieselLiters, 4) : 0m;
        line.UpdatedAtUtc = DateTime.UtcNow; line.UpdatedBy = actor;

        var aux = await _db.FuelVoucherAuxiliaryFuelsDetails.IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.CompanyId == master.CompanyId && a.VoucherMasterId == master.Id && !a.IsDeleted, ct)
            ?? new FuelVoucherAuxiliaryFuelsDetail { CompanyId = master.CompanyId, VoucherMasterId = master.Id, CreatedBy = actor, CreatedAtUtc = DateTime.UtcNow };
        if (aux.Id == 0) _db.FuelVoucherAuxiliaryFuelsDetails.Add(aux);

        decimal uSub = Math.Round(ureaLiters * ureaUnitPrice, 2), uIva = Math.Round(uSub * 0.16m, 2);
        decimal gSub = Math.Round(gasLiters * gasUnitPrice, 2), gIva = Math.Round(gSub * 0.16m, 2);
        aux.UreaSupplierId = ureaSupplierId; aux.UreaWarehouseId = ureaWarehouseId;
        aux.UreaLiters = ureaLiters; aux.UreaGallons = Math.Round(ureaLiters * LitersToGallons, 4); aux.UreaUnitPrice = ureaUnitPrice;
        aux.UreaSubtotal = uSub; aux.UreaIvaAmount = uIva; aux.UreaTotalNet = uSub + uIva;
        aux.GasSupplierId = gasSupplierId; aux.GasLiters = gasLiters; aux.GasGallons = Math.Round(gasLiters * LitersToGallons, 4);
        aux.GasUnitPrice = gasUnitPrice; aux.GasSubtotal = gSub; aux.GasIvaAmount = gIva; aux.GasTotalNet = gSub + gIva;
        aux.GrandTotalNet = line.DieselTotalNet + aux.UreaTotalNet + aux.GasTotalNet;
        aux.UpdatedAtUtc = DateTime.UtcNow; aux.UpdatedBy = actor;

        var gov = await EnsureGovernanceSatelliteAsync(master, actor, ct);
        gov.IsResetLitros = isResetLitros; gov.ResetLiters = resetLiters; gov.ResetKm = resetKm;
        gov.ResetYieldKmPerLiter = isResetLitros && resetLiters > 0m && resetKm > 0m ? Math.Round(resetKm / resetLiters, 4) : 0m;
        gov.SplitIeps = splitIeps; gov.PricesIncludeTax = pricesIncludeTax;
        gov.UpdatedAtUtc = DateTime.UtcNow; gov.UpdatedBy = actor;
    }

    private async Task<FuelVoucherResetAndGovernanceSatellite> EnsureGovernanceSatelliteAsync(FuelVoucherMasterRecord master, string? actor, CancellationToken ct)
    {
        var gov = await _db.FuelVoucherResetAndGovernances.IgnoreQueryFilters()
            .FirstOrDefaultAsync(g => g.CompanyId == master.CompanyId && g.VoucherMasterId == master.Id && !g.IsDeleted, ct);
        if (gov != null) return gov;
        gov = new FuelVoucherResetAndGovernanceSatellite
        {
            CompanyId = master.CompanyId, VoucherMasterId = master.Id,
            CreatedAtUtc = DateTime.UtcNow, CreatedBy = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim()
        };
        _db.FuelVoucherResetAndGovernances.Add(gov);
        return gov;
    }

    private async Task<FuelVoucherDetailDto> HydrateDetailDtoAsync(FuelVoucherMasterRecord m, CancellationToken ct)
    {
        var l = await _db.FuelVoucherDieselLines.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(x => x.VoucherMasterId == m.Id && !x.IsDeleted, ct);
        var a = await _db.FuelVoucherAuxiliaryFuelsDetails.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(x => x.VoucherMasterId == m.Id && !x.IsDeleted, ct);
        var g = await _db.FuelVoucherResetAndGovernances.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(x => x.VoucherMasterId == m.Id && !x.IsDeleted, ct);
        var p = await _db.FuelVoucherExternalPartnerDetails.IgnoreQueryFilters().AsNoTracking().FirstOrDefaultAsync(x => x.VoucherMasterId == m.Id && !x.IsDeleted, ct);

        return new FuelVoucherDetailDto(
            m.Id, m.CompanyId, m.VoucherCode, m.Mode, m.OperatingBaseId, m.AssignmentOrderId, m.TripFolio,
            m.UnitId, m.UnitEconomicNumber, m.ReeferUnitCode, m.DriverId, m.DriverName, m.FuelCategoryCode, m.FuelStationId,
            m.VoucherDateUtc, m.IsSelfConsumption, m.IsFullTank, m.IsExternalVoucher, m.IsCardVoucher, m.Status, m.Observations,
            l?.DieselSupplierId, l?.DieselWarehouseId, l?.DieselLiters ?? 0m, l?.DieselGallons ?? 0m, l?.DieselUnitPrice ?? 0m,
            l?.DieselSubtotal ?? 0m, l?.DieselIepsRatePerLiter ?? 0m, l?.DieselIepsAmount ?? 0m, l?.DieselIvaPercent ?? 16m,
            l?.DieselIvaAmount ?? 0m, l?.DieselTotalNet ?? 0m, l?.PreviousOdometerKm ?? 0m, l?.CurrentOdometerKm ?? 0m,
            l?.PreviousHorometer ?? 0m, l?.CurrentHorometer ?? 0m, l?.IsInitialOdometerLoad ?? false, l?.YieldKmPerLiter ?? 0m,
            a?.UreaSupplierId, a?.UreaWarehouseId, a?.UreaLiters ?? 0m, a?.UreaUnitPrice ?? 0m, a?.UreaSubtotal ?? 0m, a?.UreaIvaAmount ?? 0m, a?.UreaTotalNet ?? 0m,
            a?.GasSupplierId, a?.GasLiters ?? 0m, a?.GasUnitPrice ?? 0m, a?.GasSubtotal ?? 0m, a?.GasIvaAmount ?? 0m, a?.GasTotalNet ?? 0m,
            a?.GrandTotalNet ?? 0m, a?.CardAuthorizationDateUtc,
            g?.IsResetLitros ?? false, g?.ResetLiters ?? 0m, g?.ResetKm ?? 0m, g?.ResetYieldKmPerLiter ?? 0m, g?.SplitIeps ?? false,
            g?.AuthorizedBy, g?.AuthorizedAtUtc, g?.CancelledBy, g?.CancelledAtUtc, g?.CancellationReason,
            g?.OperatorChargeRemoved ?? false, g?.RetransmittedCount ?? 0,
            p?.OwnerPartnerId, p?.OwnerPartnerName, p?.ExternalCustomerId, p?.ExternalUnitCode, p?.ExternalUnitPlates, p?.ExternalDriverName,
            p?.IsReconciledToInvoice ?? false, p?.IsSettledInOwnerLiquidation ?? false);
    }
}
