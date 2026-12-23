using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.FixedAssetsAndTires.DTOs;

namespace Vortex.Application.Features.FixedAssetsAndTires.Services;

public interface IFixedAssetAndTireService
{
    Task<Result<List<FixedAssetDto>>> GetAssetsAsync(int companyId, string? assetType = null, CancellationToken ct = default);
    Task<Result<FixedAssetDto>> GetAssetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<FixedAssetDto>> CreateAssetAsync(CreateFixedAssetRequest request, CancellationToken ct = default);
    Task<Result<FixedAssetDepreciationDto>> GenerateMonthlyDepreciationAsync(GenerateDepreciationRequest request, CancellationToken ct = default);

    Task<Result<List<TireAssetDto>>> GetTiresAsync(int companyId, string? conditionStatus = null, CancellationToken ct = default);
    Task<Result<TireAssetDto>> GetTireByIdAsync(int id, CancellationToken ct = default);
    Task<Result<TireAssetDto>> CreateTireAsync(CreateTireAssetRequest request, CancellationToken ct = default);
    Task<Result<TireInspectionDto>> InspectTireAsync(InspectTireRequest request, CancellationToken ct = default);
    Task<Result<TireAssetDto>> MountTireAsync(MountTireRequest request, CancellationToken ct = default);
    Task<Result<TireRetreadLogDto>> RetreadTireAsync(RetreadTireRequest request, CancellationToken ct = default);

    Task<Result<List<VehicleInsurancePolicyDto>>> GetInsurancePoliciesAsync(int companyId, CancellationToken ct = default);
    Task<Result<VehicleInsurancePolicyDto>> CreateInsurancePolicyAsync(CreateVehicleInsurancePolicyRequest request, CancellationToken ct = default);

    Task<Result<FixedAssetAndTireDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
}
