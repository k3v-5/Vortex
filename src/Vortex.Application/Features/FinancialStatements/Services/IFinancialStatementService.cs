using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FinancialStatements.Services;

public interface IFinancialStatementService
{
    Task<Result<FinancialStatementKpisDto>> GetFinancialKpisAsync(int companyId, int year, int month, CancellationToken ct = default);
    Task<Result<List<FinancialStatementConfigurationDto>>> GetConfigurationsAsync(int companyId, string? statementType, CancellationToken ct = default);
    Task<Result<FinancialStatementConfigurationDto>> GetConfigurationByIdAsync(int id, CancellationToken ct = default);
    Task<Result<FinancialStatementConfigurationDto>> CreateConfigurationAsync(int companyId, CreateFinancialStatementConfigurationCommand cmd, string user, CancellationToken ct = default);
    Task<Result<FinancialStatementConfigurationDto>> UpdateConfigurationAsync(int id, UpdateFinancialStatementConfigurationCommand cmd, string user, CancellationToken ct = default);
    Task<Result<bool>> DeleteConfigurationAsync(int id, string user, CancellationToken ct = default);

    Task<Result<FinancialStatementSectionDto>> CreateSectionAsync(int companyId, CreateFinancialStatementSectionCommand cmd, string user, CancellationToken ct = default);
    Task<Result<FinancialStatementAccountMappingDto>> MapAccountAsync(int companyId, MapAccountToSectionCommand cmd, string user, CancellationToken ct = default);
    Task<Result<bool>> DeleteAccountMappingAsync(int mappingId, string user, CancellationToken ct = default);

    Task<Result<List<GeneralBalanceAccountItemDto>>> GetGeneralBalanceItemsAsync(int companyId, string? group1 = null, CancellationToken ct = default);
    Task<Result<GeneralBalanceAccountItemDto>> GetGeneralBalanceItemByIdAsync(int id, CancellationToken ct = default);
    Task<Result<GeneralBalanceAccountItemDto>> SaveGeneralBalanceItemAsync(int companyId, SaveGeneralBalanceItemCommand cmd, string user, CancellationToken ct = default);
    Task<Result<bool>> DeleteGeneralBalanceItemAsync(int id, string user, CancellationToken ct = default);

    Task<Result<FinancialStatementReportResultDto>> GenerateIncomeStatementReportAsync(int companyId, GenerateFinancialStatementReportQuery query, CancellationToken ct = default);
    Task<Result<FinancialStatementReportResultDto>> GenerateBalanceSheetReportAsync(int companyId, GenerateFinancialStatementReportQuery query, CancellationToken ct = default);
    Task<Result<TrialBalanceReportResultDto>> GenerateFiscalTrialBalanceReportAsync(int companyId, GenerateTrialBalanceReportQuery query, CancellationToken ct = default);

    Task<Result<List<AccountingPeriodControlDto>>> GetAccountingPeriodsAsync(int companyId, int fiscalYear, CancellationToken ct = default);
    Task<Result<AccountingPeriodControlDto>> ClosePeriodAsync(int companyId, CloseAccountingPeriodCommand cmd, string user, CancellationToken ct = default);

    Task<Result<List<CompanyAccountingParameterDto>>> GetAccountingParametersAsync(int companyId, string? grouping, CancellationToken ct = default);
    Task<Result<CompanyAccountingParameterDto>> UpdateAccountingParameterAsync(int id, UpdateCompanyAccountingParameterCommand cmd, string user, CancellationToken ct = default);

    Task<Result<AccountingAuxiliaryLedgerResultDto>> GetAuxiliaryLedgerAsync(int companyId, AccountingAuxiliaryLedgerQuery query, CancellationToken ct = default);
    Task<Result<bool>> TransferJournalDetailMovementAsync(int companyId, TransferPolicyDetailMovementCommand cmd, string user, CancellationToken ct = default);

    Task<Result<List<Vortex.Application.Dtos.AccountingParameterLegacyDto>>> GetAccountingParametersLegacyAsync(int companyId, string? grouping = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingParameterLegacyDto>> GetAccountingParameterLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingParameterLegacyDto>> InsertAccountingParameterLegacyAsync(Vortex.Application.Dtos.SaveAccountingParameterLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.AccountingParameterLegacyDto>> UpdateAccountingParameterLegacyAsync(int companyId, int id, Vortex.Application.Dtos.SaveAccountingParameterLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteAccountingParameterLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
