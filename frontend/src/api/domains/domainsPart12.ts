// Vortex ERP - API domainsPart12
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuthorizeTripModificationRequest, CancelRealArrivalRequest, CreateTripEmptyConceptRequest, CreateTripInTransitModificationRequest, CreateTripMovementTypeRequest, CreateTripRequiredSupplyRequest, CreateTripScheduleAdjustmentRequest, DisperseSupplyToTripRequest, RecordTripAuditLogRequest, ReleaseTripResourceRequest, ReopenTripRequest, TripEmptyConceptDto, TripInTransitAuditLogDto, TripInTransitModificationDto, TripInTransitSummaryDto, TripMovementTypeDto, TripRequiredSupplyDto, TripScheduleAdjustmentDto, TripSupplyDispersionDto } from '../../types/modular-engine';

export const domainsPart12 = {
tripTransitAudit: {
    getSummary: async (companyId?: number): Promise<TripInTransitSummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TripInTransitSummaryDto>(`/trip-transit-audit/summary${q}`);
    },

    getModifications: async (params?: { companyId?: number; tripAssignmentId?: number; status?: string }): Promise<TripInTransitModificationDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.tripAssignmentId) q.set('tripAssignmentId', String(params.tripAssignmentId));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TripInTransitModificationDto[]>(`/trip-transit-audit/modifications${query}`);
    },

    requestModification: async (payload: CreateTripInTransitModificationRequest, user?: string): Promise<TripInTransitModificationDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<TripInTransitModificationDto>(`/trip-transit-audit/modifications/request${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeModification: async (payload: AuthorizeTripModificationRequest): Promise<TripInTransitModificationDto> => {
      return request<TripInTransitModificationDto>('/trip-transit-audit/modifications/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reopenTrip: async (payload: ReopenTripRequest, companyId?: number): Promise<{ success: boolean; message: string }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean; message: string }>(`/trip-transit-audit/trips/reopen${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSchedules: async (params?: { companyId?: number; tripAssignmentId?: number }): Promise<TripScheduleAdjustmentDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.tripAssignmentId) q.set('tripAssignmentId', String(params.tripAssignmentId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TripScheduleAdjustmentDto[]>(`/trip-transit-audit/schedules${query}`);
    },

    adjustSchedule: async (payload: CreateTripScheduleAdjustmentRequest, user?: string): Promise<TripScheduleAdjustmentDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<TripScheduleAdjustmentDto>(`/trip-transit-audit/schedules/adjust${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    cancelArrival: async (payload: CancelRealArrivalRequest, companyId?: number): Promise<{ success: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean }>(`/trip-transit-audit/schedules/cancel-arrival${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSupplies: async (companyId?: number): Promise<TripRequiredSupplyDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TripRequiredSupplyDto[]>(`/trip-transit-audit/supplies${q}`);
    },

    createSupply: async (payload: CreateTripRequiredSupplyRequest, user?: string): Promise<TripRequiredSupplyDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<TripRequiredSupplyDto>(`/trip-transit-audit/supplies${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDispersions: async (params?: { companyId?: number; tripAssignmentId?: number }): Promise<TripSupplyDispersionDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.tripAssignmentId) q.set('tripAssignmentId', String(params.tripAssignmentId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TripSupplyDispersionDto[]>(`/trip-transit-audit/dispersions${query}`);
    },

    disperseSupply: async (payload: DisperseSupplyToTripRequest): Promise<TripSupplyDispersionDto> => {
      return request<TripSupplyDispersionDto>('/trip-transit-audit/dispersions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getMovementTypes: async (companyId?: number): Promise<TripMovementTypeDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TripMovementTypeDto[]>(`/trip-transit-audit/movement-types${q}`);
    },

    createMovementType: async (payload: CreateTripMovementTypeRequest, user?: string): Promise<TripMovementTypeDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<TripMovementTypeDto>(`/trip-transit-audit/movement-types${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getEmptyConcepts: async (companyId?: number): Promise<TripEmptyConceptDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TripEmptyConceptDto[]>(`/trip-transit-audit/empty-concepts${q}`);
    },

    createEmptyConcept: async (payload: CreateTripEmptyConceptRequest, user?: string): Promise<TripEmptyConceptDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<TripEmptyConceptDto>(`/trip-transit-audit/empty-concepts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuditLogs: async (companyId: number, tripAssignmentId: number): Promise<TripInTransitAuditLogDto[]> => {
      return request<TripInTransitAuditLogDto[]>(`/trip-transit-audit/audit-logs?companyId=${companyId}&tripAssignmentId=${tripAssignmentId}`);
    },

    recordAuditLog: async (payload: RecordTripAuditLogRequest): Promise<TripInTransitAuditLogDto> => {
      return request<TripInTransitAuditLogDto>('/trip-transit-audit/audit-logs', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    releaseResource: async (payload: ReleaseTripResourceRequest): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>('/trip-transit-audit/resources/release', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
