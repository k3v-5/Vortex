using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<IReadOnlyList<MasterFreightOrderReportItemWave17Dto>>> GetMasterFreightOrdersReportWave17Async(
        int companyId, string? statusFilter = null, string? folioFilter = null, CancellationToken ct = default);
}
