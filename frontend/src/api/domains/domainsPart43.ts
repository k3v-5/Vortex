// Vortex ERP - API domainsPart43
// Clean Code & SOLID modularity (< 400 lines)

import { request, getActiveCompanyId } from '../baseClient';

export const domainsPart43 = {
fleetMaintenance: {
    getKpis: async () => {
      return request<import('../../types/modular-engine').PreventiveMaintenanceKpiDto>('/fleet-maintenance/kpi-summary');
    },
    getMechanicalSystems: async () => {
      return request<import('../../types/modular-engine').MechanicalSystemDto[]>('/fleet-maintenance/systems');
    },
    createMechanicalSystem: async (payload: import('../../types/modular-engine').CreateMechanicalSystemDto) => {
      return request<import('../../types/modular-engine').MechanicalSystemDto>('/fleet-maintenance/systems', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getClassifications: async () => {
      return request<import('../../types/modular-engine').PreventiveClassificationDto[]>('/fleet-maintenance/classifications');
    },
    createClassification: async (payload: import('../../types/modular-engine').CreatePreventiveClassificationDto) => {
      return request<import('../../types/modular-engine').PreventiveClassificationDto>('/fleet-maintenance/classifications', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPlans: async () => {
      return request<import('../../types/modular-engine').PreventivePlanDto[]>('/fleet-maintenance/plans');
    },
    getPlanById: async (id: number) => {
      return request<import('../../types/modular-engine').PreventivePlanDto>(`/fleet-maintenance/plans/${id}`);
    },
    createPlan: async (payload: import('../../types/modular-engine').CreatePreventivePlanDto) => {
      return request<import('../../types/modular-engine').PreventivePlanDto>('/fleet-maintenance/plans', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    addTaskToPlan: async (payload: import('../../types/modular-engine').CreatePlanTaskDto) => {
      return request<import('../../types/modular-engine').PreventivePlanTaskDto>(`/fleet-maintenance/plans/${payload.planId}/tasks`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAssignments: async () => {
      return request<import('../../types/modular-engine').VehiclePreventiveAssignmentDto[]>('/fleet-maintenance/vehicle-assignments');
    },
    createAssignment: async (payload: import('../../types/modular-engine').CreateVehicleAssignmentDto) => {
      return request<import('../../types/modular-engine').VehiclePreventiveAssignmentDto>('/fleet-maintenance/vehicle-assignments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getForecasts: async (alertStatus?: string) => {
      const q = alertStatus ? `?alertStatus=${encodeURIComponent(alertStatus)}` : '';
      return request<import('../../types/modular-engine').PreventiveServiceForecastDto[]>(`/fleet-maintenance/forecasts${q}`);
    },
    updateOdometer: async (vehicleId: number, newOdometerKms: number) => {
      return request<import('../../types/modular-engine').PreventiveServiceForecastDto>(`/fleet-maintenance/forecasts/update-odometer?vehicleId=${vehicleId}&newOdometerKms=${newOdometerKms}`, {
        method: 'POST',
      });
    },
    getAppointments: async (fromDate?: string, toDate?: string) => {
      const q = new URLSearchParams();
      if (fromDate) q.set('fromDate', fromDate);
      if (toDate) q.set('toDate', toDate);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').WorkshopAppointmentDto[]>(`/fleet-maintenance/appointments${query}`);
    },
    scheduleAppointment: async (payload: import('../../types/modular-engine').CreateWorkshopAppointmentDto) => {
      return request<import('../../types/modular-engine').WorkshopAppointmentDto>('/fleet-maintenance/appointments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateAppointmentStatus: async (id: number, newStatus: string) => {
      return request<import('../../types/modular-engine').WorkshopAppointmentDto>(`/fleet-maintenance/appointments/${id}/status`, {
        method: 'PUT',
        body: JSON.stringify({ newStatus }),
      });
    },
    getFaultNotices: async (status?: string) => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').WorkshopNoticeOfFaultDto[]>(`/fleet-maintenance/fault-notices${q}`);
    },
    reportNoticeOfFault: async (payload: import('../../types/modular-engine').CreateWorkshopNoticeOfFaultDto) => {
      return request<import('../../types/modular-engine').WorkshopNoticeOfFaultDto>('/fleet-maintenance/fault-notices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateFaultNoticeStatus: async (id: number, newStatus: string, resultingWorkOrderId?: number) => {
      return request<import('../../types/modular-engine').WorkshopNoticeOfFaultDto>(`/fleet-maintenance/fault-notices/${id}/status`, {
        method: 'PUT',
        body: JSON.stringify({ newStatus, resultingWorkOrderId }),
      });
    },
    getBillableOrders: async (billingStatus?: string) => {
      const q = billingStatus ? `?billingStatus=${encodeURIComponent(billingStatus)}` : '';
      return request<import('../../types/modular-engine').MaintenanceBillableOrderDto[]>(`/fleet-maintenance/billable-orders${q}`);
    },
    createBillableOrder: async (payload: import('../../types/modular-engine').CreateMaintenanceBillableOrderDto) => {
      return request<import('../../types/modular-engine').MaintenanceBillableOrderDto>('/fleet-maintenance/billable-orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    addAssociatedPart: async (payload: import('../../types/modular-engine').AddAssociatedPartDto) => {
      return request<import('../../types/modular-engine').MaintenanceAssociatedPartDto>(`/fleet-maintenance/billable-orders/${payload.billableOrderId}/parts`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeAndBillOrder: async (id: number, satFiscalUuid?: string) => {
      const q = satFiscalUuid ? `?satUuid=${encodeURIComponent(satFiscalUuid)}` : '';
      return request<import('../../types/modular-engine').MaintenanceBillableOrderDto>(`/fleet-maintenance/billable-orders/${id}/authorize-and-bill${q}`, {
        method: 'POST',
      });
    },
  },

cfdiCartaPorte: {
    getDocuments: async (companyId = getActiveCompanyId(), searchTerm = '', status = '', pageNumber = 1, pageSize = 10) => {
      const q = new URLSearchParams({
        companyId: companyId.toString(),
        searchTerm,
        status,
        pageNumber: pageNumber.toString(),
        pageSize: pageSize.toString(),
      });
      return request<{ items: import('../../types/modular-engine').CfdiCartaPorteDocumentDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/billing-logistics/carta-porte/documents?${q}`);
    },
    getDocumentById: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').CfdiCartaPorteDocumentDto>(`/billing-logistics/carta-porte/documents/${id}?companyId=${companyId}`);
    },
    createDocument: async (payload: import('../../types/modular-engine').CreateCfdiCartaPorteRequest) => {
      return request<import('../../types/modular-engine').CfdiCartaPorteDocumentDto>('/billing-logistics/carta-porte/documents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    stampDocument: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').CfdiCartaPorteDocumentDto>(`/billing-logistics/carta-porte/documents/${id}/stamp?companyId=${companyId}`, {
        method: 'POST',
      });
    },
    cancelDocument: async (payload: import('../../types/modular-engine').CancelCartaPorteFiscalRequest) => {
      return request<import('../../types/modular-engine').CfdiCartaPorteCancellationLogDto>('/billing-logistics/carta-porte/cancel', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPrintablePayload: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').CartaPortePrintPayload>(`/billing-logistics/carta-porte/documents/${id}/print?companyId=${companyId}`);
    },
    getInstructionLetters: async (companyId = getActiveCompanyId(), searchTerm = '', pageNumber = 1, pageSize = 10) => {
      const q = new URLSearchParams({
        companyId: companyId.toString(),
        searchTerm,
        pageNumber: pageNumber.toString(),
        pageSize: pageSize.toString(),
      });
      return request<{ items: import('../../types/modular-engine').CartaPorteInstructionLetterDto[]; totalCount: number }>(`/billing-logistics/carta-porte/instruction-letters?${q}`);
    },
    createInstructionLetter: async (payload: import('../../types/modular-engine').CreateInstructionLetterRequest) => {
      return request<import('../../types/modular-engine').CartaPorteInstructionLetterDto>('/billing-logistics/carta-porte/instruction-letters', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTransitDamageRecords: async (companyId = getActiveCompanyId(), searchTerm = '', pageNumber = 1, pageSize = 10) => {
      const q = new URLSearchParams({
        companyId: companyId.toString(),
        searchTerm,
        pageNumber: pageNumber.toString(),
        pageSize: pageSize.toString(),
      });
      return request<{ items: import('../../types/modular-engine').TransitDamageRecordDto[]; totalCount: number }>(`/billing-logistics/carta-porte/damage-records?${q}`);
    },
    createTransitDamageRecord: async (payload: import('../../types/modular-engine').CreateTransitDamageRecordRequest) => {
      return request<import('../../types/modular-engine').TransitDamageRecordDto>('/billing-logistics/carta-porte/damage-records', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDamageCatalogCodes: async () => {
      return request<import('../../types/modular-engine').TransitDamageCatalogCodeDto[]>('/billing-logistics/carta-porte/damage-codes');
    },
  },
};
