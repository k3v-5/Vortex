using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.GeneralLedger;

public partial interface IGeneralLedgerService
{
    Task<Result<string>> AssignGlCostCenterAndPropertyTaxWave09Async(int companyId, GlCostCenterMappingWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<int>> BulkDeactivateGlAccountsWave09Async(int companyId, GlBulkDeactivateAccountsWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> UpsertPnlGlAccountWave09Async(int companyId, UpsertPnlGlAccountWave09Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> MarkClientBalanceUncollectibleWave09Async(int companyId, ClientUncollectibleBalanceWave09Request request, string user = "system", CancellationToken ct = default);
}
