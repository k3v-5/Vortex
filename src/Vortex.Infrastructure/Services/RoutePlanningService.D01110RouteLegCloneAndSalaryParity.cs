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
    public Task<Result<RouteLegCompleteLegacyDto>> CloneRouteLegLegacyAsync(int companyId, int legId, string user, CancellationToken ct = default) =>
        DuplicateRouteLegInternalAsync(companyId, legId, swapDirection: false, user, ct);

    public Task<Result<RouteLegCompleteLegacyDto>> CreateReturnRouteLegLegacyAsync(int companyId, int legId, string user, CancellationToken ct = default) =>
        DuplicateRouteLegInternalAsync(companyId, legId, swapDirection: true, user, ct);

    public Task<Result<OperatorLegSalaryResultDto>> CalculateOperatorLegSalaryLegacyAsync(
        CalculateOperatorLegSalaryRequest request,
        CancellationToken ct = default)
    {
        if (request.DriverPayRateAmount < 0m || request.DistanceKm < 0m || request.DistanceMiles < 0m)
            return Task.FromResult(Result<OperatorLegSalaryResultDto>.Failure("Los montos y distancias no pueden ser negativos.", "VALIDATION_ERROR"));

        decimal fx = request.ExchangeRate > 0m ? request.ExchangeRate : 1m;
        var payType = (request.DriverPayType ?? "FIJO").Trim().ToUpperInvariant();
        decimal baseSalary = payType switch
        {
            "POR_KILOMETRO" or "KILOMETRO" or "KM" => request.DriverPayRateAmount * request.DistanceKm,
            "POR_MILLA" or "MILLA" or "MI" => request.DriverPayRateAmount * request.DistanceMiles,
            _ => request.DriverPayRateAmount
        };

        var currency = (request.DriverPayCurrency ?? "MXN").Trim().ToUpperInvariant();
        decimal mxn = currency == "USD"
            ? Math.Round(baseSalary * fx, 2, MidpointRounding.AwayFromZero)
            : Math.Round(baseSalary, 2, MidpointRounding.AwayFromZero);
        decimal usd = currency == "USD"
            ? Math.Round(baseSalary, 2, MidpointRounding.AwayFromZero)
            : Math.Round(fx > 0m ? baseSalary / fx : 0m, 2, MidpointRounding.AwayFromZero);

        return Task.FromResult(Result<OperatorLegSalaryResultDto>.Success(new OperatorLegSalaryResultDto(mxn, usd)));
    }

    private async Task<Result<RouteLegCompleteLegacyDto>> DuplicateRouteLegInternalAsync(
        int companyId,
        int sourceLegId,
        bool swapDirection,
        string user,
        CancellationToken ct)
    {
        if (companyId <= 0)
            return Result<RouteLegCompleteLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var source = await _context.RouteLegs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == sourceLegId && !l.IsDeleted, ct);

        if (source is null)
            return Result<RouteLegCompleteLegacyDto>.Failure("Tramo origen no encontrado.", "NOT_FOUND");

        var srcExt = await _context.RouteLegLegacyExtensions
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.RouteLegId == sourceLegId && !e.IsDeleted, ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var originId = swapDirection ? source.DestinationLocationId : source.OriginLocationId;
        var originName = swapDirection ? source.DestinationLocationName : source.OriginLocationName;
        var destId = swapDirection ? source.OriginLocationId : source.DestinationLocationId;
        var destName = swapDirection ? source.OriginLocationName : source.DestinationLocationName;
        var suffix = swapDirection ? "RET" : "CLN";

        var clonedLeg = new RouteLeg
        {
            CompanyId = companyId,
            LegCode = $"{source.LegCode}-{suffix}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
            LegName = $"{originName} - {destName}",
            OriginLocationId = originId,
            OriginLocationName = originName,
            DestinationLocationId = destId,
            DestinationLocationName = destName,
            DistanceKm = source.DistanceKm,
            StandardTimeMinutes = source.StandardTimeMinutes,
            FullTimeMinutes = source.FullTimeMinutes,
            SingleFuelEfficiencyKmpl = source.SingleFuelEfficiencyKmpl,
            FullFuelEfficiencyKmpl = source.FullFuelEfficiencyKmpl,
            RoadType = source.RoadType,
            IsCriticalLeg = source.IsCriticalLeg,
            IsAuthorized = true,
            CreatedBy = actor,
            CreatedAtUtc = now
        };
        _context.RouteLegs.Add(clonedLeg);
        await _context.SaveChangesAsync(ct);

        var clonedExt = new RouteLegLegacyExtension
        {
            CompanyId = companyId,
            RouteLegId = clonedLeg.Id,
            GroupName = srcExt?.GroupName,
            RouteStrategyType = srcExt?.RouteStrategyType ?? "practical",
            VehicleAssetType = srcExt?.VehicleAssetType,
            SctConfigurationCode = srcExt?.SctConfigurationCode,
            SctAxleCount = srcExt?.SctAxleCount ?? 0,
            DistanceMiles = srcExt?.DistanceMiles ?? Math.Round(source.DistanceKm * KmToMilesFactor, 2, MidpointRounding.AwayFromZero),
            TransitTimeHours = srcExt?.TransitTimeHours ?? 0m,
            MovementType = srcExt?.MovementType ?? "CARGADO",
            OperatorCostCategoryId = srcExt?.OperatorCostCategoryId,
            DriverPayType = srcExt?.DriverPayType ?? "POR_KILOMETRO",
            DriverPayRateAmount = srcExt?.DriverPayRateAmount ?? 0m,
            DriverPayCurrency = srcExt?.DriverPayCurrency ?? "MXN",
            FuelYieldParam = srcExt?.FuelYieldParam ?? 0m,
            CityFuelYieldParam = srcExt?.CityFuelYieldParam ?? 0m,
            HighwayFuelYieldParam = srcExt?.HighwayFuelYieldParam ?? 0m,
            FuelCostPerLiter = srcExt?.FuelCostPerLiter ?? 0m,
            ExchangeRate = srcExt?.ExchangeRate ?? 1m,
            OriginLatitude = swapDirection ? (srcExt?.DestinationLatitude ?? 0m) : (srcExt?.OriginLatitude ?? 0m),
            OriginLongitude = swapDirection ? (srcExt?.DestinationLongitude ?? 0m) : (srcExt?.OriginLongitude ?? 0m),
            DestinationLatitude = swapDirection ? (srcExt?.OriginLatitude ?? 0m) : (srcExt?.DestinationLatitude ?? 0m),
            DestinationLongitude = swapDirection ? (srcExt?.OriginLongitude ?? 0m) : (srcExt?.DestinationLongitude ?? 0m),
            SatProductServiceCode = srcExt?.SatProductServiceCode,
            ContainsHazardousMaterial = srcExt?.ContainsHazardousMaterial ?? false,
            IsReeferRequired = srcExt?.IsReeferRequired ?? false,
            IsReturnLeg = swapDirection || (srcExt?.IsReturnLeg ?? false),
            IsCriticalRoute = srcExt?.IsCriticalRoute ?? false,
            IsTollFreeLeg = srcExt?.IsTollFreeLeg ?? string.Equals(source.RoadType, "Libre", StringComparison.OrdinalIgnoreCase),
            IsAuthorized = true,
            GeneratedFromCompleteScreen = srcExt?.GeneratedFromCompleteScreen ?? false,
            SourceClonedLegId = source.Id,
            Notes = srcExt?.Notes,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = now
        };
        _context.RouteLegLegacyExtensions.Add(clonedExt);

        var srcTolls = await _context.RouteLegTollBoothLinks
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(t => t.CompanyId == companyId && t.RouteLegId == source.Id && !t.IsDeleted && t.Status == "ACTIVO")
            .OrderBy(t => t.SequenceOrder)
            .ToListAsync(ct);

        var orderedTolls = swapDirection ? srcTolls.AsEnumerable().Reverse().ToList() : srcTolls;
        int seq = 1;
        foreach (var toll in orderedTolls)
        {
            _context.RouteLegTollBoothLinks.Add(new RouteLegTollBoothLink
            {
                CompanyId = companyId,
                RouteLegId = clonedLeg.Id,
                TollBoothCatalogId = toll.TollBoothCatalogId,
                BoothName = toll.BoothName,
                HighwayName = toll.HighwayName,
                StateName = toll.StateName,
                CountryCode = toll.CountryCode,
                AxleCount = toll.AxleCount,
                TagOrAgreedCost = toll.TagOrAgreedCost,
                CashCost = toll.CashCost,
                UsesCashFallback = toll.UsesCashFallback,
                IsAgreed = toll.IsAgreed,
                SequenceOrder = seq++,
                RoutingProvider = toll.RoutingProvider,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = now
            });
        }

        await _context.SaveChangesAsync(ct);
        return await GetRouteLegCompleteLegacyByIdAsync(companyId, clonedLeg.Id, ct);
    }

    public static int ResolveSctAxleCount(string? sctConfigurationCode)
    {
        if (string.IsNullOrWhiteSpace(sctConfigurationCode))
            return 0;

        var normalized = sctConfigurationCode.Replace("-", string.Empty).Replace(" ", string.Empty).Trim();
        return SctAxleLookup.TryGetValue(normalized, out var axles) ? axles : 0;
    }
}
