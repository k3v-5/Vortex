using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public Task<Result<int>> ManageInspectionImageWave10Async(
        int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default)
        => YardManagementService.ManageInspectionImageCoreWave10Async(_context, companyId, request, user, ct);
}
