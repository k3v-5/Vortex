using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.BankReconciliation.DTOs;

namespace Vortex.Application.Features.BankReconciliation.Services;

public interface IBankReconciliationService
{

    Task<Result<List<BankStatementItemDto>>> GetStatementItemsAsync(int companyId, int? bankAccountId, string? status, CancellationToken ct = default);
    Task<Result<BankStatementItemDto>> CreateStatementItemAsync(int companyId, CreateBankStatementItemRequest request, CancellationToken ct = default);

    Task<Result<List<BankReconciliationRecordDto>>> GetReconciliationRecordsAsync(int companyId, int? year, CancellationToken ct = default);
    Task<Result<BankReconciliationRecordDto>> GetReconciliationRecordByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<BankReconciliationRecordDto>> CreateReconciliationRecordAsync(int companyId, CreateBankReconciliationRecordRequest request, CancellationToken ct = default);

    Task<Result<AutoMatchReconciliationResultDto>> ProcessAutoMatchingAsync(int companyId, int recordId, CancellationToken ct = default);
    Task<Result<BankReconciliationMatchDto>> ProcessManualMatchAsync(int companyId, int recordId, ManualMatchReconciliationRequest request, CancellationToken ct = default);
    Task<Result<BankReconciliationRecordDto>> CloseReconciliationRecordAsync(int companyId, int recordId, CloseBankReconciliationRequest request, CancellationToken ct = default);

    Task<Result<CashFlowForecastProjectionDto>> GetCashFlowProjectionAsync(int companyId, CancellationToken ct = default);
    Task<Result<CashFlowForecastItemDto>> CreateCashFlowForecastItemAsync(int companyId, CreateCashFlowForecastItemRequest request, CancellationToken ct = default);

    Task<Result<BankReconciliationDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
}
