using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<string>> RecordExternalMaintReceptionDateWave11Async(int companyId, int workOrderId, DateTime receptionDateUtc, string user = "system", CancellationToken ct = default);
}
