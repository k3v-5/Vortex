using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.DistributionNetwork.Dtos;

namespace Vortex.Application.Features.DistributionNetwork.Services;

public interface IDistributionNetworkService
{
    Task<Result<DistributionCenterDto>> CreateOrUpdateCenterAsync(int? id, CreateOrUpdateDistributionCenterPayload payload, CancellationToken cancellationToken = default);
    Task<Result<DistributionFacilityAddressDto>> ConfigureAddressAsync(int centerId, ConfigureFacilityAddressPayload payload, CancellationToken cancellationToken = default);
    Task<Result<DistributionOperatingScheduleDto>> ConfigureScheduleAsync(int centerId, ConfigureOperatingSchedulePayload payload, CancellationToken cancellationToken = default);
    Task<Result<DistributionClientAssignmentDto>> AssignClientAsync(int centerId, AssignClientPayload payload, CancellationToken cancellationToken = default);
    Task<Result<DistributionSlaAgreementDto>> ConfigureSlaAsync(int centerId, ConfigureSlaAgreementPayload payload, CancellationToken cancellationToken = default);
    Task<Result<DistributionPortalUserDto>> CreatePortalUserAsync(int centerId, RegisterPortalUserPayload payload, CancellationToken cancellationToken = default);
    Task<Result<ProximityValidationResult>> ValidateDeliveryProximityAsync(ProximityValidationRequest request, CancellationToken cancellationToken = default);
    Task<Result<DistributionFacilityDetailDto>> GetFacilityDetailAsync(int centerId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<DistributionCenterDto>>> GetCentersAsync(string? zone = null, string? facilityType = null, bool? activeOnly = true, CancellationToken cancellationToken = default);
    Task<Result<DistributionSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DistributorMapMarkerLegacyDto>>> GetDistributorsMapMarkersLegacyAsync(int companyId, CancellationToken cancellationToken = default);
}
