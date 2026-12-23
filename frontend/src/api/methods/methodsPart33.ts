// Vortex ERP - API methodsPart33
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApproveProcurementOrderRequest, AuthorizeExternalWorkshopOrderRequest, AuthorizeTravelExpenseAdvanceRequest, ConvertRequisitionToOrderRequest, CreateExternalWorkshopOrderRequest, CreateProcurementOrderRequest, CreatePurchaseRequisitionRequest, CreateTravelExpenseAdvanceRequest, CreateTravelExpenseDisbursementRequest, CreateVendorQuotationRequest, CreateWorkshopAppointmentRequest, CreateWorkshopStandardTaskRequest, ExternalWorkshopOrderDto, FinishWorkshopTaskTimeLogRequest, FulfillRequisitionItemsRequest, LiquidateTravelExpenseAdvanceRequest, MaintenanceRoutinePlanDto, PagedResult, ProcurementDashboardSummaryDto, ProcurementOrderDto, PurchaseRequisitionDto, ReceiveExternalWorkshopOrderRequest, RegisterTravelExpenseVoucherRequest, SelectVendorQuotationRequest, StartWorkshopTaskTimeLogRequest, TravelExpenseAdvanceDto, TravelExpenseDisbursementDto, TravelExpenseExpenseVoucherDto, UpdateWorkshopAppointmentStatusRequest, VendorQuotationDto, VerifyVoucherAccountingRequest, VerifyVoucherOperationalRequest, WorkshopAppointmentDto, WorkshopDashboardSummaryDto, WorkshopMechanicTimeLogDto, WorkshopStandardTaskDto } from '../../types/modular-engine';

export const methodsPart33 = {
getWorkshopRoutineById: async (id: number, companyId?: number): Promise<MaintenanceRoutinePlanDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<MaintenanceRoutinePlanDto>(`/workshop/routines/${id}${q}`);
  },

