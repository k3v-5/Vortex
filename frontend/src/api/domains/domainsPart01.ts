// Vortex ERP - API domainsPart01
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuditPodDocumentFileRequest, CloseTripTrackingRequest, CreatePodTripMasterRequest, CreateTripTrackingMasterRequest, IngestGpsPingRequest, LiberatePodForBillingRequest, PagedResult, PodDashboardSummaryDto, PodDeliveryDiscrepancyDto, PodDocumentFileDto, PodTripMasterDto, RecordCheckpointArrivalRequest, RegisterPodDiscrepancyRequest, ReportTrackingIncidentRequest, ResolvePodDiscrepancyRequest, ResolveTrackingIncidentRequest, TripTrackingControlMasterDto, TripTrackingDashboardSummaryDto, TripTrackingGpsPositionDto, TripTrackingIncidentLogDto, TripTrackingRouteCheckpointDto, UploadPodDocumentFileRequest } from '../../types/modular-engine';

export const domainsPart01 = {
tripTracking: {
    getActiveTrips: async (
      pageNumber: number = 1,
      pageSize: number = 20,
      status?: string,
      filters?: {
        search?: string;
        assignmentOrderFolio?: string;
        unitEconomicNumber?: string;
        driverName?: string;
        originCity?: string;
        destinationCity?: string;
        dateFromUtc?: string;
        dateToUtc?: string;
        hasPanicOrCritical?: boolean;
        routeDeviationOnly?: boolean;
      }
    ): Promise<PagedResult<TripTrackingControlMasterDto>> => {
      const q = new URLSearchParams({ pageNumber: pageNumber.toString(), pageSize: pageSize.toString() });
      if (status) q.append('status', status);
      if (filters?.search?.trim()) q.append('search', filters.search.trim());
      if (filters?.assignmentOrderFolio?.trim()) q.append('assignmentOrderFolio', filters.assignmentOrderFolio.trim());
      if (filters?.unitEconomicNumber?.trim()) q.append('unitEconomicNumber', filters.unitEconomicNumber.trim());
      if (filters?.driverName?.trim()) q.append('driverName', filters.driverName.trim());
      if (filters?.originCity?.trim()) q.append('originCity', filters.originCity.trim());
      if (filters?.destinationCity?.trim()) q.append('destinationCity', filters.destinationCity.trim());
      if (filters?.dateFromUtc) q.append('dateFromUtc', filters.dateFromUtc);
      if (filters?.dateToUtc) q.append('dateToUtc', filters.dateToUtc);
      if (filters?.hasPanicOrCritical) q.append('hasPanicOrCritical', 'true');
      if (filters?.routeDeviationOnly) q.append('routeDeviationOnly', 'true');
      return request<PagedResult<TripTrackingControlMasterDto>>(`/trip-tracking/active-trips?${q.toString()}`);
    },

    updateCheckpointOperationState: async (
      checkpointId: number,
      operationState: 'CARGANDO' | 'DESCARGANDO' | 'COMPLETADO',
      notes?: string
    ): Promise<TripTrackingRouteCheckpointDto> => {
      return request<TripTrackingRouteCheckpointDto>(`/trip-tracking/checkpoints/${checkpointId}/operation-state`, {
        method: 'POST',
        body: JSON.stringify({ checkpointId, operationState, notes }),
      });
    },

    getById: async (id: number): Promise<TripTrackingControlMasterDto> => {
      return request<TripTrackingControlMasterDto>(`/trip-tracking/trips/${id}`);
    },

    getByFolio: async (folio: string): Promise<TripTrackingControlMasterDto> => {
      return request<TripTrackingControlMasterDto>(`/trip-tracking/trips/folio/${folio}`);
    },

    getByAssignmentOrderFolio: async (orderFolio: string): Promise<TripTrackingControlMasterDto> => {
      return request<TripTrackingControlMasterDto>(`/trip-tracking/trips/assignment/${orderFolio}`);
    },

    createTracking: async (payload: CreateTripTrackingMasterRequest): Promise<TripTrackingControlMasterDto> => {
      return request<TripTrackingControlMasterDto>('/trip-tracking/trips', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    recordCheckpointArrival: async (payload: RecordCheckpointArrivalRequest): Promise<TripTrackingRouteCheckpointDto> => {
      return request<TripTrackingRouteCheckpointDto>('/trip-tracking/checkpoints/arrival', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reportIncident: async (payload: ReportTrackingIncidentRequest): Promise<TripTrackingIncidentLogDto> => {
      return request<TripTrackingIncidentLogDto>('/trip-tracking/incidents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    resolveIncident: async (payload: ResolveTrackingIncidentRequest): Promise<TripTrackingIncidentLogDto> => {
      return request<TripTrackingIncidentLogDto>('/trip-tracking/incidents/resolve', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    ingestGpsPing: async (payload: IngestGpsPingRequest): Promise<TripTrackingGpsPositionDto> => {
      return request<TripTrackingGpsPositionDto>('/trip-tracking/telemetry/ping', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    closeTrip: async (payload: CloseTripTrackingRequest): Promise<TripTrackingControlMasterDto> => {
      return request<TripTrackingControlMasterDto>('/trip-tracking/trips/close', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDashboardSummary: async (): Promise<TripTrackingDashboardSummaryDto> => {
      return request<TripTrackingDashboardSummaryDto>('/trip-tracking/dashboard-summary');
    },
  },

pod: {
    getDossiers: async (params?: { pageNumber?: number; pageSize?: number; status?: string; customerId?: number }): Promise<PagedResult<PodTripMasterDto>> => {
      const q = new URLSearchParams();
      if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.status) q.set('status', params.status);
      if (params?.customerId) q.set('customerId', String(params.customerId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<PodTripMasterDto>>(`/pod/dossiers${query}`);
    },

    getDossierById: async (id: number): Promise<PodTripMasterDto> => {
      return request<PodTripMasterDto>(`/pod/dossiers/${id}`);
    },

    getDossierByFolio: async (folio: string): Promise<PodTripMasterDto> => {
      return request<PodTripMasterDto>(`/pod/dossiers/folio/${encodeURIComponent(folio)}`);
    },

    getDossierByAssignmentOrderFolio: async (assignmentOrderFolio: string): Promise<PodTripMasterDto> => {
      return request<PodTripMasterDto>(`/pod/dossiers/assignment/${encodeURIComponent(assignmentOrderFolio)}`);
    },

    createDossier: async (payload: CreatePodTripMasterRequest): Promise<PodTripMasterDto> => {
      return request<PodTripMasterDto>('/pod/dossiers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    uploadDocument: async (payload: UploadPodDocumentFileRequest): Promise<PodDocumentFileDto> => {
      return request<PodDocumentFileDto>('/pod/documents/upload', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    auditDocument: async (payload: AuditPodDocumentFileRequest): Promise<PodDocumentFileDto> => {
      return request<PodDocumentFileDto>('/pod/documents/audit', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    registerDiscrepancy: async (payload: RegisterPodDiscrepancyRequest): Promise<PodDeliveryDiscrepancyDto> => {
      return request<PodDeliveryDiscrepancyDto>('/pod/discrepancies', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    resolveDiscrepancy: async (payload: ResolvePodDiscrepancyRequest): Promise<PodDeliveryDiscrepancyDto> => {
      return request<PodDeliveryDiscrepancyDto>('/pod/discrepancies/resolve', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    liberateForBilling: async (payload: LiberatePodForBillingRequest): Promise<PodTripMasterDto> => {
      return request<PodTripMasterDto>('/pod/liberate-for-billing', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDashboardSummary: async (): Promise<PodDashboardSummaryDto> => {
      return request<PodDashboardSummaryDto>('/pod/dashboard-summary');
    },
  },
};
