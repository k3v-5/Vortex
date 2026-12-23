using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelAndDieselService
{
    private const decimal LitersPerGallon = 3.785411784m;

    public async Task<Result<FuelTaxBreakdownResultDto>> CalculateFuelTaxBreakdownAsync(
        int companyId,
        DateTime referenceDate,
        string fuelType,
        FuelTaxBreakdownInputDto input,
        CancellationToken ct = default)
    {
        var factorIeps = await ResolveIepsFactorAsync(companyId, referenceDate, fuelType, input.IepsFactorPerLiter, ct);
        return Result<FuelTaxBreakdownResultDto>.Success(ComputeLegacyTaxBreakdown(input, factorIeps));
    }

    public async Task<Result<LegacyDieselChargeResultDto>> SaveLegacyDieselChargeAsync(
        SaveLegacyDieselChargeRequest request,
        CancellationToken ct = default)
    {
        if (!HasSupplierOrWarehouse(request))
            return Result<LegacyDieselChargeResultDto>.Failure("Es necesario seleccionar por lo menos un proveedor o un almacén para guardar");

        if (request.CompanyId <= 0 || request.UnitId <= 0 || string.IsNullOrWhiteSpace(request.UnitCode))
            return Result<LegacyDieselChargeResultDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var activeRules = await _dbContext.WorkflowActiveValidationRules
            .AsNoTracking()
            .Where(r => r.CompanyId == request.CompanyId && r.IsActiveForCompany && !r.IsDeleted)
            .Select(r => r.ValidationRuleCode)
            .ToListAsync(ct);

        var ruleSet = activeRules.ToHashSet(StringComparer.OrdinalIgnoreCase);

        if ((!request.ChargeId.HasValue || request.ChargeId.Value <= 0) && !string.IsNullOrWhiteSpace(request.TicketNumber))
        {
            var dayStart = request.DispatchedAtUtc.Date;
            var dayEnd = dayStart.AddDays(1);
            var dup = await _dbContext.FuelCharges.AnyAsync(c =>
                c.CompanyId == request.CompanyId &&
                c.UnitId == request.UnitId &&
                c.TicketNumber == request.TicketNumber.Trim() &&
                c.DispatchedAtUtc >= dayStart &&
                c.DispatchedAtUtc < dayEnd &&
                !c.IsDeleted, ct);

            if (dup)
                return Result<LegacyDieselChargeResultDto>.Failure("Carga duplicada, favor de revisar.");
        }

        var unitPrice = request.DieselUnitPrice;
        if (request.DieselWarehouseId.HasValue && request.DieselWarehouseId.Value > 0 &&
            ruleSet.Contains("CALCULA_IMPORTE_CARGA_DIESEL_ULTIMA_ENTRADA"))
        {
            var lastWarehousePrice = await _dbContext.YardTankRefills
                .AsNoTracking()
                .Where(r => r.CompanyId == request.CompanyId && r.TankId == request.DieselWarehouseId.Value && !r.IsDeleted && r.UnitPriceNet > 0)
                .OrderByDescending(r => r.Id)
                .Select(r => (decimal?)r.UnitPriceNet)
                .FirstOrDefaultAsync(ct);

            if (lastWarehousePrice.HasValue && (unitPrice <= 0 || ruleSet.Contains("NO_PERMITE_MODIFICAR_PRECIO_CARGA_AUTOCONSUMO")))
                unitPrice = lastWarehousePrice.Value;
        }

        var splitIeps = request.SplitIepsOverride ?? ruleSet.Contains("DESGLOZAR_IEPS_CARGA_DIESEL");
        var pricesIncludeTax = request.PricesIncludeTaxOverride ?? ruleSet.Contains("CAPTURA_TOTAL_PRECIO_COMBUSTIBLE");
        var resolvedFactor = await ResolveIepsFactorAsync(request.CompanyId, request.DispatchedAtUtc, request.FuelType, request.IepsFactorOverride ?? 0m, ct);

        var breakdown = ComputeLegacyTaxBreakdown(new FuelTaxBreakdownInputDto(
            request.DieselLiters,
            unitPrice,
            request.IvaPercentage,
            resolvedFactor,
            splitIeps,
            pricesIncludeTax,
            request.NetTotalOverride,
            request.UreaLiters,
            request.UreaUnitPrice,
            request.TankLiters), resolvedFactor);

        var performer = string.IsNullOrWhiteSpace(request.RecordedBy) ? "SYSTEM" : request.RecordedBy.Trim();
        FuelCharge charge;

        if (request.ChargeId.HasValue && request.ChargeId.Value > 0)
        {
            charge = await _dbContext.FuelCharges
                .FirstOrDefaultAsync(c => c.Id == request.ChargeId.Value && c.CompanyId == request.CompanyId && !c.IsDeleted, ct)
                ?? throw new InvalidOperationException("Carga no encontrada.");
        }
        else
        {
            var seq = await _dbContext.FuelCharges.CountAsync(c => c.CompanyId == request.CompanyId, ct) + 1;
            charge = new FuelCharge
            {
                CompanyId = request.CompanyId,
                Folio = $"CRG-{DateTime.UtcNow:yyyy}-{seq:D4}",
                Status = request.FuelVoucherId.HasValue ? FuelChargeStatus.ConciliadoTotal : FuelChargeStatus.Pendiente,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.FuelCharges.Add(charge);
        }

        charge.FuelVoucherId = request.FuelVoucherId;
        charge.UnitId = request.UnitId;
        charge.UnitCode = request.UnitCode.Trim();
        charge.DriverId = request.DriverId;
        charge.DriverFullName = request.DriverFullName;
        charge.TripId = request.TripId;
        charge.TripFolio = request.TripFolio;
        charge.StationId = request.FuelStationId ?? request.DieselSupplierId ?? request.DieselWarehouseId ?? 0;
        charge.StationName = request.StationName ?? "Estación / Autoconsumo";
        charge.TicketNumber = request.TicketNumber ?? string.Empty;
        charge.CardNumber = request.CardNumber;
        charge.FuelType = string.IsNullOrWhiteSpace(request.FuelType) ? "Diesel" : request.FuelType.Trim();
        charge.LitersCharged = request.DieselLiters;
        charge.UnitPrice = Math.Round(breakdown.ResolvedUnitPrice, 4);
        charge.SubtotalAmount = Math.Round(breakdown.SubtotalAmount, 2);
        charge.IepsAmount = Math.Round(breakdown.IepsAmount, 2);
        charge.IvaAmount = Math.Round(breakdown.IvaAmount, 2);
        charge.TotalAmount = Math.Round(breakdown.TotalAmount, 2);
        charge.Odometer = request.Odometer;
        charge.DispatchedAtUtc = DateTime.SpecifyKind(request.DispatchedAtUtc, DateTimeKind.Utc);
        charge.Notes = request.Notes;
        charge.UpdatedAtUtc = DateTime.UtcNow;
        charge.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(ct);

        var satellite = await _dbContext.FuelChargeTaxAndUreaSatellites
            .FirstOrDefaultAsync(s => s.FuelChargeId == charge.Id && s.CompanyId == request.CompanyId && !s.IsDeleted, ct);

        if (satellite == null)
        {
            satellite = new FuelChargeTaxAndUreaSatellite
            {
                CompanyId = request.CompanyId,
                FuelChargeId = charge.Id,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.FuelChargeTaxAndUreaSatellites.Add(satellite);
        }

        satellite.DieselSupplierId = request.DieselSupplierId;
        satellite.DieselWarehouseId = request.DieselWarehouseId;
        satellite.FuelStationCargaId = request.FuelStationId;
        satellite.UreaSupplierId = request.UreaSupplierId;
        satellite.UreaWarehouseId = request.UreaWarehouseId;
        satellite.UreaLiters = request.UreaLiters;
        satellite.UreaUnitPrice = request.UreaUnitPrice;
        satellite.UreaSubtotalAmount = Math.Round(breakdown.UreaSubtotal, 2);
        satellite.UreaIvaAmount = Math.Round(breakdown.UreaIva, 2);
        satellite.UreaIepsAmount = Math.Round(breakdown.UreaIeps, 2);
        satellite.UreaTotalAmount = Math.Round(breakdown.UreaTotal, 2);
        satellite.IvaPercentage = request.IvaPercentage;
        satellite.IepsFactorPerLiter = breakdown.IepsFactorApplied;
        satellite.TaxBaseAmount = breakdown.BaseIvaAmount;
        satellite.PricesIncludeTax = pricesIncludeTax;
        satellite.SplitIeps = splitIeps;
        satellite.GalDiesel = breakdown.GalDiesel;
        satellite.GalUrea = breakdown.GalUrea;
        satellite.TankLiters = request.TankLiters;
        satellite.TankDifferenceLiters = breakdown.TankDifferenceLiters;
        satellite.IsInitialLoad = request.IsInitialLoad;
        satellite.UpdatedAtUtc = DateTime.UtcNow;
        satellite.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyDieselChargeResultDto>.Success(
            new LegacyDieselChargeResultDto(charge.Id, charge.Folio, charge.Status, breakdown, $"El registro {charge.Id} fue actualizado!."));
    }

    public async Task<Result<string>> DeleteLegacyDieselChargeAsync(int companyId, int chargeId, string user, CancellationToken ct = default)
    {
        var charge = await _dbContext.FuelCharges
            .FirstOrDefaultAsync(c => c.Id == chargeId && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (charge == null)
            return Result<string>.Failure("No se pudo eliminar el registro, por favor contacte a soporte.");

        if (charge.Status == FuelChargeStatus.DispersadoLiquidacion || !string.IsNullOrWhiteSpace(charge.SettlementFolio))
            return Result<string>.Failure("Carga relacionada a una liquidación. No es posible eliminar.");

        var year = charge.DispatchedAtUtc.Year;
        var month = charge.DispatchedAtUtc.Month;

        var periodClosed = await _dbContext.ErpAccountingPeriods.AnyAsync(p =>
                               p.CompanyId == companyId && p.FiscalYear == year && p.PeriodMonth == month && p.IsClosed && !p.IsDeleted, ct)
                           || await _dbContext.AccountingFiscalPeriods.AnyAsync(p =>
                               p.CompanyId == companyId && p.FiscalYear == year && p.FiscalMonth == month && p.PeriodStatus == "CERRADO" && !p.IsDeleted, ct);

        if (periodClosed)
            return Result<string>.Failure("Carga con póliza en un periodo cerrado. No es posible eliminar.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        charge.IsDeleted = true;
        charge.DeletedAtUtc = DateTime.UtcNow;
        charge.DeletedBy = performer;

        var satellite = await _dbContext.FuelChargeTaxAndUreaSatellites
            .FirstOrDefaultAsync(s => s.FuelChargeId == charge.Id && s.CompanyId == companyId && !s.IsDeleted, ct);

        if (satellite != null)
        {
            satellite.IsDeleted = true;
            satellite.DeletedAtUtc = DateTime.UtcNow;
            satellite.DeletedBy = performer;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Se eliminó el registro {chargeId}");
    }

    public async Task<Result<TripLogDieselChargesReportDto>> GetTripLogDieselChargesWithGpsAsync(
        int companyId,
        int? tripId,
        string? tripFolio,
        CancellationToken ct = default)
    {
        var query = _dbContext.FuelCharges
            .AsNoTracking()
            .Include(c => c.FuelVoucher)
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (tripId.HasValue && tripId.Value > 0 && !string.IsNullOrWhiteSpace(tripFolio))
            query = query.Where(c => c.TripId == tripId.Value || c.TripFolio == tripFolio);
        else if (tripId.HasValue && tripId.Value > 0)
            query = query.Where(c => c.TripId == tripId.Value);
        else if (!string.IsNullOrWhiteSpace(tripFolio))
            query = query.Where(c => c.TripFolio == tripFolio);

        var charges = await query.OrderBy(c => c.DispatchedAtUtc).ToListAsync(ct);
        var chargeDtos = charges.Select(MapChargeToDto).ToList();

        AssignmentOrder? order = null;
        if (tripId.HasValue && tripId.Value > 0)
        {
            order = await _dbContext.AssignmentOrders
                .AsNoTracking()
                .Include(o => o.Resources)
                .Include(o => o.Schedule)
                .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.Id == tripId.Value && !o.IsDeleted, ct);
        }
        else if (!string.IsNullOrWhiteSpace(tripFolio))
        {
            order = await _dbContext.AssignmentOrders
                .AsNoTracking()
                .Include(o => o.Resources)
                .Include(o => o.Schedule)
                .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.Folio == tripFolio && !o.IsDeleted, ct);
        }

        var unitId = order?.Resources?.UnitId ?? charges.FirstOrDefault()?.UnitId ?? 0;
        var unitCode = charges.FirstOrDefault()?.UnitCode ?? string.Empty;
        var windowStart = order?.Schedule?.ActualDeparture ?? order?.Schedule?.ScheduledDeparture ?? charges.FirstOrDefault()?.DispatchedAtUtc.AddDays(-1);
        var windowEnd = order?.Schedule?.ActualArrival ?? order?.Schedule?.ScheduledArrival ?? charges.LastOrDefault()?.DispatchedAtUtc.AddDays(1);

        var gpsFixes = unitId > 0
            ? await _dbContext.VehiclePositionFixes
                .AsNoTracking()
                .Include(f => f.EngineMetrics)
                .Where(f => f.CompanyId == companyId &&
                            f.UnitId == unitId &&
                            !f.IsDeleted &&
                            (!windowStart.HasValue || f.FixTimestampUtc >= windowStart.Value) &&
                            (!windowEnd.HasValue || f.FixTimestampUtc <= windowEnd.Value))
                .OrderBy(f => f.FixTimestampUtc)
                .ToListAsync(ct)
            : new List<VehiclePositionFix>();

        var firstFix = gpsFixes.FirstOrDefault();
        var lastFix = gpsFixes.LastOrDefault();
        var startOdo = firstFix?.EngineMetrics?.OdometerKm;
        var endOdo = lastFix?.EngineMetrics?.OdometerKm;
        var dist = (startOdo.HasValue && endOdo.HasValue && endOdo.Value >= startOdo.Value) ? endOdo.Value - startOdo.Value : 0d;

        var gpsSummary = new TripLogGpsFuelSummaryDto(
            TelemetryAvailable: gpsFixes.Count > 0,
            UnitId: unitId,
            UnitEconomicNumber: !string.IsNullOrWhiteSpace(unitCode) ? unitCode : (firstFix?.UnitEconomicNumber ?? string.Empty),
            StartUtc: firstFix?.FixTimestampUtc ?? windowStart,
            EndUtc: lastFix?.FixTimestampUtc ?? windowEnd,
            StartOdometerKm: startOdo,
            EndOdometerKm: endOdo,
            DistanceKm: dist,
            TotalLitersDispatched: charges.Sum(c => c.LitersCharged));

        return Result<TripLogDieselChargesReportDto>.Success(new TripLogDieselChargesReportDto(tripId, tripFolio, chargeDtos, gpsSummary));
    }

    private async Task<decimal> ResolveIepsFactorAsync(
        int companyId,
        DateTime referenceDate,
        string fuelType,
        decimal requestedFactor,
        CancellationToken ct)
    {
        if (requestedFactor > 0m)
            return requestedFactor;

        var param = await _dbContext.TaxFuelIepsCostParameters
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId &&
                        !p.IsDeleted &&
                        p.EffectiveStartDateUtc <= referenceDate &&
                        p.EffectiveEndDateUtc >= referenceDate &&
                        (string.IsNullOrEmpty(fuelType) || p.FuelTypeDescription.ToLower().Contains(fuelType.ToLower())))
            .OrderByDescending(p => p.EffectiveStartDateUtc)
            .FirstOrDefaultAsync(ct);

        if (param == null)
            return 0m;

        return param.IncentiveAmountPerLiter > 0m ? param.IncentiveAmountPerLiter : param.QuotaAmountPerLiter;
    }

    private static bool HasSupplierOrWarehouse(SaveLegacyDieselChargeRequest r) =>
        (r.DieselSupplierId.HasValue && r.DieselSupplierId.Value > 0) ||
        (r.DieselWarehouseId.HasValue && r.DieselWarehouseId.Value > 0) ||
        (r.UreaSupplierId.HasValue && r.UreaSupplierId.Value > 0) ||
        (r.UreaWarehouseId.HasValue && r.UreaWarehouseId.Value > 0);

    private static FuelTaxBreakdownResultDto ComputeLegacyTaxBreakdown(FuelTaxBreakdownInputDto input, decimal resolvedFactor)
    {
        var tasaIva = Math.Max(0m, input.IvaPercentage) / 100m;
        var appliedFactor = input.SplitIeps ? Math.Max(0m, resolvedFactor) : 0m;
        var ieps = Math.Round(input.Liters * appliedFactor, 4);

        decimal baseIva, subtotal, iva, total, unitPrice = input.UnitPrice;

        if (!input.PricesIncludeTax)
        {
            if (input.NetTotalOverride.HasValue && input.NetTotalOverride.Value > 0m && input.Liters > 0m)
            {
                total = Math.Round(input.NetTotalOverride.Value, 4);
                baseIva = Math.Round((total - ieps) / (1m + tasaIva), 4);
                iva = Math.Round(baseIva * tasaIva, 4);
                subtotal = Math.Round(baseIva + ieps, 4);
                unitPrice = Math.Round(subtotal / input.Liters, 4);
            }
            else
            {
                baseIva = Math.Round(input.Liters * input.UnitPrice, 4);
                subtotal = Math.Round(baseIva + ieps, 4);
                iva = Math.Round(baseIva * tasaIva, 4);
                total = Math.Round(baseIva + iva + ieps, 4);
            }
        }
        else
        {
            total = Math.Round(input.UnitPrice * input.Liters, 4);
            baseIva = Math.Round((total - ieps) / (1m + tasaIva), 4);
            iva = Math.Round(baseIva * tasaIva, 4);
            subtotal = Math.Round(ieps + baseIva, 4);
        }

        var ureaSub = Math.Round(input.UreaLiters * input.UreaUnitPrice, 4);
        var ureaIva = Math.Round(ureaSub * tasaIva, 4);
        var ureaTotal = Math.Round(ureaSub + ureaIva, 4);

        return new FuelTaxBreakdownResultDto(
            BaseIvaAmount: baseIva,
            SubtotalAmount: subtotal,
            IepsFactorApplied: Math.Round(appliedFactor, 6),
            IepsAmount: ieps,
            IvaAmount: iva,
            TotalAmount: total,
            ResolvedUnitPrice: Math.Round(unitPrice, 4),
            GalDiesel: Math.Round(input.Liters / LitersPerGallon, 4),
            UreaSubtotal: ureaSub,
            UreaIva: ureaIva,
            UreaIeps: 0m,
            UreaTotal: ureaTotal,
            GalUrea: Math.Round(input.UreaLiters / LitersPerGallon, 4),
            TankDifferenceLiters: Math.Abs(input.TankLiters - input.Liters));
    }
}
