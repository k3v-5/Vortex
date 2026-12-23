using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IDriverSettlementService
{

    Task<Result<DriverSettlementDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<DriverTripSettlementDto>> CreateSettlementAsync(CreateDriverTripSettlementDto dto, int companyId, string user, CancellationToken ct = default);
    Task<PagedResult<DriverTripSettlementDto>> GetSettlementsAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, int? operatorId = null, CancellationToken ct = default);
    Task<Result<DriverTripSettlementDto>> GetSettlementByIdAsync(int id, int companyId, CancellationToken ct = default);

    Task<Result<DriverRouteLegPaymentDto>> CreateRouteLegAsync(AddRouteLegPaymentDto dto, int companyId, string user, CancellationToken ct = default);

    Task<Result<DriverSettlementPerceptionDto>> CreatePerceptionAsync(AddPerceptionDto dto, int companyId, string user, CancellationToken ct = default);
    Task<Result<DriverSettlementDeductionDto>> CreateDeductionAsync(AddDeductionDto dto, int companyId, string user, CancellationToken ct = default);

    Task<Result<DriverTripSettlementDto>> CalculateFuelEconomyAsync(CalculateFuelEconomyDto dto, int companyId, string user, CancellationToken ct = default);

    Task<Result<DriverTripSettlementDto>> AuthorizeSettlementAsync(int settlementId, AuthorizeSettlementDto dto, int companyId, string user, CancellationToken ct = default);

    Task<Result<DriverSettlementFiscalStampDto>> StampSettlementFiscalCfdiAsync(int settlementId, int companyId, string user, CancellationToken ct = default);

    Task<Result<DriverTripSettlementDto>> DisburseSettlementAsync(int settlementId, string bankRef, int companyId, string user, CancellationToken ct = default);
}
