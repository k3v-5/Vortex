using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Payroll;

public partial interface IPayrollService
{
    Task<Result<IReadOnlyList<WorkerStampingRequirementWave13Dto>>> GetWorkerStampingRequirementsWave13Async(
        int companyId, string? statusFilter = null, string? search = null, CancellationToken ct = default);

    Task<Result<int>> AttachBeneficiaryDocumentWave13Async(
        int companyId, RegisterTypedAttachmentWave13Request request, string user = "system", CancellationToken ct = default);
}
