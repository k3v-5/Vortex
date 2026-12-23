using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.YardManagement;

public partial interface IYardManagementService
{
    Task<Result<YardReportSummaryWave19Dto>> ExportYardReportWave19Async(
        int companyId,
        int? yardLocationId,
        CancellationToken cancellationToken = default);

    Task<Result<string>> SaveOrDeleteYardExitWave19Async(
        YardExitWave19Request request,
        CancellationToken cancellationToken = default);
}
