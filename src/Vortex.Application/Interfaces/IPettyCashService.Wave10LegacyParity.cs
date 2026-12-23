using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<int>> ManagePettyCashMovementEvidenceWave10Async(int companyId, PettyCashAttachmentWave08Request request, string user = "system", CancellationToken ct = default);
}
