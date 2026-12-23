// Vortex ERP - API domainsPart82
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart82 = {
tireLifecycle: {
    getMetrics: async (): Promise<import('../../types/modular-engine').TireLifecycleMetricsDto> => {
      return request<import('../../types/modular-engine').TireLifecycleMetricsDto>('/tire-lifecycle/metrics');
    },
    getAllTires: async (status?: string, warehouseId?: number): Promise<import('../../types/modular-engine').TireMasterDto[]> => {
      const params = new URLSearchParams();
      if (status) params.append('status', status);
      if (warehouseId) params.append('warehouseId', warehouseId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').TireMasterDto[]>(`/tire-lifecycle/tires${q}`);
    },
    getTireById: async (id: number): Promise<import('../../types/modular-engine').TireMasterDto> => {
      return request<import('../../types/modular-engine').TireMasterDto>(`/tire-lifecycle/tires/${id}`);
    },
    createTire: async (payload: import('../../types/modular-engine').CreateTireMasterRequest): Promise<import('../../types/modular-engine').TireMasterDto> => {
      return request<import('../../types/modular-engine').TireMasterDto>('/tire-lifecycle/tires', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateTire: async (id: number, payload: import('../../types/modular-engine').UpdateTireMasterRequest): Promise<import('../../types/modular-engine').TireMasterDto> => {
      return request<import('../../types/modular-engine').TireMasterDto>(`/tire-lifecycle/tires/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    mountTire: async (payload: import('../../types/modular-engine').TireLifecycleMountRequest): Promise<import('../../types/modular-engine').TireAssignmentMountDto> => {
      return request<import('../../types/modular-engine').TireAssignmentMountDto>('/tire-lifecycle/mounts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    unmountTire: async (payload: import('../../types/modular-engine').UnmountTireRequest): Promise<import('../../types/modular-engine').TireAssignmentMountDto> => {
      return request<import('../../types/modular-engine').TireAssignmentMountDto>('/tire-lifecycle/unmounts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMountHistory: async (tireId: number): Promise<import('../../types/modular-engine').TireAssignmentMountDto[]> => {
      return request<import('../../types/modular-engine').TireAssignmentMountDto[]>(`/tire-lifecycle/mounts/tire/${tireId}`);
    },
    getCurrentUnitTires: async (unitId: number): Promise<import('../../types/modular-engine').TireAssignmentMountDto[]> => {
      return request<import('../../types/modular-engine').TireAssignmentMountDto[]>(`/tire-lifecycle/mounts/unit/${unitId}`);
    },
    recordInspection: async (payload: import('../../types/modular-engine').RecordTireLifecycleInspectionRequest): Promise<import('../../types/modular-engine').TireLifecycleInspectionDto> => {
      return request<import('../../types/modular-engine').TireLifecycleInspectionDto>('/tire-lifecycle/inspections', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTireInspections: async (tireId: number): Promise<import('../../types/modular-engine').TireLifecycleInspectionDto[]> => {
      return request<import('../../types/modular-engine').TireLifecycleInspectionDto[]>(`/tire-lifecycle/inspections/tire/${tireId}`);
    },
    getRetreadOrders: async (status?: string): Promise<import('../../types/modular-engine').TireProcessRetreadOrderDto[]> => {
      const q = status ? `?status=${status}` : '';
      return request<import('../../types/modular-engine').TireProcessRetreadOrderDto[]>(`/tire-lifecycle/retread-orders${q}`);
    },
    createRetreadOrder: async (payload: import('../../types/modular-engine').CreateRetreadOrderRequest): Promise<import('../../types/modular-engine').TireProcessRetreadOrderDto> => {
      return request<import('../../types/modular-engine').TireProcessRetreadOrderDto>('/tire-lifecycle/retread-orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    receiveRetreadOrder: async (payload: import('../../types/modular-engine').ReceiveRetreadOrderRequest): Promise<import('../../types/modular-engine').TireProcessRetreadOrderDto> => {
      return request<import('../../types/modular-engine').TireProcessRetreadOrderDto>('/tire-lifecycle/retread-orders/receive', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    scrapTire: async (payload: import('../../types/modular-engine').ScrapTireRequest): Promise<import('../../types/modular-engine').TireScrapDisposalDto> => {
      return request<import('../../types/modular-engine').TireScrapDisposalDto>('/tire-lifecycle/scraps', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getScrappedTires: async (): Promise<import('../../types/modular-engine').TireScrapDisposalDto[]> => {
      return request<import('../../types/modular-engine').TireScrapDisposalDto[]>('/tire-lifecycle/scraps');
    },
    checkDualPairing: async (payload: import('../../types/modular-engine').DualPairingCheckRequest): Promise<import('../../types/modular-engine').DualPairingCheckResult> => {
      return request<import('../../types/modular-engine').DualPairingCheckResult>('/tire-lifecycle/check-dual', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBrands: async (): Promise<import('../../types/modular-engine').TireBrandDto[]> => {
      return request<import('../../types/modular-engine').TireBrandDto[]>('/tire-lifecycle/brands');
    },
    getSizes: async (): Promise<import('../../types/modular-engine').TireSizeDto[]> => {
      return request<import('../../types/modular-engine').TireSizeDto[]>('/tire-lifecycle/sizes');
    },
    getModels: async (): Promise<import('../../types/modular-engine').TireModelDto[]> => {
      return request<import('../../types/modular-engine').TireModelDto[]>('/tire-lifecycle/models');
    },
    getPositions: async (): Promise<import('../../types/modular-engine').TirePositionSchemeDto[]> => {
      return request<import('../../types/modular-engine').TirePositionSchemeDto[]>('/tire-lifecycle/positions');
    },
    getDamages: async (): Promise<import('../../types/modular-engine').TireDamageTypeDto[]> => {
      return request<import('../../types/modular-engine').TireDamageTypeDto[]>('/tire-lifecycle/damages');
    },
  },

automatedReportsBi: {
    getKpis: async (): Promise<import('../../types/modular-engine').AutomatedReportsBiKpisDto> => {
      return request<import('../../types/modular-engine').AutomatedReportsBiKpisDto>('/automated-reports-bi/kpis');
    },
    getSchedules: async (): Promise<import('../../types/modular-engine').AutomatedReportScheduleDto[]> => {
      return request<import('../../types/modular-engine').AutomatedReportScheduleDto[]>('/automated-reports-bi/schedules');
    },
    createSchedule: async (payload: import('../../types/modular-engine').CreateAutomatedReportScheduleRequest): Promise<import('../../types/modular-engine').AutomatedReportScheduleDto> => {
      return request<import('../../types/modular-engine').AutomatedReportScheduleDto>('/automated-reports-bi/schedules', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateSchedule: async (payload: import('../../types/modular-engine').UpdateAutomatedReportScheduleRequest): Promise<import('../../types/modular-engine').AutomatedReportScheduleDto> => {
      return request<import('../../types/modular-engine').AutomatedReportScheduleDto>('/automated-reports-bi/schedules', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getScheduleById: async (id: number): Promise<import('../../types/modular-engine').AutomatedReportScheduleDto> => {
      return request<import('../../types/modular-engine').AutomatedReportScheduleDto>(`/automated-reports-bi/schedules/${id}`);
    },
    triggerSchedule: async (id: number): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/automated-reports-bi/schedules/${id}/trigger`, {
        method: 'POST',
      });
    },
    deleteSchedule: async (id: number): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/automated-reports-bi/schedules/${id}`, {
        method: 'DELETE',
      });
    },
    enqueueAsyncReport: async (payload: import('../../types/modular-engine').EnqueueAsyncReportRequest): Promise<import('../../types/modular-engine').AsyncReportExecutionRequestDto> => {
      return request<import('../../types/modular-engine').AsyncReportExecutionRequestDto>('/automated-reports-bi/async-reports/enqueue', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAsyncQueue: async (): Promise<import('../../types/modular-engine').AsyncReportExecutionRequestDto[]> => {
      return request<import('../../types/modular-engine').AsyncReportExecutionRequestDto[]>('/automated-reports-bi/async-reports');
    },
    getAsyncStatus: async (id: number): Promise<import('../../types/modular-engine').AsyncReportExecutionRequestDto> => {
      return request<import('../../types/modular-engine').AsyncReportExecutionRequestDto>(`/automated-reports-bi/async-reports/${id}`);
    },
    cancelAsyncReport: async (id: number): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/automated-reports-bi/async-reports/${id}/cancel`, {
        method: 'POST',
      });
    },
    getDashboardGroups: async (): Promise<import('../../types/modular-engine').GraphicDashboardGroupDto[]> => {
      return request<import('../../types/modular-engine').GraphicDashboardGroupDto[]>('/automated-reports-bi/dashboard-groups');
    },
    createDashboardGroup: async (payload: import('../../types/modular-engine').CreateGraphicDashboardGroupRequest): Promise<import('../../types/modular-engine').GraphicDashboardGroupDto> => {
      return request<import('../../types/modular-engine').GraphicDashboardGroupDto>('/automated-reports-bi/dashboard-groups', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    addDashboardItem: async (payload: import('../../types/modular-engine').CreateGraphicDashboardItemRequest): Promise<import('../../types/modular-engine').GraphicDashboardItemDto> => {
      return request<import('../../types/modular-engine').GraphicDashboardItemDto>('/automated-reports-bi/dashboard-items', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDashboardItemsByGroup: async (groupId: number): Promise<import('../../types/modular-engine').GraphicDashboardItemDto[]> => {
      return request<import('../../types/modular-engine').GraphicDashboardItemDto[]>(`/automated-reports-bi/dashboard-items/group/${groupId}`);
    },
    getMetrics: async (): Promise<import('../../types/modular-engine').AnalyticsMetricDefinitionDto[]> => {
      return request<import('../../types/modular-engine').AnalyticsMetricDefinitionDto[]>('/automated-reports-bi/metrics');
    },
    createMetric: async (payload: import('../../types/modular-engine').CreateAnalyticsMetricRequest): Promise<import('../../types/modular-engine').AnalyticsMetricDefinitionDto> => {
      return request<import('../../types/modular-engine').AnalyticsMetricDefinitionDto>('/automated-reports-bi/metrics', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateMetric: async (payload: import('../../types/modular-engine').UpdateAnalyticsMetricRequest): Promise<import('../../types/modular-engine').AnalyticsMetricDefinitionDto> => {
      return request<import('../../types/modular-engine').AnalyticsMetricDefinitionDto>('/automated-reports-bi/metrics', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    queueNotification: async (payload: import('../../types/modular-engine').QueueNotificationMessageRequest): Promise<import('../../types/modular-engine').NotificationOutboxMessageDto> => {
      return request<import('../../types/modular-engine').NotificationOutboxMessageDto>('/automated-reports-bi/outbox', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getOutboxMessages: async (status?: string): Promise<import('../../types/modular-engine').NotificationOutboxMessageDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').NotificationOutboxMessageDto[]>(`/automated-reports-bi/outbox${q}`);
    },
    retryNotification: async (id: number): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/automated-reports-bi/outbox/${id}/retry`, {
        method: 'POST',
      });
    },
    executeBiQuery: async (payload: import('../../types/modular-engine').ExecuteBiInsightQueryRequest): Promise<import('../../types/modular-engine').BusinessIntelligenceInsightQueryDto> => {
      return request<import('../../types/modular-engine').BusinessIntelligenceInsightQueryDto>('/automated-reports-bi/bi/query', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRecentBiQueries: async (): Promise<import('../../types/modular-engine').BusinessIntelligenceInsightQueryDto[]> => {
      return request<import('../../types/modular-engine').BusinessIntelligenceInsightQueryDto[]>('/automated-reports-bi/bi/recent');
    },
  },
};
