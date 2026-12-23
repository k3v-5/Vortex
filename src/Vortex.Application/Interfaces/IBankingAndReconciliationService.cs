using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IBankingAndReconciliationService
{
    Task<Result<List<BankingInstitutionDto>>> GetBankingInstitutionsAsync(int companyId, CancellationToken ct = default);
    Task<Result<BankingInstitutionDto>> GetBankingInstitutionByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<BankingInstitutionDto>> UpdateBankingInstitutionAsync(int companyId, UpsertBankingInstitutionDto dto, int? id = null, CancellationToken ct = default);
    Task<Result<bool>> DeleteBankingInstitutionAsync(int companyId, int id, string user, CancellationToken ct = default);

    Task<Result<List<CorporateBankAccountDto>>> GetCompanyBankAccountsAsync(int companyId, CancellationToken ct = default);
    Task<Result<CorporateBankAccountDto>> UpdateCompanyBankAccountAsync(int companyId, UpsertCorporateBankAccountDto dto, int? id = null, CancellationToken ct = default);

    Task<Result<List<BeneficiaryBankAccountDto>>> GetBeneficiaryBankAccountsAsync(int companyId, string? beneficiaryType = null, CancellationToken ct = default);
    Task<Result<BeneficiaryBankAccountDto>> UpdateBeneficiaryBankAccountAsync(int companyId, UpsertBeneficiaryBankAccountDto dto, int? id = null, CancellationToken ct = default);

    Task<Result<List<TreasuryMovementDto>>> GetTreasuryMovementsAsync(int companyId, int? bankAccountId = null, int? year = null, int? month = null, CancellationToken ct = default);
    Task<Result<TreasuryMovementDto>> CreateTreasuryMovementAsync(int companyId, RegisterTreasuryMovementDto dto, string user, CancellationToken ct = default);

    Task<Result<List<InterbankTransferDto>>> GetInterbankTransfersAsync(int companyId, CancellationToken ct = default);
    Task<Result<InterbankTransferDto>> ProcessInterbankTransferAsync(int companyId, ExecuteInterbankTransferDto dto, string user, CancellationToken ct = default);

    Task<Result<List<BankReconciliationPeriodDto>>> GetReconciliationPeriodsAsync(int companyId, int? bankAccountId = null, int? year = null, CancellationToken ct = default);
    Task<Result<BankReconciliationPeriodDto>> OpenReconciliationPeriodAsync(int companyId, OpenBankReconciliationPeriodDto dto, string user, CancellationToken ct = default);
    Task<Result<BankReconciliationPeriodDto>> CloseReconciliationPeriodAsync(int companyId, CloseBankReconciliationPeriodDto dto, string user, CancellationToken ct = default);
    Task<Result<BankReconciliationPeriodDto>> ReopenReconciliationPeriodAsync(int companyId, int periodId, string user, CancellationToken ct = default);

    Task<Result<List<BankStatementImportItemDto>>> GetStatementItemsAsync(int companyId, int periodId, CancellationToken ct = default);
    Task<Result<int>> ImportBankStatementAsync(int companyId, ImportBankStatementRequestDto request, string user, CancellationToken ct = default);
    Task<Result<AutoReconciliationExecutionResultDto>> ProcessAutoReconciliationAsync(int companyId, int periodId, string user, CancellationToken ct = default);
    Task<Result<bool>> ManualMatchAsync(int companyId, ManualReconcileMatchDto matchDto, string user, CancellationToken ct = default);

    Task<Result<BankingKpiSummaryDto>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);
}
