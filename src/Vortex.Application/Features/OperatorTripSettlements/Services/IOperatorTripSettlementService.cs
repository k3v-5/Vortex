using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;

namespace Vortex.Application.Features.OperatorTripSettlements.Services
{
    public interface IOperatorTripSettlementService
    {
        Task<OperatorTripSettlementDashboardKpisDto> GetDashboardKpisAsync(int companyId, CancellationToken cancellationToken = default);

        Task<PagedResult<OperatorTripSettlementDto>> GetSettlementsAsync(
            int companyId,
            int? periodId,
            string? status,
            string? search,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);

        Task<OperatorTripSettlementDto?> GetSettlementByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<CalculateSettlementPreviewResult> CalculateSettlementPreviewAsync(CalculateSettlementPreviewRequest request, CancellationToken cancellationToken = default);

        Task<Result<OperatorTripSettlementDto>> CreateSettlementAsync(CreateOperatorTripSettlementRequest request, CancellationToken cancellationToken = default);

        Task<Result<OperatorTripSettlementDto>> AuthorizeSettlementAsync(AuthorizeOperatorTripSettlementRequest request, CancellationToken cancellationToken = default);

        Task<MassSettlementProcessResult> ProcessMassSettlementAsync(MassSettlementProcessRequest request, CancellationToken cancellationToken = default);

        Task<List<OperatorTripSettlementPeriodDto>> GetSettlementPeriodsAsync(int companyId, int? fiscalYear, CancellationToken cancellationToken = default);

        Task<Result<OperatorTripSettlementPeriodDto>> CreateSettlementPeriodAsync(CreateSettlementPeriodRequest request, CancellationToken cancellationToken = default);

        Task<Result<bool>> CloseSettlementPeriodAsync(int periodId, string closedBy, CancellationToken cancellationToken = default);

        Task<List<CreateSettlementLineItem>> GetUnsettledTripsAsync(int companyId, int? operatorId, CancellationToken cancellationToken = default);

        Task<List<OperatorTripSettlementDocumentHoldDto>> GetDocumentHoldsAsync(int companyId, int? settlementId, bool? onlyPending, CancellationToken cancellationToken = default);

        Task<Result<bool>> ReleaseDocumentHoldAsync(ReleaseDocumentHoldRequest request, CancellationToken cancellationToken = default);

        Task<List<OperatorTripSettlementAuditCommentDto>> GetSettlementCommentsAsync(int settlementId, CancellationToken cancellationToken = default);

        Task<Result<OperatorTripSettlementAuditCommentDto>> CreateSettlementCommentAsync(AddSettlementCommentRequest request, CancellationToken cancellationToken = default);

        Task<List<OperatorTripSettlementNonFiscalLayoutDto>> GetNonFiscalLayoutsAsync(int companyId, int? periodId, CancellationToken cancellationToken = default);

