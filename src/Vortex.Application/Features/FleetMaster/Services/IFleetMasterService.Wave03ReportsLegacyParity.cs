using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    // Wave 3 (L1162, L1164, L1165, L1166, L1167, L1174, L1192, L1197, L1198)
    Task<Result<TrafficMasterReportWave03Dto>> QueryTrafficMasterReportWave03Async(int companyId, string? groupBy = "CUSTOMER", string? customerSearch = null, string? status = null, DateTime? startDateUtc = null, DateTime? endDateUtc = null, CancellationToken ct = default);
    Task<Result<UnitsMasterReportWave03Dto>> QueryUnitsMasterReportWave03Async(int companyId, string? unitCode = null, string? unitType = null, string? status = null, CancellationToken ct = default);
    Task<Result<ExportUnitsMasterWave03Response>> ExportUnitsMasterWave03Async(int companyId, ExportUnitsMasterWave03Request request, CancellationToken ct = default);
    Task<Result<TripsGenericReportWave03Dto>> QueryTripsGenericReportWave03Async(int companyId, string? folio = null, string? tripType = null, string? status = null, CancellationToken ct = default);
    Task<Result<TripsWithoutRateReportWave03Dto>> QueryTripsWithoutRateReportWave03Async(int companyId, string? customerSearch = null, string? folio = null, CancellationToken ct = default);
    Task<Result<UpdateTripControlDeskStatusWave03Response>> UpdateTripControlDeskStatusWave03Async(int companyId, UpdateTripControlDeskStatusWave03Request request, CancellationToken ct = default);
    Task<Result<VinsBillingReportWave03Dto>> QueryVinsBillingReportWave03Async(int companyId, string? corridorType = null, string? vin = null, string? customerSearch = null, CancellationToken ct = default);
    Task<Result<BusinessUnitsSummaryReportWave03Dto>> QueryBusinessUnitsSummaryWave03Async(int companyId, string? unitType = null, CancellationToken ct = default);
    Task<Result<SerialNumberTrackingReportWave03Dto>> QuerySerialNumberTrackingWave03Async(int companyId, string? serialOrVin = null, CancellationToken ct = default);
    Task<Result<OwnerGeneratedTripsReportWave03Dto>> QueryOwnerGeneratedTripsWave03Async(int companyId, string? unitNumber = null, string? status = null, CancellationToken ct = default);
    Task<Result<CancelOwnerGeneratedTripWave03Response>> CancelOwnerGeneratedTripWave03Async(int companyId, int recordId, string? performedBy = null, CancellationToken ct = default);
    Task<Result<UnitInsurancesMonitorReportWave03Dto>> QueryUnitInsurancesMonitorWave03Async(int companyId, string? unitNumber = null, string? insurerSearch = null, bool? onlyExpired = null, CancellationToken ct = default);
}
