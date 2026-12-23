using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    // Wave 7 (L1460, L1470, L1472, L1475, L1478, L1480-L1482, L1522-L1523, L1525, L1527)
    Task<Result<IReadOnlyList<TollDisputeClaimRowWave07Dto>>> GetTollDisputesWave07Async(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> UpsertOrCancelTollDisputeWave07Async(int companyId, UpsertTollDisputeWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<UnitDocAttachmentRowWave07Dto>>> GetUnitDocumentAttachmentsWave07Async(int companyId, int unitId, string? category = null, CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> AttachOrDeleteUnitDocumentWave07Async(int companyId, AttachOrDeleteUnitDocWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> AddLocalityPostalCodeWave07Async(int companyId, AddLocalityPostalCodeWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> ToggleMenuReportModuleAccessWave07Async(int companyId, ToggleMenuOrReportAccessWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> AssignOrDismountUnitTireWave07Async(int companyId, AssignOrDismountTireWave07Request request, string user = "system", CancellationToken ct = default);
    Task<Result<LegacyPickActionResultWave07Dto>> ToggleUnitMaintenanceRelationWave07Async(int companyId, ToggleUnitMaintenanceRelationWave07Request request, string user = "system", CancellationToken ct = default);
}
