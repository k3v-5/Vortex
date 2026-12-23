// Vortex ERP - API domainsPart07
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { CreateDollyCouplingRequest, CreateEquipmentInspectionRequest, CreateEquipmentMaintenanceOrderRequest, CreateMaintenanceTaskItemRequest, CreateTowingEquipmentRequest, DecoupleDollyRequest, DollyCouplingAssignmentDto, EquipmentInspectionRecordDto, EquipmentMaintenanceOrderDto, MaintenanceTaskItemDto, RecordReeferTelemetryRequest, ReeferTelemetryLogDto, TowingEquipmentDto, TrailerMaintenanceKpisDto, TrailerMaintenancePagedFilterRequest, UpdateEquipmentMaintenanceOrderStatusRequest, UpdateTowingEquipmentRequest } from '../../types/modular-engine';

export const domainsPart07 = {
trailerMaintenance: {
    getKpis: async (): Promise<TrailerMaintenanceKpisDto> => {
      return request<TrailerMaintenanceKpisDto>('/trailer-maintenance/kpis');
    },

    getEquipments: async (params?: TrailerMaintenancePagedFilterRequest): Promise<{ items: TowingEquipmentDto[]; totalCount: number }> => {
      const q = new URLSearchParams();
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.searchTerm) q.set('searchTerm', params.searchTerm);
      if (params?.equipmentType) q.set('equipmentType', params.equipmentType);
      if (params?.status) q.set('status', params.status);
      if (params?.hasReeferUnit !== undefined) q.set('hasReeferUnit', String(params.hasReeferUnit));
      if (params?.yardLocation) q.set('yardLocation', params.yardLocation);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: TowingEquipmentDto[]; totalCount: number }>(`/trailer-maintenance/equipments${query}`);
    },

    getEquipmentById: async (id: number): Promise<TowingEquipmentDto> => {
      return request<TowingEquipmentDto>(`/trailer-maintenance/equipments/${id}`);
    },

    createEquipment: async (payload: CreateTowingEquipmentRequest): Promise<TowingEquipmentDto> => {
      return request<TowingEquipmentDto>('/trailer-maintenance/equipments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateEquipment: async (id: number, payload: UpdateTowingEquipmentRequest): Promise<TowingEquipmentDto> => {
      return request<TowingEquipmentDto>(`/trailer-maintenance/equipments/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    deleteEquipment: async (id: number): Promise<void> => {
      return request<void>(`/trailer-maintenance/equipments/${id}`, {
        method: 'DELETE',
      });
    },

    getCouplings: async (): Promise<DollyCouplingAssignmentDto[]> => {
      return request<DollyCouplingAssignmentDto[]>('/trailer-maintenance/couplings');
    },

    coupleDolly: async (payload: CreateDollyCouplingRequest): Promise<DollyCouplingAssignmentDto> => {
      return request<DollyCouplingAssignmentDto>('/trailer-maintenance/couplings', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    decoupleDolly: async (payload: DecoupleDollyRequest): Promise<DollyCouplingAssignmentDto> => {
      return request<DollyCouplingAssignmentDto>('/trailer-maintenance/couplings/decouple', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getOrders: async (params?: { equipmentId?: number; status?: string }): Promise<EquipmentMaintenanceOrderDto[]> => {
      const q = new URLSearchParams();
      if (params?.equipmentId) q.set('equipmentId', String(params.equipmentId));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<EquipmentMaintenanceOrderDto[]>(`/trailer-maintenance/orders${query}`);
    },

    getOrderById: async (id: number): Promise<EquipmentMaintenanceOrderDto> => {
      return request<EquipmentMaintenanceOrderDto>(`/trailer-maintenance/orders/${id}`);
    },

    createOrder: async (payload: CreateEquipmentMaintenanceOrderRequest): Promise<EquipmentMaintenanceOrderDto> => {
      return request<EquipmentMaintenanceOrderDto>('/trailer-maintenance/orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateOrderStatus: async (id: number, payload: UpdateEquipmentMaintenanceOrderStatusRequest): Promise<EquipmentMaintenanceOrderDto> => {
      return request<EquipmentMaintenanceOrderDto>(`/trailer-maintenance/orders/${id}/status`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    certifyOrder: async (id: number): Promise<EquipmentMaintenanceOrderDto> => {
      return request<EquipmentMaintenanceOrderDto>(`/trailer-maintenance/orders/${id}/certify`, {
        method: 'POST',
      });
    },

    getTasks: async (orderId: number): Promise<MaintenanceTaskItemDto[]> => {
      return request<MaintenanceTaskItemDto[]>(`/trailer-maintenance/orders/${orderId}/tasks`);
    },

    addTask: async (orderId: number, payload: CreateMaintenanceTaskItemRequest): Promise<MaintenanceTaskItemDto> => {
      return request<MaintenanceTaskItemDto>(`/trailer-maintenance/orders/${orderId}/tasks`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    completeTask: async (taskId: number, notes?: string): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/trailer-maintenance/tasks/${taskId}/complete`, {
        method: 'POST',
        body: JSON.stringify({ notes }),
      });
    },

    getTelemetry: async (equipmentId: number, limit?: number): Promise<ReeferTelemetryLogDto[]> => {
      const q = limit ? `?limit=${limit}` : '';
      return request<ReeferTelemetryLogDto[]>(`/trailer-maintenance/telemetry/${equipmentId}${q}`);
    },

    recordTelemetry: async (payload: RecordReeferTelemetryRequest): Promise<ReeferTelemetryLogDto> => {
      return request<ReeferTelemetryLogDto>('/trailer-maintenance/telemetry', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getInspections: async (equipmentId: number): Promise<EquipmentInspectionRecordDto[]> => {
      return request<EquipmentInspectionRecordDto[]>(`/trailer-maintenance/inspections/${equipmentId}`);
    },

    createInspection: async (payload: CreateEquipmentInspectionRequest): Promise<EquipmentInspectionRecordDto> => {
      return request<EquipmentInspectionRecordDto>('/trailer-maintenance/inspections', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