        Task<Result<OperatorTripSettlementNonFiscalLayoutDto>> GenerateNonFiscalLayoutAsync(GenerateNonFiscalLayoutRequest request, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<Vortex.Application.Dtos.SettlementCommentLegacyDto>>> ListSettlementCommentsCatalogLegacyAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);
        Task<Result<(string Message, Vortex.Application.Dtos.SettlementCommentLegacyDto Data)>> SaveSettlementCommentCatalogLegacyAsync(Vortex.Application.Dtos.SaveSettlementCommentLegacyRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<string>> DeleteSettlementCommentCatalogLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.NationalSettlementLegacyPreviewResult>> CalculateNationalSettlementLegacyAsync(Vortex.Application.Dtos.NationalSettlementLegacyPreviewRequest request, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.NationalSettlementLegacyResult>> SaveNationalSettlementLegacyAsync(Vortex.Application.Dtos.SaveNationalSettlementLegacyRequest request, CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.B1SettlementLegacyPreviewResult>> CalculateB1SettlementLegacyAsync(Vortex.Application.Dtos.B1SettlementLegacyPreviewRequest request, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.B1SettlementLegacyResult>> SaveB1SettlementLegacyAsync(Vortex.Application.Dtos.SaveB1SettlementLegacyRequest request, CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.MasterSettlementV2LegacyResponse>> CalculateMasterSettlementV2LegacyAsync(Vortex.Application.Dtos.CalculateMasterSettlementV2LegacyRequest request, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.MasterSettlementV2LegacyResponse>> SaveMasterSettlementV2LegacyAsync(Vortex.Application.Dtos.SaveMasterSettlementV2LegacyRequest request, CancellationToken cancellationToken = default);
        Task<Result<List<Vortex.Application.Dtos.MassSettlementPendingTripDto>>> GetPendingTripsMassSettlementLegacyAsync(int companyId, Vortex.Application.Dtos.MassSettlementPendingTripsFilter filter, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.MassSettlementOperationResponse>> SettleTripMassLegacyAsync(int companyId, Vortex.Application.Dtos.ProcessMassSettlementTripRequest request, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.MassSettlementOperationResponse>> UnsettleTripMassLegacyAsync(int companyId, Vortex.Application.Dtos.ProcessMassSettlementTripRequest request, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.PieceworkSettlementCalculationResponse>> CalculatePieceworkSettlementLegacyAsync(Vortex.Application.Dtos.PieceworkSettlementCalculationRequest request, CancellationToken cancellationToken = default);
        Task<Result<List<Vortex.Application.Dtos.SettlementCompanyPeriodDto>>> ListCompanyPeriodsLegacyAsync(int companyId, int? fiscalYear = null, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.SettlementCompanyPeriodDto>> GetCompanyPeriodByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.SettlementCompanyPeriodDto>> SaveCompanyPeriodLegacyAsync(int companyId, Vortex.Application.Dtos.SaveSettlementCompanyPeriodRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteCompanyPeriodLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.BeneficiaryOperatorInfoDto>> GetSalaryMatrixBeneficiaryInfoLegacyAsync(int companyId, int beneficiaryId, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<Vortex.Application.Dtos.OperatorSalaryMatrixRuleDto>>> ListSalaryMatrixRulesLegacyAsync(int companyId, int beneficiaryId, CancellationToken cancellationToken = default);
        Task<Result<Vortex.Application.Dtos.OperatorSalaryMatrixRuleDto>> SaveSalaryMatrixRuleLegacyAsync(int companyId, Vortex.Application.Dtos.SaveOperatorSalaryMatrixRuleRequest request, string user, CancellationToken cancellationToken = default);
        Task<Result<string>> DeleteSalaryMatrixRuleLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.PendingPaperworkBoardLegacyDto>> ListPendingPaperworkLegacyAsync(
            int companyId,
            string? operador = null,
            string? unidad = null,
            bool soloPendientes = false,
            DateTime? referenceDate = null,
            CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.PendingPaperworkTripLegacyDto>> SavePendingPaperworkHoldLegacyAsync(
            Vortex.Application.Dtos.SavePendingPaperworkHoldLegacyRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<string>> DeletePendingPaperworkHoldLegacyAsync(
            int companyId,
            int id,
            string user,
            CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<Vortex.Application.Dtos.SettlementModificationAuthorizationRowLegacyDto>>> ListPendingSettlementModificationRequestsLegacyAsync(
            int companyId,
            DateTime? referenceUtc = null,
            CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.SettlementModificationAuthorizationRowLegacyDto>> CreateSettlementModificationRequestLegacyAsync(
            Vortex.Application.Dtos.CreateSettlementModificationAuthorizationLegacyRequest request,
            CancellationToken cancellationToken = default);

        Task<Result<Vortex.Application.Dtos.SettlementModificationAuthorizationRowLegacyDto>> ResolveSettlementModificationRequestLegacyAsync(
            Vortex.Application.Dtos.ResolveSettlementModificationAuthorizationLegacyRequest request,
            CancellationToken cancellationToken = default);
    }
}
