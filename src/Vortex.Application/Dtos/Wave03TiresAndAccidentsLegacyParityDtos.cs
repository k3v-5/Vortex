using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record TireTrafficLightItemWave03Dto(
    int TireId,
    string Folio,
    string EconomicNumber,
    string SerialNumber,
    string BrandName,
    decimal CurrentTreadDepthMm,
    decimal OriginalTreadDepthMm,
    string TrafficLightColor,
    string? CurrentUnitEconomicNumber,
    string Status);

public sealed record TiresTrafficLightReportWave03Dto(
    int CompanyId,
    int TotalCount,
    int RedCount,
    int YellowCount,
    int GreenCount,
    IReadOnlyList<TireTrafficLightItemWave03Dto> Items);

public sealed record RoadAccidentItemWave03Dto(
    int SiniestroId,
    string SiniestroFolio,
    string InsuranceReportNumber,
    string UnitEconomicNumber,
    string OperatorName,
    DateTime IncidentDateUtc,
    string HighwayLocationDescription,
    string SiniestroType,
    string SiniestroSeverity,
    bool HasInjuries);

public sealed record RoadAccidentsBrowserReportWave03Dto(
    int CompanyId,
    int TotalCount,
    int WithInjuriesCount,
    IReadOnlyList<RoadAccidentItemWave03Dto> Items);

public sealed record RoadAccidentDetailWave03Dto(
    int SiniestroId,
    string SiniestroFolio,
    string InsuranceReportNumber,
    string UnitEconomicNumber,
    string OperatorName,
    DateTime IncidentDateUtc,
    string HighwayLocationDescription,
    string SiniestroType,
    string SiniestroSeverity,
    bool HasInjuries,
    decimal TotalEstimatedLossAmount,
    decimal DeductiblePayableAmount,
    string? ResponsibilityVerdict,
    string? AdjusterFullName);
