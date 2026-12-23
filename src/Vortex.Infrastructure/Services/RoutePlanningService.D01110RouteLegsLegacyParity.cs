using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService
{
    private const decimal KmToMilesFactor = 0.621371m;

    private static readonly Dictionary<string, int> SctAxleLookup = new(StringComparer.OrdinalIgnoreCase)
    {
        ["C2"] = 2,
        ["C3"] = 3,
        ["T2S1"] = 3,
        ["T2S2"] = 4,
        ["T2S3"] = 5,
        ["T3S1"] = 4,
        ["T3S2"] = 5,
        ["T3S3"] = 6,
        ["T2S1R2"] = 5,
        ["T2S1R3"] = 6,
        ["T3S1R2"] = 6,
        ["T3S2R2"] = 7,
        ["T3S2R3"] = 8,
        ["T3S2R4"] = 9,
        ["T3S3S2"] = 8
    };

    public async Task<Result<RouteLegCompleteLegacyDto>> GetRouteLegCompleteLegacyByIdAsync(
        int companyId,
        int legId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RouteLegCompleteLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var leg = await _context.RouteLegs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == legId && !l.IsDeleted, ct);

        if (leg is null)
            return Result<RouteLegCompleteLegacyDto>.Failure("Tramo no encontrado.", "NOT_FOUND");

        var ext = await _context.RouteLegLegacyExtensions
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.RouteLegId == legId && !e.IsDeleted, ct);

        var payRateRows = await _context.RouteLegOperatorPayRates
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && p.RouteLegId == legId && !p.IsDeleted && p.Status == "ACTIVO")
            .OrderBy(p => p.Id)
            .ToListAsync(ct);
        var payRates = payRateRows.Select(MapOperatorPayRateDto).ToList();

        var tollRows = await _context.RouteLegTollBoothLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && t.RouteLegId == legId && !t.IsDeleted && t.Status == "ACTIVO")
            .OrderBy(t => t.SequenceOrder).ThenBy(t => t.Id)
            .ToListAsync(ct);
        var tolls = tollRows.Select(MapTollBoothDto).ToList();

        return Result<RouteLegCompleteLegacyDto>.Success(BuildCompleteLegDto(leg, ext, payRates, tolls));
    }

    public async Task<Result<RouteLegCompleteLegacyDto>> SaveRouteLegCompleteLegacyAsync(
        int companyId,
        SaveRouteLegCompleteLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RouteLegCompleteLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (request.DistanceKm <= 0m)
            return Result<RouteLegCompleteLegacyDto>.Failure("Debe capturar la cantidad de kilómetros.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.OriginLocationName) || string.IsNullOrWhiteSpace(request.DestinationLocationName))
            return Result<RouteLegCompleteLegacyDto>.Failure("Localidad origen y destino son requeridas.", "VALIDATION_ERROR");

        if (request.EnforceCompleteValidations)
        {
            if (string.IsNullOrWhiteSpace(request.VehicleAssetType))
                return Result<RouteLegCompleteLegacyDto>.Failure("Selecciona el Tipo de Activo.", "VALIDATION_ERROR");
            if (string.IsNullOrWhiteSpace(request.SctConfigurationCode))
                return Result<RouteLegCompleteLegacyDto>.Failure("Selecciona una Configuración SCT.", "VALIDATION_ERROR");
            if (string.IsNullOrWhiteSpace(request.RouteStrategyType))
                return Result<RouteLegCompleteLegacyDto>.Failure("Selecciona un Tipo de Ruta.", "VALIDATION_ERROR");
            if (request.FuelYieldParam <= 0m || request.FuelCostPerLiter <= 0m || request.ExchangeRate <= 0m || request.DriverPayRateAmount <= 0m)
                return Result<RouteLegCompleteLegacyDto>.Failure("Rendimiento, costo de combustible, tipo de cambio y monto de pago al operador deben ser mayores a 0.", "VALIDATION_ERROR");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        decimal roundedKm = Math.Round(request.DistanceKm, 2, MidpointRounding.AwayFromZero);
        decimal computedMiles = Math.Round(roundedKm * KmToMilesFactor, 2, MidpointRounding.AwayFromZero);
        int axles = ResolveSctAxleCount(request.SctConfigurationCode);

        RouteLeg? leg;
        if (request.Id > 0)
        {
            leg = await _context.RouteLegs
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == request.Id && !l.IsDeleted, ct);

            if (leg is null)
                return Result<RouteLegCompleteLegacyDto>.Failure("Tramo no encontrado.", "NOT_FOUND");

            bool usedInLogs = await _context.RouteLegExecutionLogs
                .AsNoTracking()
                .IgnoreQueryFilters()
                .AnyAsync(log => log.CompanyId == companyId && log.RouteLegId == leg.Id && !log.IsDeleted, ct);

            if (usedInLogs)
            {
                return Result<RouteLegCompleteLegacyDto>.Failure(
                    $"No se puede modificar el tramo. El tramo {leg.Id} está relacionado a una o varias bitácoras.",
                    "CONFLICT");
            }

            leg.OriginLocationId = request.OriginLocationId;
            leg.OriginLocationName = request.OriginLocationName.Trim();
            leg.DestinationLocationId = request.DestinationLocationId;
            leg.DestinationLocationName = request.DestinationLocationName.Trim();
            leg.LegCode = string.IsNullOrWhiteSpace(request.LegCode) ? leg.LegCode : request.LegCode.Trim();
            leg.LegName = string.IsNullOrWhiteSpace(request.LegName)
                ? $"{leg.OriginLocationName} - {leg.DestinationLocationName}"
                : request.LegName.Trim();
            leg.DistanceKm = roundedKm;
            leg.StandardTimeMinutes = request.StandardTimeMinutes > 0 ? request.StandardTimeMinutes : (int)Math.Round(request.TransitTimeHours * 60m);
            leg.FullTimeMinutes = request.FullTimeMinutes > 0 ? request.FullTimeMinutes : leg.StandardTimeMinutes;
            leg.SingleFuelEfficiencyKmpl = request.SingleFuelEfficiencyKmpl;
            leg.FullFuelEfficiencyKmpl = request.FullFuelEfficiencyKmpl;
            leg.RoadType = request.IsTollFreeLeg ? "Libre" : "Cuota";
            leg.IsCriticalLeg = request.IsCriticalRoute;
            leg.IsAuthorized = request.IsAuthorized;
            leg.UpdatedBy = actor;
            leg.UpdatedAtUtc = now;
        }
        else
        {
            var legCode = string.IsNullOrWhiteSpace(request.LegCode)
                ? $"TRM-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}"
                : request.LegCode.Trim();
            var legName = string.IsNullOrWhiteSpace(request.LegName)
                ? $"{request.OriginLocationName.Trim()} - {request.DestinationLocationName.Trim()}"
                : request.LegName.Trim();

            leg = new RouteLeg
            {
                CompanyId = companyId,
                LegCode = legCode,
                LegName = legName,
                OriginLocationId = request.OriginLocationId,
                OriginLocationName = request.OriginLocationName.Trim(),
                DestinationLocationId = request.DestinationLocationId,
                DestinationLocationName = request.DestinationLocationName.Trim(),
                DistanceKm = roundedKm,
                StandardTimeMinutes = request.StandardTimeMinutes > 0 ? request.StandardTimeMinutes : (int)Math.Round(request.TransitTimeHours * 60m),
                FullTimeMinutes = request.FullTimeMinutes > 0 ? request.FullTimeMinutes : (int)Math.Round(request.TransitTimeHours * 60m),
                SingleFuelEfficiencyKmpl = request.SingleFuelEfficiencyKmpl,
                FullFuelEfficiencyKmpl = request.FullFuelEfficiencyKmpl,
                RoadType = request.IsTollFreeLeg ? "Libre" : "Cuota",
                IsCriticalLeg = request.IsCriticalRoute,
                IsAuthorized = request.IsAuthorized,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.RouteLegs.Add(leg);
            await _context.SaveChangesAsync(ct);
        }

        var ext = await _context.RouteLegLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.RouteLegId == leg.Id && !e.IsDeleted, ct);

        if (ext is null)
        {
            ext = new RouteLegLegacyExtension
            {
                CompanyId = companyId,
                RouteLegId = leg.Id,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.RouteLegLegacyExtensions.Add(ext);
        }

        ext.GroupName = string.IsNullOrWhiteSpace(request.GroupName) ? null : request.GroupName.Trim();
        ext.RouteStrategyType = string.IsNullOrWhiteSpace(request.RouteStrategyType) ? "practical" : request.RouteStrategyType.Trim().ToLowerInvariant();
        ext.VehicleAssetType = request.VehicleAssetType?.Trim();
        ext.SctConfigurationCode = request.SctConfigurationCode?.Trim().ToUpperInvariant();
        ext.SctAxleCount = axles;
        ext.DistanceMiles = computedMiles;
        ext.TransitTimeHours = request.TransitTimeHours;
        ext.MovementType = string.IsNullOrWhiteSpace(request.MovementType) ? "CARGADO" : request.MovementType.Trim().ToUpperInvariant();
        ext.OperatorCostCategoryId = request.OperatorCostCategoryId;
        ext.DriverPayType = string.IsNullOrWhiteSpace(request.DriverPayType) ? "POR_KILOMETRO" : request.DriverPayType.Trim().ToUpperInvariant();
        ext.DriverPayRateAmount = request.DriverPayRateAmount;
        ext.DriverPayCurrency = string.IsNullOrWhiteSpace(request.DriverPayCurrency) ? "MXN" : request.DriverPayCurrency.Trim().ToUpperInvariant();
        ext.FuelYieldParam = request.FuelYieldParam;
        ext.CityFuelYieldParam = request.CityFuelYieldParam;
        ext.HighwayFuelYieldParam = request.HighwayFuelYieldParam;
        ext.FuelCostPerLiter = request.FuelCostPerLiter;
        ext.ExchangeRate = request.ExchangeRate > 0m ? request.ExchangeRate : 1m;
        ext.OriginLatitude = request.OriginLatitude;
        ext.OriginLongitude = request.OriginLongitude;
        ext.DestinationLatitude = request.DestinationLatitude;
        ext.DestinationLongitude = request.DestinationLongitude;
        ext.SatProductServiceCode = request.SatProductServiceCode?.Trim();
        ext.ContainsHazardousMaterial = request.ContainsHazardousMaterial;
        ext.IsReeferRequired = request.IsReeferRequired;
        ext.IsReturnLeg = request.IsReturnLeg;
        ext.IsCriticalRoute = request.IsCriticalRoute;
        ext.IsTollFreeLeg = request.IsTollFreeLeg;
        ext.IsAuthorized = request.IsAuthorized;
        ext.GeneratedFromCompleteScreen = request.EnforceCompleteValidations;
        ext.EncodedPolyline = request.EncodedPolyline;
        ext.WaypointsJson = request.WaypointsJson;
        ext.Notes = request.Notes?.Trim();
        ext.Status = "ACTIVO";
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = now;

        await _context.SaveChangesAsync(ct);
        return await GetRouteLegCompleteLegacyByIdAsync(companyId, leg.Id, ct);
    }

    public async Task<Result<string>> DeleteRouteLegSafeLegacyAsync(
        int companyId,
        int legId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var leg = await _context.RouteLegs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == legId && !l.IsDeleted, ct);

        if (leg is null)
            return Result<string>.Failure("Tramo no encontrado.", "NOT_FOUND");

        var execLogId = await _context.RouteLegExecutionLogs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && x.RouteLegId == legId && !x.IsDeleted)
            .Select(x => (int?)x.TripAssignmentId)
            .FirstOrDefaultAsync(ct);

        if (execLogId.HasValue)
            return Result<string>.Failure($"La bitacora ID: {execLogId.Value} esta usando el tramo. No se puede Eliminar si el tramo esta en uso", "CONFLICT");

        var routeSegmentUse = await _context.MasterRouteSegmentLegacyLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && x.SegmentId == legId && !x.IsDeleted)
            .Select(x => (int?)x.MasterRouteId)
            .FirstOrDefaultAsync(ct);

        if (routeSegmentUse.HasValue)
            return Result<string>.Failure($"El pedido/ruta ID: {routeSegmentUse.Value} esta usando el tramo. No se puede Eliminar si el tramo esta en uso", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        leg.IsDeleted = true;
        leg.DeletedBy = actor;
        leg.DeletedAtUtc = now;

        var ext = await _context.RouteLegLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.RouteLegId == legId && !e.IsDeleted, ct);
        if (ext is not null)
        {
            ext.Status = "ELIMINADO";
            ext.IsDeleted = true;
            ext.DeletedBy = actor;
            ext.DeletedAtUtc = now;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tramo Eliminado Correctamente.");
    }
}
