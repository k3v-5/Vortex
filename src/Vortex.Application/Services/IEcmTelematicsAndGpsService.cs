using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Services;

public interface IEcmTelematicsAndGpsService
{

    Task<Result<EcmDownloadAuditRecordDto>> CreateEcmDownloadAsync(RegisterEcmDownloadRequest request, CancellationToken ct = default);
    Task<Result<EcmDownloadAuditRecordDto>> ReviewEcmAuditAsync(ReviewEcmAuditRequest request, CancellationToken ct = default);
    Task<Result<EcmDownloadAuditRecordDto>> AuthorizeExtractionCostAsync(AuthorizeExtractionCostRequest request, CancellationToken ct = default);
    Task<PagedResult<EcmDownloadAuditRecordDto>> GetEcmDownloadsAsync(int? unitId, string? status, int page, int pageSize, CancellationToken ct = default);
    Task<Result<EcmDownloadAuditRecordDto>> GetEcmDownloadByIdAsync(int id, CancellationToken ct = default);

    Task<Result<EcmCriticalEngineEventDto>> LogCriticalEngineEventAsync(LogCriticalEngineEventRequest request, CancellationToken ct = default);
    Task<Result<EcmCriticalEngineEventDto>> ResolveCriticalEventAsync(ResolveCriticalEventRequest request, CancellationToken ct = default);
    Task<PagedResult<EcmCriticalEngineEventDto>> GetCriticalEventsAsync(int? unitId, string? severity, int page, int pageSize, CancellationToken ct = default);

    Task<Result<GpsExternalDeviceHardwareDto>> CreateExternalGpsHardwareAsync(RegisterExternalGpsHardwareRequest request, CancellationToken ct = default);
    Task<Result<GpsExternalDeviceHardwareDto>> UpdateHardwareStatusAsync(UpdateHardwareStatusRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<GpsExternalDeviceHardwareDto>> GetExternalGpsHardwareListAsync(int? unitId, string? status, CancellationToken ct = default);

    Task<Result<GpsDeviceReplacementRequestDto>> RequestHardwareReplacementAsync(RequestHardwareReplacementRequest request, CancellationToken ct = default);
    Task<Result<GpsDeviceReplacementRequestDto>> AuthorizeHardwareReplacementAsync(AuthorizeHardwareReplacementRequest request, CancellationToken ct = default);
    Task<Result<GpsDeviceReplacementRequestDto>> ConfirmHardwareInstallationAsync(ConfirmHardwareInstallationRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<GpsDeviceReplacementRequestDto>> GetReplacementRequestsAsync(string? status, CancellationToken ct = default);

    Task<Result<EcmDownloadAttachmentDto>> UploadAttachmentAsync(UploadEcmAttachmentRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<EcmDownloadAttachmentDto>> GetAttachmentsByDownloadIdAsync(int downloadId, CancellationToken ct = default);

    Task<Result<EcmTelematicsDashboardDto>> GetDashboardMetricsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<HistoricalPositionPointDto>> GetAssetTrailAsync(int unitId, DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task<IReadOnlyList<LatestAssetPositionDto>> GetLatestAssetPositionsAsync(CancellationToken ct = default);

    Task<Result<EcmTelematicsDownloadLegacyDto>> SaveEcmTelematicsDownloadLegacyAsync(SaveEcmTelematicsDownloadLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteEcmTelematicsDownloadLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<EcmTelematicsDownloadLegacyDto?>> GetEcmTelematicsDownloadByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> LinkEcmDieselChargeLegacyAsync(LinkEcmDieselChargeLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> UnlinkEcmDieselChargeLegacyAsync(int companyId, int linkId, string user, CancellationToken ct = default);
    Task<Result<List<EcmDieselChargeLegacyItemDto>>> GetLinkedDieselChargesByDownloadIdLegacyAsync(int companyId, int downloadId, CancellationToken ct = default);

    Task<Result<MeasurementDeviceLegacyDto>> SaveMeasurementDeviceLegacyAsync(SaveMeasurementDeviceLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteMeasurementDeviceLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<MeasurementDeviceLegacyDto?>> GetMeasurementDeviceByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<List<MeasurementDeviceLegacyDto>>> GetMeasurementDevicesLegacyAsync(int companyId, CancellationToken ct = default);

    Task<Result<GpsUnitPositionDetailLegacyDto?>> GetGpsUnitPositionDetailLegacyAsync(int companyId, int unitId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<GpsUnitPositionDetailLegacyDto>>> GetGpsUnitPositionHistoryLegacyAsync(int companyId, int unitId, DateTime? fromUtc = null, DateTime? toUtc = null, int limit = 100, CancellationToken ct = default);
    Task<Result<GpsUnitPositionDetailLegacyDto>> SaveGpsUnitPositionDetailLegacyAsync(SaveGpsUnitPositionLegacyRequest request, CancellationToken ct = default);
}
