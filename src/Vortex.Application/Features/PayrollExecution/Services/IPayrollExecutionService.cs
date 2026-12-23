using Vortex.Application.Features.PayrollExecution.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.PayrollExecution.Services;

public interface IPayrollExecutionService
{
    Task<Result<IReadOnlyList<PayrollPeriodSummaryDto>>> GetPeriodsAsync(int companyId, int? year = null, CancellationToken ct = default);
    Task<Result<int>> CreatePeriodAsync(CreatePayrollPeriodRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<bool>> ClosePeriodAsync(int id, string currentUser, CancellationToken ct = default);

    Task<Result<IReadOnlyList<PayrollReceiptSummaryDto>>> GetReceiptsAsync(int companyId, int? periodId = null, string? status = null, CancellationToken ct = default);
    Task<Result<PayrollReceiptDetailsDto>> GetReceiptByIdAsync(int id, CancellationToken ct = default);
    Task<Result<int>> CalculateReceiptAsync(CalculatePayrollReceiptRequest request, string currentUser, CancellationToken ct = default);
    Task<Result<bool>> AuthorizeReceiptAsync(AuthorizePayrollReceiptRequest request, CancellationToken ct = default);
    Task<Result<PayrollReceiptStampDto>> StampReceiptAsync(int id, string currentUser, CancellationToken ct = default);

    Task<Result<IReadOnlyList<EmployeeLoanSummaryDto>>> GetLoansAsync(int companyId, int? employeeId = null, string? status = null, CancellationToken ct = default);
    Task<Result<int>> CreateLoanAsync(CreateEmployeeLoanRequest request, string currentUser, CancellationToken ct = default);

    Task<Result<PayrollExecutionDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
}
