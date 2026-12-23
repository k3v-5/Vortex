// Vortex ERP - API domainsPart47
// Clean Code & SOLID modularity (< 400 lines)

import { request, getActiveCompanyId } from '../baseClient';

export const domainsPart47 = {
operationalTracking: {
    getSummary: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').OperationalTrackingSummaryDto>('/tracking/operational/summary', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getTrips: async (status?: string, refrigeratedOnly?: boolean, companyId = getActiveCompanyId()) => {
      const params = new URLSearchParams();
      if (status) params.set('status', status);
      if (refrigeratedOnly !== undefined) params.set('refrigeratedOnly', refrigeratedOnly.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').TripLogDto[]>(`/tracking/operational/trips${query}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getTripDetail: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogDetailDto>(`/tracking/operational/trips/${id}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createTrip: async (payload: import('../../types/modular-engine').CreateTripLogPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogDto>('/tracking/operational/trips', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    addCheckpoint: async (tripId: number, payload: import('../../types/modular-engine').AddTripCheckpointPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogCheckpointDto>('/tracking/operational/checkpoints', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify({
          tripLogId: tripId,
          eventType: payload.checkpointType,
          locationName: payload.locationName,
          odometer: Math.round(payload.odometerAtCheckpointKm ?? 0),
          temperatureCelsius: payload.temperatureAtCheckpointCelsius ?? null,
          thermoAlarmCode: '',
          notes: payload.notes ?? '',
          reportedBy: payload.user,
        })
      });
    },
    addObservation: async (tripId: number, payload: import('../../types/modular-engine').AddTripObservationPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogObservationDto>('/tracking/operational/observations', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify({
          tripLogId: tripId,
          category: payload.observationType,
          severity: payload.urgencyLevel,
          title: payload.observationType,
          comments: payload.observationText,
          recordedBy: payload.recordedBy,
        })
      });
    },
    recordDeviation: async (tripId: number, payload: import('../../types/modular-engine').RecordRouteDeviationPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripRouteDeviationDto>('/tracking/operational/deviations', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify({
          tripLogId: tripId,
          originalRouteName: '',
          deviatedRouteName: '',
          reason: payload.reason,
          additionalDistanceKm: payload.deviationKm,
          additionalTollCost: 0,
          authorizedBy: payload.authorizedBy ?? '',
        })
      });
    },
    confirmLoading: async (tripId: number, user = 'dispatcher', companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogDto>('/tracking/operational/loading', {
        method: 'PUT',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify({ tripLogId: tripId, isLoadingCompleted: true, user })
      });
    },
    confirmUnloading: async (tripId: number, user = 'dispatcher', companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogDto>('/tracking/operational/unloading', {
        method: 'PUT',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify({ tripLogId: tripId, isUnloadingCompleted: true, user })
      });
    },
    truncateRoute: async (tripId: number, payload: import('../../types/modular-engine').TruncateRoutePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogDto>('/tracking/operational/truncate', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify({
          tripLogId: tripId,
          reasonCategory: 'OPERATIVO',
          description: payload.reason,
          salvageAction: '',
          authorizedBy: payload.user,
        })
      });
    },
    finishRoute: async (tripId: number, payload: import('../../types/modular-engine').FinishRoutePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TripLogDto>('/tracking/operational/finish', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify({
          tripLogId: tripId,
          finalOdometer: Math.round(payload.finalOdometerKm),
          finishedBy: payload.user,
          closureNotes: '',
        })
      });
    },
    getLookups: async (catalogType: string, companyId = getActiveCompanyId()) => {
      return request<any[]>(`/tracking/operational/lookups/${encodeURIComponent(catalogType)}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
  },

driverTravelExpenses: {
    getSummary: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelExpenseSummaryDto>('/driver-expenses/summary', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getAdvances: async (params?: { status?: string; operatorId?: number }, companyId = getActiveCompanyId()) => {
      const q = new URLSearchParams();
      if (params?.status) q.set('status', params.status);
      if (params?.operatorId) q.set('operatorId', String(params.operatorId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').DriverTravelAdvanceDto[]>(`/driver-expenses/advances${query}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getAdvanceById: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelAdvanceDetailDto>(`/driver-expenses/advances/${id}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createAdvance: async (payload: import('../../types/modular-engine').CreateDriverAdvancePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelAdvanceDto>('/driver-expenses/advances', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    authorizeAdvance: async (id: number, payload: import('../../types/modular-engine').AuthorizeDriverAdvancePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelAdvanceDto>(`/driver-expenses/advances/${id}/authorize`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    disburseAdvance: async (id: number, payload: import('../../types/modular-engine').DisburseDriverAdvancePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelAdvanceDto>(`/driver-expenses/advances/${id}/disburse`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    registerExpenseProof: async (advanceId: number, payload: import('../../types/modular-engine').RegisterExpenseProofPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TravelExpenseProofDto>(`/driver-expenses/advances/${advanceId}/proofs`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    auditExpenseProof: async (proofId: number, payload: import('../../types/modular-engine').AuditExpenseProofPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TravelExpenseProofDto>(`/driver-expenses/proofs/${proofId}/audit`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    liquidateAdvance: async (id: number, payload: import('../../types/modular-engine').LiquidateAdvancePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelAdvanceDto>(`/driver-expenses/advances/${id}/liquidate`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    cancelAdvance: async (id: number, payload: import('../../types/modular-engine').CancelAdvancePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelAdvanceDto>(`/driver-expenses/advances/${id}/cancel`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    consolidateAdvances: async (payload: import('../../types/modular-engine').ConsolidateAdvancesPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelAdvanceDto>('/driver-expenses/advances/consolidate', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    createPartnerDeduction: async (advanceId: number, payload: import('../../types/modular-engine').CreatePartnerDeductionPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').PartnerExpenseDeductionDto>(`/driver-expenses/advances/${advanceId}/partner-deductions`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getPendingExpenseProofs: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TravelExpenseProofDto[]>('/driver-expenses/proofs/pending', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getLookups: async (catalogType: string, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').DriverTravelExpenseLookupItemDto[]>(`/driver-expenses/lookups/${encodeURIComponent(catalogType)}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
  },
};
