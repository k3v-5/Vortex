using Vortex.Application.Features.ElectronicAccounting.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ElectronicAccounting.Services;

public interface IElectronicAccountingService
{
    Task<Result<AccountingAccountDto>> CreateAccountAsync(CreateAccountingAccountRequest request, CancellationToken ct = default);
    Task<Result<List<AccountingAccountDto>>> GetAccountsAsync(int companyId, CancellationToken ct = default);
    Task<Result<JournalVoucherDto>> CreateJournalVoucherAsync(CreateJournalVoucherRequest request, CancellationToken ct = default);
    Task<Result<List<JournalVoucherDto>>> GetJournalVouchersAsync(int companyId, int? fiscalYear = null, int? periodNumber = null, string? voucherType = null, CancellationToken ct = default);
    Task<Result<JournalVoucherDto>> GetJournalVoucherByIdAsync(int id, CancellationToken ct = default);
    Task<Result<AccountingPeriodDto>> ChangePeriodStatusAsync(ChangeAccountingPeriodStatusRequest request, CancellationToken ct = default);
    Task<Result<List<AccountingPeriodDto>>> GetPeriodsAsync(int companyId, int fiscalYear, CancellationToken ct = default);
    Task<Result<TrialBalanceReportDto>> GetTrialBalanceAsync(int companyId, int fiscalYear, int periodNumber, CancellationToken ct = default);
    Task<Result<SatXmlBatchDto>> GenerateSatXmlAsync(GenerateSatXmlRequest request, CancellationToken ct = default);
    Task<Result<List<SatXmlBatchDto>>> GetSatXmlBatchesAsync(int companyId, int fiscalYear, CancellationToken ct = default);
    Task<Result<ElectronicAccountingSummaryDto>> GetSummaryAsync(int companyId, int fiscalYear, CancellationToken ct = default);

    Task<Result<AccountingAccountLegacyCatalogsDto>> RefreshAndGetAccountCatalogTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AccountingAccountCatalogOptionDto>>> GetAccountCatalogTypesByGroupAsync(int companyId, string catalogGroup, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AccountingAccountLegacyDto>>> SearchAccountingAccountsLegacyAsync(int companyId, int? id, string? accountNumber, string? parentAccountName, CancellationToken ct = default);
    Task<Result<AccountingAccountLegacyDto>> GetAccountingAccountLegacyByIdOrCodeAsync(int companyId, int? id, string? accountNumber, CancellationToken ct = default);
    Task<Result<AccountingAccountLegacyDto>> SaveAccountingAccountLegacyAsync(int companyId, SaveAccountingAccountLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<AccountingAccountMassUpdateResultDto>> MassUpdateAccountingAccountsLegacyAsync(int companyId, AccountingAccountMassUpdateRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteAccountingAccountLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.IncomeStatementMajorCategoryLegacyDto>> SaveIncomeStatementMajorCategoryLegacyAsync(Vortex.Application.Dtos.SaveIncomeStatementMajorCategoryLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIncomeStatementMajorCategoryLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.IncomeStatementMajorCategoryLegacyDto>>> GetIncomeStatementMajorCategoriesLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<Vortex.Application.Dtos.IncomeStatementLayoutConfigurationLegacyDto>> SaveIncomeStatementLayoutConfigurationLegacyAsync(Vortex.Application.Dtos.SaveIncomeStatementLayoutConfigurationLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIncomeStatementLayoutConfigurationLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.IncomeStatementLayoutConfigurationLegacyDto>>> GetIncomeStatementLayoutConfigurationsLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<(string Message, Vortex.Application.Dtos.IncomeStatementLayoutConfigurationLegacyDto Data)>> SaveIncomeStatementNamedConfigurationLegacyAsync(Vortex.Application.Dtos.SaveIncomeStatementLayoutConfigurationLegacyRequest request, CancellationToken ct = default);
    Task<Result<(string Message, Vortex.Application.Dtos.IncomeStatementLayoutConfigurationLegacyDto Data)>> DuplicateIncomeStatementConfigurationLegacyAsync(int companyId, int configurationId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IncomeStatementTreeConfigurationDto>> GetIncomeStatementTreeLegacyAsync(int companyId, int configurationId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IncomeStatementTitleNodeDto>> SaveIncomeStatementTitleLegacyAsync(Vortex.Application.Dtos.SaveIncomeStatementTitleRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIncomeStatementTitleLegacyAsync(int companyId, int titleId, string user, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.IncomeStatementTitleNodeDto>>> MoveIncomeStatementTitleLegacyAsync(int companyId, int titleId, string direction, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IncomeStatementSubtitleNodeDto>> SaveIncomeStatementSubtitleLegacyAsync(Vortex.Application.Dtos.SaveIncomeStatementSubtitleRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIncomeStatementSubtitleLegacyAsync(int companyId, int subtitleId, string user, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.IncomeStatementSubtitleNodeDto>>> MoveIncomeStatementSubtitleLegacyAsync(int companyId, int subtitleId, string direction, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IncomeStatementAccountNodeDto>> AddIncomeStatementAccountLegacyAsync(Vortex.Application.Dtos.AddIncomeStatementAccountRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIncomeStatementAccountLegacyAsync(int companyId, int accountNodeId, string user, CancellationToken ct = default);
    Task<Result<System.Collections.Generic.IReadOnlyList<Vortex.Application.Dtos.IncomeStatementAccountNodeDto>>> MoveIncomeStatementAccountLegacyAsync(int companyId, int accountNodeId, string direction, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.IncomeStatementRelatedTitleDto>> AddIncomeStatementRelatedTitleLegacyAsync(Vortex.Application.Dtos.AddIncomeStatementRelatedTitleRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteIncomeStatementRelatedTitleLegacyAsync(int companyId, int linkId, string user, CancellationToken ct = default);

    // Sub-lot D-01.192: L1038 brwReporteBalanzaComprobacion.aspx & L1039 brwReporteBalanzaFiscal.aspx
    Task<Result<System.Collections.Generic.IReadOnlyList<int>>> ListElectronicAccountingAccountLevelsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyTrialBalanceAccountLookupDto>> FindElectronicAccountingAccountLegacyAsync(int companyId, string accountNumber, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyTrialBalanceReportResultDto>> GetComprobacionTrialBalanceReportLegacyAsync(int companyId, bool isExtraordinaryPeriod = false, int? fiscalYear = null, int? periodNumber = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? accountStart = null, string? accountEnd = null, int? accountLevel = null, bool onlyAccountsWithMovement = false, bool includeInitialBalances = true, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyTrialBalanceReportResultDto>> GetFiscalTrialBalanceReportLegacyAsync(int companyId, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? voucherStatus = null, string? accountStart = null, string? accountEnd = null, int? accountLevel = null, bool onlyAccountsWithMovement = false, bool includeInitialBalances = true, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LegacyTrialBalanceXmlExportDto>> GetComprobacionTrialBalanceSatXmlLegacyAsync(int companyId, int fiscalYear, int periodNumber, string? sendType = null, string? companyRfc = null, CancellationToken ct = default);
}
