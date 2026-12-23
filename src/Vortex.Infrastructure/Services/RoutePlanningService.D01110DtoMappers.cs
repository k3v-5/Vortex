using System;
using System.Collections.Generic;
using System.Linq;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RoutePlanningService
{
    private static RouteLegCompleteLegacyDto BuildCompleteLegDto(
        RouteLeg leg,
        RouteLegLegacyExtension? ext,
        IReadOnlyList<RouteLegOperatorPayRateLegacyDto> payRates,
        IReadOnlyList<RouteLegTollBoothLegacyDto> tolls)
    {
        decimal distanceMiles = ext?.DistanceMiles ?? Math.Round(leg.DistanceKm * KmToMilesFactor, 2, MidpointRounding.AwayFromZero);
        var summary = new RouteLegTollAxleSummaryDto(
            tolls.Count,
            tolls.Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 2).Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 3).Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 4).Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 5).Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 6).Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 7).Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 8).Sum(t => t.EffectiveCost),
            tolls.Where(t => t.AxleCount == 9).Sum(t => t.EffectiveCost));

        return new RouteLegCompleteLegacyDto(
            leg.Id,
            leg.CompanyId,
            leg.LegCode,
            leg.LegName,
            leg.OriginLocationId,
            leg.OriginLocationName,
            leg.DestinationLocationId,
            leg.DestinationLocationName,
            leg.DistanceKm,
            distanceMiles,
            ext?.TransitTimeHours ?? 0m,
            leg.StandardTimeMinutes,
            leg.FullTimeMinutes,
            leg.SingleFuelEfficiencyKmpl,
            leg.FullFuelEfficiencyKmpl,
            ext?.GroupName,
            ext?.RouteStrategyType ?? "practical",
            ext?.VehicleAssetType,
            ext?.SctConfigurationCode,
            ext?.SctAxleCount ?? 0,
            ext?.MovementType ?? "CARGADO",
            ext?.OperatorCostCategoryId,
            ext?.DriverPayType ?? "POR_KILOMETRO",
            ext?.DriverPayRateAmount ?? 0m,
            ext?.DriverPayCurrency ?? "MXN",
            ext?.FuelYieldParam ?? 0m,
            ext?.CityFuelYieldParam ?? 0m,
            ext?.HighwayFuelYieldParam ?? 0m,
            ext?.FuelCostPerLiter ?? 0m,
            ext?.ExchangeRate ?? 1m,
            ext?.OriginLatitude ?? 0m,
            ext?.OriginLongitude ?? 0m,
            ext?.DestinationLatitude ?? 0m,
            ext?.DestinationLongitude ?? 0m,
            ext?.SatProductServiceCode,
            ext?.ContainsHazardousMaterial ?? false,
            ext?.IsReeferRequired ?? false,
            ext?.IsReturnLeg ?? false,
            ext?.IsCriticalRoute ?? leg.IsCriticalLeg,
            ext?.IsTollFreeLeg ?? string.Equals(leg.RoadType, "Libre", StringComparison.OrdinalIgnoreCase),
            ext?.IsAuthorized ?? leg.IsAuthorized,
            ext?.GeneratedFromCompleteScreen ?? false,
            ext?.SourceClonedLegId,
            ext?.Notes,
            ext?.Status ?? "ACTIVO",
            tolls.Count,
            payRates,
            tolls,
            summary);
    }

    private static RouteLegOperatorPayRateLegacyDto MapOperatorPayRateDto(RouteLegOperatorPayRate p) =>
        new(p.Id, p.CompanyId, p.RouteLegId, p.SubWorkerTypeId, p.SubWorkerTypeName, p.OperatorLicenseType,
            p.UnitSubType, p.MovementType, p.LegMovementType, p.MovementClassificationId, p.CustomerId,
            p.PaymentAmount, p.PaymentPercentage, p.FreightRate, p.Status);

    private static RouteLegTollBoothLegacyDto MapTollBoothDto(RouteLegTollBoothLink t)
    {
        decimal effective = t.TagOrAgreedCost > 0m ? t.TagOrAgreedCost : t.CashCost;
        return new RouteLegTollBoothLegacyDto(
            t.Id,
            t.CompanyId,
            t.RouteLegId,
            t.TollBoothCatalogId,
            t.BoothName,
            t.HighwayName,
            t.StateName,
            t.CountryCode,
            t.AxleCount,
            t.TagOrAgreedCost,
            t.CashCost,
            effective,
            t.TagOrAgreedCost <= 0m,
            t.IsAgreed,
            t.SequenceOrder,
            t.RoutingProvider,
            t.Status);
    }
}
