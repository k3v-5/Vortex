using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ICargoInsuranceService
{

    Task<Result<CargoInsuranceDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<PagedResult<VehicleCargoInsurancePolicyDto>> GetPoliciesAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, CancellationToken ct = default);
    Task<Result<VehicleCargoInsurancePolicyDto>> GetPolicyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<VehicleCargoInsurancePolicyDto>> CreatePolicyAsync(CreateVehicleCargoInsurancePolicyDto dto, int companyId, string user, CancellationToken ct = default);

    Task<PagedResult<AccidentSiniestroRecordDto>> GetSiniestrosAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, CancellationToken ct = default);
    Task<Result<AccidentSiniestroRecordDto>> GetSiniestroByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<AccidentSiniestroRecordDto>> CreateSiniestroAsync(CreateAccidentSiniestroRecordDto dto, int companyId, string user, CancellationToken ct = default);

    Task<Result<SiniestroAdjusterAssessmentDto>> CreateAdjusterAssessmentAsync(RegisterAdjusterAssessmentDto dto, int companyId, string user, CancellationToken ct = default);

    Task<PagedResult<CargoDamageClaimRecordDto>> GetCargoClaimsAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, CancellationToken ct = default);
    Task<Result<CargoDamageClaimRecordDto>> CreateCargoDamageClaimAsync(CreateCargoDamageClaimRecordDto dto, int companyId, string user, CancellationToken ct = default);
    Task<Result<CargoDamageClaimRecordDto>> ResolveCargoDamageClaimAsync(int claimId, string resolutionType, string notes, int companyId, string user, CancellationToken ct = default);

    Task<PagedResult<InsuranceIndemnificationRecoveryDto>> GetIndemnificationsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<InsuranceIndemnificationRecoveryDto>> CreateIndemnificationRecoveryAsync(RegisterIndemnificationRecoveryDto dto, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<CargoInsuranceReclamationLegacyDto>>> ListReclamationsLegacyAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<CargoInsuranceReclamationLegacyDto>> GetReclamationLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<CargoInsuranceReclamationLegacyDto>> SaveReclamationLegacyAsync(SaveCargoInsuranceReclamationLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteReclamationLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    // Wave 3 (L1201 brwsiniestrodetalle & L1202 brwsiniestrosviales)
    Task<Result<RoadAccidentsBrowserReportWave03Dto>> QueryRoadAccidentsBrowserWave03Async(int companyId, string? folio = null, string? unitCode = null, string? severity = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<RoadAccidentDetailWave03Dto>> GetRoadAccidentDetailWave03Async(int companyId, int siniestroId, CancellationToken ct = default);
}
