using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FleetMaster.Dtos;

public sealed record TrafficMasterItemWave03Dto(
    int OrderId,
    string Folio,
    string CustomerName,
    string Origin,
    string Destination,
    string TractorCode,
    string DriverFullName,
    DateTime OrderDateUtc,
    decimal TotalAmount,
    string Status);

public sealed record TrafficMasterReportWave03Dto(
    int CompanyId,
    string GroupBy,
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<TrafficMasterItemWave03Dto> Items);

public sealed record UnitsMasterItemWave03Dto(
    int UnitId,
    string EconomicNumber,
    string Vin,
    string Plate,
    string Brand,
    int ModelYear,
    string UnitType,
    string Status,
    string? CivilInsuranceCompany,
    DateTime? CivilPolicyExpiryDate);

public sealed record UnitsMasterReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<UnitsMasterItemWave03Dto> Items);

public sealed record ExportUnitsMasterWave03Request(
    List<int> UnitIds,
    string? PerformedBy = null);

public sealed record ExportUnitsMasterWave03Response(
    int ExportedCount,
    string ExportToken);

public sealed record TripsGenericItemWave03Dto(
    int AssignmentId,
    string Serie,
    string Folio,
    string TripType,
    string? Origin,
    string? Destination,
    decimal TotalDistanceKm,
    decimal FreightRevenue,
    decimal TotalOperatingCost,
    string Status);

public sealed record TripsGenericReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalRevenue,
    IReadOnlyList<TripsGenericItemWave03Dto> Items);

public sealed record TripWithoutRateItemWave03Dto(
    int OrderId,
    string Folio,
    string CustomerName,
    string Origin,
    string Destination,
    DateTime OrderDateUtc,
    decimal FreightRateAmount,
    string Notes,
    string Status);

public sealed record TripsWithoutRateReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<TripWithoutRateItemWave03Dto> Items);

public sealed record UpdateTripControlDeskStatusWave03Request(
    int OrderId,
    string BillingStatus,
    string? Notes = null,
    string? PerformedBy = null);

public sealed record UpdateTripControlDeskStatusWave03Response(
    int OrderId,
    string Folio,
    string BillingStatus,
    string Message);

public sealed record VinBillingItemWave03Dto(
    int RecordId,
    string CorridorType,
    string ClienteFactura,
    string FolioBitacora,
    string Vin,
    decimal Importe,
    string Moneda,
    decimal KmCliente,
    DateTime FechaOrdenUtc);

public sealed record VinsBillingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalAmount,
    IReadOnlyList<VinBillingItemWave03Dto> Items);

public sealed record BusinessUnitsSummaryItemWave03Dto(
    string UnitType,
    int TotalUnits,
    int ActiveUnits,
    int InMaintenanceUnits);

public sealed record BusinessUnitsSummaryReportWave03Dto(
    int CompanyId,
    int TotalUnits,
    IReadOnlyList<BusinessUnitsSummaryItemWave03Dto> Items);

public sealed record SerialNumberTrackingItemWave03Dto(
    string SourceType,
    string Identifier,
    string UnitCodeOrClient,
    string Description,
    string Status);

public sealed record SerialNumberTrackingReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<SerialNumberTrackingItemWave03Dto> Items);

public sealed record OwnerGeneratedTripItemWave03Dto(
    int RecordId,
    int OrderId,
    string UnitNumber,
    string? CartaPorteFolio,
    string? AssignmentFolio,
    DateTime? TripStartDateUtc,
    string OrderStatus);

public sealed record OwnerGeneratedTripsReportWave03Dto(
    int CompanyId,
    int TotalCount,
    IReadOnlyList<OwnerGeneratedTripItemWave03Dto> Items);

public sealed record CancelOwnerGeneratedTripWave03Response(
    int RecordId,
    string Status,
    string Message);

public sealed record UnitInsuranceMonitorItemWave03Dto(
    int PolicyId,
    int UnitId,
    string UnitNumber,
    string InsuranceCompanyName,
    string PolicyNumber,
    string CoverageType,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal InsuredAmount,
    string PolicyStatus,
    bool IsExpired);

public sealed record UnitInsurancesMonitorReportWave03Dto(
    int CompanyId,
    int TotalCount,
    int ExpiredCount,
    IReadOnlyList<UnitInsuranceMonitorItemWave03Dto> Items);
