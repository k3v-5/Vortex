using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed partial class FuelVoucherLegacyService
{
    public async Task<Result<FuelVoucherLookupsResponseDto>> GetLookupsAsync(
        int companyId,
        DateTime? referenceDateUtc,
        string? fuelType,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FuelVoucherLookupsResponseDto>.Failure("Empresa requerida.", "VALIDATION");

        var bases = await _db.OperatingBases
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status == "ACTIVO")
            .OrderBy(b => b.Order)
            .ThenBy(b => b.Name)
            .Select(b => new FuelLookupOptionDto(b.Id, b.Code, b.Name))
            .ToListAsync(ct);

        var warehouses = await _db.WarehouseStores
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && !w.IsDeleted && w.IsActive)
            .OrderBy(w => w.Name)
            .Select(w => new FuelLookupOptionDto((int)w.Id, w.Code, w.Name))
            .ToListAsync(ct);

        var stations = await _db.FuelGasStationDispensaries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.IsActive)
            .OrderBy(s => s.StationName)
            .Select(s => new FuelLookupOptionDto(s.Id, s.StationCode, s.StationName))
            .ToListAsync(ct);

        var refDate = (referenceDateUtc ?? DateTime.UtcNow).Date;
        var activeCost = await ResolveActiveDieselCostInternalAsync(companyId, refDate, false, ct);
        var activeBorderCost = await ResolveActiveDieselCostInternalAsync(companyId, refDate, true, ct);
        var activeIepsRate = await ResolveActiveIepsRateInternalAsync(companyId, refDate, fuelType ?? "DIESEL", ct);
        var rules = await LoadCompanyRulesAsync(companyId, ct);

        return Result<FuelVoucherLookupsResponseDto>.Success(new FuelVoucherLookupsResponseDto(
            bases, warehouses, stations, 16.0m, activeCost, activeBorderCost, activeIepsRate, rules));
    }

    public async Task<Result<decimal>> GetActiveDieselCostAsync(
        int companyId,
        bool borderPrice = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<decimal>.Failure("Empresa requerida.", "VALIDATION");

        var cost = await ResolveActiveDieselCostInternalAsync(companyId, DateTime.UtcNow.Date, borderPrice, ct);
        return Result<decimal>.Success(cost);
    }

    private async Task<decimal> ResolveActiveDieselCostInternalAsync(
        int companyId,
        DateTime refDate,
        bool borderPrice,
        CancellationToken ct)
    {
        var costRow = await _db.FuelDieselCostPriceRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.Status == "ACTIVO" &&
                        c.FuelType.ToUpper() == "DIESEL" && c.PriceDate.Date <= refDate)
            .OrderByDescending(c => c.PriceDate)
            .ThenByDescending(c => c.Id)
            .FirstOrDefaultAsync(ct);

        if (costRow != null)
            return borderPrice ? costRow.BorderCost : costRow.InteriorCost;

        var legacyStation = await _db.FuelStationConvenios
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsActive)
            .OrderByDescending(c => c.Id)
            .FirstOrDefaultAsync(ct);

        return legacyStation?.AgreedDieselPrice ?? 0m;
    }

    private async Task<decimal> ResolveActiveIepsRateInternalAsync(
        int companyId,
        DateTime refDate,
        string fuelType,
        CancellationToken ct)
    {
        var normalizedFuel = string.IsNullOrWhiteSpace(fuelType) ? "DIESEL" : fuelType.Trim().ToUpperInvariant();
        var iepsRow = await _db.TaxFuelIepsCostParameters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted &&
                        p.EffectiveStartDateUtc.Date <= refDate &&
                        p.EffectiveEndDateUtc.Date >= refDate &&
                        p.FuelTypeDescription.ToUpper().Contains(normalizedFuel))
            .OrderByDescending(p => p.DecreeDateUtc)
            .FirstOrDefaultAsync(ct);

        return iepsRow?.QuotaAmountPerLiter ?? 0m;
    }

    private async Task<FuelVoucherCompanyRulesDto> LoadCompanyRulesAsync(int companyId, CancellationToken ct)
    {
        var keys = new[]
        {
            "CONSECUTIVO_AUTOMATICO_VALE_DIESEL",
            "MOSTRAR_CATEGORIA_PARA_VALES_VALE_DIESEL",
            "USA_ESTACIONES_CARGA_DIESEL",
            "VALIDA_VISUALIZA_ODOMETRO_VALE_ANTERIOR",
            "NO_PERMITIR_COLOCAR_TANQUE_LLENO_EN_VALES_EXTERNOS",
            "NO_EDITAR_PRECIO_DIESEL_VALE_AUTOCONSUMO",
            "CAPTURA_TOTAL_PRECIO_COMBUSTIBLE",
            "DESGLOZAR_IEPS_CARGA_DIESEL",
            "LLENADO_COSTO_UNITARIO_OBLIGATORIO",
            "OMITIR_VALIDA_BITACORA_VALE_DIESEL",
            "VALE_DIESEL_MAX_LITROS",
            "VALE_DIESEL_MAX_PRECIO"
        };

        var rows = await _db.CompanyParameterSettings
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && keys.Contains(p.ParameterKey))
            .ToListAsync(ct);

        bool Flag(string key, bool def = false)
        {
            var val = rows.FirstOrDefault(r => r.ParameterKey == key)?.ParameterValue?.Trim();
            if (string.IsNullOrEmpty(val)) return def;
            return val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase) || val.Equals("SI", StringComparison.OrdinalIgnoreCase);
        }

        decimal Dec(string key, decimal def = 0m)
        {
            var val = rows.FirstOrDefault(r => r.ParameterKey == key)?.ParameterValue?.Trim();
            return decimal.TryParse(val, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : def;
        }

        return new FuelVoucherCompanyRulesDto(
            AutoConsecutiveFolio: Flag("CONSECUTIVO_AUTOMATICO_VALE_DIESEL", true),
            ShowCategorySelector: Flag("MOSTRAR_CATEGORIA_PARA_VALES_VALE_DIESEL"),
            UseDispensingStations: Flag("USA_ESTACIONES_CARGA_DIESEL"),
            ValidatePreviousOdometer: Flag("VALIDA_VISUALIZA_ODOMETRO_VALE_ANTERIOR", true),
            DisallowFullTankOnExternal: Flag("NO_PERMITIR_COLOCAR_TANQUE_LLENO_EN_VALES_EXTERNOS"),
            LockDieselPriceOnSelfConsumption: Flag("NO_EDITAR_PRECIO_DIESEL_VALE_AUTOCONSUMO"),
            CaptureTotalFuelPrice: Flag("CAPTURA_TOTAL_PRECIO_COMBUSTIBLE"),
            SplitIepsOnDiesel: Flag("DESGLOZAR_IEPS_CARGA_DIESEL"),
            UnitPriceMandatory: Flag("LLENADO_COSTO_UNITARIO_OBLIGATORIO"),
            OmitTripValidation: Flag("OMITIR_VALIDA_BITACORA_VALE_DIESEL"),
            MaxAllowedLiters: Dec("VALE_DIESEL_MAX_LITROS"),
            MaxAllowedUnitPrice: Dec("VALE_DIESEL_MAX_PRECIO"));
    }

    private async Task<Result<bool>> ValidateBusinessRulesAsync(
        int companyId,
        int excludeVoucherId,
        int? unitId,
        int? assignmentOrderId,
        string? tripFolio,
        bool isSelfConsumption,
        bool isFullTank,
        bool isExternalMode,
        long? dieselWarehouseId,
        int? dieselSupplierId,
        long? ureaWarehouseId,
        int? ureaSupplierId,
        int? gasSupplierId,
        decimal dieselLiters,
        decimal dieselUnitPrice,
        decimal currentOdometerKm,
        bool isInitialOdometerLoad,
        FuelVoucherCompanyRulesDto rules,
        CancellationToken ct)
    {
        if (isSelfConsumption)
        {
            if ((dieselWarehouseId ?? 0) <= 0 && (ureaWarehouseId ?? 0) <= 0 && (gasSupplierId ?? 0) <= 0)
                return Result<bool>.Failure("Debe seleccionar un almacén de autoconsumo.", "WAREHOUSE_REQUIRED");
        }
        else if ((dieselSupplierId ?? 0) <= 0 && (ureaSupplierId ?? 0) <= 0 && (gasSupplierId ?? 0) <= 0)
        {
            return Result<bool>.Failure("Debe seleccionar al menos un proveedor de combustible.", "SUPPLIER_REQUIRED");
        }

        if (rules.DisallowFullTankOnExternal && !isSelfConsumption && isFullTank)
            return Result<bool>.Failure("No se permite marcar tanque lleno en vales externos.", "FULL_TANK_NOT_ALLOWED_EXTERNAL");

        if (rules.UnitPriceMandatory && dieselLiters > 0m && dieselUnitPrice <= 0m)
            return Result<bool>.Failure("El costo unitario del diésel es obligatorio para esta empresa.", "UNIT_PRICE_REQUIRED");

        if (rules.MaxAllowedLiters > 0m && dieselLiters > rules.MaxAllowedLiters)
            return Result<bool>.Failure($"Los litros ({dieselLiters:N2}) exceden el límite por vale ({rules.MaxAllowedLiters:N2}).", "EXCEEDS_MAX_LITERS");

        if (rules.MaxAllowedUnitPrice > 0m && dieselUnitPrice > rules.MaxAllowedUnitPrice)
            return Result<bool>.Failure($"El precio unitario ({dieselUnitPrice:N4}) excede el máximo autorizado ({rules.MaxAllowedUnitPrice:N4}).", "EXCEEDS_MAX_PRICE");

        if (unitId is > 0 && !isExternalMode)
        {
            var unitSpec = await _db.UnitSpecifications.AsNoTracking()
                .FirstOrDefaultAsync(s => s.UnitId == unitId.Value, ct);
            if (unitSpec != null && unitSpec.FuelTankCapacityLiters > 0m && dieselLiters > unitSpec.FuelTankCapacityLiters)
                return Result<bool>.Failure(
                    $"Los litros solicitados ({dieselLiters:N2}) superan la capacidad de tanque de la unidad ({unitSpec.FuelTankCapacityLiters:N2}).",
                    "EXCEEDS_TANK_CAPACITY");

            if (!rules.OmitTripValidation && (assignmentOrderId ?? 0) <= 0 && string.IsNullOrWhiteSpace(tripFolio))
            {
                var unit = await _db.Units.IgnoreQueryFilters().AsNoTracking()
                    .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.Id == unitId.Value && !u.IsDeleted, ct);
                bool isUtility = unit != null && unit.UnitType.Contains("UTILITARIO", StringComparison.OrdinalIgnoreCase);
                if (!isUtility)
                    return Result<bool>.Failure("La bitácora / orden de asignación es obligatoria para esta unidad.", "BITACORA_REQUIRED");
            }

            if (rules.ValidatePreviousOdometer && !isInitialOdometerLoad && currentOdometerKm > 0m)
            {
                var lastLine = await _db.FuelVoucherDieselLines
                    .Include(l => l.VoucherMaster)
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(l => l.CompanyId == companyId && !l.IsDeleted &&
                                l.VoucherMaster != null && !l.VoucherMaster.IsDeleted &&
                                l.VoucherMaster.UnitId == unitId.Value &&
                                l.VoucherMasterId != excludeVoucherId &&
                                l.VoucherMaster.Status != "CANCELADO")
                    .OrderByDescending(l => l.VoucherMaster!.VoucherDateUtc)
                    .ThenByDescending(l => l.VoucherMasterId)
                    .FirstOrDefaultAsync(ct);

                if (lastLine != null && lastLine.CurrentOdometerKm > 0m && currentOdometerKm < lastLine.CurrentOdometerKm)
                    return Result<bool>.Failure(
                        $"El odómetro actual ({currentOdometerKm:N2}) no puede ser menor al odómetro del vale anterior ({lastLine.CurrentOdometerKm:N2}).",
                        "ODOMETER_LESS_THAN_PREVIOUS");
            }
        }

        return Result<bool>.Success(true);
    }
}
