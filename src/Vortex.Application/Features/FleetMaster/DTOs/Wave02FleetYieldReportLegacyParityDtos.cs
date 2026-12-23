using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FleetMaster.Dtos;

public sealed record FleetKmYieldItemWave02Dto(
    string UnitEconomicNumber,
    int LoadCount,
    int TripCount,
    decimal TotalKm,
    decimal TotalLiters,
    decimal TotalFuelSpend,
    decimal AverageKmPerLiter);

public sealed record FleetKmYieldReportWave02Dto(
    int CompanyId,
    int UnitCount,
    decimal TotalKm,
    decimal TotalLiters,
    decimal OverallKmPerLiter,
    IReadOnlyList<FleetKmYieldItemWave02Dto> Items);
