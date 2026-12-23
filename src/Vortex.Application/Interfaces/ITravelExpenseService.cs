using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface ITravelExpenseService
{
    Task<Result<TravelExpenseAdvanceDto>> CreateAdvanceAsync(CreateTravelExpenseAdvanceRequest request, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseAdvanceDto>> AuthorizeAdvanceAsync(int advanceId, AuthorizeTravelExpenseAdvanceRequest request, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseDisbursementDto>> DisburseAdvanceAsync(int advanceId, CreateTravelExpenseDisbursementRequest request, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseExpenseVoucherDto>> CreateExpenseVoucherAsync(int advanceId, RegisterTravelExpenseVoucherRequest request, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseExpenseVoucherDto>> ReviewOperationalVoucherAsync(int voucherId, VerifyVoucherOperationalRequest request, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseExpenseVoucherDto>> ReviewAccountingVoucherAsync(int voucherId, VerifyVoucherAccountingRequest request, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseAdvanceDto>> LiquidateAdvanceAsync(int advanceId, LiquidateTravelExpenseAdvanceRequest request, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseAdvanceDto>> GetAdvanceByIdAsync(int advanceId, CancellationToken cancellationToken = default);
    Task<PagedResult<TravelExpenseAdvanceDto>> GetAdvancesPagedAsync(int page = 1, int pageSize = 20, TravelExpenseStatus? status = null, string? employee = null, CancellationToken cancellationToken = default);
    Task<Result<TravelExpenseDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TravelExpenseConceptPolicyDto>> GetConceptPoliciesAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TravelExpenseReasonLegacyDto>>> ListReasonsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<TravelExpenseReasonLegacyDto>> SaveReasonLegacyAsync(SaveTravelExpenseReasonLegacyRequest request, CancellationToken ct = default);
    Task<Result<TravelExpenseLegacyRequestDto>> GetLegacyRequestByIdAsync(int companyId, int advanceId, CancellationToken ct = default);
    Task<Result<TravelExpenseLegacyRequestDto>> SaveLegacyRequestAsync(SaveTravelExpenseLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyRequestAsync(int companyId, int advanceId, string? actorUser = null, CancellationToken ct = default);
    Task<Result<SendTravelExpenseToReviewResultDto>> SendLegacyRequestToReviewAsync(int companyId, int advanceId, string? actorUser = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TravelExpenseCompanionLegacyDto>>> ListCompanionsLegacyAsync(int companyId, int advanceId, CancellationToken ct = default);
    Task<Result<TravelExpenseCompanionLegacyDto>> AddCompanionLegacyAsync(AddTravelExpenseCompanionLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCompanionLegacyAsync(int companyId, int advanceId, int companionEmployeeId, string? actorUser = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TravelExpenseConceptLegacyDto>>> ListExpenseConceptsLegacyAsync(int companyId, string? search = null, bool? onlyPettyCash = null, bool? onlyExpenseRequest = null, CancellationToken ct = default);
    Task<Result<TravelExpenseConceptLegacyDto>> GetExpenseConceptByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<TravelExpenseConceptLegacyDto>> SaveExpenseConceptLegacyAsync(SaveTravelExpenseConceptLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteExpenseConceptLegacyAsync(int companyId, int id, string? actorUser = null, CancellationToken ct = default);
}
