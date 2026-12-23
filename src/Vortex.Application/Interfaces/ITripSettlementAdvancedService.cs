using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface ITripSettlementAdvancedService
{

    Task<Result<TripSettlementMasterDto>> CreateTripSettlementAsync(CreateTripSettlementMasterRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripSettlementMasterDto>> AuthorizeTripSettlementAsync(int settlementId, AuthorizeTripSettlementRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripSettlementMasterDto>> RequestSettlementReopeningAsync(int settlementId, RequestSettlementReopeningRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripSettlementMasterDto>> GetTripSettlementByIdAsync(int settlementId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TripSettlementMasterDto>>> GetTripSettlementsAsync(int? employeeId = null, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<PartnerSettlementMasterDto>> CreatePartnerSettlementAsync(CreatePartnerSettlementRequest request, CancellationToken cancellationToken = default);
    Task<Result<PartnerSettlementMasterDto>> AuthorizePartnerSettlementAsync(int settlementId, AuthorizePartnerSettlementRequest request, CancellationToken cancellationToken = default);
    Task<Result<PartnerSettlementMasterDto>> GetPartnerSettlementByIdAsync(int settlementId, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PartnerSettlementMasterDto>>> GetPartnerSettlementsAsync(int? partnerVendorId = null, CancellationToken cancellationToken = default);

    Task<Result<TripSettlementDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
}
