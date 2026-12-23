using Vortex.Common.Results;
using Vortex.Application.Features.SpecializedDispatch.Dtos;

namespace Vortex.Application.Features.SpecializedDispatch.Services;

public interface ISpecializedDispatchService
{
    Task<Result<SpecializedDispatchSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<List<SpecializedDispatchOrderDto>>> GetDispatchesAsync(int companyId, string? dispatchType = null, string? status = null, CancellationToken ct = default);
    Task<Result<SpecializedDispatchOrderDto>> GetDispatchByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<SpecializedDispatchOrderDto>> CreateDispatchAsync(int companyId, string user, CreateSpecializedDispatchRequest req, CancellationToken ct = default);

    Task<Result<List<ReturnTripOrderDto>>> GetReturnTripsAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<ReturnTripOrderDto>> GetReturnTripByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<ReturnTripOrderDto>> CreateReturnTripAsync(int companyId, string user, CreateReturnTripRequest req, CancellationToken ct = default);
    Task<Result<ReturnTripOrderDto>> AuthorizeReturnTripAsync(int id, int companyId, string user, AuthorizeReturnTripRequest req, CancellationToken ct = default);

    Task<Result<List<SpecialRouteDto>>> GetSpecialRoutesAsync(int companyId, CancellationToken ct = default);
    Task<Result<SpecialRouteDto>> GetSpecialRouteByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<SpecialRouteDto>> CreateSpecialRouteAsync(int companyId, string user, CreateSpecialRouteRequest req, CancellationToken ct = default);

    Task<Result<List<MyScaniaTelemetrySnapshotDto>>> GetMyScaniaSnapshotsAsync(int companyId, CancellationToken ct = default);
    Task<Result<MyScaniaTelemetrySnapshotDto>> SyncMyScaniaTelemetryAsync(int companyId, string user, SyncMyScaniaTelemetryRequest req, CancellationToken ct = default);

    Task<Result<List<UnitBaseReallocationDto>>> GetBaseReallocationsAsync(int companyId, CancellationToken ct = default);
    Task<Result<UnitBaseReallocationDto>> ReallocateUnitBaseAsync(int companyId, string user, ReallocateUnitBaseRequest req, CancellationToken ct = default);

    Task<Result<List<UnitClientRetentionHoldDto>>> GetRetentionHoldsAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<UnitClientRetentionHoldDto>> CreateRetentionHoldAsync(int companyId, string user, RegisterUnitRetentionHoldRequest req, CancellationToken ct = default);
    Task<Result<UnitClientRetentionHoldDto>> ReleaseRetentionHoldAsync(int id, int companyId, string user, ReleaseUnitHoldRequest req, CancellationToken ct = default);

    Task<Result<List<UnitEquipmentRelationDto>>> GetEquipmentRelationsAsync(int companyId, bool? activeOnly = null, CancellationToken ct = default);
    Task<Result<UnitEquipmentRelationDto>> CoupleEquipmentAsync(int companyId, string user, CoupleEquipmentRelationRequest req, CancellationToken ct = default);
    Task<Result<UnitEquipmentRelationDto>> DecoupleEquipmentAsync(int id, int companyId, string user, DecoupleEquipmentRelationRequest req, CancellationToken ct = default);

    Task<Result<List<CarrierInstructionDto>>> GetCarrierInstructionsAsync(int companyId, CancellationToken ct = default);
    Task<Result<CarrierInstructionDto>> UpdateCarrierInstructionAsync(int companyId, string user, UpdateCarrierInstructionRequest req, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AutomaticReportCatalogItemDto>>> ListReturnTypesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReturnOrderLegacyDetailDto>> GetReturnOrderLegacyByIdAsync(int companyId, int returnTripOrderId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReturnOrderLegacyDetailDto>> SaveReturnDestinationLegacyAsync(int companyId, Vortex.Application.Dtos.SaveReturnOrderLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ReturnOrderLegacyDetailDto>> GenerateReturnOrderLegacyAsync(int companyId, Vortex.Application.Dtos.GenerateReturnOrderLegacyRequest request, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SpecialRouteBaseOptionLegacyDto>>> ListSpecialRouteBasesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SpecialRouteLegacyDto>> GetSpecialRouteLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SpecialRouteSaveLegacyResultDto>> SaveSpecialRouteLegacyAsync(int companyId, Vortex.Application.Dtos.SaveSpecialRouteLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteSpecialRouteLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SpecialRouteSaveLegacyResultDto>> AddSpecialRouteSegmentLegacyAsync(int companyId, Vortex.Application.Dtos.AddSpecialRouteSegmentLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteSpecialRouteSegmentLegacyAsync(int companyId, int routeId, int segmentLinkId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.SpecialRouteSegmentsDetailSummaryDto>> GetSpecialRouteSegmentsDetailLegacyAsync(int companyId, int routeId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SpecialRouteExtraDieselFamilyLegacyDto>>> CalculateExtraDieselByFamilyLegacyAsync(int companyId, int routeId, decimal extraDieselKm, CancellationToken ct = default);
}
