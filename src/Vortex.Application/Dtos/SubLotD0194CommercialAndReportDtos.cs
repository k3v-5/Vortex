using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record AccountExecutiveStretchOptionDto(int Id, string StretchName);

public sealed record AccountExecutiveRelationshipLegacyDto(
    int Id,
    int CompanyId,
    string ExecutiveCode,
    string ExecutiveName,
    int EmployeeId,
    int SystemUserId,
    string SystemUserName,
    int ClientBeneficiaryId,
    string ClientBusinessName,
    int? RouteStretchId,
    decimal AllowedHours,
    string Status,
    string? Message = null);

public sealed record SaveAccountExecutiveLegacyRequest(
    int Id,
    int? CompanyId,
    int EmployeeId,
    int SystemUserId,
    int ClientBeneficiaryId,
    int? RouteStretchId,
    decimal AllowedHours,
    string? ExecutiveName = null,
    string? ClientBusinessName = null,
    string? User = null);

public sealed record GenericReportDefinitionDto(
    int Id,
    int CompanyId,
    string Name,
    string ReportTitle,
    string ProcedureName,
    string ParametersList,
    string SumEndFields,
    string SumStartFields,
    string CountEndFields,
    bool SumRows,
    string ChartProcedureName,
    bool ClientReleased,
    bool IsAsync,
    string HideColumns,
    string Status,
    string? Message = null);

public sealed record SaveGenericReportLegacyRequest(
    int Id,
    int? CompanyId,
    string Name,
    string ReportTitle,
    string ProcedureName,
    string? ChartProcedureName = null,
    bool ClientReleased = false,
    bool IsAsync = false,
    string? User = null);

public sealed record UpdateGenericReportParamsRequest(
    int? CompanyId,
    string ParametersList,
    string SumEndFields,
    string SumStartFields,
    string CountEndFields = "",
    bool SumRows = false,
    string HideColumns = "",
    string? User = null);

public sealed record ProcedureMetadataPreviewDto(
    string ProcedureName,
    bool ExistsInCatalog,
    IReadOnlyList<string> DetectedParameters,
    string SummaryText);

public sealed record PlacementCatalogOptionDto(int Id, string Name);

public sealed record PlacementLookupsLegacyDto(
    int CompanyId,
    int? CustomerId,
    string? CustomerName,
    IReadOnlyList<PlacementCatalogOptionDto> Origins,
    IReadOnlyList<PlacementCatalogOptionDto> Destinations);

public sealed record PlacementUnitLookupLegacyDto(
    bool Found,
    int UnitId,
    string EconomicNumber,
    int OperatorId,
    string OperatorName);

public sealed record EquipmentPlacementLegacyDto(
    int Id,
    int CompanyId,
    string PlacementFolio,
    int CustomerId,
    string CustomerName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    int UnitId,
    string UnitCode,
    string TrailerCode,
    int OperatorId,
    string OperatorName,
    DateTime PlacementDateUtc,
    DateTime TargetLoadingDateUtc,
    decimal TariffAmount,
    string Currency,
    string Observations,
    string Status,
    string? Message = null);

public sealed record SaveEquipmentPlacementLegacyRequest(
    int Id,
    int? CompanyId,
    int CustomerId,
    string? CustomerName,
    int OriginLocationId,
    string? OriginLocationName,
    int DestinationLocationId,
    string? DestinationLocationName,
    int UnitId,
    string UnitCode,
    string? TrailerCode,
    int OperatorId,
    string? OperatorName,
    DateTime? PlacementDateUtc,
    DateTime? TargetLoadingDateUtc,
    decimal? TariffAmount,
    string? Currency,
    string? Observations,
    string? User = null);
