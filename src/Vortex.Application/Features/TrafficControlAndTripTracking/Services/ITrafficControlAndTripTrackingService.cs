using Vortex.Application.Features.TrafficControlAndTripTracking.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.TrafficControlAndTripTracking.Services;

public interface ITrafficControlAndTripTrackingService
{
    Task<Result<TrafficControlKpiDto>> GetKpiMetricsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripTrackingLogEntryDto>>> GetTripTrackingLogsAsync(TripTrackingFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingLogEntryDto>> CreateTripTrackingLogAsync(RecordTripTrackingLogRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<MasterTrafficMonitoringItemDto>>> GetMasterTrafficMonitoringAsync(TrafficControlTowerFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<MasterTrafficMonitoringItemDto>> UpdateTrafficMonitoringStatusAsync(UpdateTrafficMonitoringStatusRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripReShipmentConfigurationDto>>> GetReShipmentsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TripReShipmentConfigurationDto>> CreateReShipmentAsync(CreateTripReShipmentRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripReShipmentConfigurationDto>> CompleteReShipmentAsync(CompleteTripReShipmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripOperationalAlertDto>>> GetOperationalAlertsAsync(OperationalAlertFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<TripOperationalAlertDto>> TriggerTripAlertAsync(TriggerTripAlertRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripOperationalAlertDto>> AcknowledgeAlertAsync(AcknowledgeTrafficAlertRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripOperationalAlertDto>> ResolveAlertAsync(ResolveTrafficAlertRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FleetEquipmentPlacementDto>>> GetEquipmentPlacementsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<FleetEquipmentPlacementDto>> CreateEquipmentPlacementAsync(CreateFleetEquipmentPlacementRequest request, CancellationToken cancellationToken = default);
    Task<Result<FleetEquipmentPlacementDto>> UpdateEquipmentPlacementStatusAsync(UpdateEquipmentPlacementStatusRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<TripProofOfDeliveryDocumentDto>>> GetProofOfDeliveryDocumentsAsync(int companyId, string? tripFolio, CancellationToken cancellationToken = default);
    Task<Result<TripProofOfDeliveryDocumentDto>> SubmitProofOfDeliveryAsync(SubmitTripProofOfDeliveryRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripProofOfDeliveryDocumentDto>> AuditProofOfDeliveryAsync(AuditProofOfDeliveryRequest request, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.PlacementLookupsLegacyDto>> GetPlacementLookupsLegacyAsync(int companyId, int? customerId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.PlacementUnitLookupLegacyDto>> FindUnitForPlacementLegacyAsync(int companyId, string economicNumber, CancellationToken cancellationToken = default);
    Task<Result<decimal>> CalculatePlacementTariffLegacyAsync(int companyId, int customerId, int destinationId, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EquipmentPlacementLegacyDto>> GetPlacementLegacyByIdAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.EquipmentPlacementLegacyDto>> SavePlacementLegacyAsync(int companyId, Vortex.Application.Dtos.SaveEquipmentPlacementLegacyRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeletePlacementLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.CompanyOperationalAlertBannerLegacyDto>> EvaluateCompanyAlertBannerLegacyAsync(
        Vortex.Application.Dtos.EvaluateCompanyAlertBannerLegacyRequest request,
        CancellationToken cancellationToken = default);
}
