// Vortex ERP - API domainsPart04
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuthorizeExternalWorkOrderDto, CompleteExternalWorkOrderDto, ConfirmShopBayAppointmentDto, CreateExternalRepairWorkOrderDto, CreateMaintenanceTaskStandardDto, CreatePreventativeScheduleDto, CreateRetreadBatchItemDto, CreateRoadsideEmergencyServiceDto, CreateShopBayAppointmentDto, CreateTaskRequiredSupplyDto, CreateTireAxleSchemePositionDto, CreateTireDamageDiagnosisDto, CreateTireModelDesignDto, CreateTireSpecificationDto, DismountTireRequestDto, ExternalRepairWorkOrderDto, MaintenanceTaskRequiredSupplyDto, MaintenanceTaskStandardDto, MountTireRequestDto, PreventativeMaintenanceScheduleDto, ReceiveUnitAtShopBayDto, ShopBayAppointmentCalendarDto, TireAxleSchemePositionDto, TireDamageDiagnosisDto, TireLifecycleDashboardSummaryDto, TireModelDesignDto, TireRetreadBatchItemDto, TireRoadsideEmergencyServiceDto, TireTechnicalSpecificationDto, UpdateOdometerPreventativeDto, WorkshopExternalDashboardSummaryDto } from '../../types/modular-engine';

