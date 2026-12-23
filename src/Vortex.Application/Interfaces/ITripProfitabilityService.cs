using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ITripProfitabilityService
{
    Task<Result<TripCostParametersDto>> GetCostParametersAsync(int companyId, CancellationToken ct = default);
    Task<Result<TripCostParametersDto>> UpdateCostParametersAsync(int companyId, SaveTripCostParametersDto dto, string user, CancellationToken ct = default);
    
    Task<Result<IReadOnlyList<TripCostMatrixDto>>> GetCostMatricesAsync(int companyId, CancellationToken ct = default);
    Task<Result<TripCostMatrixDto>> UpdateCostMatrixAsync(int companyId, SaveTripCostMatrixDto dto, string user, CancellationToken ct = default);
    Task<Result<bool>> DeleteCostMatrixAsync(int companyId, int id, string user, CancellationToken ct = default);
    
    Task<Result<IReadOnlyList<TripClosureTypeDto>>> GetClosureTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<TripClosureTypeDto>> UpdateClosureTypeAsync(int companyId, SaveTripClosureTypeDto dto, string user, CancellationToken ct = default);
    
    Task<Result<IReadOnlyList<TripProfitabilityAnalysisDto>>> GetPendingTariffTripsAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TripProfitabilityAnalysisDto>>> GetAllTripsProfitabilityAsync(int companyId, CancellationToken ct = default);
    Task<Result<TripProfitabilityAnalysisDto>> GetTripProfitabilityByIdAsync(int companyId, int id, CancellationToken ct = default);
    
    Task<Result<TripProfitabilityAnalysisDto>> CalculateAndRegisterTripProfitabilityAsync(int companyId, CalculateTripProfitabilityRequestDto request, string user, CancellationToken ct = default);
    Task<Result<TripProfitabilityAnalysisDto>> CreateTripClosureAsync(int companyId, RegisterTripClosureRequestDto request, string user, CancellationToken ct = default);
    Task<Result<TripProfitabilityAnalysisDto>> AuditTripFinancialsAsync(int companyId, AuditTripFinancialsRequestDto request, string user, CancellationToken ct = default);
    
    Task<Result<IReadOnlyList<TripHistoricalAuditLogDto>>> GetTripHistoricalLogsAsync(int companyId, string tripFolio, CancellationToken ct = default);
    Task<Result<TripCostsSummaryDto>> GetTripCostsSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<TripCostMatrixLegacyDto?>> GetTop1TripCostMatrixLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<TripCostMatrixLegacyDto>>> ListTripCostMatricesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<TripCostMatrixLegacyDto>> SaveTripCostMatrixLegacyAsync(int companyId, SaveTripCostMatrixLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTripCostMatrixLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<TripCostMatrixV2LegacyDto?>> GetTop1TripCostMatrixV2LegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<TripCostMatrixV2LegacyDto>>> ListTripCostMatricesV2LegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<TripCostMatrixV2LegacyDto>> GetTripCostMatrixV2ByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TripCostMatrixV2LegacyDto>> SaveTripCostMatrixV2LegacyAsync(int companyId, SaveTripCostMatrixV2LegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteTripCostMatrixV2LegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<TripCostParametersLegacyDto>> GetTripCostParametersLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<(string Message, TripCostParametersLegacyDto Data)>> SaveTripCostParametersLegacyAsync(int companyId, SaveTripCostParametersLegacyRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TripClosureTypeLegacyDto>>> ListClosureTypesLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);
    Task<Result<TripClosureTypeLegacyDto>> GetClosureTypeByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TripClosureTypeLegacyDto>> SaveClosureTypeLegacyAsync(int companyId, SaveTripClosureTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteClosureTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
