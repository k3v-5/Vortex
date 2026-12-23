using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPartnerSettlementService
{
    Task<Result<PartnerSettlementSummaryKpisDto>> GetSummaryKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<List<SpecializedPartnerSettlementDto>>> GetPartnerSettlementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<SpecializedPartnerSettlementDto>> GetPartnerSettlementByIdAsync(int settlementId, CancellationToken cancellationToken = default);

    Task<Result<SpecializedPartnerSettlementDto>> CreatePartnerSettlementAsync(CreateSpecializedPartnerSettlementRequest request, string createdBy, CancellationToken cancellationToken = default);

    Task<Result<SpecializedPartnerSettlementDto>> AuthorizePartnerSettlementAsync(AuthorizeSpecializedPartnerSettlementRequest request, CancellationToken cancellationToken = default);

    Task<Result<SpecializedPartnerSettlementDto>> DeauthorizePartnerSettlementAsync(DeauthorizePartnerSettlementRequest request, CancellationToken cancellationToken = default);

    Task<Result<SpecializedPartnerTripItemDto>> ExcludeTripFromSettlementAsync(ExcludeTripFromSettlementRequest request, CancellationToken cancellationToken = default);

    Task<Result<SpecializedPartnerExpenseItemDto>> CreateDeductibleExpenseAsync(AddPartnerExpenseItemRequest request, string createdBy, CancellationToken cancellationToken = default);

    Task<Result<List<AllyCarrierSettlementDto>>> GetAllyCarrierSettlementsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<AllyCarrierSettlementDto>> CreateAllyCarrierSettlementAsync(CreateAllyCarrierSettlementRequest request, string createdBy, CancellationToken cancellationToken = default);

    Task<Result<List<YardMovementSettlementDto>>> GetYardMovementSettlementsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<YardMovementSettlementDto>> CreateYardMovementSettlementAsync(CreateYardMovementSettlementRequest request, string createdBy, CancellationToken cancellationToken = default);

    Task<Result<List<TieDownCrewSettlementDto>>> GetTieDownCrewSettlementsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<TieDownCrewSettlementDto>> CreateTieDownCrewSettlementAsync(CreateTieDownCrewSettlementRequest request, string createdBy, CancellationToken cancellationToken = default);

    Task<Result<List<PartnerSettlementAuditLogDto>>> GetAuditLogsAsync(int companyId, int? settlementId = null, CancellationToken cancellationToken = default);

    Task<Result<GeneratePartnerTreasuryLayoutResult>> GenerateTreasuryLayoutAsync(GeneratePartnerTreasuryLayoutRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<PartnerSettlementExpenseConceptDto>>> ListPartnerSettlementExpenseConceptsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<PartnerSettlementExpenseConceptDto>> GetPartnerSettlementExpenseConceptByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<PartnerSettlementExpenseConceptDto>> SavePartnerSettlementExpenseConceptLegacyAsync(int companyId, SavePartnerSettlementExpenseConceptRequest request, string user, CancellationToken ct = default);
    Task<Result<bool>> DeletePartnerSettlementExpenseConceptLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PartnerSettlementOperatingBaseOptionDto>>> GetPartnerSettlementOperatingBasesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<PartnerSettlementAuthorizationRowLegacyDto>>> SearchPartnerSettlementsForAuthorizationLegacyAsync(PartnerSettlementAuthorizationSearchFilterDto filter, CancellationToken ct = default);
    Task<Result<PartnerSettlementAuthorizationRowLegacyDto>> SavePartnerSettlementAuthorizationRecordLegacyAsync(SavePartnerSettlementAuthorizationRecordLegacyRequest request, CancellationToken ct = default);
    Task<Result<PartnerSettlementBatchAuthorizationResultDto>> AuthorizePartnerSettlementsBatchLegacyAsync(AuthorizePartnerSettlementsBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeauthorizePartnerSettlementByIdLegacyAsync(DeauthorizePartnerSettlementByIdLegacyRequest request, CancellationToken ct = default);
}
