using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IDriverSettlementPayrollService
{
    Task<Result<IReadOnlyList<MassLiquidationReportItemWave19Dto>>> GetMassLiquidationReportWave19Async(
        int companyId,
        CancellationToken cancellationToken = default);
}
