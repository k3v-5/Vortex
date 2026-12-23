using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Distribution.Dtos;

namespace Vortex.Application.Features.Distribution.Services;

public interface IDealerNetworkAndPricingService
{
    Task<DealerNetworkKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default);

    Task<List<AutomotiveDealerDto>> GetDealersAsync(int companyId, CancellationToken ct = default);
    Task<AutomotiveDealerDto> CreateDealerAsync(int companyId, CreateAutomotiveDealerRequest request, CancellationToken ct = default);

    Task<List<DealerClientRelationshipDto>> GetDealerClientRelationshipsAsync(int companyId, int? dealerId = null, CancellationToken ct = default);
    Task<DealerClientRelationshipDto> CreateDealerClientRelationshipAsync(int companyId, CreateDealerClientRelationshipRequest request, CancellationToken ct = default);

    Task<List<DealerTransitUnitDto>> GetTransitUnitsAsync(int companyId, int? dealerId = null, CancellationToken ct = default);
    Task<DealerTransitUnitDto> RegisterTransitUnitAsync(int companyId, RegisterDealerTransitUnitRequest request, CancellationToken ct = default);
    Task<DealerTransitUnitDto> UpdateTransitStatusAsync(int companyId, UpdateTransitStatusRequest request, CancellationToken ct = default);

    Task<List<FreightOrderPricingDto>> GetOrderPricingsAsync(int companyId, int? orderId = null, CancellationToken ct = default);
    Task<FreightOrderPricingDto> CreateOrderPricingAsync(int companyId, CreateFreightOrderPricingRequest request, CancellationToken ct = default);
    Task<FreightOrderPricingDto> ModifyOrderPricingAsync(int companyId, ModifyFreightOrderPricingRequest request, CancellationToken ct = default);
    Task<List<FreightOrderPricingHistoryDto>> GetPricingHistoriesAsync(int companyId, int orderId, CancellationToken ct = default);

    Task<List<CommercialAgreementPricingDto>> GetAgreementPricingsAsync(int companyId, CancellationToken ct = default);
    Task<CommercialAgreementPricingDto> CreateAgreementPricingAsync(int companyId, CreateCommercialAgreementPricingRequest request, CancellationToken ct = default);

    Task<List<DirectPaymentAgreementDto>> GetDirectPaymentAgreementsAsync(int companyId, CancellationToken ct = default);
    Task<DirectPaymentAgreementDto> CreateDirectPaymentAgreementAsync(int companyId, CreateDirectPaymentAgreementRequest request, CancellationToken ct = default);

    Task<List<LogisticsProjectDto>> GetLogisticsProjectsAsync(int companyId, CancellationToken ct = default);
    Task<LogisticsProjectDto> CreateLogisticsProjectAsync(int companyId, CreateLogisticsProjectRequest request, CancellationToken ct = default);

    Task<List<DistributionPlacementOrderDto>> GetPlacementOrdersAsync(int companyId, CancellationToken ct = default);
    Task<DistributionPlacementOrderDto> CreatePlacementOrderAsync(int companyId, CreateDistributionPlacementOrderRequest request, CancellationToken ct = default);

    Task<Vortex.Common.Results.Result<IReadOnlyList<Vortex.Application.Dtos.LogisticsProjectLegacyDto>>> ListLogisticsProjectsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.LogisticsProjectLegacyDto>> GetLogisticsProjectLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<Vortex.Application.Dtos.LogisticsProjectLegacyDto>> SaveLogisticsProjectLegacyAsync(Vortex.Application.Dtos.SaveLogisticsProjectLegacyRequest request, CancellationToken ct = default);
    Task<Vortex.Common.Results.Result<string>> DeleteLogisticsProjectLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
