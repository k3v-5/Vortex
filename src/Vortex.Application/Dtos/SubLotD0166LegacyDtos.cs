using System;

namespace Vortex.Application.Dtos;

public record ValidateLocalityNameLegacyRequest(
    int LocalityId,
    string Name
);

public record ValidateLocalityNameLegacyResponse(
    bool IsAvailable,
    string Message
);

public record GeographicLocalityLegacyDto(
    int Id,
    int CompanyId,
    string LocalityName,
    string? Street,
    int? StateId,
    string? StateName,
    int? MunicipalityId,
    string? MunicipalityName,
    string? Neighborhood,
    int CountryId,
    string? CountryName,
    string PostalCode,
    string? LocalityCode,
    bool BorderCrossing,
    int? ReturnBaseId,
    decimal? Latitude,
    decimal? Longitude
);

public record SaveGeographicLocalityLegacyRequest(
    int? Id,
    string LocalityName,
    string? Street,
    int? StateId,
    string? StateName,
    int? MunicipalityId,
    string? MunicipalityName,
    string? Neighborhood,
    int CountryId,
    string PostalCode,
    string? LocalityCode,
    bool BorderCrossing,
    int? ReturnBaseId,
    decimal? Latitude,
    decimal? Longitude
);

public record LocalityPostalCodeItemDto(
    int Id,
    int CompanyId,
    int LocalityId,
    string PostalCode,
    int? MunicipalityId,
    string? MunicipalityName
);

public record SaveLocalityPostalCodeItemRequest(
    int LocalityId,
    string PostalCode,
    int? MunicipalityId,
    string? MunicipalityName
);

public record DeleteLocalityPostalCodeItemRequest(
    int LocalityId,
    string PostalCode,
    int? Id
);

public record LocalityMapViewerDto(
    int RouteContractId,
    int History,
    string UserName
);

public record MaintenanceCatalogLegacyDto(
    int Id,
    int CompanyId,
    string Name,
    string? Description,
    int? AccountingAccountId,
    string? AccountingAccountName
);

public record SaveMaintenanceCatalogLegacyRequest(
    int? Id,
    string Name,
    string? Description,
    int? AccountingAccountId,
    string? AccountingAccountName
);

public record TireBrandCatalogLegacyDto(
    int Id,
    int CompanyId,
    string BrandName,
    bool IsActive
);

public record SaveTireBrandCatalogLegacyRequest(
    int? Id,
    string BrandName
);
