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
    public async Task<Result<FuelChargeConfirmationReportLegacyDto>> QueryFuelChargeConfirmationsLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? operatorName = null,
        int? voucherId = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = companyId > 0 ? companyId : CurrentCompanyId;
        var query = _context.FuelChargeConfirmationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
        {
            var term = unitNumber.Trim();
            query = query.Where(x => x.UnitNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(operatorName))
        {
            var term = operatorName.Trim();
            query = query.Where(x => x.OperatorName.Contains(term));
        }

        if (voucherId is > 0)
            query = query.Where(x => x.VoucherId == voucherId.Value);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.ChargeDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.ChargeDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.ChargeDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapFuelChargeConfirmationDto).ToList();

        return Result<FuelChargeConfirmationReportLegacyDto>.Success(new FuelChargeConfirmationReportLegacyDto(
            items,
            items.Sum(x => x.VoucherLiters),
            items.Sum(x => x.DieselPumpLiters),
            items.Sum(x => x.TotalChargeAmount)));
    }

    public async Task<Result<FuelChargeConfirmationLegacyDto>> ConfirmFuelChargeLegacyAsync(
        ConfirmFuelChargeLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ConfirmFuelChargeLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FuelChargeConfirmationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var fuelType = request.FuelType.Trim().ToUpperInvariant();

        // Legacy parity (brwConfirmacionCargaCombustible.aspx.cs L679-706)
        if (fuelType == "DIESEL")
        {
            if (request.ProviderEnabled && !request.WarehouseEnabled && request.ProviderId is not > 0)
                return Result<FuelChargeConfirmationLegacyDto>.Failure("No se ha seleccionado un Proveedor, favor de seleccionarlo", "VALIDATION_ERROR");

            if (request.WarehouseEnabled && !request.ProviderEnabled && request.WarehouseId is not > 0)
                return Result<FuelChargeConfirmationLegacyDto>.Failure("No se ha seleccionado un Almacén, favor de seleccionarlo", "VALIDATION_ERROR");

            if (request.DieselPumpLiters <= 0m)
                return Result<FuelChargeConfirmationLegacyDto>.Failure("No se ha indicado la cantidad de Litros, favor de indicarlo", "VALIDATION_ERROR");

            if (request.DieselUnitPrice <= 0m)
                return Result<FuelChargeConfirmationLegacyDto>.Failure("No se ha indicado el Precio Unitario, favor de indicarlo", "VALIDATION_ERROR");

            if (request.DieselSubtotal <= 0m)
                return Result<FuelChargeConfirmationLegacyDto>.Failure("No se ha indicado el Subtotal, favor de indicarlo", "VALIDATION_ERROR");
        }

        // Legacy parity (validaReglaHorometro L598-602)
        if (request.IsReeferOrBoxTrailer && request.OdometerOrHourmeter > 1500m)
            return Result<FuelChargeConfirmationLegacyDto>.Failure(
                "No se debe de capturar más de 1500 en el horómetro cuando el remolque es termo o caja, favor de cambiar el valor",
                "HOURMETER_LIMIT_EXCEEDED");

        // Legacy parity (L717-725): at least one fuel type must have liters >= 0.1 and price >= 0.1
        var hasValidDiesel = request.DieselPumpLiters >= 0.1m && request.DieselUnitPrice >= 0.1m;
        var hasValidUrea = request.UreaLiters >= 0.1m && request.UreaUnitPrice >= 0.1m;
        var hasValidGas = request.GasLiters >= 0.1m && request.GasUnitPrice >= 0.1m;
        if (!hasValidDiesel && !hasValidUrea && !hasValidGas)
            return Result<FuelChargeConfirmationLegacyDto>.Failure("Debe registrar los litros y el precio por litro.", "VALIDATION_ERROR");

        // Dynamic company parameters (stp_Empresa_SelectParametros: Capacidad & Precio; stp_Valida_LitrosReseteo)
        var paramMap = await _context.CompanyParameterSettings
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId
                && (x.ParameterKey == "FUEL_MAX_LITERS_CAPACIDAD"
                    || x.ParameterKey == "FUEL_MAX_PRICE_PER_LITER"
                    || x.ParameterKey == "FUEL_RESET_LITERS_TOLERANCE"))
            .ToDictionaryAsync(x => x.ParameterKey, x => x.ParameterValue, ct);

        if (request.DieselPumpLiters > 0m)
        {
            var maxLiters = ParseDecimalParam(paramMap, "FUEL_MAX_LITERS_CAPACIDAD", 0m);
            if (!request.IsFullTankVoucher && request.DieselPumpLiters > maxLiters)
            {
                if (maxLiters <= 0m)
                    return Result<FuelChargeConfirmationLegacyDto>.Failure("No se han configurado aun los litros máximos por carga. Contacte a soporte.", "CONFIG_MISSING");

                return Result<FuelChargeConfirmationLegacyDto>.Failure($"La cantidad maxima de litros debe ser menor a {maxLiters}", "MAX_LITERS_EXCEEDED");
            }

            var maxPrice = ParseDecimalParam(paramMap, "FUEL_MAX_PRICE_PER_LITER", 0m);
            if (request.DieselUnitPrice > maxPrice)
            {
                if (maxPrice <= 0m)
                    return Result<FuelChargeConfirmationLegacyDto>.Failure("No se ha configurado aun el precio máximo por carga. Contacte a soporte.", "CONFIG_MISSING");

                return Result<FuelChargeConfirmationLegacyDto>.Failure($"El precio por litro debe ser menor a {maxPrice}", "MAX_PRICE_EXCEEDED");
            }
        }

        if (request.ResetLiters.HasValue)
        {
            var tolerance = ParseDecimalParam(paramMap, "FUEL_RESET_LITERS_TOLERANCE", 0m);
            if (Math.Abs(request.DieselPumpLiters - request.ResetLiters.Value) > tolerance)
                return Result<FuelChargeConfirmationLegacyDto>.Failure(
                    "La diferencia de litros y litros reseteo es mayor a la tolerancia permitida, favor de cambiar el valor",
                    "RESET_LITERS_TOLERANCE_EXCEEDED");
        }

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        FuelChargeConfirmationRecord? entity = null;
        if (request.ChargeId is > 0)
        {
            entity = await _context.FuelChargeConfirmationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.ChargeId.Value, ct);
        }

        if (entity == null)
        {
            entity = new FuelChargeConfirmationRecord
            {
                CompanyId = request.CompanyId,
                VoucherId = request.VoucherId,
                FuelType = fuelType,
                ChargeDateUtc = request.ChargeDateUtc,
                UnitNumber = request.UnitNumber.Trim().ToUpperInvariant(),
                OperatorName = request.OperatorName?.Trim() ?? string.Empty,
                ProviderId = request.ProviderId,
                WarehouseId = request.WarehouseId,
                OdometerOrHourmeter = request.OdometerOrHourmeter,
                VoucherLiters = request.VoucherLiters,
                DieselPumpLiters = request.DieselPumpLiters,
                DieselUnitPrice = request.DieselUnitPrice,
                DieselSubtotal = request.DieselSubtotal,
                UreaLiters = request.UreaLiters,
                UreaUnitPrice = request.UreaUnitPrice,
                GasLiters = request.GasLiters,
                GasUnitPrice = request.GasUnitPrice,
                TotalChargeAmount = request.TotalChargeAmount,
                TicketNumber = string.IsNullOrWhiteSpace(request.TicketNumber) ? null : request.TicketNumber.Trim(),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.FuelChargeConfirmationRecords.Add(entity);
        }
        else
        {
            entity.FuelType = fuelType;
            entity.ChargeDateUtc = request.ChargeDateUtc;
            entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
            entity.OperatorName = request.OperatorName?.Trim() ?? string.Empty;
            entity.ProviderId = request.ProviderId;
            entity.WarehouseId = request.WarehouseId;
            entity.OdometerOrHourmeter = request.OdometerOrHourmeter;
            entity.VoucherLiters = request.VoucherLiters;
            entity.DieselPumpLiters = request.DieselPumpLiters;
            entity.DieselUnitPrice = request.DieselUnitPrice;
            entity.DieselSubtotal = request.DieselSubtotal;
            entity.UreaLiters = request.UreaLiters;
            entity.UreaUnitPrice = request.UreaUnitPrice;
            entity.GasLiters = request.GasLiters;
            entity.GasUnitPrice = request.GasUnitPrice;
            entity.TotalChargeAmount = request.TotalChargeAmount;
            entity.TicketNumber = string.IsNullOrWhiteSpace(request.TicketNumber) ? null : request.TicketNumber.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<FuelChargeConfirmationLegacyDto>.Success(MapFuelChargeConfirmationDto(entity));
    }

    private static decimal ParseDecimalParam(Dictionary<string, string> map, string key, decimal fallback)
    {
        if (!map.TryGetValue(key, out var raw) || string.IsNullOrWhiteSpace(raw))
            return fallback;

        return decimal.TryParse(raw.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : fallback;
    }

    private static FuelChargeConfirmationLegacyDto MapFuelChargeConfirmationDto(FuelChargeConfirmationRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.VoucherId,
            x.FuelType,
            x.ChargeDateUtc,
            x.UnitNumber,
            x.OperatorName,
            x.ProviderId,
            x.WarehouseId,
            x.OdometerOrHourmeter,
            x.VoucherLiters,
            x.DieselPumpLiters,
            x.DieselUnitPrice,
            x.DieselSubtotal,
            x.UreaLiters,
            x.GasLiters,
            x.TotalChargeAmount,
            x.TicketNumber);
}
