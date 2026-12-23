using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Application.Interfaces;

public interface IAccountingService
{

    Task<Result<ChartOfAccountDto>> CreateAccountAsync(CreateChartOfAccountRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ChartOfAccountDto>>> GetAccountsAsync(CancellationToken ct = default);
    Task<Result<string>> GenerateSatAccountsCatalogXmlAsync(CancellationToken ct = default);

    Task<Result<TrialBalanceDto>> GenerateTrialBalanceAsync(GenerateTrialBalanceRequest request, CancellationToken ct = default);
    Task<Result<TrialBalanceDto>> GetTrialBalanceByIdAsync(int id, CancellationToken ct = default);
    Task<Result<TrialBalanceEvaluationResult>> EvaluateTrialBalanceAsync(int id, CancellationToken ct = default);
    Task<Result<string>> GenerateSatTrialBalanceXmlAsync(int id, CancellationToken ct = default);

    Task<Result<AccountingVoucherDto>> CreateVoucherAsync(CreateAccountingVoucherRequest request, CancellationToken ct = default);
    Task<Result<AccountingVoucherDto>> GetVoucherByIdAsync(int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AccountingVoucherDto>>> GetVouchersByPeriodAsync(int fiscalYear, int fiscalMonth, CancellationToken ct = default);
    Task<Result<VoucherValidationResult>> AuditVoucherAsync(int voucherId, CancellationToken ct = default);
    Task<Result<string>> GenerateSatVouchersXmlAsync(int fiscalYear, int fiscalMonth, CancellationToken ct = default);

    Task<Result<IReadOnlyList<AccountingFiscalPeriodDto>>> GetFiscalPeriodsAsync(int fiscalYear, CancellationToken ct = default);
    Task<Result<PeriodClosureValidationResult>> CloseFiscalPeriodAsync(ClosePeriodRequest request, CancellationToken ct = default);
    Task<Result<AccountingFiscalPeriodDto>> ReopenFiscalPeriodAsync(ReopenPeriodRequest request, string userRole, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TaxCatalogLegacyDto>>> GetTaxesLegacyAsync(int? companyId, string? filter, CancellationToken ct = default);
    Task<Result<TaxCatalogLegacyDto>> GetTaxLegacyByIdAsync(int id, int? companyId, CancellationToken ct = default);
    Task<Result<TaxCatalogLegacyDto>> SaveTaxLegacyAsync(SaveTaxCatalogLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteTaxLegacyAsync(int id, int? companyId, string? user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TaxScopeCatalogItemDto>>> GetTaxScopesLegacyAsync(CancellationToken ct = default);
    Task<Result<TaxAccountingLookupDto>> LookupTaxAccountLegacyAsync(int? companyId, string accountPrefix, CancellationToken ct = default);
}
