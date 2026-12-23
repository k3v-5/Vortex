using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.TripLogistics.Services;

public interface ITripLogisticsService
{

    Task<Result<IReadOnlyList<TripMasterLogDto>>> GetMasterLogsAsync(CancellationToken cancellationToken = default);
    Task<Result<TripMasterLogDto>> GetMasterLogByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<TripMasterLogDto>> CreateMasterLogAsync(CreateTripMasterLogRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripMasterLogDto>> UpdateMasterLogStatusAsync(int id, UpdateTripMasterLogStatusRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripLogisticsTrackingRecordDto>>> GetTrackingRecordsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default);
    Task<Result<TripLogisticsTrackingRecordDto>> CreateTrackingRecordAsync(CreateTripTrackingRecordRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CargoLashingAssignmentDto>>> GetLashingAssignmentsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default);
    Task<Result<CargoLashingAssignmentDto>> CreateLashingAssignmentAsync(CreateCargoLashingAssignmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripEmptyLegRecordDto>>> GetEmptyLegsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default);
    Task<Result<TripEmptyLegRecordDto>> CreateEmptyLegAsync(CreateTripEmptyLegRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripEmptyLegRecordDto>> AuthorizeEmptyLegAsync(int id, AuthorizeTripEmptyLegRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripLogCancellationRecordDto>>> GetCancellationsAsync(CancellationToken cancellationToken = default);
    Task<Result<TripLogCancellationRecordDto>> CreateCancellationAsync(CreateTripCancellationRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripLogCancellationRecordDto>> DictamineCancellationAsync(int id, DictamineTripCancellationRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripFuelConciliationRecordDto>>> GetFuelConciliationsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default);
    Task<Result<TripFuelConciliationRecordDto>> CreateFuelConciliationAsync(CreateTripFuelConciliationRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripCustomerOrderLinkDto>>> GetCustomerOrderLinksByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default);
    Task<Result<TripCustomerOrderLinkDto>> CreateCustomerOrderLinkAsync(CreateTripCustomerOrderLinkRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<TripEventObservationRecordDto>>> GetObservationsByTripIdAsync(int tripMasterLogId, CancellationToken cancellationToken = default);
    Task<Result<TripEventObservationRecordDto>> CreateObservationAsync(CreateTripEventObservationRequest request, CancellationToken cancellationToken = default);

    Task<Result<TripLogisticsSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EmptyTripDispatchLogDto>>> GetEmptyTripDispatchLogsAsync(CancellationToken cancellationToken = default);
    Task<Result<EmptyTripDispatchLogDto>> GetEmptyTripDispatchLogByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<EmptyTripDispatchLogDto>> SaveEmptyTripDispatchLogAsync(SaveEmptyTripDispatchLogRequest request, CancellationToken cancellationToken = default);
    Task<Result<EmptyTripDispatchLogDto>> GenerateEmptyTripDocumentationAsync(int id, bool withoutRouteStretchesMode = false, CancellationToken cancellationToken = default);

    // Sub-lot D-01.190: L1022 brwRelacionarCargasBitacoras.aspx & L1027 brwRelacionPedidoBitacora.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FuelLoadBitacoraBrowseItemLegacyDto>>> QueryFuelLoadsForBitacoraLegacyAsync(int companyId, bool showLinked = false, int? loadId = null, int? tripMasterLogId = null, string? vendorSearch = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.FuelLoadBitacoraBrowseItemLegacyDto>>> AssignFuelLoadsToBitacoraLegacyAsync(Vortex.Application.Dtos.BatchAssignFuelLoadsBitacoraLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DetachFuelLoadsFromBitacoraLegacyAsync(Vortex.Application.Dtos.BatchFuelLoadsActionLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> HideOrDeleteFuelLoadsLegacyAsync(Vortex.Application.Dtos.BatchFuelLoadsActionLegacyRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CustomerOrderTripCandidateLegacyDto>>> QueryCustomerOrdersForTripLinkLegacyAsync(int companyId, int? customerOrderId = null, string? customerSearch = null, bool showAlreadyLinked = false, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.CustomerOrderTripCandidateLegacyDto>>> LinkCustomerOrdersToTripLegacyAsync(Vortex.Application.Dtos.BatchLinkCustomerOrdersTripLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> UnlinkCustomerOrderFromTripLegacyAsync(int companyId, int orderLinkId, string? user = null, CancellationToken cancellationToken = default);

    // Sub-lot D-01.191: L1029 brwReporteAdjuntosDeEntregas.aspx
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.DeliveryAttachmentReportItemLegacyDto>>> QueryDeliveryAttachmentsReportLegacyAsync(int companyId, string? folio = null, string? unitSearch = null, string? operatorSearch = null, bool? hasDocuments = null, bool? releasedOnly = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.DeliveryAttachmentReportItemLegacyDto>> SaveTripLiberationCheckLegacyAsync(Vortex.Application.Dtos.SaveTripLiberationCheckLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> BatchLiberateTripsLegacyAsync(Vortex.Application.Dtos.BatchLiberateTripsLegacyRequest request, CancellationToken cancellationToken = default);
}