getWorkshopTasks: async (companyId?: number, routinePlanId?: number): Promise<WorkshopStandardTaskDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (routinePlanId) q.set('routinePlanId', String(routinePlanId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<WorkshopStandardTaskDto[]>(`/workshop/tasks${query}`);
  },

createWorkshopTask: async (command: CreateWorkshopStandardTaskRequest, companyId?: number): Promise<WorkshopStandardTaskDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopStandardTaskDto>(`/workshop/tasks${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getWorkshopAppointments: async (companyId?: number): Promise<WorkshopAppointmentDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopAppointmentDto[]>(`/workshop/appointments${q}`);
  },

createWorkshopAppointment: async (command: CreateWorkshopAppointmentRequest, companyId?: number): Promise<WorkshopAppointmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopAppointmentDto>(`/workshop/appointments${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

updateWorkshopAppointmentStatus: async (id: number, command: UpdateWorkshopAppointmentStatusRequest, companyId?: number): Promise<WorkshopAppointmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopAppointmentDto>(`/workshop/appointments/${id}/status${q}`, {
      method: 'PUT',
      body: JSON.stringify(command),
    });
  },

getWorkshopExternalOrders: async (companyId?: number): Promise<ExternalWorkshopOrderDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExternalWorkshopOrderDto[]>(`/workshop/external-orders${q}`);
  },

createWorkshopExternalOrder: async (command: CreateExternalWorkshopOrderRequest, companyId?: number): Promise<ExternalWorkshopOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExternalWorkshopOrderDto>(`/workshop/external-orders${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

authorizeWorkshopExternalOrder: async (id: number, command: AuthorizeExternalWorkshopOrderRequest, companyId?: number): Promise<ExternalWorkshopOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExternalWorkshopOrderDto>(`/workshop/external-orders/${id}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

receiveWorkshopExternalOrder: async (id: number, command: ReceiveExternalWorkshopOrderRequest, companyId?: number): Promise<ExternalWorkshopOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExternalWorkshopOrderDto>(`/workshop/external-orders/${id}/receive${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

startWorkshopTimeLog: async (command: StartWorkshopTaskTimeLogRequest, companyId?: number): Promise<WorkshopMechanicTimeLogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopMechanicTimeLogDto>(`/workshop/time-logs/start${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

finishWorkshopTimeLog: async (id: number, command: FinishWorkshopTaskTimeLogRequest, companyId?: number): Promise<WorkshopMechanicTimeLogDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopMechanicTimeLogDto>(`/workshop/time-logs/${id}/finish${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getActiveWorkshopTimeLogs: async (companyId?: number): Promise<WorkshopMechanicTimeLogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopMechanicTimeLogDto[]>(`/workshop/time-logs/active${q}`);
  },

getWorkshopDashboardSummary: async (companyId?: number): Promise<WorkshopDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WorkshopDashboardSummaryDto>(`/workshop/dashboard-summary${q}`);
  },

getProcurementRequisitions: async (companyId?: number, status?: number): Promise<PurchaseRequisitionDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.set('companyId', String(companyId));
    if (status !== undefined) params.set('status', String(status));
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<PurchaseRequisitionDto[]>(`/procurement/requisitions${q}`);
  },

createProcurementRequisition: async (command: CreatePurchaseRequisitionRequest, companyId?: number): Promise<PurchaseRequisitionDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PurchaseRequisitionDto>(`/procurement/requisitions${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getProcurementRequisitionById: async (id: number): Promise<PurchaseRequisitionDto> => {
    return request<PurchaseRequisitionDto>(`/procurement/requisitions/${id}`);
  },

createProcurementQuotation: async (command: CreateVendorQuotationRequest, companyId?: number): Promise<VendorQuotationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorQuotationDto>(`/procurement/quotations${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getProcurementQuotationsByRequisition: async (requisitionId: number): Promise<VendorQuotationDto[]> => {
    return request<VendorQuotationDto[]>(`/procurement/quotations/by-requisition/${requisitionId}`);
  },

selectProcurementQuotation: async (command: SelectVendorQuotationRequest): Promise<VendorQuotationDto> => {
    return request<VendorQuotationDto>('/procurement/quotations/select', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getProcurementOrders: async (companyId?: number, status?: number): Promise<ProcurementOrderDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.set('companyId', String(companyId));
    if (status !== undefined) params.set('status', String(status));
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<ProcurementOrderDto[]>(`/procurement/orders${q}`);
  },

createProcurementOrder: async (command: CreateProcurementOrderRequest, companyId?: number): Promise<ProcurementOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ProcurementOrderDto>(`/procurement/orders${q}`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getProcurementOrderById: async (id: number): Promise<ProcurementOrderDto> => {
    return request<ProcurementOrderDto>(`/procurement/orders/${id}`);
  },

convertRequisitionToOrder: async (command: ConvertRequisitionToOrderRequest): Promise<ProcurementOrderDto> => {
    return request<ProcurementOrderDto>('/procurement/orders/convert-requisition', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

approveProcurementOrder: async (command: ApproveProcurementOrderRequest): Promise<ProcurementOrderDto> => {
    return request<ProcurementOrderDto>('/procurement/orders/approve', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

fulfillProcurementRequisition: async (command: FulfillRequisitionItemsRequest): Promise<PurchaseRequisitionDto> => {
    return request<PurchaseRequisitionDto>('/procurement/requisitions/fulfill', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

getProcurementDashboardSummary: async (companyId?: number): Promise<ProcurementDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ProcurementDashboardSummaryDto>(`/procurement/dashboard-summary${q}`);
  },

getTravelExpenseAdvances: async (params?: { page?: number; pageSize?: number; status?: number; employee?: string }): Promise<PagedResult<TravelExpenseAdvanceDto>> => {
    const q = new URLSearchParams();
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.status !== undefined) q.set('status', String(params.status));
    if (params?.employee) q.set('employee', params.employee);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<TravelExpenseAdvanceDto>>(`/travel-expenses/advances${query}`);
  },

getTravelExpenseAdvanceById: async (id: number): Promise<TravelExpenseAdvanceDto> => {
    return request<TravelExpenseAdvanceDto>(`/travel-expenses/advances/${id}`);
  },

createTravelExpenseAdvance: async (command: CreateTravelExpenseAdvanceRequest): Promise<TravelExpenseAdvanceDto> => {
    return request<TravelExpenseAdvanceDto>('/travel-expenses/advances', {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

authorizeTravelExpenseAdvance: async (id: number, command: AuthorizeTravelExpenseAdvanceRequest): Promise<TravelExpenseAdvanceDto> => {
    return request<TravelExpenseAdvanceDto>(`/travel-expenses/advances/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

disburseTravelExpenseAdvance: async (id: number, command: CreateTravelExpenseDisbursementRequest): Promise<TravelExpenseDisbursementDto> => {
    return request<TravelExpenseDisbursementDto>(`/travel-expenses/advances/${id}/disburse`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

registerTravelExpenseVoucher: async (id: number, command: RegisterTravelExpenseVoucherRequest): Promise<TravelExpenseExpenseVoucherDto> => {
    return request<TravelExpenseExpenseVoucherDto>(`/travel-expenses/advances/${id}/vouchers`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

reviewVoucherOperational: async (id: number, command: VerifyVoucherOperationalRequest): Promise<TravelExpenseExpenseVoucherDto> => {
    return request<TravelExpenseExpenseVoucherDto>(`/travel-expenses/vouchers/${id}/review-operational`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

reviewVoucherAccounting: async (id: number, command: VerifyVoucherAccountingRequest): Promise<TravelExpenseExpenseVoucherDto> => {
    return request<TravelExpenseExpenseVoucherDto>(`/travel-expenses/vouchers/${id}/review-accounting`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },

liquidateTravelExpenseAdvance: async (id: number, command: LiquidateTravelExpenseAdvanceRequest): Promise<TravelExpenseAdvanceDto> => {
    return request<TravelExpenseAdvanceDto>(`/travel-expenses/advances/${id}/liquidate`, {
      method: 'POST',
      body: JSON.stringify(command),
    });
  },
};
