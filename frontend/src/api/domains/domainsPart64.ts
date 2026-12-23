// Vortex ERP - API domainsPart64
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart64 = {
loadPlanning: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LoadPlanningAndLogisticsKpiDto>(`/load-planning/kpis${q}`);
    },
    getLoadPlans: async (companyId?: number, pageNumber = 1, pageSize = 20, status?: string) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      if (status) params.append('status', status);
      return request<{ items: import('../../types/modular-engine').LogisticsLoadPlanDto[]; totalCount: number }>(`/load-planning/load-plans?${params.toString()}`);
    },
    getLoadPlanById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsLoadPlanDto>(`/load-planning/load-plans/${id}${q}`);
    },
    createLoadPlan: async (payload: import('../../types/modular-engine').CreateLogisticsLoadPlanRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsLoadPlanDto>(`/load-planning/load-plans${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    dispatchLoadPlan: async (id: number, payload: import('../../types/modular-engine').ValidateAndDispatchLoadPlanRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsLoadPlanDto>(`/load-planning/load-plans/${id}/dispatch${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTransportOrders: async (companyId?: number, pageNumber = 1, pageSize = 20, status?: string) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      if (status) params.append('status', status);
      return request<{ items: import('../../types/modular-engine').TransportOrderRequestDto[]; totalCount: number }>(`/load-planning/transport-orders?${params.toString()}`);
    },
    createTransportOrder: async (payload: import('../../types/modular-engine').CreateTransportOrderRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TransportOrderRequestDto>(`/load-planning/transport-orders${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    assignOrderToPlan: async (orderId: number, planId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TransportOrderRequestDto>(`/load-planning/transport-orders/${orderId}/assign-plan/${planId}${q}`, {
        method: 'POST',
      });
    },
    getCarHaulers: async (companyId?: number, pageNumber = 1, pageSize = 20, operationalStatus?: string) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      if (operationalStatus) params.append('operationalStatus', operationalStatus);
      return request<{ items: import('../../types/modular-engine').CarHaulerMadrinaYardItemDto[]; totalCount: number }>(`/load-planning/car-haulers?${params.toString()}`);
    },
    createCarHauler: async (payload: import('../../types/modular-engine').CreateCarHaulerMadrinaYardItemRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CarHaulerMadrinaYardItemDto>(`/load-planning/car-haulers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTrackedVins: async (companyId?: number, pageNumber = 1, pageSize = 20, vinNumber?: string) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      if (vinNumber) params.append('vinNumber', vinNumber);
      return request<{ items: import('../../types/modular-engine').VehicleVinTrackingItemDto[]; totalCount: number }>(`/load-planning/tracked-vins?${params.toString()}`);
    },
    registerTrackedVin: async (payload: import('../../types/modular-engine').CreateVehicleVinTrackingItemRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VehicleVinTrackingItemDto>(`/load-planning/tracked-vins${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRiggingEquipments: async (companyId?: number, pageNumber = 1, pageSize = 20) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').CargoRiggingEquipmentAssignmentDto[]; totalCount: number }>(`/load-planning/rigging-equipments?${params.toString()}`);
    },
    createRiggingEquipment: async (payload: import('../../types/modular-engine').CreateCargoRiggingEquipmentAssignmentRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CargoRiggingEquipmentAssignmentDto>(`/load-planning/rigging-equipments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCargoClassifications: async (companyId?: number, pageNumber = 1, pageSize = 20) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').CargoTypeClassificationDto[]; totalCount: number }>(`/load-planning/cargo-classifications?${params.toString()}`);
    },
    createCargoClassification: async (payload: import('../../types/modular-engine').CreateCargoTypeClassificationRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CargoTypeClassificationDto>(`/load-planning/cargo-classifications${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
