using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IYardManagementService
{
    Task<Result<int>> ManageInspectionImageWave10Async(int companyId, ManageDigitalAttachmentWave10Request request, string user = "system", CancellationToken ct = default);
}
