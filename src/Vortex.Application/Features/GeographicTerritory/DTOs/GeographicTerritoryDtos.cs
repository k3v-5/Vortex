using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.GeographicTerritory.DTOs;

public record CountryDto(
    int Id,
    int CompanyId,
    string Code,
    string Iso2Code,
    string Name,
    string Continent,
    string PhonePrefix,
    string CurrencyCode,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateCountryRequest(
    string Code,
    string Iso2Code,
    string Name,
    string Continent,
    string PhonePrefix,
    string CurrencyCode
);

public record StateProvinceDto(
    int Id,
    int CompanyId,
    int CountryId,
    string CountryCode,
    string SatStateCode,
    string Name,
    string? NissanCode,
    string CapitalCity,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateStateProvinceRequest(
    int CountryId,
    string CountryCode,
    string SatStateCode,
    string Name,
    string? NissanCode,
    string CapitalCity
);

public record MunicipalityDto(
    int Id,
    int CompanyId,
    int StateProvinceId,
    string StateProvinceCode,
    string SatMunicipalityCode,
    string? InegiCode,
    string Name,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateMunicipalityRequest(
    int StateProvinceId,
    string StateProvinceCode,
    string SatMunicipalityCode,
    string? InegiCode,
    string Name
);

public record PostalCodeSettlementDto(
    int Id,
    int CompanyId,
    int MunicipalityId,
    string StateProvinceCode,
    string PostalCode,
    string SettlementName,
    string SettlementType,
    string ZoneType,
    string SatColoniaCode,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreatePostalCodeSettlementRequest(
    int MunicipalityId,
    string StateProvinceCode,
    string PostalCode,
    string SettlementName,
    string SettlementType,
    string ZoneType,
    string SatColoniaCode
);

public record GeographicCoordinatesDto(
    int Id,
    int CompanyId,
    string EntityType,
    string EntityReference,
    decimal Latitude,
    decimal Longitude,
    decimal? AltitudeMeters,
    string GeocodingSource,
    string? ReverseGeocodeAddress,
    int AccuracyRadiusMeters,
    bool IsVerified,
    DateTime? VerifiedAtUtc,
    string? VerifiedBy,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record RegisterCoordinatesRequest(
    string EntityType,
    string EntityReference,
    decimal Latitude,
    decimal Longitude,
    decimal? AltitudeMeters,
    string GeocodingSource,
    string? ReverseGeocodeAddress,
    int AccuracyRadiusMeters
);

public record LogisticsCorridorDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string OriginHub,
    string DestinationHub,
    string HighwayClassification,
    decimal DistanceKm,
    decimal EstimatedTollCostMxn,
    int MaxSpeedKmh,
    bool IsHazmatPermitted,
    bool AllowsDoubleArticulatedFull,
    bool RequiresExecutiveSwitchApproval,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateLogisticsCorridorRequest(
    string Code,
    string Name,
    string OriginHub,
    string DestinationHub,
    string HighwayClassification,
    decimal DistanceKm,
    decimal EstimatedTollCostMxn,
    int MaxSpeedKmh,
    bool IsHazmatPermitted,
    bool AllowsDoubleArticulatedFull,
    bool RequiresExecutiveSwitchApproval
);

public record SwitchCorridorRequest(
    int CorridorId,
    string Reason,
    string SupervisorAuthorizationNotes
);

public record SoilTerrainTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string TerrainCategory,
    decimal RollingResistanceFactor,
    decimal TireWearImpactFactor,
    bool RequiresAllTerrainTractor,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateSoilTerrainTypeRequest(
    string Code,
    string Description,
    string TerrainCategory,
    decimal RollingResistanceFactor,
    decimal TireWearImpactFactor,
    bool RequiresAllTerrainTractor
);

public record GeographicAddressDto(
    int Id,
    int CompanyId,
    string TargetEntity,
    int TargetEntityId,
    string Street,
    string ExteriorNumber,
    string? InteriorNumber,
    string PostalCode,
    string SettlementName,
    string MunicipalityName,
    string StateProvinceName,
    string CountryCode,
    decimal Latitude,
    decimal Longitude,
    string AddressType,
    string? DeliveryAccessNotes,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateGeographicAddressRequest(
    string TargetEntity,
    int TargetEntityId,
    string Street,
    string ExteriorNumber,
    string? InteriorNumber,
    string PostalCode,
    string SettlementName,
    string MunicipalityName,
    string StateProvinceName,
    string CountryCode,
    decimal Latitude,
    decimal Longitude,
    string AddressType,
    string? DeliveryAccessNotes
);

public record GeographicKpisDto(
    int TotalCountries,
    int TotalStates,
    int TotalMunicipalities,
    int TotalPostalCodes,
    int TotalActiveCorridors,
    int TotalGeocodedAddresses
);

public record PostalCodeLookupResultDto(
    string PostalCode,
    string StateProvinceCode,
    string StateProvinceName,
    string MunicipalityName,
    List<string> Settlements
);
