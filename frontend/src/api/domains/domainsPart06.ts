// Vortex ERP - API domainsPart06
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { CreateOperationalRouteRequest, CreateRouteCheckpointRequest, CreateRouteGeofenceRequest, CreateRouteSafetyRestrictionRequest, CreateRouteSubSegmentRequest, CreateRouteTransitTimeMatrixRequest, OperationalRouteDto, PagedResult, RouteAuditSummaryDto, RouteCheckpointDto, RouteGeofenceDto, RouteSafetyRestrictionDto, RouteSubSegmentDto, RouteTelemetryComplianceResultDto, RouteTransitTimeMatrixDto, UpdateOperationalRouteRequest, VerifyRouteComplianceRequest } from '../../types/modular-engine';

export const domainsPart06 = {
routeOperations: {
    getAllPaged: async (params?: { page?: number; pageSize?: number; searchTerm?: string; isSecurityCorridor?: boolean }): Promise<PagedResult<OperationalRouteDto>> => {
      const q = new URLSearchParams();
      if (params?.page) q.append('page', params.page.toString());
      if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
      if (params?.searchTerm) q.append('searchTerm', params.searchTerm);
      if (params?.isSecurityCorridor !== undefined) q.append('isSecurityCorridor', params.isSecurityCorridor.toString());
      const qs = q.toString();
      return request<PagedResult<OperationalRouteDto>>(`/routes${qs ? `?${qs}` : ''}`);
    },

    getAuditSummary: async (): Promise<RouteAuditSummaryDto> => {
      return request<RouteAuditSummaryDto>('/routes/summary');
    },

    getById: async (id: number): Promise<OperationalRouteDto> => {
      return request<OperationalRouteDto>(`/routes/${id}`);
    },

    create: async (payload: CreateOperationalRouteRequest): Promise<OperationalRouteDto> => {
      return request<OperationalRouteDto>('/routes', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    update: async (id: number, payload: UpdateOperationalRouteRequest): Promise<OperationalRouteDto> => {
      return request<OperationalRouteDto>(`/routes/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    delete: async (id: number): Promise<boolean> => {
      return request<boolean>(`/routes/${id}`, {
        method: 'DELETE',
      });
    },

    certify: async (id: number): Promise<OperationalRouteDto> => {
      return request<OperationalRouteDto>(`/routes/${id}/certify`, {
        method: 'POST',
      });
    },

    getSubSegments: async (id: number): Promise<RouteSubSegmentDto[]> => {
      return request<RouteSubSegmentDto[]>(`/routes/${id}/subsegments`);
    },

    addSubSegment: async (id: number, payload: CreateRouteSubSegmentRequest): Promise<RouteSubSegmentDto> => {
      return request<RouteSubSegmentDto>(`/routes/${id}/subsegments`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    deleteSubSegment: async (id: number, segmentId: number): Promise<boolean> => {
      return request<boolean>(`/routes/${id}/subsegments/${segmentId}`, {
        method: 'DELETE',
      });
    },

    getCheckpoints: async (id: number): Promise<RouteCheckpointDto[]> => {
      return request<RouteCheckpointDto[]>(`/routes/${id}/checkpoints`);
    },

    addCheckpoint: async (id: number, payload: CreateRouteCheckpointRequest): Promise<RouteCheckpointDto> => {
      return request<RouteCheckpointDto>(`/routes/${id}/checkpoints`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    deleteCheckpoint: async (id: number, checkpointId: number): Promise<boolean> => {
      return request<boolean>(`/routes/${id}/checkpoints/${checkpointId}`, {
        method: 'DELETE',
      });
    },

    getGeofences: async (id: number): Promise<RouteGeofenceDto[]> => {
      return request<RouteGeofenceDto[]>(`/routes/${id}/geofences`);
    },

    addGeofence: async (id: number, payload: CreateRouteGeofenceRequest): Promise<RouteGeofenceDto> => {
      return request<RouteGeofenceDto>(`/routes/${id}/geofences`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    deleteGeofence: async (id: number, geofenceId: number): Promise<boolean> => {
      return request<boolean>(`/routes/${id}/geofences/${geofenceId}`, {
        method: 'DELETE',
      });
    },

    getTransitTimes: async (id: number): Promise<RouteTransitTimeMatrixDto[]> => {
      return request<RouteTransitTimeMatrixDto[]>(`/routes/${id}/transit-times`);
    },

    addTransitTime: async (id: number, payload: CreateRouteTransitTimeMatrixRequest): Promise<RouteTransitTimeMatrixDto> => {
      return request<RouteTransitTimeMatrixDto>(`/routes/${id}/transit-times`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSafetyRestrictions: async (id: number): Promise<RouteSafetyRestrictionDto[]> => {
      return request<RouteSafetyRestrictionDto[]>(`/routes/${id}/safety-restrictions`);
    },

    addSafetyRestriction: async (id: number, payload: CreateRouteSafetyRestrictionRequest): Promise<RouteSafetyRestrictionDto> => {
      return request<RouteSafetyRestrictionDto>(`/routes/${id}/safety-restrictions`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    verifyCompliance: async (payload: VerifyRouteComplianceRequest): Promise<RouteTelemetryComplianceResultDto> => {
      return request<RouteTelemetryComplianceResultDto>('/routes/verify-compliance', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
