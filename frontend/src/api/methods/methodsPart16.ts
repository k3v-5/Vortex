// Vortex ERP - API methodsPart16
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AcknowledgeCustomerNotificationDto, CreateCustomerIncidentNotificationDto, CreateCustomerSlaIncidentDto, CreateMobileTelephonyAccessoryDto, CreateMobileTelephonyAssignmentDto, CreateMobileTelephonyCorporateAccountDto, CreateMobileTelephonyDataPlanDto, CreateMobileTelephonyDeviceDto, CreateMobileTelephonySimChipDto, CreateTripIncidentTypeCatalogDto, CustomerIncidentNotificationDto, CustomerSlaIncidentDto, MobileTelephonyAccessoryDto, MobileTelephonyAssignmentDto, MobileTelephonyCorporateAccountDto, MobileTelephonyDashboardSummaryDto, MobileTelephonyDataPlanDto, MobileTelephonyDeviceDto, MobileTelephonySimChipDto, ProcessAssignmentReturnDto, ReportLossOrDamageDto, TripIncidentTypeCatalogDto, UpdateMobileTelephonyDeviceDto, UpdateMobileTelephonySimChipDto, YardBayTerminalDto, YardOperationsDashboardSummaryDto } from '../../types/modular-engine';

export const methodsPart16 = {
calculateTripIncidentPenalty: async (id: number, companyId?: number): Promise<number> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<number>(`/trip-incidents/incidents/${id}/calculate-penalty${q}`, {
      method: 'POST',
    });
  },

