using Vortex.Common.Results;
using Vortex.Application.Features.CustomerPortalTracking.Dtos;

namespace Vortex.Application.Features.CustomerPortalTracking.Services;

public interface ICustomerPortalTrackingService
{
    Task<Result<CustomerPortalKpisDto>> GetPortalKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<PagedResult<FreightShipmentTrackingDto>> GetShipmentsPagedAsync(
        int companyId,
        int? customerId,
        string? status,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Result<FreightShipmentTrackingDto>> GetShipmentByFolioAsync(int companyId, string shipmentFolio, CancellationToken cancellationToken = default);

    Task<Result<FreightShipmentTrackingDto>> CreateShipmentAsync(int companyId, CreateFreightShipmentRequest request, CancellationToken cancellationToken = default);

    Task<Result<GpsAssetPositionDto>> CreateGpsPositionAsync(int companyId, RecordGpsPositionRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<GpsAssetPositionDto>>> GetRecentPositionsAsync(int companyId, string? vehicleEconomic, int limit = 50, CancellationToken cancellationToken = default);

    Task<Result<FreightCheckpointEventDto>> CreateCheckpointEventAsync(int companyId, RecordCheckpointEventRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<FreightCheckpointEventDto>>> GetShipmentCheckpointsAsync(int companyId, int shipmentId, CancellationToken cancellationToken = default);

    Task<Result<DeliveryProofEvidenceDto>> CreateDeliveryProofEvidenceAsync(int companyId, RegisterDeliveryProofRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<DeliveryProofEvidenceDto>>> GetDeliveryProofEvidencesAsync(int companyId, int? shipmentId, int? customerId, CancellationToken cancellationToken = default);

    Task<Result<SuatSecurityAlertDto>> ResolveSuatAlertAsync(int companyId, ResolveSuatAlertRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SuatSecurityAlertDto>>> GetActiveSuatAlertsAsync(int companyId, CancellationToken cancellationToken = default);

    Task<PagedResult<CustomerAccountStatementItemDto>> GetAccountStatementItemsPagedAsync(
        int companyId,
        int? customerId,
        string? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CustomerPaymentReceiptDto>>> GetCustomerPaymentReceiptsAsync(int companyId, int customerId, CancellationToken cancellationToken = default);

    Task<Result<CustomerGeofenceLocationDto>> CreateGeofenceLocationAsync(int companyId, CreateCustomerGeofenceRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CustomerGeofenceLocationDto>>> GetCustomerGeofencesAsync(int companyId, int? customerId, CancellationToken cancellationToken = default);

    Task<Result<CustomerPortalAccountDto>> CreatePortalAccountAsync(int companyId, CreateCustomerPortalAccountRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<CustomerPortalAccountDto>> GetPortalAccountsPagedAsync(
        int companyId,
        int? customerId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
