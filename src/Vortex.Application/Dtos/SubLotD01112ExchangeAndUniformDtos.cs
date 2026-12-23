using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TrailerExchangeUnitCatalogDto(
    int Id,
    int CompanyId,
    string UnitTypeName,
    int AxleCount,
    string ExchangeCategory,
    string Status,
    string? Notes);

public record SaveTrailerExchangeUnitCatalogRequest(
    int Id,
    int CompanyId,
    string UnitTypeName,
    int AxleCount,
    string ExchangeCategory,
    string? Notes = null,
    string? User = null);

public record UniformSizeConfigurationItemDto(
    int Id,
    int CompanyId,
    string GarmentCategory,
    string SizeCode,
    string SizeLabel,
    int SortOrder,
    bool IsActive,
    string? Remarks);

public record UniformSizePolicySummaryDto(
    int CompanyId,
    string PolicyName,
    int DefaultIssuanceCycleMonths,
    int AnnualShoeQuota,
    string MinimumReflectiveVestClass,
    bool IncludesReeferColdJacketByDefault,
    IReadOnlyList<UniformSizeConfigurationItemDto> Sizes);

public record SaveUniformSizeConfigurationRequest(
    int Id,
    int CompanyId,
    string GarmentCategory,
    string SizeCode,
    string SizeLabel,
    int SortOrder = 1,
    bool IsActive = true,
    string? Remarks = null,
    string? User = null);
