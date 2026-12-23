using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces;

public interface IEmployeePersonalLoanService
{

    Task<Result<List<LoanAgreementTypeDto>>> GetLoanAgreementTypesAsync(int companyId, CancellationToken ct = default);
    Task<Result<LoanAgreementTypeDto>> CreateLoanAgreementTypeAsync(CreateLoanAgreementTypeDto dto, CancellationToken ct = default);
    Task<Result<LoanAgreementTypeDto>> UpdateLoanAgreementTypeAsync(int id, UpdateLoanAgreementTypeDto dto, CancellationToken ct = default);

    Task<Result<List<EmployeePersonalLoanDto>>> GetLoansAsync(int companyId, string? status = null, int? employeeId = null, CancellationToken ct = default);
    Task<Result<EmployeePersonalLoanDto>> GetLoanByIdAsync(int id, CancellationToken ct = default);
    Task<Result<SimulatedLoanScheduleResultDto>> CalculateLoanScheduleAsync(SimulateLoanScheduleDto dto, CancellationToken ct = default);
    Task<Result<EmployeePersonalLoanDto>> CreateLoanRequestAsync(CreatePersonalLoanRequestDto dto, CancellationToken ct = default);
    Task<Result<EmployeePersonalLoanDto>> ApproveLoanAsync(ApprovePersonalLoanDto dto, CancellationToken ct = default);
    Task<Result<EmployeePersonalLoanDto>> RejectLoanAsync(RejectPersonalLoanDto dto, CancellationToken ct = default);

    Task<Result<List<PersonalLoanInstallmentDto>>> GetLoanInstallmentsAsync(int loanId, CancellationToken ct = default);
    Task<Result<PersonalLoanInstallmentDto>> CreateInstallmentPaymentAsync(RecordInstallmentPaymentDto dto, CancellationToken ct = default);

    Task<Result<List<EmployeeSalaryAdvanceDto>>> GetSalaryAdvancesAsync(int companyId, string? status = null, int? employeeId = null, CancellationToken ct = default);
    Task<Result<EmployeeSalaryAdvanceDto>> CreateSalaryAdvanceAsync(CreateSalaryAdvanceDto dto, CancellationToken ct = default);
    Task<Result<EmployeeSalaryAdvanceDto>> ApproveSalaryAdvanceAsync(ApproveSalaryAdvanceDto dto, CancellationToken ct = default);
    Task<Result<EmployeeSalaryAdvanceDto>> RejectSalaryAdvanceAsync(RejectSalaryAdvanceDto dto, CancellationToken ct = default);

    Task<Result<List<PersonalLoanSettlementDto>>> GetSettlementsAsync(int companyId, CancellationToken ct = default);
    Task<Result<PersonalLoanSettlementDto>> ProcessSettlementAsync(ExecuteLoanSettlementDto dto, CancellationToken ct = default);

    Task<Result<AltaPrestamoSimulationResultLegacyDto>> SimulateAltaPrestamoLegacyAsync(SimulateAltaPrestamoLegacyRequest request, CancellationToken ct = default);
    Task<Result<EmployeePersonalLoanDto>> SaveAltaPrestamoLegacyAsync(SaveAltaPrestamoLegacyRequest request, CancellationToken ct = default);
}
