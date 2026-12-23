using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface ITireManagementService
{
    Task<Result<string>> AssignTireAndRegisterInspectionWave21Async(
        TireAssignmentInspectionWave21Request request,
        CancellationToken cancellationToken = default);
}
