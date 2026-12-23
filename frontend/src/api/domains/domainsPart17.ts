// Vortex ERP - API domainsPart17
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AccessoryDashboardKpiDto, AccessoryInspectionComplianceDto, AccessoryTransferLogDto, AssignAccessoryRequest, CreateFleetAccessoryRequest, FleetAccessorySummaryDto, PagedResult, RecordInspectionComplianceRequest, ReturnAccessoryRequest, TransferAccessoryRequest, UpdateFleetAccessoryRequest, VehicleAccessoryAssignmentDto, VehicleDispatchCheckResultDto } from '../../types/modular-engine';

export const domainsPart17 = {
fleetAccessories: {
    getKpis: async (companyId?: number): Promise<AccessoryDashboardKpiDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<AccessoryDashboardKpiDto>(`/fleet-accessories/kpis${q}`);
    },

    getCatalog: async (params?: {
      companyId?: number;
      category?: number;
      status?: number;
      search?: string;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<FleetAccessorySummaryDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.category !== undefined) q.set('category', String(params.category));
      if (params?.status !== undefined) q.set('status', String(params.status));
      if (params?.search) q.set('search', params.search);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<FleetAccessorySummaryDto>>(`/fleet-accessories/catalog${query}`);
    },

    getCatalogById: async (id: number, companyId?: number): Promise<FleetAccessorySummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<FleetAccessorySummaryDto>(`/fleet-accessories/catalog/${id}${q}`);
    },

    createCatalogItem: async (payload: CreateFleetAccessoryRequest, companyId?: number): Promise<FleetAccessorySummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<FleetAccessorySummaryDto>(`/fleet-accessories/catalog${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateCatalogItem: async (id: number, payload: UpdateFleetAccessoryRequest, companyId?: number): Promise<FleetAccessorySummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<FleetAccessorySummaryDto>(`/fleet-accessories/catalog/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    deleteCatalogItem: async (id: number, companyId?: number): Promise<{ success: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean }>(`/fleet-accessories/catalog/${id}${q}`, {
        method: 'DELETE',
      });
    },

    getAssignments: async (params?: {
      companyId?: number;
      unitId?: number;
      targetType?: number;
      status?: number;
      search?: string;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<VehicleAccessoryAssignmentDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.unitId) q.set('unitId', String(params.unitId));
      if (params?.targetType !== undefined) q.set('targetType', String(params.targetType));
      if (params?.status !== undefined) q.set('status', String(params.status));
      if (params?.search) q.set('search', params.search);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<VehicleAccessoryAssignmentDto>>(`/fleet-accessories/assignments${query}`);
    },

    assignAccessory: async (payload: AssignAccessoryRequest, companyId?: number): Promise<VehicleAccessoryAssignmentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<VehicleAccessoryAssignmentDto>(`/fleet-accessories/assignments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    transferAccessory: async (payload: TransferAccessoryRequest, companyId?: number): Promise<AccessoryTransferLogDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<AccessoryTransferLogDto>(`/fleet-accessories/assignments/transfer${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    returnAccessory: async (payload: ReturnAccessoryRequest, companyId?: number): Promise<AccessoryTransferLogDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<AccessoryTransferLogDto>(`/fleet-accessories/assignments/return${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getInspections: async (params?: {
      companyId?: number;
      unitId?: number;
      status?: string;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<AccessoryInspectionComplianceDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.unitId) q.set('unitId', String(params.unitId));
      if (params?.status) q.set('status', params.status);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<AccessoryInspectionComplianceDto>>(`/fleet-accessories/inspections${query}`);
    },

    recordInspection: async (payload: RecordInspectionComplianceRequest, companyId?: number): Promise<AccessoryInspectionComplianceDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<AccessoryInspectionComplianceDto>(`/fleet-accessories/inspections${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    dispatchCheck: async (unitId: number, params?: {
      companyId?: number;
      isRefrigerated?: boolean;
      isHazardous?: boolean;
      isCrossBorderCtpat?: boolean;
    }): Promise<VehicleDispatchCheckResultDto> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.isRefrigerated) q.set('isRefrigerated', 'true');
      if (params?.isHazardous) q.set('isHazardous', 'true');
      if (params?.isCrossBorderCtpat) q.set('isCrossBorderCtpat', 'true');
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<VehicleDispatchCheckResultDto>(`/fleet-accessories/dispatch-check/${unitId}${query}`);
    },

    getTransfers: async (params?: {
      companyId?: number;
      assignmentId?: number;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<AccessoryTransferLogDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.assignmentId) q.set('assignmentId', String(params.assignmentId));
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<AccessoryTransferLogDto>>(`/fleet-accessories/transfers${query}`);
    },
  },
};
