using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.GeneralLedger;

public partial interface IGeneralLedgerService
{
    Task<Result<IReadOnlyList<CostCenterItemWave08Dto>>> GetCostCentersWave08Async(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<string>> AssignCostCenterToJournalItemWave08Async(int companyId, CostCenterAssignmentWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<FiscalYearCloseWave08Response>> UpdateFiscalYearClosePeriodWave08Async(int companyId, FiscalYearCloseWave08Request request, string user = "system", CancellationToken ct = default);
}
