using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IVacationNonTakenLegacyService
{
    Task<Result<VacationNonTakenWorkerSummaryDto>> GetWorkerSummaryAsync(
        int companyId,
        int employeeId,
        int? vacationPeriodId,
        CancellationToken ct = default);

    Task<Result<VacationNonTakenPayrollSettlementDto>> SaveAsync(
        SaveVacationNonTakenPayrollRequest request,
        CancellationToken ct = default);

    Task<Result<bool>> DeleteAsync(
        DeleteVacationNonTakenPayrollRequest request,
        CancellationToken ct = default);
}
