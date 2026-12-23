using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{

    Task<Result<IReadOnlyList<BankAccountSummaryDto>>> GetBankAccountsAsync(
        int? companyId = null,
        CancellationToken cancellationToken = default);

    Task<Result<BankAccountDetailDto>> GetBankAccountByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<BankAccountDetailDto>> CreateBankAccountAsync(
        CreateBankAccountRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<TreasuryHealthDto>> GetAccountHealthAsync(
        int accountId,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<BankMovementSummaryDto>>> GetBankMovementsAsync(
        int? companyId = null,
        int? accountId = null,
        string? status = null,
        CancellationToken cancellationToken = default);

    Task<Result<BankMovementDetailDto>> GetBankMovementByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<BankMovementDetailDto>> CreateBankMovementAsync(
        CreateBankMovementRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<BankMovementDetailDto>> ReconcileMovementAsync(
        int movementId,
        ReconcileBankMovementRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<PaymentComplementSummaryDto>>> GetPaymentComplementsAsync(
        int? companyId = null,
        string? status = null,
        CancellationToken cancellationToken = default);

    Task<Result<PaymentComplementDetailDto>> GetPaymentComplementByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<PaymentComplementDetailDto>> CreatePaymentComplementAsync(
        CreatePaymentComplementRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<PaymentComplementDetailDto>> StampPaymentComplementAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<Result<PaymentComplementDetailDto>> CancelPaymentComplementAsync(
        int id,
        string motive = "02",
        CancellationToken cancellationToken = default);

    Task<Result<List<BankAccountLegacyDto>>> ListBankAccountsLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<BankAccountLegacyDto>> GetBankAccountByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<BankAccountLegacyDto>> SaveBankAccountLegacyAsync(int companyId, SaveBankAccountLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteBankAccountLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.CashFlowExpenseCategoryLegacyDto>> SaveCashFlowExpenseCategoryLegacyAsync(Vortex.Application.Dtos.SaveCashFlowExpenseCategoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCashFlowExpenseCategoryLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CashFlowExpenseCategoryLegacyDto>> GetCashFlowExpenseCategoryByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CashFlowExpenseCategoryLegacyDto>>> GetCashFlowExpenseCategoriesLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.CashFlowIncomeCategoryLegacyDto>> SaveCashFlowIncomeCategoryLegacyAsync(Vortex.Application.Dtos.SaveCashFlowIncomeCategoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteCashFlowIncomeCategoryLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CashFlowIncomeCategoryLegacyDto>> GetCashFlowIncomeCategoryByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CashFlowIncomeCategoryLegacyDto>>> GetCashFlowIncomeCategoriesLegacyAsync(int companyId, string? filter = null, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.AccountToAccountTransferOperationResult>> SaveAccountToAccountTransferLegacyAsync(Vortex.Application.Dtos.CreateAccountToAccountTransferLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountToAccountTransferV2OperationResult>> SaveAccountToAccountTransferV2LegacyAsync(Vortex.Application.Dtos.SaveAccountToAccountTransferV2LegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountToAccountTransferV2Dto>> GetAccountToAccountTransferV2ByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeleteAccountToAccountTransferV2LegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SupplierPaymentLayoutRefLegacyDto>>> GetSupplierPaymentReferencesLegacyAsync(int companyId, int? supplierId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplierPaymentLayoutRefLegacyDto>> GetSupplierPaymentReferenceByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplierPaymentLayoutRefLegacyDto>> SaveSupplierPaymentReferenceLegacyAsync(Vortex.Application.Dtos.SaveSupplierPaymentReferenceLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteSupplierPaymentReferenceLegacyAsync(Vortex.Application.Dtos.DeleteSupplierPaymentReferenceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplierPaymentLayoutRefLegacyDto>> ApplySupplierAdvanceReferenceLegacyAsync(Vortex.Application.Dtos.ApplySupplierAdvanceReferenceLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExternalCardSystemDto>>> GetExternalCardSystemsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalCardSystemDto>> SaveExternalCardSystemLegacyAsync(Vortex.Application.Dtos.SaveExternalCardSystemLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExternalCardProductDto>>> GetExternalCardProductsLegacyAsync(int companyId, int externalSystemId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalCardProductDto>> SaveExternalCardProductLegacyAsync(Vortex.Application.Dtos.SaveExternalCardProductLegacyRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExternalSystemCardLegacyDto>>> GetExternalCardsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalSystemCardLegacyDto>> GetExternalCardByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExternalSystemCardLegacyDto>> SaveExternalCardLegacyAsync(Vortex.Application.Dtos.SaveExternalCardLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> AssignExternalCardWorkerLegacyAsync(Vortex.Application.Dtos.AssignExternalCardWorkerLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteExternalCardLegacyAsync(Vortex.Application.Dtos.DeleteExternalCardLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LowesCorporateCardLegacyDto>>> GetLowesCardsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LowesCorporateCardLegacyDto>> GetLowesCardByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LowesCorporateCardLegacyDto>> SaveLowesCardLegacyAsync(Vortex.Application.Dtos.SaveLowesCardLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> AssignLowesCardWorkerLegacyAsync(Vortex.Application.Dtos.AssignLowesCardWorkerLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteLowesCardLegacyAsync(Vortex.Application.Dtos.DeleteLowesCardLegacyRequest request, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DailyCurrencyRateLegacyDto>>> ListDailyCurrencyRatesLegacyAsync(int companyId, DateTime? fromDateUtc = null, DateTime? toDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DailyCurrencyRateLegacyDto>> GetDailyCurrencyRateByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DailyCurrencyRateLegacyDto>> SaveDailyCurrencyRateLegacyAsync(Vortex.Application.Dtos.SaveDailyCurrencyRateLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteDailyCurrencyRateLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AverageExchangeRateHeaderDto>>> ListAverageExchangeRateHeadersLegacyAsync(int companyId, DateTime? fromDateUtc = null, DateTime? toDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AverageExchangeRateHeaderDto>> GetAverageExchangeRateHeaderByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AverageExchangeRateHeaderDto>> SaveAverageExchangeRateHeaderLegacyAsync(Vortex.Application.Dtos.SaveAverageExchangeRateHeaderRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAverageExchangeRateHeaderLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AverageExchangeRateHeaderDto>> SaveExchangeHouseRateItemLegacyAsync(Vortex.Application.Dtos.SaveExchangeHouseRateItemRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AverageExchangeRateHeaderDto>> DeleteExchangeHouseRateItemLegacyAsync(int companyId, int headerId, int itemId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SettledConceptOptionDto>>> ListSettledConceptsCatalogLegacyAsync(int companyId, string? movementType, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettledConceptsReportResponseDto>> QuerySettledConceptsSummaryLegacyAsync(int companyId, string? movementType, string? conceptCode, string? operatorName, DateTime? startDate, DateTime? endDate, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettledConceptsExportDto>> ExportSettledConceptsSummaryLegacyAsync(int companyId, string? movementType, string? conceptCode, string? operatorName, DateTime? startDate, DateTime? endDate, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkerCardAssignmentRowDto>>> ListWorkerCardAssignmentsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkerCardAssignmentRowDto>> AssignWorkerCardLegacyAsync(int companyId, Vortex.Application.Dtos.AssignWorkerCardRequest request, string actor, CancellationToken ct = default);
    Task<Result<string>> RemoveWorkerCardLegacyAsync(int companyId, Vortex.Application.Dtos.RemoveWorkerCardRequest request, string actor, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReceivableAgingSummaryResponseDto>> QueryReceivablesAgingLegacyAsync(int companyId, string? filtro = null, string? riskLevel = null, DateTime? asOfDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReceivableAgingExportDto>> ExportReceivablesAgingLegacyAsync(int companyId, string? filtro = null, string? riskLevel = null, DateTime? asOfDateUtc = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AccountingCxpApplicationRowDto>>> QueryAccountingCxpApplicationsLegacyAsync(
        int companyId,
        bool isSubBrowser = false,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? beneficiaryFilter = null,
        int? policyId = null,
        string? reference = null,
        string? concept = null,
        string? invoiceFolio = null,
        string? policyFolio = null,
        string? status = null,
        CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingCxpApplicationRowDto>> SaveAccountingCxpApplicationLegacyAsync(int companyId, Vortex.Application.Dtos.SaveAccountingCxpApplicationRequest request, string actor, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchApplyCxpAccountingResponseDto>> BatchApplyCxpAccountingLegacyAsync(int companyId, Vortex.Application.Dtos.BatchApplyCxpAccountingRequest request, string actor, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.CxpOrderApplicationsGridDto>> GetCxpOrderApplicationsGridLegacyAsync(int companyId, int? vendorInvoiceId = null, int? serviceOrderId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ApplyCxpToOrderResponseDto>> ApplyCxpToOrderLegacyAsync(int companyId, Vortex.Application.Dtos.ApplyCxpToOrderRequest request, string actor, CancellationToken ct = default);
    Task<Result<string>> RemoveCxpOrderApplicationLegacyAsync(int companyId, int applicationId, string actor, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.InvoicePaymentApplicationsReportDto>> QueryInvoicePaymentApplicationsLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? clientFilter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.InvoicePaymentApplicationsExportDto>> ExportInvoicePaymentApplicationsLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? clientFilter = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.LowesCardWorkerAssignmentItemDto>>> GetLowesCardWorkerAssignmentsAsync(Vortex.Application.Dtos.LowesCardWorkerAssignmentFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LowesCardWorkerAssignmentItemDto>> SaveLowesCardAssignmentAsync(Vortex.Application.Dtos.SaveLowesCardAssignmentRequest request, string username, CancellationToken ct = default);
    Task<Result<bool>> BajaLowesCardAsync(Vortex.Application.Dtos.LowesCardBajaRequest request, string username, CancellationToken ct = default);
    Task<Result<bool>> UpdateLowesCardAssignmentEndDateAsync(Vortex.Application.Dtos.UpdateLowesCardAssignmentEndDateRequest request, string username, CancellationToken ct = default);
    Task<Result<int>> BatchSaveLowesCardAssignmentsAsync(Vortex.Application.Dtos.BatchSaveLowesCardAssignmentRequest request, string username, CancellationToken ct = default);

    Task<Result<PagedResult<Vortex.Application.Dtos.VendorAdvanceAuthorizationDto>>> ListVendorAdvanceAuthorizationsLegacyAsync(int companyId, Vortex.Application.Dtos.VendorAdvanceAuthorizationFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAdvanceAuthorizationDto>> GetVendorAdvanceAuthorizationByIdLegacyAsync(long id, int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAdvanceAuthorizationDto>> AuthorizeVendorAdvanceLegacyAsync(long id, int companyId, Vortex.Application.Dtos.AuthorizeVendorAdvanceLegacyRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAdvanceAuthorizationDto>> RejectVendorAdvanceLegacyAsync(long id, int companyId, Vortex.Application.Dtos.RejectVendorAdvanceLegacyRequest request, string username, CancellationToken ct = default);

    Task<Result<PagedResult<Vortex.Application.Dtos.PettyCashAuthorizationDto>>> ListPettyCashAuthorizationsLegacyAsync(int companyId, Vortex.Application.Dtos.PettyCashAuthorizationFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PettyCashAuthorizationDto>> GetPettyCashAuthorizationByIdLegacyAsync(long id, int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PettyCashAuthorizationDto>> ProcessPettyCashAuthorizationLegacyAsync(long id, int companyId, Vortex.Application.Dtos.AuthorizePettyCashExpenseRequest request, string username, CancellationToken ct = default);

    // Sub-lot D-01.127: brwAutorizacionCXP.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.VendorAccountsPayableAuthDto>>> ListVendorAccountsPayableAuthLegacyAsync(int companyId, DateTime? startDate = null, DateTime? endDate = null, string? status = null, string? folio = null, string? vendor = null, string? user = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAccountsPayableAuthDto>> GetVendorAccountsPayableAuthByIdLegacyAsync(int companyId, long id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAccountsPayableAuthDto>> CreateVendorAccountsPayableAuthLegacyAsync(int companyId, Vortex.Application.Dtos.CreateVendorAccountsPayableAuthRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAccountsPayableAuthDto>> AuthorizeVendorAccountsPayableLegacyAsync(int companyId, long id, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAccountsPayableAuthDto>> RejectVendorAccountsPayableLegacyAsync(int companyId, long id, Vortex.Application.Dtos.RejectVendorCxpRequest request, string username, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAccountsPayableSummaryDto>> GetVendorAccountsPayableSummaryLegacyAsync(int companyId, CancellationToken ct = default);

    // Sub-lot D-01.128 Parity (L652 & L654)
    Task<Result<PagedResult<Vortex.Application.Dtos.TripComplementaryExpenseAuthorizationDto>>> SearchTripComplementaryExpensesLegacyAsync(Vortex.Application.Dtos.TripComplementaryExpenseAuthorizationSearchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TripComplementaryExpenseActionResult>> AuthorizeTripComplementaryExpenseLegacyAsync(Vortex.Application.Dtos.AuthorizeTripComplementaryExpenseRequest request, string username, CancellationToken ct = default);
    Task<Result<PagedResult<Vortex.Application.Dtos.PerDiemViaticosAuthorizationDto>>> SearchPerDiemViaticosLegacyAsync(Vortex.Application.Dtos.PerDiemViaticosAuthorizationSearchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PerDiemViaticosActionResult>> AuthorizePerDiemViaticosLegacyAsync(Vortex.Application.Dtos.AuthorizePerDiemViaticosRequest request, string username, CancellationToken ct = default);

    // Sub-lot D-01.129 Parity (L658: brwAutorizarAportacionaCajadeAhorro.aspx)
    Task<PagedResult<Vortex.Application.Dtos.SavingsBankContributionItemDto>> SearchSavingsBankContributionsAsync(Vortex.Application.Dtos.SavingsBankContributionSearchRequest request, CancellationToken ct = default);
    Task<Result<bool>> AuthorizeSavingsBankContributionAsync(Vortex.Application.Dtos.AuthorizeSavingsBankContributionRequest request, CancellationToken ct = default);
    Task<Result<bool>> RejectSavingsBankContributionAsync(Vortex.Application.Dtos.RejectSavingsBankContributionRequest request, CancellationToken ct = default);

    // Sub-lot D-01.130 Parity (L663, L665, L666)
    Task<Result<List<Vortex.Application.Dtos.PettyCashReplenishmentItemDto>>> GetPettyCashReplenishmentsAsync(Vortex.Application.Dtos.PettyCashReplenishmentFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AuthorizePettyCashReplenishmentResponse>> AuthorizePettyCashReplenishmentAsync(Vortex.Application.Dtos.AuthorizePettyCashReplenishmentRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.ExtraordinaryExpenseItemDto>>> GetExtraordinaryExpensesForApprovalAsync(Vortex.Application.Dtos.ExtraordinaryExpenseFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AuthorizeExtraordinaryExpenseBatchResponse>> AuthorizeExtraordinaryExpenseBatchAsync(Vortex.Application.Dtos.AuthorizeExtraordinaryExpenseBatchRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.RevertExtraordinaryExpenseResponse>> RevertExtraordinaryExpenseToPendingAsync(Vortex.Application.Dtos.RevertExtraordinaryExpenseRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.DriverSettlementItemDto>>> GetDriverSettlementsForAuthorizationAsync(Vortex.Application.Dtos.DriverSettlementFilterDto filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AuthorizeDriverSettlementBatchResponse>> AuthorizeDriverSettlementBatchAsync(Vortex.Application.Dtos.AuthorizeDriverSettlementBatchRequest request, CancellationToken ct = default);

    // Sub-lot D-01.131 Parity (L669: brwAutorizarViaticos.aspx, L671: brwAuxiliarContable.aspx)
    Task<Result<PagedResult<Vortex.Application.Dtos.OperatorPerDiemItemDto>>> GetOperatorPerDiemsAsync(Vortex.Application.Dtos.OperatorPerDiemFilterRequestDto request, CancellationToken ct = default);
    Task<Result<int>> AuthorizeOperatorPerDiemBatchAsync(Vortex.Application.Dtos.AuthorizeOperatorPerDiemBatchRequestDto request, CancellationToken ct = default);
    Task<Result<int>> CancelOperatorPerDiemBatchAsync(Vortex.Application.Dtos.CancelOperatorPerDiemBatchRequestDto request, CancellationToken ct = default);
    Task<Result<bool>> RevertOperatorPerDiemToRegisteredAsync(Vortex.Application.Dtos.RevertOperatorPerDiemToRegisteredRequestDto request, CancellationToken ct = default);
    Task<Result<PagedResult<Vortex.Application.Dtos.GeneralLedgerAuxiliaryItemDto>>> GetGeneralLedgerAuxiliaryAsync(Vortex.Application.Dtos.GeneralLedgerAuxiliaryFilterRequestDto request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GeneralLedgerAuxiliaryTotalsDto>> GetGeneralLedgerAuxiliaryTotalsAsync(string reportToken, CancellationToken ct = default);

    // Sub-lot D-01.132 Parity (L674-L679: brwBalanceGeneral, brwbalancegeneral_periodos, brwbalanzacomprobacionsat, brwbancocuenta, brwbancoestadocuenta, brwbancomovimientoscuenta)
    Task<Result<Vortex.Application.Dtos.GeneralBalanceSheetReportResponse>> GetGeneralBalanceSheetReportAsync(Vortex.Application.Dtos.GeneralBalanceSheetFilterRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.GeneralBalanceSheetPeriodDto>>> GetGeneralBalanceSheetPeriodsAsync(Vortex.Application.Dtos.GeneralBalanceSheetPeriodFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GeneralBalanceSheetPeriodDto>> CloseBalanceSheetPeriodAsync(Vortex.Application.Dtos.CloseBalanceSheetPeriodRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SatTrialBalanceReportResponse>> GetSatTrialBalanceReportAsync(Vortex.Application.Dtos.SatTrialBalanceFilterRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.TreasuryBankAccountDto>>> GetTreasuryBankAccountsAsync(Vortex.Application.Dtos.TreasuryBankAccountFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryBankAccountDto>> CreateTreasuryBankAccountAsync(Vortex.Application.Dtos.CreateTreasuryBankAccountRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryBankAccountDto>> UpdateTreasuryBankAccountAsync(int id, Vortex.Application.Dtos.UpdateTreasuryBankAccountRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.TreasuryBankStatementItemDto>>> GetTreasuryBankStatementsAsync(Vortex.Application.Dtos.TreasuryBankStatementFilterRequest request, CancellationToken ct = default);
    Task<Result<int>> ImportBankStatementAsync(Vortex.Application.Dtos.TreasuryImportBankStatementBatchRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.TreasuryBankTransactionDto>>> GetTreasuryBankTransactionsAsync(Vortex.Application.Dtos.TreasuryBankTransactionFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryBankTransactionDto>> CreateTreasuryBankTransactionAsync(Vortex.Application.Dtos.CreateTreasuryBankTransactionRequest request, CancellationToken ct = default);
    Task<Result<bool>> ConciliateBankTransactionAsync(Vortex.Application.Dtos.ConciliateBankTransactionRequest request, CancellationToken ct = default);

    // Sub-lot D-01.133 Parity (L681: brwbeneficiario.aspx, L682: brwbeneficiarioadjunto.aspx)
    Task<Result<List<Vortex.Application.Dtos.BeneficiaryPortfolioItemDto>>> GetBeneficiaryCustomerPortfolioAsync(Vortex.Application.Dtos.BeneficiaryPortfolioFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BeneficiaryPortfolioItemDto>> UpdateBeneficiaryCreditTermsAsync(Vortex.Application.Dtos.UpdateBeneficiaryCreditTermsRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.BeneficiaryAttachmentItemDto>>> GetBeneficiaryAttachmentsAsync(Vortex.Application.Dtos.BeneficiaryAttachmentFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BeneficiaryAttachmentItemDto>> UploadBeneficiaryAttachmentAsync(Vortex.Application.Dtos.UploadBeneficiaryAttachmentRequest request, CancellationToken ct = default);
    Task<Result<bool>> VerifyBeneficiaryAttachmentAsync(Vortex.Application.Dtos.VerifyBeneficiaryAttachmentRequest request, CancellationToken ct = default);

    // Sub-lot D-01.135 Parity (L695: brwCancelacionAnticiposProveedor.aspx, L696: brwCancelacionAnticiposProveedor_v2.aspx)
    Task<Result<List<Vortex.Application.Dtos.VendorAdvanceCancellationDto>>> GetVendorAdvanceCancellationsAsync(Vortex.Application.Dtos.VendorAdvanceCancellationFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAdvanceCancellationDto>> CancelVendorAdvanceAsync(Vortex.Application.Dtos.CancelVendorAdvanceRequest request, CancellationToken ct = default);
    Task<Result<bool>> UncancelVendorAdvanceAsync(Vortex.Application.Dtos.UncancelVendorAdvanceRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.VendorAdvanceBalanceAdjustmentDto>>> GetVendorAdvanceBalanceAdjustmentsAsync(Vortex.Application.Dtos.VendorAdvanceBalanceAdjustmentFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorAdvanceBalanceAdjustmentDto>> AdjustVendorAdvanceBalanceAsync(Vortex.Application.Dtos.AdjustVendorAdvanceBalanceRequest request, CancellationToken ct = default);

    // Sub-lot D-01.136 Parity (L700: brwcargasdiesel.aspx, L701: brwCargasDieselALiquidar.aspx, L702: brwCargasDieselMaster.aspx)
    Task<Result<List<Vortex.Application.Dtos.FuelDieselDispatchItemLegacyDto>>> GetFuelDieselDispatchesAsync(int companyId, string? unitCode = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelDieselDispatchItemLegacyDto>> SaveFuelDieselDispatchAsync(Vortex.Application.Dtos.SaveFuelDieselDispatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> CancelFuelDieselDispatchAsync(Vortex.Application.Dtos.CancelFuelDieselDispatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.FuelDieselSettlementPendingItemLegacyDto>>> GetFuelDieselSettlementPendingListAsync(int companyId, string? unitCode = null, string? settlementStatus = null, CancellationToken ct = default);
    Task<Result<int>> ExecuteFuelDieselSettlementBatchAsync(Vortex.Application.Dtos.ExecuteFuelDieselSettlementBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.FuelDieselMasterItemLegacyDto>>> GetFuelDieselMasterListAsync(int companyId, string? unitCode = null, string? syncStatus = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.FuelDieselMasterItemLegacyDto>> SaveFuelDieselMasterAsync(Vortex.Application.Dtos.SaveFuelDieselMasterLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteFuelDieselMasterAsync(Vortex.Application.Dtos.DeleteFuelDieselMasterLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.138 Parity (L710: brwcatalogocuentassat.aspx, L711: brwCatalogoPolizasExistentes.aspx)
    Task<Result<List<Vortex.Application.Dtos.SatAccountCatalogItemLegacyDto>>> GetSatAccountCatalogAsync(int companyId, string? filter = null, string? status = "ACTIVA", CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SatAccountCatalogItemLegacyDto>> SaveSatAccountCatalogAsync(Vortex.Application.Dtos.SaveSatAccountCatalogLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ExistingJournalVoucherCatalogItemLegacyDto>>> GetExistingJournalVouchersAsync(int companyId, string? journalNumber = null, string? voucherType = null, string? periodLabel = null, string? sourceModule = null, string? conciliationStatus = null, string? clientName = null, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ExistingJournalVoucherDetailCfdiItemLegacyDto>>> GetExistingJournalVoucherDetailsAsync(int companyId, int headerVoucherId, string? voucherType = null, string? periodLabel = null, string? detailStatus = null, int? entryNumber = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExistingJournalVoucherCatalogItemLegacyDto>> ConciliateExistingJournalVoucherAsync(Vortex.Application.Dtos.ConciliateExistingJournalVoucherLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExistingJournalVoucherDetailCfdiItemLegacyDto>> ConciliateExistingVoucherDetailAsync(Vortex.Application.Dtos.ConciliateExistingVoucherDetailLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ExistingJournalVoucherDetailCfdiItemLegacyDto>>> SearchExistingVoucherCfdiDocumentsAsync(int companyId, string? issuerRfc = null, DateTime? documentDate = null, string? businessName = null, decimal? totalAmount = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ExistingJournalVoucherDetailCfdiItemLegacyDto>> AttachCfdiToExistingVoucherDetailAsync(Vortex.Application.Dtos.AttachCfdiToExistingVoucherDetailLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> RemoveCfdiFromExistingVoucherDetailAsync(Vortex.Application.Dtos.RemoveCfdiFromExistingVoucherDetailLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.140 Parity (L725: brwcomplementopago.aspx)
    Task<Result<List<Vortex.Application.Dtos.PaymentComplementBrowserItemLegacyDto>>> BrowsePaymentComplementsAsync(Vortex.Application.Dtos.PaymentComplementBrowserFilterLegacyRequest filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PaymentComplementBrowserItemLegacyDto>> UpdatePaymentComplementSatCheckStatusAsync(Vortex.Application.Dtos.UpdatePaymentComplementSatCheckStatusLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> UpdatePaymentComplementRelDocSatFieldsAsync(Vortex.Application.Dtos.UpdatePaymentComplementRelDocSatFieldsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.141 Parity (L729..L732: Vendor invoices browser, deposits browser, bank reconciliation v1/v2)
    Task<Result<List<Vortex.Application.Dtos.VendorInvoiceBrowserRowLegacyDto>>> BrowseVendorInvoicesLegacyAsync(Vortex.Application.Dtos.VendorInvoiceBrowserFilterLegacyRequest filter, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.DepositCollectionApplicationRowLegacyDto>>> BrowseDepositCollectionApplicationsAsync(Vortex.Application.Dtos.DepositCollectionApplicationFilterLegacyRequest filter, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.LegacyBankReconciliationAccountItemDto>>> GetReconciliationBankAccountsAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyBankReconciliationHeaderStateDto>> UpsertLegacyBankReconciliationHeaderAsync(Vortex.Application.Dtos.UpsertLegacyBankReconciliationHeaderRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyBankReconciliationHeaderStateDto>> GetLegacyBankReconciliationStateAsync(int companyId, int bankReconciliationRecordId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyBankReconciliationDossierDocDto>> AttachBankReconciliationDossierDocAsync(Vortex.Application.Dtos.AttachBankReconciliationDossierDocRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyBankReconciliationHeaderStateDto>> CloseLegacyBankReconciliationAsync(Vortex.Application.Dtos.BankReconciliationActionByIdRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyBankReconciliationHeaderStateDto>> ReopenLegacyBankReconciliationAsync(Vortex.Application.Dtos.BankReconciliationActionByIdRequest request, CancellationToken ct = default);
    Task<Result<int>> ClearLegacyBankReconciliationMatchesAsync(Vortex.Application.Dtos.BankReconciliationActionByIdRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteLegacyBankReconciliationAsync(Vortex.Application.Dtos.BankReconciliationActionByIdRequest request, CancellationToken ct = default);
    Task<Result<bool>> UnreconcileLegacyBankMatchAsync(Vortex.Application.Dtos.UnreconcileBankMatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> DeleteLegacyBankReconciliationDayAsync(Vortex.Application.Dtos.DeleteBankReconciliationStatementDayRequest request, CancellationToken ct = default);
    Task<Result<int>> AutoMatchLegacyBankReconciliationAsync(Vortex.Application.Dtos.BankReconciliationActionByIdRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.LegacyBankReconciliationStatementLineDto>>> QueryLegacyBankReconciliationStatementsAsync(Vortex.Application.Dtos.LegacyBankReconciliationFilterRequest filter, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.LegacyBankReconciliationSummaryRowDto>>> GetLegacyBankReconciliationMovementsSummaryAsync(int companyId, int bankReconciliationRecordId, CancellationToken ct = default);

    // Sub-lot D-01.142 Parity (L734 CFDI Gastos, L737 Devolucion NC CxP, L738 Supervisor Tractores, L739 Tarjeta Credito)
    Task<Result<List<Vortex.Application.Dtos.CfdiExpenseReconciliationLinkLegacyDto>>> SearchCfdiExpenseReconciliationsLegacyAsync(Vortex.Application.Dtos.CfdiExpenseInvoiceSearchLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CfdiExpenseReconciliationBatchResultDto>> ReconcileCfdiWithExpensesLegacyAsync(Vortex.Application.Dtos.ReconcileCfdiWithExpensesLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> DeleteCfdiExpenseReconciliationLegacyAsync(Vortex.Application.Dtos.DeleteCfdiExpenseReconciliationLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.CreditNotePayableApplicationLegacyDto>>> BrowseCreditNotePayableApplicationsLegacyAsync(Vortex.Application.Dtos.CreditNotePayableFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CreditNotePayableAgingSummaryDto>> GetCreditNotePayableAgingSummaryLegacyAsync(int companyId, int creditNoteId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CreditNotePayableApplicationLegacyDto>> ApplyCreditNoteToPayableInvoiceLegacyAsync(Vortex.Application.Dtos.ApplyCreditNoteToPayableInvoiceRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteCreditNotePayableApplicationLegacyAsync(Vortex.Application.Dtos.DeleteCreditNotePayableApplicationRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.SupervisorUniverseTractorDto>>> GetSupervisorUnassignedTractorsLegacyAsync(Vortex.Application.Dtos.SupervisorUnitsUniverseFilterRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.SupervisorCellTractorLegacyDto>>> GetSupervisorAssignedTractorsLegacyAsync(int companyId, int supervisorId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupervisorCellTractorLegacyDto>> AssignTractorToSupervisorCellLegacyAsync(Vortex.Application.Dtos.AssignSupervisorTractorCellRequest request, CancellationToken ct = default);
    Task<Result<bool>> RemoveTractorFromSupervisorCellLegacyAsync(Vortex.Application.Dtos.RemoveSupervisorTractorCellRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.CorporateCardStatementLineLegacyDto>>> BrowseCorporateCardStatementLinesLegacyAsync(Vortex.Application.Dtos.CorporateCardStatementFilterRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CorporateCardStatementLineLegacyDto>> RegisterCorporateCardStatementLineLegacyAsync(Vortex.Application.Dtos.RegisterCorporateCardStatementLineRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CorporateCardStatementLineLegacyDto>> ReconcileCorporateCardStatementLineLegacyAsync(Vortex.Application.Dtos.ReconcileCorporateCardStatementLineRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CorporateCardStatementLineLegacyDto>> UnreconcileCorporateCardStatementLineLegacyAsync(int companyId, int statementLineId, string user, CancellationToken ct = default);

    // Sub-lot D-01.144 Parity (L751: brwConfiguracionBeneficiarioCFDI.aspx)
    Task<Result<List<Vortex.Application.Dtos.BeneficiaryCfdiXmlNodeConfigLegacyDto>>> BrowseBeneficiaryCfdiXmlConfigsLegacyAsync(int companyId, string? clientName = null, string? rfc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BeneficiaryCfdiXmlNodeConfigLegacyDto>> UpsertBeneficiaryCfdiXmlConfigLegacyAsync(Vortex.Application.Dtos.UpsertBeneficiaryCfdiXmlConfigLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BeneficiaryCfdiXmlNodeConfigLegacyDto>> ToggleBeneficiaryCfdiXmlNodeParamLegacyAsync(Vortex.Application.Dtos.ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.145 Parity (L755: brwConfiguracionLiquidacionEmpresa.aspx)
    Task<Result<List<Vortex.Application.Dtos.CompanySettlementRuleActivationLegacyDto>>> ListCompanySettlementRulesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanySettlementRuleActivationLegacyDto>> UpsertCompanySettlementRuleLegacyAsync(Vortex.Application.Dtos.UpsertCompanySettlementRuleLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CompanySettlementRuleActivationLegacyDto>> ToggleCompanySettlementRuleStatusLegacyAsync(Vortex.Application.Dtos.ToggleCompanySettlementRuleStatusLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.147 Parity (L769: brwConfirmarPagos.aspx)
    Task<Result<Vortex.Application.Dtos.SupplierPaymentConfirmationRowLegacyDto>> UpsertSupplierPaymentConfirmationLegacyAsync(Vortex.Application.Dtos.UpsertSupplierPaymentConfirmationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SupplierPaymentConfirmationSummaryLegacyDto>> QuerySupplierPaymentConfirmationsLegacyAsync(Vortex.Application.Dtos.SupplierPaymentConfirmationFilterLegacyRequest filter, CancellationToken ct = default);

    // Sub-lot D-01.148 Parity (L775: brwcontabilidadelectronica_balanza.aspx)
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingTrialBalanceLineLegacyDto>> UpsertElectronicAccountingTrialBalanceLineLegacyAsync(Vortex.Application.Dtos.UpsertElectronicAccountingTrialBalanceLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ElectronicAccountingTrialBalanceLineLegacyDto>>> ListElectronicAccountingTrialBalanceLinesLegacyAsync(int companyId, int periodId, int? accountLevel = null, bool onlyMissingSatCode = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingTrialBalanceExportLegacyDto>> GenerateElectronicAccountingTrialBalanceFileLegacyAsync(Vortex.Application.Dtos.GenerateElectronicAccountingTrialBalanceFileLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.149 Parity (L776-L781: Contabilidad Electronica BalanzaXML, Cuentas/CuentasXML, PeriodosFiscales, Polizas/PolizaXML)
    Task<Result<List<Vortex.Application.Dtos.ElectronicAccountingFiscalPeriodLegacyDto>>> ListElectronicAccountingFiscalPeriodsLegacyAsync(int companyId, int? fiscalYear = null, int? fiscalMonth = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingFiscalPeriodLegacyDto>> UpsertElectronicAccountingFiscalPeriodLegacyAsync(Vortex.Application.Dtos.UpsertElectronicAccountingFiscalPeriodLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ElectronicAccountingChartAccountLegacyDto>>> ListElectronicAccountingChartAccountsLegacyAsync(int companyId, int? accountLevel = null, bool onlyWithMovements = false, bool onlyMissingSatCode = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingChartAccountLegacyDto>> UpsertElectronicAccountingChartAccountLegacyAsync(Vortex.Application.Dtos.UpsertElectronicAccountingChartAccountLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingChartXmlLegacyDto>> GenerateAndSaveElectronicAccountingChartXmlLegacyAsync(Vortex.Application.Dtos.GenerateElectronicAccountingChartXmlLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ElectronicAccountingChartXmlLegacyDto>>> ListElectronicAccountingChartXmlsLegacyAsync(int companyId, int? fiscalPeriodId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingTrialBalanceXmlLegacyDto>> GenerateAndSaveTrialBalanceXmlLegacyAsync(Vortex.Application.Dtos.GenerateAndSaveTrialBalanceXmlLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ElectronicAccountingTrialBalanceXmlLegacyDto>>> ListElectronicAccountingTrialBalanceXmlsLegacyAsync(int companyId, int? fiscalPeriodId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingPolicyHeaderLegacyDto>> UpsertElectronicAccountingPolicyHeaderLegacyAsync(Vortex.Application.Dtos.UpsertElectronicAccountingPolicyHeaderLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingPolicyHeaderLegacyDto>> AddElectronicAccountingPolicyEntryLegacyAsync(Vortex.Application.Dtos.AddElectronicAccountingPolicyEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.ElectronicAccountingPolicyHeaderLegacyDto>>> ListElectronicAccountingPoliciesLegacyAsync(int companyId, int? fiscalPeriodId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ElectronicAccountingPolicyHeaderLegacyDto>> GenerateAndSaveElectronicAccountingPolicyXmlLegacyAsync(Vortex.Application.Dtos.GenerateElectronicAccountingPolicyXmlLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.150 Parity (L784: brwcontrarecibofact.aspx)
    Task<Result<List<Vortex.Application.Dtos.VendorInvoiceReceiptVoucherLegacyDto>>> ListVendorInvoiceReceiptVouchersLegacyAsync(int companyId, string? beneficiaryName = null, string? receiptFolio = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VendorInvoiceReceiptVoucherLegacyDto>> UpsertVendorInvoiceReceiptVoucherLegacyAsync(Vortex.Application.Dtos.UpsertVendorInvoiceReceiptVoucherLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.152 Parity (L797: brwDepositosDirectosTesoreriaBancos.aspx)
    Task<Result<List<Vortex.Application.Dtos.TreasuryDirectDepositLegacyDto>>> ListTreasuryDirectDepositsLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? status = null, string? beneficiary = null, string? requester = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryDirectDepositLegacyDto>> CreateTreasuryDirectDepositLegacyAsync(Vortex.Application.Dtos.CreateTreasuryDirectDepositLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryDirectDepositLegacyDto>> ExecuteTreasuryDirectDepositPaymentLegacyAsync(Vortex.Application.Dtos.ExecuteTreasuryDirectDepositPaymentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryDirectDepositLegacyDto>> RegisterDirectDepositBankReferenceLegacyAsync(Vortex.Application.Dtos.RegisterDirectDepositBankReferenceLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteTreasuryDirectDepositLegacyAsync(int companyId, int requestId, string user, CancellationToken ct = default);

    // Sub-lot D-01.153 Parity (L801 brwDetalleDeAuxiliar.aspx & L803 brwDetallepolizas.aspx)
    Task<Result<Vortex.Application.Dtos.AuxiliaryAccountingLedgerReportLegacyDto>> QueryAuxiliaryLedgerDetailLegacyAsync(int companyId, string? startAccount = null, string? endAccount = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? beneficiary = null, string? reference = null, string? concept = null, string? policyNumber = null, string? policyType = null, string? policyStatus = null, string? originSystem = null, string? sortBy = null, bool sortDescending = false, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AuxiliaryAccountingLedgerEntryLegacyDto>> UpsertAuxiliaryLedgerEntryLegacyAsync(Vortex.Application.Dtos.UpsertAuxiliaryAccountingLedgerEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.AuxiliaryAccountLookupResultLegacyDto>>> SearchAuxiliaryAccountsLegacyAsync(int companyId, string criteria, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.VoucherOriginDrilldownLegacyDto>>> QueryVoucherOriginDetailLegacyAsync(int companyId, string originSystem, int? referenceId = null, int? depositId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.VoucherOriginDrilldownLegacyDto>> UpsertVoucherOriginDetailLegacyAsync(Vortex.Application.Dtos.UpsertVoucherOriginDrilldownLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.154 Parity (L807 brwDevolucionDeposito.aspx)
    Task<Result<List<Vortex.Application.Dtos.ClientDepositReturnLegacyDto>>> ListClientDepositReturnsLegacyAsync(int companyId, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? clientName = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ClientDepositReturnLegacyDto>> UpsertClientDepositReturnLegacyAsync(Vortex.Application.Dtos.UpsertClientDepositReturnLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> CancelClientDepositReturnsLegacyAsync(Vortex.Application.Dtos.CancelClientDepositReturnsLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> UncancelClientDepositReturnsLegacyAsync(Vortex.Application.Dtos.UncancelClientDepositReturnsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.163: L863 brwInformeViaticos.aspx
    Task<Result<Vortex.Application.Dtos.TravelExpenseInformativeReportLegacyDto>> GetTravelExpenseInformativeReportLegacyAsync(int companyId, int reportId, CancellationToken ct = default);
    Task<Result<List<Vortex.Application.Dtos.TravelExpenseInformativeReportLegacyDto>>> ListTravelExpenseInformativeReportsLegacyAsync(int companyId, string? requestFolio = null, string? workerName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TravelExpenseInformativeReportLegacyDto>> UpsertTravelExpenseInformativeReportLegacyAsync(Vortex.Application.Dtos.UpsertTravelExpenseInformativeReportLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.165: L873 brwLibroMayor, L875 brwLiquidacion, L876 brwLiquidacionAnterioraConvenio, L877 brwliquidacionbonocombustible
    Task<Result<Vortex.Application.Dtos.GeneralLedgerMayorSummaryLegacyDto>> QueryGeneralLedgerMayorLegacyAsync(int companyId, int? majorAccountId = null, string? startAccount = null, string? endAccount = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GeneralLedgerMayorEntryLegacyDto>> UpsertGeneralLedgerMayorEntryLegacyAsync(Vortex.Application.Dtos.UpsertGeneralLedgerMayorEntryLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.DriverTripSettlementControlLegacyDto>>> QueryDriverTripSettlementControlLegacyAsync(int companyId, int? operatorId = null, int? settlementId = null, bool? includeExcluded = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DriverTripSettlementControlLegacyDto>> UpsertDriverTripSettlementControlLegacyAsync(Vortex.Application.Dtos.UpsertDriverTripSettlementControlLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DriverTripSettlementControlLegacyDto>> UpdateSettlementBitacoraRealKmLegacyAsync(Vortex.Application.Dtos.UpdateSettlementBitacoraRealKmLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DriverTripSettlementControlLegacyDto>> ExcludeBitacoraFromSettlementLegacyAsync(int companyId, int controlRecordId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DriverTripSettlementControlLegacyDto>> MarkSettlementAdvanceSettledLegacyAsync(int companyId, int controlRecordId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.PriorSettlementAgreementSummaryLegacyDto>> QueryPriorSettlementBalancesLegacyAsync(int companyId, int? workerId = null, string? status = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.PriorSettlementAgreementBalanceLegacyDto>> UpsertPriorSettlementBalanceLegacyAsync(Vortex.Application.Dtos.UpsertPriorSettlementBalanceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateGroupedAgreementLegacyResultDto>> GenerateGroupedSettlementAgreementLegacyAsync(Vortex.Application.Dtos.GenerateGroupedAgreementLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.SettlementFuelBonusAuditLegacyDto>>> QuerySettlementFuelBonusAuditsLegacyAsync(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettlementFuelBonusAuditLegacyDto>> UpsertSettlementFuelBonusAuditLegacyAsync(Vortex.Application.Dtos.UpsertSettlementFuelBonusAuditLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.166: L878 brwLiquidacionConsulta_B1, L879 deduccionesdetalle, L881 operadoresresumen, L882 recibosnominasat, L883 tramospago
    Task<Result<Vortex.Application.Dtos.TeamDriverSettlementReadOnlyLegacyDto>> GetTeamDriverSettlementByTokenLegacyAsync(int companyId, string tokenLiquidacion, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TeamDriverSettlementReadOnlyLegacyDto>> SaveTeamDriverSettlementCalculationLegacyAsync(Vortex.Application.Dtos.SaveTeamDriverSettlementCalculationLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateTeamSettlementResultLegacyDto>> GenerateTeamDriverSettlementLegacyAsync(int companyId, int recordId, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.SettlementDeductionSummaryLegacyDto>> QuerySettlementDeductionDetailsLegacyAsync(int companyId, int? settlementId = null, string? deductionType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettlementDeductionDetailLegacyDto>> UpsertSettlementDeductionDetailLegacyAsync(Vortex.Application.Dtos.UpsertSettlementDeductionDetailLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.OperatorSettlementSummaryLegacyDto>>> QueryOperatorSettlementSummariesLegacyAsync(int companyId, string? status = null, string? settlementType = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatorSettlementSummaryLegacyDto>> UpsertOperatorSettlementSummaryLegacyAsync(Vortex.Application.Dtos.UpsertOperatorSettlementSummaryLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.SettlementPayrollSatReceiptLegacyDto>>> QuerySettlementPayrollSatReceiptsLegacyAsync(int companyId, string? stampingStatus = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SettlementPayrollSatReceiptLegacyDto>> UpsertSettlementPayrollSatReceiptLegacyAsync(Vortex.Application.Dtos.UpsertSettlementPayrollSatReceiptLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.OperatorSettlementRouteLegPaymentLegacyDto>>> QueryOperatorSettlementRouteLegsLegacyAsync(int companyId, int? driverTripSettlementId = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.OperatorSettlementRouteLegPaymentLegacyDto>> UpsertOperatorSettlementRouteLegLegacyAsync(Vortex.Application.Dtos.UpsertOperatorSettlementRouteLegLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.199: L1076 brwReporteDeComprobacionCajaChica.aspx
    Task<Result<Vortex.Application.Dtos.PettyCashClearanceReportResultLegacyDto>> QueryPettyCashClearanceReportLegacyAsync(int companyId, string? applicantName = null, string? conceptName = null, string? voucherType = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
}
