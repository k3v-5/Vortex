using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    // Sub-lot D-01.158 Parity: L832 brwEnvioReciboLiquidaciones, L834 brwespecificacionesdecentrodecosto, L835 brwEstadoResultados
    Task<Result<List<SettlementReceiptEmailDispatchLegacyDto>>> ListSettlementReceiptEmailQueueLegacyAsync(
        int companyId, string? workerName = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, int? settlementId = null, string? folio = null, bool? emailSent = null, CancellationToken ct = default);
    Task<Result<SettlementReceiptEmailDispatchLegacyDto>> UpsertSettlementReceiptEmailLegacyAsync(
        UpsertSettlementReceiptEmailLegacyRequest request, CancellationToken ct = default);
    Task<Result<int>> SendSettlementReceiptsEmailLegacyAsync(
        SendSettlementReceiptsEmailLegacyRequest request, CancellationToken ct = default);

    Task<Result<CostCenterSpecificationsGroupedLegacyDto>> QueryCostCenterSpecificationsLegacyAsync(
        int companyId, string? costCenterCode = null, CancellationToken ct = default);
    Task<Result<CostCenterSpecificationLineLegacyDto>> UpsertCostCenterSpecificationLegacyAsync(
        UpsertCostCenterSpecificationLegacyRequest request, CancellationToken ct = default);

    Task<Result<IncomeStatementReportSummaryLegacyDto>> QueryIncomeStatementReportLegacyAsync(
        int companyId, int reportConfigId, int periodYear, int periodMonth, int? costCenterId = null, bool compareAgainstBudget = false, CancellationToken ct = default);
    Task<Result<IncomeStatementReportRowLegacyDto>> UpsertIncomeStatementLineLegacyAsync(
        UpsertIncomeStatementLineLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.159 Parity: L841 brwflujoefectivosemanal.aspx
    Task<Result<WeeklyCashFlowSummaryLegacyDto>> QueryWeeklyCashFlowForecastLegacyAsync(
        int companyId, string? filtro = null, string? flowType = null, string? certaintyLevel = null, string? status = null, int? weekYear = null, int? weekNumber = null, CancellationToken ct = default);
    Task<Result<WeeklyCashFlowForecastLegacyDto>> UpsertWeeklyCashFlowForecastLegacyAsync(
        UpsertWeeklyCashFlowForecastLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.171 Parity: L908, L909, L911, L912, L913 (Petty Cash Workflow & Replenishments)
    Task<Result<List<PettyCashMovementAuthLegacyDto>>> QueryPettyCashAuthMovementsLegacyAsync(
        int companyId, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? pettyCashBoxName = null, string? userFilter = null, CancellationToken ct = default);
    Task<Result<PettyCashMovementAuthLegacyDto>> SavePettyCashAuthMovementLegacyAsync(
        SavePettyCashMovementAuthLegacyRequest request, CancellationToken ct = default);
    Task<Result<List<PettyCashMovementAuthLegacyDto>>> ProcessPettyCashAuthDecisionLegacyAsync(
        BatchPettyCashDecisionLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeletePettyCashAuthMovementLegacyAsync(
        int companyId, int recordId, string? user = null, CancellationToken ct = default);

    Task<Result<PettyCashVoucherSummaryLegacyDto>> QueryPettyCashVouchersLegacyAsync(
        int companyId, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? pettyCashBoxName = null, string? userFilter = null, CancellationToken ct = default);
    Task<Result<PettyCashVoucherClearanceLegacyDto>> SavePettyCashVoucherClearanceLegacyAsync(
        SavePettyCashVoucherClearanceLegacyRequest request, CancellationToken ct = default);
    Task<Result<PettyCashVoucherClearanceLegacyDto>> ExecutePettyCashClearanceActionLegacyAsync(
        ExecutePettyCashClearanceActionLegacyRequest request, CancellationToken ct = default);

    Task<Result<List<PettyCashReplenishmentHistoryLegacyDto>>> QueryPettyCashReplenishmentHistoryLegacyAsync(
        int companyId, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? pettyCashBoxName = null, string? userFilter = null, CancellationToken ct = default);
    Task<Result<PettyCashReplenishmentHistoryLegacyDto>> SavePettyCashReplenishmentHistoryLegacyAsync(
        SavePettyCashReplenishmentHistoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<PettyCashReplenishmentHistoryLegacyDto>> DecidePettyCashReplenishmentHistoryLegacyAsync(
        int companyId, int recordId, bool authorize, string? user = null, CancellationToken ct = default);

    Task<Result<List<PettyCashReplenishmentQueueLegacyDto>>> QueryPettyCashReplenishmentQueueLegacyAsync(
        int companyId, bool withoutReplenishment, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? pettyCashBoxName = null, CancellationToken ct = default);
    Task<Result<PettyCashReplenishmentQueueLegacyDto>> SavePettyCashReplenishmentQueueLegacyAsync(
        SavePettyCashReplenishmentQueueLegacyRequest request, CancellationToken ct = default);
    Task<Result<PettyCashReplenishmentBatchResultLegacyDto>> GeneratePettyCashReplenishmentBatchLegacyAsync(
        GeneratePettyCashReplenishmentBatchLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.172 Parity: L916 brwMovimientosBanco.aspx & L917 brwMovimientosBancoEditar.aspx
    Task<Result<BankLedgerMovementSummaryLegacyDto>> QueryBankMovementsLegacyAsync(
        int companyId, string accountCode, DateTime? startDateUtc = null, DateTime? endDateUtc = null, string? counterpartyAccount = null, string? movementType = null, string? beneficiary = null, string? reference = null, string? policyStatus = null, int? depositId = null, CancellationToken ct = default);
    Task<Result<BankLedgerMovementLegacyDto>> SaveBankMovementLegacyAsync(
        SaveBankLedgerMovementLegacyRequest request, CancellationToken ct = default);
    Task<Result<BankLedgerMovementLegacyDto>> UpdateBankMovementEditableLegacyAsync(
        int companyId, int recordId, SaveBankLedgerMovementLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> AttachBankStatementPdfLegacyAsync(
        AttachBankStatementPdfLegacyRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteBankStatementPdfLegacyAsync(
        int companyId, string accountCode, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.177: L947 brwPagosMasivos.aspx & L948 brwPagosPendientesConPoliza.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.MassPaymentCandidateInvoiceLegacyDto>>> QueryMassPaymentCandidateInvoicesLegacyAsync(
        int companyId, int clientId, bool pendingOnly = true, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.MassPaymentCandidateInvoiceLegacyDto>> SaveMassPaymentCandidateInvoiceLegacyAsync(
        Vortex.Application.Dtos.SaveMassPaymentCandidateInvoiceLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.GenerateMassPaymentsResultLegacyDto>> GenerateMassPaymentsLegacyAsync(
        Vortex.Application.Dtos.GenerateMassPaymentsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DirectDepositPendingPolicySummaryLegacyDto>> QueryDirectDepositsPendingPolicyLegacyAsync(
        int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DirectDepositPendingPolicyLegacyDto>> SaveDirectDepositPendingPolicyLegacyAsync(
        Vortex.Application.Dtos.SaveDirectDepositPendingPolicyLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DirectDepositPendingPolicyLegacyDto>> GenerateDirectDepositAccountingPolicyLegacyAsync(
        int companyId, int recordId, string? user = null, CancellationToken ct = default);

    // Sub-lot D-01.178: L953 brwParcialidadCxP.aspx
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CxpInvoiceInstallmentLegacyDto>>> QueryCxpInstallmentsLegacyAsync(
        int companyId, int cxpInvoiceId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CxpInvoiceInstallmentLegacyDto>> GetCxpInstallmentDetailLegacyAsync(
        int companyId, int installmentId, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.List<Vortex.Application.Dtos.CxpInvoiceInstallmentLegacyDto>>> SaveCxpInstallmentLegacyAsync(
        Vortex.Application.Dtos.SaveCxpInvoiceInstallmentLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.CxpInvoiceInstallmentLegacyDto>> GenerateCxpInstallmentPolicyLegacyAsync(
        int companyId, int installmentId, string? user = null, CancellationToken ct = default);
    Task<Result<int>> DeleteCxpInstallmentsLegacyAsync(
        Vortex.Application.Dtos.DeleteCxpInvoiceInstallmentsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.181: L970 brwPermisoCuentasBancoPorUsuario.aspx
    Task<Result<Vortex.Application.Dtos.UserBankAccountPermissionSummaryLegacyDto>> QueryUserBankAccountPermissionsLegacyAsync(
        int companyId, string? userLogin, string? filter = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModifyUserBankAccountPermissionsResultLegacyDto>> AssignUserBankAccountPermissionsLegacyAsync(
        Vortex.Application.Dtos.ModifyUserBankAccountPermissionsLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ModifyUserBankAccountPermissionsResultLegacyDto>> RemoveUserBankAccountPermissionsLegacyAsync(
        Vortex.Application.Dtos.ModifyUserBankAccountPermissionsLegacyRequest request, CancellationToken ct = default);

    // Sub-lot D-01.182: L978 brwpolizascontables.aspx
    Task<Result<Vortex.Application.Dtos.AccountingPolicyBrowseSummaryLegacyDto>> QueryAccountingPoliciesBrowseLegacyAsync(
        int companyId, int? fiscalYear = null, int? periodNumber = null, string? voucherType = null, string? status = null, string? sourceModule = null, bool onlyUnbalanced = false, string? search = null, CancellationToken ct = default);
}
