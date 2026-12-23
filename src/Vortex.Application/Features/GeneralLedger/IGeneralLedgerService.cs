using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.GeneralLedger;

public partial interface IGeneralLedgerService
{
    Task<Result<IReadOnlyList<JournalEntrySummaryDto>>> GetJournalEntriesAsync(
        int companyId,
        int? fiscalYear,
        int? fiscalMonth,
        JournalEntryType? entryType,
        CancellationToken ct = default);

    Task<Result<JournalEntryDetailDto>> GetJournalEntryByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<Result<JournalEntryDetailDto>> CreateJournalEntryAsync(
        CreateJournalEntryCommand command,
        CancellationToken ct = default);

    Task<Result<JournalEntrySummaryDto>> ApplyJournalEntryAsync(
        ApplyJournalEntryCommand command,
        CancellationToken ct = default);

    Task<Result<JournalEntrySummaryDto>> CancelJournalEntryAsync(
        CancelJournalEntryCommand command,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<AccountingAccountDto>>> GetAccountingAccountsAsync(
        int companyId,
        CancellationToken ct = default);

    Task<Result<AccountingAccountDto>> CreateAccountingAccountAsync(
        CreateAccountingAccountCommand command,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<AccountingPeriodDto>>> GetAccountingPeriodsAsync(
        int companyId,
        int? fiscalYear,
        CancellationToken ct = default);

    Task<Result<AccountingPeriodDto>> UpdatePeriodStatusAndLocksAsync(
        UpdatePeriodStatusAndLocksCommand command,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<TrialBalanceAccountDto>>> GetTrialBalanceAsync(
        int companyId,
        int fiscalYear,
        int fiscalMonth,
        CancellationToken ct = default);

    Task<Result<IReadOnlyList<DiotRecordDto>>> GetDiotRecordsAsync(
        int companyId,
        int fiscalYear,
        int fiscalMonth,
        CancellationToken ct = default);

    Task<Result<DiotLayoutResultDto>> GenerateDiotLayoutAsync(
        GenerateDiotLayoutCommand command,
        CancellationToken ct = default);

    Task<Result<GeneralLedgerStatsDto>> GetGeneralLedgerStatsAsync(
        int companyId,
        CancellationToken ct = default);

    Task<Result<AccountLookupLegacyDto>> GetAccountByCodeLegacyAsync(int companyId, string accountCode, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> SaveOrGenerateFolioLegacyAsync(SaveJournalEntryHeaderLegacyRequest request, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> AddOrUpdateJournalLineLegacyAsync(AddOrUpdateJournalEntryLineLegacyRequest request, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> AttachVoucherToJournalEntryLegacyAsync(AttachJournalEntryVoucherLegacyRequest request, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> ApplyJournalEntryLegacyAsync(int companyId, int journalEntryId, string user, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> CancelJournalEntryLegacyAsync(CancelJournalEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> GenerateNegativeContraEntryLegacyAsync(GenerateNegativeContraEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> CloneJournalEntryLegacyAsync(CloneJournalEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> GenerateFromTemplateLegacyAsync(GenerateFromTemplateLegacyRequest request, CancellationToken ct = default);
    Task<Result<LegacyPolizaOperationResultDto>> ReopenAppliedJournalEntryLegacyAsync(ReopenJournalEntryLegacyRequest request, CancellationToken ct = default);
    Task<Result<JournalEntryDetailDto>> NavigateJournalEntryLegacyAsync(int companyId, int currentId, string direction, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AccountingPeriodControlLegacyDto>>> GetElectronicAccountingPeriodsLegacyAsync(int companyId, int? fiscalYear, int? periodNumber, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AccountingPeriodControlLegacyDto>>> GetAccountingPeriodsControlLegacyAsync(int companyId, int? fiscalYear, int? periodNumber, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingPeriodControlLegacyDto>> GetAccountingPeriodControlLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingPeriodControlLegacyDto>> SaveAccountingPeriodControlLegacyAsync(Vortex.Application.Dtos.SaveAccountingPeriodControlLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAccountingPeriodControlLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.AccountingPeriodsAdminGridResponseDto>> ListAccountingPeriodsAdminLegacyAsync(int companyId, int? fiscalYear, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingPeriodBalanceRecalcResultDto>> RecalculateAccountingPeriodBalancesLegacyAsync(int companyId, int periodId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingPeriodAdminSummaryRowDto>> ToggleAccountingPeriodStatusLegacyAsync(int companyId, int periodId, string user, CancellationToken ct = default);
    Task<Result<string>> BulkChangeAccountingPeriodModulesStatusLegacyAsync(int companyId, int periodId, bool closeAll, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AccountingPeriodModuleStatusRowDto>>> ListAccountingPeriodModulesLegacyAsync(int companyId, int? fiscalYear, int? periodNumber, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingPeriodModuleStatusRowDto>> ToggleAccountingPeriodModuleStatusLegacyAsync(int companyId, Vortex.Application.Dtos.ToggleAccountingPeriodModuleStatusRequest request, string user, CancellationToken ct = default);

    // Sub-lot D-01.200: L1083 brwreportediotsat.aspx
    Task<Result<Vortex.Application.Dtos.DiotSatReportResultLegacyDto>> QueryDiotSatReportLegacyAsync(int companyId, int? fiscalYear = null, int? fiscalMonth = null, string? vendorRfc = null, string? vendorName = null, string? thirdPartyType = null, string? operationType = null, CancellationToken ct = default);

    // Sub-lot D-01.204: L1106 brwReporteImprimirPolizasEnProceso.aspx & L1109 brwreportelibrodediario.aspx
    Task<Result<Vortex.Application.Dtos.InProcessPoliciesReportResultLegacyDto>> QueryInProcessPoliciesReportLegacyAsync(int companyId, bool fiscalAccountingMode = false, string? bankAccount = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? entryNumber = null, int? fiscalMonth = null, int? fiscalYear = null, string? concept = null, string? folio = null, string? originSource = null, string? sourceSystem = null, string? beneficiary = null, string? status = null, string? entryType = null, int maxRows = 500, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.BatchPrintPoliciesResultLegacyDto>> BatchPrintInProcessPoliciesLegacyAsync(Vortex.Application.Dtos.BatchPrintPoliciesLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.DailyJournalBookReportResultLegacyDto>> QueryDailyJournalBookReportLegacyAsync(int companyId, string? entryType = null, string? fromNumber = null, string? toNumber = null, bool allEntries = false, bool filterByDate = true, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? accountCode = null, string? costCenter = null, string? originSource = null, string? beneficiary = null, string? reference = null, CancellationToken ct = default);

    // Wave 2 (L1134 brwReportePreeliminarDIOT.aspx)
    Task<Result<Vortex.Application.Features.GeneralLedger.Dtos.DiotPreliminaryReportWave02Dto>> QueryDiotPreliminaryWave02Async(int companyId, int? fiscalYear = null, int? fiscalMonth = null, string? vendorRfc = null, string? vendorName = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.GeneralLedger.Dtos.ExportDiotBatchLayoutWave02Response>> ExportDiotBatchLayoutWave02Async(int companyId, Vortex.Application.Features.GeneralLedger.Dtos.ExportDiotBatchLayoutWave02Request request, CancellationToken ct = default);

    // Wave 4 (L1223 brwTraspasoMovimientosCuentas.aspx)
    Task<Result<Vortex.Application.Features.GeneralLedger.Dtos.AccountMovementsBrowserWave04ResponseDto>> GetAccountMovementsForTransferWave04Async(int companyId, string? accountCode = null, DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Features.GeneralLedger.Dtos.TransferAccountMovementsResultWave04Dto>> TransferAccountMovementsWave04Async(int companyId, Vortex.Application.Features.GeneralLedger.Dtos.TransferAccountMovementsWave04Request request, string user = "system", CancellationToken ct = default);

    // Wave 7 (L1445, L1448, L1530, L1531)
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FinancialStatementAccountRowWave07Dto>>> GetFinancialStatementAccountsWave07Async(int companyId, string statementType = "BALANCE", string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyPickActionResultWave07Dto>> UpdateFinancialStatementAccountMappingWave07Async(int companyId, Vortex.Application.Dtos.ToggleFinancialAccountMappingWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AccountingAuxRowWave07Dto>>> GetAccountingAuxiliaryWave07Async(int companyId, string? accountCode = null, bool fiscalOnly = false, DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken ct = default);
}