export const domainsPart04 = {
tireLifecycleTelemetry: {
    getDashboardSummary: async (): Promise<TireLifecycleDashboardSummaryDto> => {
      return request<TireLifecycleDashboardSummaryDto>('/tire-lifecycle-telemetry/dashboard-summary');
    },

    getAxlePositions: async (vehicleConfig?: string): Promise<TireAxleSchemePositionDto[]> => {
      const q = vehicleConfig ? `?vehicleConfig=${encodeURIComponent(vehicleConfig)}` : '';
      return request<TireAxleSchemePositionDto[]>(`/tire-lifecycle-telemetry/axle-positions${q}`);
    },

    createAxlePosition: async (payload: CreateTireAxleSchemePositionDto): Promise<TireAxleSchemePositionDto> => {
      return request<TireAxleSchemePositionDto>('/tire-lifecycle-telemetry/axle-positions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getModelDesigns: async (brand?: string): Promise<TireModelDesignDto[]> => {
      const q = brand ? `?brand=${encodeURIComponent(brand)}` : '';
      return request<TireModelDesignDto[]>(`/tire-lifecycle-telemetry/model-designs${q}`);
    },

    createModelDesign: async (payload: CreateTireModelDesignDto): Promise<TireModelDesignDto> => {
      return request<TireModelDesignDto>('/tire-lifecycle-telemetry/model-designs', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSpecifications: async (condition?: string, isMounted?: boolean): Promise<TireTechnicalSpecificationDto[]> => {
      const q = new URLSearchParams();
      if (condition) q.set('condition', condition);
      if (isMounted !== undefined) q.set('isMounted', String(isMounted));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TireTechnicalSpecificationDto[]>(`/tire-lifecycle-telemetry/specifications${query}`);
    },

    createSpecification: async (payload: CreateTireSpecificationDto): Promise<TireTechnicalSpecificationDto> => {
      return request<TireTechnicalSpecificationDto>('/tire-lifecycle-telemetry/specifications', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    mountTire: async (payload: MountTireRequestDto): Promise<TireTechnicalSpecificationDto> => {
      return request<TireTechnicalSpecificationDto>('/tire-lifecycle-telemetry/mount', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    dismountTire: async (payload: DismountTireRequestDto): Promise<TireTechnicalSpecificationDto> => {
      return request<TireTechnicalSpecificationDto>('/tire-lifecycle-telemetry/dismount', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDamageDiagnoses: async (tireCode?: string): Promise<TireDamageDiagnosisDto[]> => {
      const q = tireCode ? `?tireCode=${encodeURIComponent(tireCode)}` : '';
      return request<TireDamageDiagnosisDto[]>(`/tire-lifecycle-telemetry/damage-diagnoses${q}`);
    },

    createDamageDiagnosis: async (payload: CreateTireDamageDiagnosisDto): Promise<TireDamageDiagnosisDto> => {
      return request<TireDamageDiagnosisDto>('/tire-lifecycle-telemetry/damage-diagnoses', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getRoadsideServices: async (unitPlate?: string): Promise<TireRoadsideEmergencyServiceDto[]> => {
      const q = unitPlate ? `?unitPlate=${encodeURIComponent(unitPlate)}` : '';
      return request<TireRoadsideEmergencyServiceDto[]>(`/tire-lifecycle-telemetry/roadside-services${q}`);
    },

    createRoadsideService: async (payload: CreateRoadsideEmergencyServiceDto): Promise<TireRoadsideEmergencyServiceDto> => {
      return request<TireRoadsideEmergencyServiceDto>('/tire-lifecycle-telemetry/roadside-services', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getRetreadBatches: async (batchFolio?: string): Promise<TireRetreadBatchItemDto[]> => {
      const q = batchFolio ? `?batchFolio=${encodeURIComponent(batchFolio)}` : '';
      return request<TireRetreadBatchItemDto[]>(`/tire-lifecycle-telemetry/retread-batches${q}`);
    },

    createRetreadBatch: async (payload: CreateRetreadBatchItemDto): Promise<TireRetreadBatchItemDto> => {
      return request<TireRetreadBatchItemDto>('/tire-lifecycle-telemetry/retread-batches', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

workshopExternalServices: {
    getDashboardSummary: async (): Promise<WorkshopExternalDashboardSummaryDto> => {
      return request<WorkshopExternalDashboardSummaryDto>('/workshop-external-services/dashboard-summary');
    },

    getExternalOrders: async (status?: string, vendorRfc?: string): Promise<ExternalRepairWorkOrderDto[]> => {
      const q = new URLSearchParams();
      if (status) q.set('status', status);
      if (vendorRfc) q.set('vendorRfc', vendorRfc);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<ExternalRepairWorkOrderDto[]>(`/workshop-external-services/external-orders${query}`);
    },

    getExternalOrderById: async (id: number): Promise<ExternalRepairWorkOrderDto> => {
      return request<ExternalRepairWorkOrderDto>(`/workshop-external-services/external-orders/${id}`);
    },

    createExternalOrder: async (payload: CreateExternalRepairWorkOrderDto): Promise<ExternalRepairWorkOrderDto> => {
      return request<ExternalRepairWorkOrderDto>('/workshop-external-services/external-orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeExternalOrder: async (payload: AuthorizeExternalWorkOrderDto): Promise<ExternalRepairWorkOrderDto> => {
      return request<ExternalRepairWorkOrderDto>('/workshop-external-services/external-orders/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    completeExternalOrder: async (payload: CompleteExternalWorkOrderDto): Promise<ExternalRepairWorkOrderDto> => {
      return request<ExternalRepairWorkOrderDto>('/workshop-external-services/external-orders/complete', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAppointments: async (status?: string, workshopId?: number): Promise<ShopBayAppointmentCalendarDto[]> => {
      const q = new URLSearchParams();
      if (status) q.set('status', status);
      if (workshopId) q.set('workshopId', String(workshopId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<ShopBayAppointmentCalendarDto[]>(`/workshop-external-services/appointments${query}`);
    },

    createAppointment: async (payload: CreateShopBayAppointmentDto): Promise<ShopBayAppointmentCalendarDto> => {
      return request<ShopBayAppointmentCalendarDto>('/workshop-external-services/appointments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    confirmAppointment: async (payload: ConfirmShopBayAppointmentDto): Promise<ShopBayAppointmentCalendarDto> => {
      return request<ShopBayAppointmentCalendarDto>('/workshop-external-services/appointments/confirm', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    receiveUnitAtShopBay: async (payload: ReceiveUnitAtShopBayDto): Promise<ShopBayAppointmentCalendarDto> => {
      return request<ShopBayAppointmentCalendarDto>('/workshop-external-services/appointments/receive', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPreventativeSchedules: async (status?: string): Promise<PreventativeMaintenanceScheduleDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<PreventativeMaintenanceScheduleDto[]>(`/workshop-external-services/preventative-schedules${q}`);
    },

    createPreventativeSchedule: async (payload: CreatePreventativeScheduleDto): Promise<PreventativeMaintenanceScheduleDto> => {
      return request<PreventativeMaintenanceScheduleDto>('/workshop-external-services/preventative-schedules', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateOdometerPreventative: async (payload: UpdateOdometerPreventativeDto): Promise<PreventativeMaintenanceScheduleDto> => {
      return request<PreventativeMaintenanceScheduleDto>('/workshop-external-services/preventative-schedules/odometer', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getMaintenanceTasks: async (systemCode?: string): Promise<MaintenanceTaskStandardDto[]> => {
      const q = systemCode ? `?systemCode=${encodeURIComponent(systemCode)}` : '';
      return request<MaintenanceTaskStandardDto[]>(`/workshop-external-services/tasks${q}`);
    },

    createMaintenanceTask: async (payload: CreateMaintenanceTaskStandardDto): Promise<MaintenanceTaskStandardDto> => {
      return request<MaintenanceTaskStandardDto>('/workshop-external-services/tasks', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTaskSupplies: async (taskId: number): Promise<MaintenanceTaskRequiredSupplyDto[]> => {
      return request<MaintenanceTaskRequiredSupplyDto[]>(`/workshop-external-services/tasks/${taskId}/supplies`);
    },

    createTaskSupply: async (payload: CreateTaskRequiredSupplyDto): Promise<MaintenanceTaskRequiredSupplyDto> => {
      return request<MaintenanceTaskRequiredSupplyDto>('/workshop-external-services/tasks/supplies', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
