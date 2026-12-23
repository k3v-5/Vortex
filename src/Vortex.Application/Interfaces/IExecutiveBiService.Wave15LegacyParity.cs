using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IExecutiveBiService
{
    Task<Result<string>> ManageCompanyPortalConfigWave15Async(
        int companyId, CompanyPortalConfigWave15Request request, string user = "system", CancellationToken ct = default);
}
