using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed partial class FuelVoucherLegacyService : IFuelVoucherLegacyService
{
    private const decimal LitersToGallons = 0.264172m;

    private readonly VortexDbContext _db;
    private readonly IValidator<SaveFuelVoucherLegacyRequest> _saveValidator;
    private readonly IValidator<SaveFuelVoucherV2LegacyRequest> _saveV2Validator;
    private readonly IValidator<SaveExternalFuelVoucherLegacyRequest> _saveExternalValidator;

    public FuelVoucherLegacyService(
        VortexDbContext db,
        IValidator<SaveFuelVoucherLegacyRequest> saveValidator,
        IValidator<SaveFuelVoucherV2LegacyRequest> saveV2Validator,
        IValidator<SaveExternalFuelVoucherLegacyRequest> saveExternalValidator)
    {
        _db = db;
        _saveValidator = saveValidator;
        _saveV2Validator = saveV2Validator;
        _saveExternalValidator = saveExternalValidator;
    }

    public async Task<Result<IReadOnlyList<FuelVoucherDetailDto>>> ListVouchersAsync(
        int companyId,
        string? mode,
        string? search,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<FuelVoucherDetailDto>>.Failure("Empresa requerida.", "VALIDATION");

        var query = _db.FuelVoucherMasters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(mode))
        {
            var m = mode.Trim().ToUpperInvariant();
            query = query.Where(v => v.Mode == m);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(v => v.VoucherCode.ToLower().Contains(s) ||
                                     v.UnitEconomicNumber.ToLower().Contains(s) ||
                                     v.DriverName.ToLower().Contains(s));
        }

        var masters = await query.OrderByDescending(v => v.VoucherDateUtc).ThenByDescending(v => v.Id).Take(100).ToListAsync(ct);
        var dtos = new List<FuelVoucherDetailDto>(masters.Count);
        foreach (var master in masters)
        {
            dtos.Add(await HydrateDetailDtoAsync(master, ct));
        }

        return Result<IReadOnlyList<FuelVoucherDetailDto>>.Success(dtos);
    }

    public async Task<Result<FuelVoucherDetailDto>> GetVoucherByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<FuelVoucherDetailDto>.Failure("Empresa y vale requeridos.", "VALIDATION");

        var master = await _db.FuelVoucherMasters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == id && !v.IsDeleted, ct);
        if (master == null)
            return Result<FuelVoucherDetailDto>.Failure("Vale de combustible no encontrado.", "NOT_FOUND");

        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master, ct));
    }

    public async Task<Result<FuelVoucherDetailDto>> SaveCompleteOrSimpleAsync(
        SaveFuelVoucherLegacyRequest request,
        CancellationToken ct = default)
    {
        var vr = await _saveValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<FuelVoucherDetailDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var rules = await LoadCompanyRulesAsync(request.CompanyId, ct);
        var effectivePrice = request.DieselUnitPrice;
        if (request.IsSelfConsumption && rules.LockDieselPriceOnSelfConsumption)
        {
            var catalogPrice = await ResolveActiveDieselCostInternalAsync(request.CompanyId, request.VoucherDateUtc.Date, false, ct);
            if (catalogPrice > 0m) effectivePrice = catalogPrice;
        }

        var ruleCheck = await ValidateBusinessRulesAsync(
            request.CompanyId, request.Id, request.UnitId, request.AssignmentOrderId, request.TripFolio,
            request.IsSelfConsumption, request.IsFullTank, false,
            request.DieselWarehouseId, request.DieselSupplierId, request.UreaWarehouseId, request.UreaSupplierId, request.GasSupplierId,
            request.DieselLiters, effectivePrice, request.CurrentOdometerKm, request.IsInitialOdometerLoad, rules, ct);
        if (!ruleCheck.IsSuccess)
            return Result<FuelVoucherDetailDto>.Failure(ruleCheck.Error, ruleCheck.ErrorCode);

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var iepsRate = request.DieselIepsRatePerLiter ?? await ResolveActiveIepsRateInternalAsync(request.CompanyId, request.VoucherDateUtc.Date, "DIESEL", ct);
        var ivaPct = request.DieselIvaPercent ?? 16.0m;

        var mode = string.IsNullOrWhiteSpace(request.Mode) ? "COMPLETO" : request.Mode.Trim().ToUpperInvariant();
        var (master, err) = await UpsertMasterAndLinesAsync(
            request.CompanyId, request.Id, request.VoucherCode, mode, rules.AutoConsecutiveFolio,
            request.OperatingBaseId, request.AssignmentOrderId, request.TripFolio,
            request.UnitId, request.UnitEconomicNumber, request.ReeferUnitCode, request.DriverId, request.DriverName,
            request.FuelCategoryCode, request.FuelStationId, request.VoucherDateUtc,
            request.IsSelfConsumption, request.IsFullTank, false, request.IsCardVoucher, request.Observations,
            request.DieselSupplierId, request.DieselWarehouseId, request.DieselLiters, effectivePrice,
            ivaPct, iepsRate, request.PreviousOdometerKm, request.CurrentOdometerKm,
            request.PreviousHorometer, request.CurrentHorometer, request.IsInitialOdometerLoad,
            request.UreaSupplierId, request.UreaWarehouseId, request.UreaLiters, request.UreaUnitPrice,
            request.GasSupplierId, request.GasLiters, request.GasUnitPrice,
            request.IsResetLitros, request.ResetLiters, request.ResetKm, request.SplitIeps, request.PricesIncludeTax,
            actor, ct);

        if (err != null) return Result<FuelVoucherDetailDto>.Failure(err.Value.Message, err.Value.Code);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master!, ct));
    }

    public async Task<Result<FuelVoucherDetailDto>> SaveV2Async(
        SaveFuelVoucherV2LegacyRequest request,
        CancellationToken ct = default)
    {
        var vr = await _saveV2Validator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<FuelVoucherDetailDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var rules = await LoadCompanyRulesAsync(request.CompanyId, ct);
        var catalogCost = await ResolveActiveDieselCostInternalAsync(request.CompanyId, request.VoucherDateUtc.Date, false, ct);
        var price = request.DieselUnitPriceOverride.HasValue && request.DieselUnitPriceOverride.Value > 0m
            ? request.DieselUnitPriceOverride.Value
            : catalogCost;

        var ruleCheck = await ValidateBusinessRulesAsync(
            request.CompanyId, request.Id, request.UnitId, request.AssignmentOrderId, null,
            request.IsSelfConsumption, request.IsFullTank, false,
            request.DieselWarehouseId, request.DieselSupplierId, null, null, null,
            request.DieselLiters, price, request.CurrentOdometerKm, false, rules, ct);
        if (!ruleCheck.IsSuccess)
            return Result<FuelVoucherDetailDto>.Failure(ruleCheck.Error, ruleCheck.ErrorCode);

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var iepsRate = await ResolveActiveIepsRateInternalAsync(request.CompanyId, request.VoucherDateUtc.Date, "DIESEL", ct);

        var (master, err) = await UpsertMasterAndLinesAsync(
            request.CompanyId, request.Id, request.VoucherCode, "V2", rules.AutoConsecutiveFolio,
            null, request.AssignmentOrderId, null, request.UnitId, request.UnitEconomicNumber, null,
            request.DriverId, request.DriverName, null, request.FuelStationId, request.VoucherDateUtc,
            request.IsSelfConsumption, request.IsFullTank, false, false, request.Observations,
            request.DieselSupplierId, request.DieselWarehouseId, request.DieselLiters, price,
            16.0m, iepsRate, request.PreviousOdometerKm, request.CurrentOdometerKm,
            0m, 0m, false, null, null, 0m, 0m, null, 0m, 0m,
            false, 0m, 0m, false, false, actor, ct);

        if (err != null) return Result<FuelVoucherDetailDto>.Failure(err.Value.Message, err.Value.Code);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master!, ct));
    }

    public async Task<Result<FuelVoucherVerificationLegacyDto>> VerifyV2EditableAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<FuelVoucherVerificationLegacyDto>.Failure("Empresa y vale requeridos.", "VALIDATION");

        var master = await _db.FuelVoucherMasters.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == id && !v.IsDeleted, ct);
        if (master == null)
            return Result<FuelVoucherVerificationLegacyDto>.Failure("Vale no encontrado.", "NOT_FOUND");

        var aux = await _db.FuelVoucherAuxiliaryFuelsDetails.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.VoucherMasterId == id && !a.IsDeleted, ct);
        var gov = await _db.FuelVoucherResetAndGovernances.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(g => g.CompanyId == companyId && g.VoucherMasterId == id && !g.IsDeleted, ct);

        bool cardAuth = aux?.CardAuthorizationDateUtc.HasValue == true;
        bool cancelled = gov?.CancelledAtUtc.HasValue == true || master.Status == "CANCELADO";
        bool editable = !cardAuth && !cancelled && gov?.AuthorizedAtUtc == null;

        return Result<FuelVoucherVerificationLegacyDto>.Success(
            new FuelVoucherVerificationLegacyDto(master.Id, master.VoucherCode, editable, cardAuth, cancelled, master.Status));
    }

    public async Task<Result<FuelVoucherDetailDto>> CancelAsync(FuelVoucherActionRequest request, CancellationToken ct = default)
    {
        var master = await _db.FuelVoucherMasters.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && !v.IsDeleted, ct);
        if (master == null) return Result<FuelVoucherDetailDto>.Failure("Vale no encontrado.", "NOT_FOUND");

        var gov = await EnsureGovernanceSatelliteAsync(master, request.ActorUser, ct);
        if (gov.AuthorizedAtUtc.HasValue)
            return Result<FuelVoucherDetailDto>.Failure("No se puede cancelar un vale ya autorizado.", "VOUCHER_LOCKED");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        master.Status = "CANCELADO";
        master.UpdatedAtUtc = DateTime.UtcNow;
        master.UpdatedBy = actor;
        gov.CancelledAtUtc = DateTime.UtcNow;
        gov.CancelledBy = actor;
        gov.CancellationReason = request.Reason?.Trim() ?? "Cancelado desde control de vales";
        gov.UpdatedAtUtc = DateTime.UtcNow;
        gov.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master, ct));
    }

    public async Task<Result<FuelVoucherDetailDto>> RemoveOperatorChargeAsync(FuelVoucherActionRequest request, CancellationToken ct = default)
    {
        var master = await _db.FuelVoucherMasters.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && !v.IsDeleted, ct);
        if (master == null) return Result<FuelVoucherDetailDto>.Failure("Vale no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var gov = await EnsureGovernanceSatelliteAsync(master, actor, ct);
        gov.OperatorChargeRemoved = true;
        gov.OperatorChargeRemovedBy = actor;
        gov.OperatorChargeRemovedAtUtc = DateTime.UtcNow;
        gov.UpdatedAtUtc = DateTime.UtcNow;
        gov.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master, ct));
    }

    public async Task<Result<FuelVoucherDetailDto>> RetransmitAsync(FuelVoucherActionRequest request, CancellationToken ct = default)
    {
        var master = await _db.FuelVoucherMasters.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && !v.IsDeleted, ct);
        if (master == null) return Result<FuelVoucherDetailDto>.Failure("Vale no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var gov = await EnsureGovernanceSatelliteAsync(master, actor, ct);
        gov.RetransmittedCount += 1;
        gov.LastRetransmittedAtUtc = DateTime.UtcNow;
        gov.UpdatedAtUtc = DateTime.UtcNow;
        gov.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master, ct));
    }

    public async Task<Result<FuelVoucherDetailDto>> NotifyAsync(FuelVoucherActionRequest request, CancellationToken ct = default)
    {
        var master = await _db.FuelVoucherMasters.IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.Id && !v.IsDeleted, ct);
        if (master == null) return Result<FuelVoucherDetailDto>.Failure("Vale no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var gov = await EnsureGovernanceSatelliteAsync(master, actor, ct);
        gov.NotifiedAtUtc = DateTime.UtcNow;
        gov.UpdatedAtUtc = DateTime.UtcNow;
        gov.UpdatedBy = actor;

        await _db.SaveChangesAsync(ct);
        return Result<FuelVoucherDetailDto>.Success(await HydrateDetailDtoAsync(master, ct));
    }
}
