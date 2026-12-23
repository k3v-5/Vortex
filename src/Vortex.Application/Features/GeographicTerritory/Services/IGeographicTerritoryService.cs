using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeographicTerritory.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.GeographicTerritory.Services;

public interface IGeographicTerritoryService
{
    Task<Result<GeographicKpisDto>> GetKpisAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CountryDto>>> GetCountriesAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<CountryDto>> CreateCountryAsync(int companyId, CreateCountryRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<StateProvinceDto>>> GetStatesAsync(int companyId, int? countryId = null, string? filter = null, CancellationToken ct = default);
    Task<Result<StateProvinceDto>> CreateStateAsync(int companyId, CreateStateProvinceRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<MunicipalityDto>>> GetMunicipalitiesAsync(int companyId, int? stateId = null, string? filter = null, CancellationToken ct = default);
    Task<Result<MunicipalityDto>> CreateMunicipalityAsync(int companyId, CreateMunicipalityRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PostalCodeSettlementDto>>> GetSettlementsAsync(int companyId, string? postalCode = null, string? filter = null, CancellationToken ct = default);
    Task<Result<PostalCodeSettlementDto>> CreateSettlementAsync(int companyId, CreatePostalCodeSettlementRequest request, CancellationToken ct = default);
    Task<Result<PostalCodeLookupResultDto>> LookupPostalCodeAsync(int companyId, string postalCode, CancellationToken ct = default);

    Task<Result<IReadOnlyList<GeographicCoordinatesDto>>> GetCoordinatesAsync(int companyId, string? entityType = null, string? filter = null, CancellationToken ct = default);
    Task<Result<GeographicCoordinatesDto>> CreateCoordinatesAsync(int companyId, RegisterCoordinatesRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<LogisticsCorridorDto>>> GetCorridorsAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<LogisticsCorridorDto>> CreateCorridorAsync(int companyId, CreateLogisticsCorridorRequest request, CancellationToken ct = default);
    Task<Result<LogisticsCorridorDto>> SwitchCorridorAsync(int companyId, SwitchCorridorRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<SoilTerrainTypeDto>>> GetSoilTypesAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<SoilTerrainTypeDto>> CreateSoilTypeAsync(int companyId, CreateSoilTerrainTypeRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<GeographicAddressDto>>> GetAddressesAsync(int companyId, string? targetEntity = null, string? filter = null, CancellationToken ct = default);
    Task<Result<GeographicAddressDto>> CreateAddressAsync(int companyId, CreateGeographicAddressRequest request, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.LegacyStateDto>> SaveLegacyStateAsync(Vortex.Application.Dtos.LegacyStateSaveRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteLegacyStateAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyStateDto>> GetLegacyStateByIdAsync(int id, int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LegacyStateOptionDto>>> GetLegacyStateOptionsAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyMunicipalityDto>> SaveLegacyMunicipalityAsync(Vortex.Application.Dtos.SaveLegacyMunicipalityRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyMunicipalityDto>> GetLegacyMunicipalityByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyMunicipalityAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<string>>> GetContinentsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyCountryDto>> GetCountryByIdLegacyAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyCountryDto>> SaveCountryLegacyAsync(Vortex.Application.Dtos.SaveLegacyCountryRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCountryLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SoilTypeLegacyDto>>> ListSoilTypesLegacyAsync(int companyId, string? filtro = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SoilTypeLegacyDto>> GetSoilTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SoilTypeLegacyDto>> SaveSoilTypeLegacyAsync(int companyId, Vortex.Application.Dtos.SaveSoilTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteSoilTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
