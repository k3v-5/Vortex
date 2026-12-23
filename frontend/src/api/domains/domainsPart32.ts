// Vortex ERP - API domainsPart32
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuthorizeExtractionCostRequest, AuthorizeHardwareReplacementRequest, ConfirmHardwareInstallationRequest, EcmCriticalEngineEventDto, EcmDownloadAttachmentDto, EcmDownloadAuditRecordDto, EcmTelematicsDashboardDto, GpsDeviceReplacementRequestDto, GpsExternalDeviceHardwareDto, HistoricalPositionPointDto, LatestAssetPositionDto, LogCriticalEngineEventRequest, PagedResult, RegisterEcmDownloadRequest, RegisterExternalGpsHardwareRequest, RequestHardwareReplacementRequest, ResolveCriticalEventRequest, ReviewEcmAuditRequest, UpdateHardwareStatusRequest, UploadEcmAttachmentRequest } from '../../types/modular-engine';

export const domainsPart32 = {
ecmTelematics: {
    getDownloads: async (unitId?: number, status?: string, page = 1, pageSize = 20): Promise<PagedResult<EcmDownloadAuditRecordDto>> => {
      const params = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (unitId) params.append('unitId', unitId.toString());
      if (status) params.append('status', status);
      return request<PagedResult<EcmDownloadAuditRecordDto>>(`/ecm-telematics/downloads?${params.toString()}`);
    },

    getDownloadById: async (id: number): Promise<EcmDownloadAuditRecordDto> => {
      return request<EcmDownloadAuditRecordDto>(`/ecm-telematics/downloads/${id}`);
    },

    registerDownload: async (payload: RegisterEcmDownloadRequest): Promise<EcmDownloadAuditRecordDto> => {
      return request<EcmDownloadAuditRecordDto>('/ecm-telematics/downloads', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reviewAudit: async (payload: ReviewEcmAuditRequest): Promise<EcmDownloadAuditRecordDto> => {
      return request<EcmDownloadAuditRecordDto>('/ecm-telematics/downloads/review', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeExtractionCost: async (payload: AuthorizeExtractionCostRequest): Promise<EcmDownloadAuditRecordDto> => {
      return request<EcmDownloadAuditRecordDto>('/ecm-telematics/downloads/authorize-cost', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getEvents: async (unitId?: number, severity?: string, page = 1, pageSize = 20): Promise<PagedResult<EcmCriticalEngineEventDto>> => {
      const params = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (unitId) params.append('unitId', unitId.toString());
      if (severity) params.append('severity', severity);
      return request<PagedResult<EcmCriticalEngineEventDto>>(`/ecm-telematics/events?${params.toString()}`);
    },

    logEvent: async (payload: LogCriticalEngineEventRequest): Promise<EcmCriticalEngineEventDto> => {
      return request<EcmCriticalEngineEventDto>('/ecm-telematics/events', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    resolveEvent: async (payload: ResolveCriticalEventRequest): Promise<EcmCriticalEngineEventDto> => {
      return request<EcmCriticalEngineEventDto>('/ecm-telematics/events/resolve', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getHardwareList: async (unitId?: number, status?: string): Promise<GpsExternalDeviceHardwareDto[]> => {
      const params = new URLSearchParams();
      if (unitId) params.append('unitId', unitId.toString());
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<GpsExternalDeviceHardwareDto[]>(`/ecm-telematics/hardware${q}`);
    },

    registerHardware: async (payload: RegisterExternalGpsHardwareRequest): Promise<GpsExternalDeviceHardwareDto> => {
      return request<GpsExternalDeviceHardwareDto>('/ecm-telematics/hardware', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateHardwareStatus: async (payload: UpdateHardwareStatusRequest): Promise<GpsExternalDeviceHardwareDto> => {
      return request<GpsExternalDeviceHardwareDto>('/ecm-telematics/hardware/status', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getReplacements: async (status?: string): Promise<GpsDeviceReplacementRequestDto[]> => {
      const params = new URLSearchParams();
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<GpsDeviceReplacementRequestDto[]>(`/ecm-telematics/replacements${q}`);
    },

    requestReplacement: async (payload: RequestHardwareReplacementRequest): Promise<GpsDeviceReplacementRequestDto> => {
      return request<GpsDeviceReplacementRequestDto>('/ecm-telematics/replacements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeReplacement: async (payload: AuthorizeHardwareReplacementRequest): Promise<GpsDeviceReplacementRequestDto> => {
      return request<GpsDeviceReplacementRequestDto>('/ecm-telematics/replacements/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    confirmInstallation: async (payload: ConfirmHardwareInstallationRequest): Promise<GpsDeviceReplacementRequestDto> => {
      return request<GpsDeviceReplacementRequestDto>('/ecm-telematics/replacements/confirm-installation', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAttachments: async (downloadId: number): Promise<EcmDownloadAttachmentDto[]> => {
      return request<EcmDownloadAttachmentDto[]>(`/ecm-telematics/attachments/download/${downloadId}`);
    },

    uploadAttachment: async (payload: UploadEcmAttachmentRequest): Promise<EcmDownloadAttachmentDto> => {
      return request<EcmDownloadAttachmentDto>('/ecm-telematics/attachments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDashboard: async (): Promise<EcmTelematicsDashboardDto> => {
      return request<EcmTelematicsDashboardDto>('/ecm-telematics/dashboard');
    },

    getAssetTrail: async (unitId: number, fromUtc?: string, toUtc?: string): Promise<HistoricalPositionPointDto[]> => {
      const params = new URLSearchParams({ unitId: unitId.toString() });
      if (fromUtc) params.append('fromUtc', fromUtc);
      if (toUtc) params.append('toUtc', toUtc);
      return request<HistoricalPositionPointDto[]>(`/ecm-telematics/assets/trail?${params.toString()}`);
    },

    getLatestPositions: async (): Promise<LatestAssetPositionDto[]> => {
      return request<LatestAssetPositionDto[]>('/ecm-telematics/assets/latest-positions');
    },
  },
};