getCustomerIncidentNotifications: async (params?: { companyId?: number; incidentId?: number; customerId?: number }): Promise<CustomerIncidentNotificationDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.incidentId) q.set('incidentId', String(params.incidentId));
    if (params?.customerId) q.set('customerId', String(params.customerId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CustomerIncidentNotificationDto[]>(`/trip-incidents/notifications${query}`);
  },

createCustomerIncidentNotification: async (payload: CreateCustomerIncidentNotificationDto, companyId?: number): Promise<CustomerIncidentNotificationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CustomerIncidentNotificationDto>(`/trip-incidents/notifications${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

acknowledgeCustomerIncidentNotification: async (payload: AcknowledgeCustomerNotificationDto, companyId?: number): Promise<CustomerIncidentNotificationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CustomerIncidentNotificationDto>(`/trip-incidents/notifications/acknowledge${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCustomerIncidentSlas: async (params?: { companyId?: number; customerId?: number }): Promise<CustomerSlaIncidentDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.customerId) q.set('customerId', String(params.customerId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CustomerSlaIncidentDto[]>(`/trip-incidents/slas${query}`);
  },

createCustomerIncidentSla: async (payload: CreateCustomerSlaIncidentDto, companyId?: number): Promise<CustomerSlaIncidentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CustomerSlaIncidentDto>(`/trip-incidents/slas${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripIncidentTypesCatalog: async (companyId?: number): Promise<TripIncidentTypeCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripIncidentTypeCatalogDto[]>(`/trip-incidents/catalogs/types${q}`);
  },

createTripIncidentTypeCatalog: async (payload: CreateTripIncidentTypeCatalogDto, companyId?: number): Promise<TripIncidentTypeCatalogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripIncidentTypeCatalogDto>(`/trip-incidents/catalogs/types${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getMobileTelephonyDashboardSummary: async (companyId?: number): Promise<MobileTelephonyDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyDashboardSummaryDto>(`/mobile-telephony/dashboard-summary${q}`);
  },

getMobileTelephonyDevices: async (params?: { status?: string; deviceType?: string; companyId?: number }): Promise<MobileTelephonyDeviceDto[]> => {
    const q = new URLSearchParams();
    if (params?.status) q.set('status', params.status);
    if (params?.deviceType) q.set('deviceType', params.deviceType);
    if (params?.companyId) q.set('companyId', String(params.companyId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<MobileTelephonyDeviceDto[]>(`/mobile-telephony/devices${query}`);
  },

getMobileTelephonyDeviceById: async (id: number, companyId?: number): Promise<MobileTelephonyDeviceDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyDeviceDto>(`/mobile-telephony/devices/${id}${q}`);
  },

createMobileTelephonyDevice: async (payload: CreateMobileTelephonyDeviceDto, companyId?: number): Promise<MobileTelephonyDeviceDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyDeviceDto>(`/mobile-telephony/devices${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateMobileTelephonyDevice: async (id: number, payload: UpdateMobileTelephonyDeviceDto, companyId?: number): Promise<MobileTelephonyDeviceDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyDeviceDto>(`/mobile-telephony/devices/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

deleteMobileTelephonyDevice: async (id: number, companyId?: number): Promise<boolean> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<boolean>(`/mobile-telephony/devices/${id}${q}`, {
      method: 'DELETE',
    });
  },

getMobileTelephonyChips: async (params?: { status?: string; carrier?: string; companyId?: number }): Promise<MobileTelephonySimChipDto[]> => {
    const q = new URLSearchParams();
    if (params?.status) q.set('status', params.status);
    if (params?.carrier) q.set('carrier', params.carrier);
    if (params?.companyId) q.set('companyId', String(params.companyId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<MobileTelephonySimChipDto[]>(`/mobile-telephony/chips${query}`);
  },

getMobileTelephonyChipById: async (id: number, companyId?: number): Promise<MobileTelephonySimChipDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonySimChipDto>(`/mobile-telephony/chips/${id}${q}`);
  },

createMobileTelephonyChip: async (payload: CreateMobileTelephonySimChipDto, companyId?: number): Promise<MobileTelephonySimChipDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonySimChipDto>(`/mobile-telephony/chips${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateMobileTelephonyChip: async (id: number, payload: UpdateMobileTelephonySimChipDto, companyId?: number): Promise<MobileTelephonySimChipDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonySimChipDto>(`/mobile-telephony/chips/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

deleteMobileTelephonyChip: async (id: number, companyId?: number): Promise<boolean> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<boolean>(`/mobile-telephony/chips/${id}${q}`, {
      method: 'DELETE',
    });
  },

getMobileTelephonyPlans: async (params?: { status?: string; companyId?: number }): Promise<MobileTelephonyDataPlanDto[]> => {
    const q = new URLSearchParams();
    if (params?.status) q.set('status', params.status);
    if (params?.companyId) q.set('companyId', String(params.companyId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<MobileTelephonyDataPlanDto[]>(`/mobile-telephony/plans${query}`);
  },

createMobileTelephonyPlan: async (payload: CreateMobileTelephonyDataPlanDto, companyId?: number): Promise<MobileTelephonyDataPlanDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyDataPlanDto>(`/mobile-telephony/plans${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getMobileTelephonyCorporateAccounts: async (companyId?: number): Promise<MobileTelephonyCorporateAccountDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyCorporateAccountDto[]>(`/mobile-telephony/corporate-accounts${q}`);
  },

createMobileTelephonyCorporateAccount: async (payload: CreateMobileTelephonyCorporateAccountDto, companyId?: number): Promise<MobileTelephonyCorporateAccountDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyCorporateAccountDto>(`/mobile-telephony/corporate-accounts${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getMobileTelephonyAssignments: async (params?: { status?: string; employeeId?: number; companyId?: number }): Promise<MobileTelephonyAssignmentDto[]> => {
    const q = new URLSearchParams();
    if (params?.status) q.set('status', params.status);
    if (params?.employeeId) q.set('employeeId', String(params.employeeId));
    if (params?.companyId) q.set('companyId', String(params.companyId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<MobileTelephonyAssignmentDto[]>(`/mobile-telephony/assignments${query}`);
  },

getMobileTelephonyAssignmentById: async (id: number, companyId?: number): Promise<MobileTelephonyAssignmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyAssignmentDto>(`/mobile-telephony/assignments/${id}${q}`);
  },

createMobileTelephonyAssignment: async (payload: CreateMobileTelephonyAssignmentDto, companyId?: number): Promise<MobileTelephonyAssignmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyAssignmentDto>(`/mobile-telephony/assignments${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

processMobileTelephonyAssignmentReturn: async (id: number, payload: ProcessAssignmentReturnDto, companyId?: number): Promise<MobileTelephonyAssignmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyAssignmentDto>(`/mobile-telephony/assignments/${id}/return${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reportMobileTelephonyLossOrDamage: async (id: number, payload: ReportLossOrDamageDto, companyId?: number): Promise<MobileTelephonyAssignmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyAssignmentDto>(`/mobile-telephony/assignments/${id}/report-loss-damage${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getMobileTelephonyAccessories: async (params?: { status?: string; companyId?: number }): Promise<MobileTelephonyAccessoryDto[]> => {
    const q = new URLSearchParams();
    if (params?.status) q.set('status', params.status);
    if (params?.companyId) q.set('companyId', String(params.companyId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<MobileTelephonyAccessoryDto[]>(`/mobile-telephony/accessories${query}`);
  },

createMobileTelephonyAccessory: async (payload: CreateMobileTelephonyAccessoryDto, companyId?: number): Promise<MobileTelephonyAccessoryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MobileTelephonyAccessoryDto>(`/mobile-telephony/accessories${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardOperationsDashboardSummary: async (yardLocationId?: number, companyId?: number): Promise<YardOperationsDashboardSummaryDto> => {
    const q = new URLSearchParams();
    if (yardLocationId) q.set('yardLocationId', String(yardLocationId));
    if (companyId) q.set('companyId', String(companyId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardOperationsDashboardSummaryDto>(`/yard-operations/dashboard-summary${query}`);
  },

getYardBayTerminals: async (params?: { companyId?: number; status?: string }): Promise<YardBayTerminalDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardBayTerminalDto[]>(`/yard-operations/terminals${query}`);
  },
};
