using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITripAdvanceService
{
    Task<Result<TripAdvanceDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
    
    Task<Result<PagedResult<TripAdvanceRequestDto>>> GetAdvanceRequestsAsync(int companyId, string? status, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<TripAdvanceRequestDto>> GetAdvanceRequestByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<TripAdvanceRequestDto>> CreateAdvanceRequestAsync(int companyId, CreateTripAdvanceRequestDto dto, string createdBy, CancellationToken ct = default);
    Task<Result<TripAdvanceRequestDto>> AuthorizeAdvanceRequestAsync(int id, int companyId, AuthorizeTripAdvanceRequestDto dto, CancellationToken ct = default);
    
    Task<Result<ElectronicDisbursementDto>> DisburseAdvanceAsync(int companyId, RegisterElectronicDisbursementDto dto, CancellationToken ct = default);

    Task<Result<PagedResult<TripAdvancePresetRateDto>>> GetPresetRatesAsync(int companyId, string? vehicleConfig, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<TripAdvancePresetRateDto>> CreatePresetRateAsync(int companyId, CreateTripAdvancePresetRateDto dto, string createdBy, CancellationToken ct = default);

    Task<Result<PagedResult<TripExpenseVoucherExpenseDto>>> GetExpenseVouchersAsync(int companyId, int? advanceRequestId, string? reviewStatus, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<TripExpenseVoucherExpenseDto>> CreateExpenseVoucherAsync(int companyId, RegisterExpenseVoucherDto dto, string createdBy, CancellationToken ct = default);
    Task<Result<TripExpenseVoucherExpenseDto>> ReviewExpenseVoucherAsync(int id, int companyId, ReviewExpenseVoucherDto dto, CancellationToken ct = default);

    Task<Result<AdvanceLiquidationBalanceDto>> GenerateLiquidationBalanceAsync(int advanceRequestId, int companyId, string settledBy, string settlementAction, string? notes, CancellationToken ct = default);
    Task<Result<AdvanceLiquidationBalanceDto>> GetLiquidationBalanceByAdvanceIdAsync(int advanceRequestId, int companyId, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.IReadOnlyList<TrafficExpenseAuthorizationRowLegacyDto>>> GetTrafficExpensesForAuthorizationLegacyAsync(TrafficExpenseAuthorizationFilterLegacyDto filter, CancellationToken ct = default);
    Task<Result<TrafficExpenseBatchActionResultLegacyDto>> AuthorizeTrafficExpensesLegacyAsync(AuthorizeOrCancelTrafficExpensesLegacyRequest request, CancellationToken ct = default);
    Task<Result<TrafficExpenseBatchActionResultLegacyDto>> CancelTrafficExpensesAuthorizationLegacyAsync(AuthorizeOrCancelTrafficExpensesLegacyRequest request, CancellationToken ct = default);

    Task<Result<System.Collections.Generic.IReadOnlyList<TravelExpenseConceptOptionLegacyDto>>> ListTravelExpenseConceptsForUserAuthLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<UserTrafficExpenseAuthorizationRowLegacyDto>>> GetUserTrafficExpensesForAuthorizationLegacyAsync(UserTrafficExpenseAuthorizationFilterLegacyDto filter, CancellationToken ct = default);
    Task<Result<UserTrafficExpenseGenerationResultLegacyDto>> GenerateUserTrafficExpensesAuthorizationLegacyAsync(GenerateUserTrafficExpenseAuthorizationLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.198: L1075 brwReporteDeAnticipos.aspx
    Task<Result<TripAdvancesReportResultLegacyDto>> QueryTripAdvancesReportLegacyAsync(int companyId, System.DateTime? startDateUtc, System.DateTime? endDateUtc, string? status = null, string? operatorName = null, string? createdByUser = null, CancellationToken ct = default);

    // Sub-lot D-01.199: L1077 brwReporteDeEnvios.aspx & L1078 brwreportedepositosviaticos.aspx
    Task<Result<DispatchShipmentsReportResultLegacyDto>> QueryDispatchShipmentsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, int? advanceId = null, string? unitNumber = null, string? operatorName = null, decimal? minAmount = null, string? bitacoraFolio = null, string? statusFilter = null, CancellationToken ct = default);
    Task<Result<ChangeDispatchShipmentDateResultLegacyDto>> ChangeDispatchShipmentDateLegacyAsync(ChangeDispatchShipmentDateLegacyRequest request, CancellationToken ct = default);
    Task<Result<TravelExpenseDepositsReportResultLegacyDto>> QueryTravelExpenseDepositsReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? operatorName = null, string? unitNumber = null, string? bankDepositReference = null, CancellationToken ct = default);

    // Wave 3 (L1173, L1176, L1182 Viaticos Saldos, Comprobantes, Convenio)
    Task<Result<ViaticosBalancesSummaryReportWave03Dto>> QueryViaticosBalancesSummaryWave03Async(int companyId, string? operatorSearch = null, CancellationToken ct = default);
    Task<Result<ViaticosVouchersReviewReportWave03Dto>> QueryViaticosVouchersReviewWave03Async(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, bool? fiscalOnly = null, CancellationToken ct = default);
    Task<Result<ConvertViaticosToAgreementWave03Response>> ConvertViaticosBalanceToAgreementWave03Async(int companyId, ConvertViaticosToAgreementWave03Request request, CancellationToken ct = default);

    // Wave 4 (L1208, L1242-L1246 Viaticos workflow)
    Task<Result<ViaticosBrowserResponseWave04Dto>> GetViaticosBrowserWave04Async(int companyId, string? mode = "ALL", string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<ViaticosActionResultWave04Dto>> ProcessViaticosBulkActionWave04Async(int companyId, ViaticosBulkActionWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<ViaticosActionResultWave04Dto>> MergeViaticosRequestsWave04Async(int companyId, MergeViaticosRequestsWave04Request request, string user = "system", CancellationToken ct = default);

    // Wave 7 (L1493, L1500, L1501, L1503, L1504, L1505, L1507)
    Task<Result<IReadOnlyList<TripAdvanceMovementRowWave07Dto>>> GetTripAdvanceDetailsAndBitacoraWave07Async(int companyId, string mode = "BITACORA", int? advanceRequestId = null, string? search = null, CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> ManageAdvanceMovementFileWave07Async(int companyId, ManageAdvanceMovementFileWave07Request request, string user = "system", CancellationToken ct = default);
}
