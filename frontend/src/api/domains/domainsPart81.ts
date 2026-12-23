// Vortex ERP - API domainsPart81
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart81 = {
specializedDispatch: {
    getSummary: async (companyId?: number): Promise<import('../../types/modular-engine').SpecializedDispatchSummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SpecializedDispatchSummaryDto>(`/specialized-dispatch/summary${q}`);
    },
    getDispatches: async (companyId?: number, dispatchType?: string, status?: string): Promise<import('../../types/modular-engine').SpecializedDispatchOrderDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (dispatchType) params.append('dispatchType', dispatchType);
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').SpecializedDispatchOrderDto[]>(`/specialized-dispatch/dispatches${q}`);
    },
    createDispatch: async (payload: import('../../types/modular-engine').CreateSpecializedDispatchRequest, companyId?: number): Promise<import('../../types/modular-engine').SpecializedDispatchOrderDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SpecializedDispatchOrderDto>(`/specialized-dispatch/dispatches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReturnTrips: async (companyId?: number, status?: string): Promise<import('../../types/modular-engine').ReturnTripOrderDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ReturnTripOrderDto[]>(`/specialized-dispatch/return-trips${q}`);
    },
    createReturnTrip: async (payload: import('../../types/modular-engine').CreateReturnTripRequest, companyId?: number): Promise<import('../../types/modular-engine').ReturnTripOrderDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ReturnTripOrderDto>(`/specialized-dispatch/return-trips${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeReturnTrip: async (id: number, payload: import('../../types/modular-engine').AuthorizeReturnTripRequest, companyId?: number): Promise<import('../../types/modular-engine').ReturnTripOrderDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ReturnTripOrderDto>(`/specialized-dispatch/return-trips/${id}/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSpecialRoutes: async (companyId?: number): Promise<import('../../types/modular-engine').SpecialRouteDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SpecialRouteDto[]>(`/specialized-dispatch/special-routes${q}`);
    },
    createSpecialRoute: async (payload: import('../../types/modular-engine').CreateSpecialRouteRequest, companyId?: number): Promise<import('../../types/modular-engine').SpecialRouteDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SpecialRouteDto>(`/specialized-dispatch/special-routes${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMyScaniaTelemetry: async (companyId?: number): Promise<import('../../types/modular-engine').MyScaniaTelemetrySnapshotDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MyScaniaTelemetrySnapshotDto[]>(`/specialized-dispatch/myscania-telemetry${q}`);
    },
    syncMyScaniaTelemetry: async (payload: import('../../types/modular-engine').SyncMyScaniaTelemetryRequest, companyId?: number): Promise<import('../../types/modular-engine').MyScaniaTelemetrySnapshotDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MyScaniaTelemetrySnapshotDto>(`/specialized-dispatch/myscania-telemetry/sync${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBaseReallocations: async (companyId?: number): Promise<import('../../types/modular-engine').UnitBaseReallocationDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UnitBaseReallocationDto[]>(`/specialized-dispatch/base-reallocations${q}`);
    },
    reallocateUnitBase: async (payload: import('../../types/modular-engine').ReallocateUnitBaseRequest, companyId?: number): Promise<import('../../types/modular-engine').UnitBaseReallocationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UnitBaseReallocationDto>(`/specialized-dispatch/base-reallocations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRetentionHolds: async (companyId?: number, status?: string): Promise<import('../../types/modular-engine').UnitClientRetentionHoldDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').UnitClientRetentionHoldDto[]>(`/specialized-dispatch/retention-holds${q}`);
    },
    registerRetentionHold: async (payload: import('../../types/modular-engine').RegisterUnitRetentionHoldRequest, companyId?: number): Promise<import('../../types/modular-engine').UnitClientRetentionHoldDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UnitClientRetentionHoldDto>(`/specialized-dispatch/retention-holds${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    releaseRetentionHold: async (id: number, payload: import('../../types/modular-engine').ReleaseUnitHoldRequest, companyId?: number): Promise<import('../../types/modular-engine').UnitClientRetentionHoldDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UnitClientRetentionHoldDto>(`/specialized-dispatch/retention-holds/${id}/release${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEquipmentRelations: async (companyId?: number, activeOnly?: boolean): Promise<import('../../types/modular-engine').UnitEquipmentRelationDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (activeOnly !== undefined) params.append('activeOnly', activeOnly.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').UnitEquipmentRelationDto[]>(`/specialized-dispatch/equipment-relations${q}`);
    },
    coupleEquipment: async (payload: import('../../types/modular-engine').CoupleEquipmentRelationRequest, companyId?: number): Promise<import('../../types/modular-engine').UnitEquipmentRelationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UnitEquipmentRelationDto>(`/specialized-dispatch/equipment-relations/couple${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    decoupleEquipment: async (id: number, payload: import('../../types/modular-engine').DecoupleEquipmentRelationRequest, companyId?: number): Promise<import('../../types/modular-engine').UnitEquipmentRelationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UnitEquipmentRelationDto>(`/specialized-dispatch/equipment-relations/${id}/decouple${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCarrierInstructions: async (companyId?: number): Promise<import('../../types/modular-engine').CarrierInstructionDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CarrierInstructionDto[]>(`/specialized-dispatch/carrier-instructions${q}`);
    },
    updateCarrierInstruction: async (payload: import('../../types/modular-engine').UpdateCarrierInstructionRequest, companyId?: number): Promise<import('../../types/modular-engine').CarrierInstructionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CarrierInstructionDto>(`/specialized-dispatch/carrier-instructions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
