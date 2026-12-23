using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IBankingTreasuryService
{
    Task<Result<BankingTreasuryDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
    Task<Result<List<CompanyBankAccountDto>>> GetCompanyBankAccountsAsync(int? companyId = null, CancellationToken cancellationToken = default);
    Task<Result<List<BankMovementSummaryDto>>> GetBankMovementsAsync(int? accountId = null, string? status = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken cancellationToken = default);
    Task<Result<List<BankInternalTransferDto>>> GetInternalTransfersAsync(int? sourceAccountId = null, int? destAccountId = null, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<BankInternalTransferDto>> CreateInternalTransferAsync(CreateBankInternalTransferRequest request, CancellationToken cancellationToken = default);
    Task<Result<BankElectronicStatementBatchDto>> ImportBankStatementAsync(ImportBankStatementRequest request, CancellationToken cancellationToken = default);
    Task<Result<AutoReconcileResultDto>> AutoReconcileStatementAsync(AutoReconcileStatementRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<BankBeneficiaryAccountDto>>> GetBeneficiaryAccountsAsync(string? beneficiaryType = null, CancellationToken cancellationToken = default);
    Task<Result<BankBeneficiaryAccountDto>> CreateBeneficiaryAccountAsync(RegisterBankBeneficiaryAccountRequest request, CancellationToken cancellationToken = default);
    Task<Result<BankDisbursementLayoutDto>> GenerateDisbursementLayoutAsync(GenerateDisbursementLayoutRequest request, CancellationToken cancellationToken = default);
    Task<Result<BankConciliationAuditRecordDto>> CloseConciliationAsync(CloseBankConciliationRequest request, CancellationToken cancellationToken = default);
    Task<Result<List<BankConciliationAuditRecordDto>>> GetConciliationAuditRecordsAsync(int? accountId = null, string? periodCode = null, CancellationToken cancellationToken = default);
}
