using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    // Wave 4 (L1227-L1231, L1235, L1247-L1250)
    Task<Result<IReadOnlyList<UnitsMasterRowWave04Dto>>> GetUnitsMasterBrowserWave04Async(int companyId, string? unitType = null, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<UnreleasedUnitHoldRowWave04Dto>>> GetUnreleasedUnitsHoldsWave04Async(int companyId, int? customerId = null, bool? onlyPending = null, CancellationToken ct = default);
    Task<Result<UnitsByBaseResponseWave04Dto>> GetUnitsByBaseWave04Async(int companyId, int? baseId = null, CancellationToken ct = default);
    Task<Result<ReassignUnitBaseResultWave04Dto>> ReassignUnitBaseWave04Async(int companyId, ReassignUnitBaseWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<UnitAdditionalInsuranceRowWave04Dto>>> GetUnitAdditionalInsurancesWave04Async(int companyId, int? unitId = null, string? status = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<UnitTollTagRowWave04Dto>>> GetUnitTollTagsWave04Async(int companyId, int? unitId = null, string? status = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<IntermodalManeuverVoucherRowWave04Dto>>> GetIntermodalManeuverVouchersWave04Async(int companyId, string? status = null, string? search = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<VinBitacoraLinkRowWave04Dto>>> GetVinBitacoraLinksWave04Async(int companyId, int? bitacoraId = null, bool? onlyLinked = null, string? search = null, CancellationToken ct = default);
    Task<Result<VinBitacoraLinkRowWave04Dto>> ToggleVinBitacoraLinkWave04Async(int companyId, ToggleVinBitacoraLinkWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<PreBitacoraVinRowWave04Dto>>> GetPreBitacoraVinsWave04Async(int companyId, int? preManifestId = null, string? search = null, CancellationToken ct = default);
    Task<Result<PreBitacoraVinRowWave04Dto>> UpdatePreBitacoraVinWave04Async(int companyId, UpdatePreBitacoraVinWave04Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<VinDistributorAddressRowWave04Dto>>> GetVinDistributorAddressesWave04Async(int companyId, string? search = null, CancellationToken ct = default);
    Task<Result<PendingVinBillingSummaryWave04Dto>> GetPendingVinBillingCountersWave04Async(int companyId, bool? onlyWithoutTariff = null, string? search = null, CancellationToken ct = default);
}
