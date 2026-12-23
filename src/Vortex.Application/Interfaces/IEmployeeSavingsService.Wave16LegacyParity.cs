using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSavingsService
{
    Task<Result<string>> GenerateSavingsContributionNotificationWave16Async(
        int companyId, SavingsFundNotificationWave16Request request, string user = "system", CancellationToken ct = default);
}
