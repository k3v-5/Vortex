using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<decimal>> UpdateScheduledDeductionAmountWave10Async(int companyId, UpdateScheduledDeductionWave10Request request, string user = "system", CancellationToken ct = default);
    Task<Result<int>> ManageDisabilityAttachmentWave10Async(int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default);
}
