// Vortex ERP - API methodsPart06
// Clean Code & SOLID modularity (< 400 lines)

import { request, getActiveCompanyId } from '../baseClient';
import type { AddSubmissionObservationPayload, CalculatePayrollReceiptPayload, CheckInDockAppointmentPayload, CreateCtpatInspectionPayload, CreateEmployeeLoanPayload, CreatePhysicalInspectionPayload, CreateVendorPortalAccountPayload, CreateYardLocationPayload, CreateYardMovementPayload, CtpatInspectionRecordDto, DockAppointmentDto, EmployeeLoanSummaryDto, GateOutValidationResult, PagedResult, PayrollExecutionDashboardSummaryDto, PayrollReceiptDetailsDto, PayrollReceiptStampDto, PayrollReceiptSummaryDto, PhysicalInspectionRecordDto, RegisterGateEventPayload, ScheduleDockAppointmentPayload, SubmitPreInvoicePayload, UploadComplianceDocumentPayload, VendorComplianceDocumentDto, VendorComplianceEvaluationResultDto, VendorPortalAccountDto, VendorPreInvoiceSubmissionDto, VendorSubmissionObservationDto, VerifyComplianceDocumentPayload, YardDashboardSummaryDto, YardGateEventDto, YardLocationDto, YardMovementDto } from '../../types/modular-engine';

export const methodsPart06 = {
getPayrollReceipts: async (params?: { companyId?: number; periodId?: number; status?: string }): Promise<PayrollReceiptSummaryDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.periodId) q.set('periodId', String(params.periodId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PayrollReceiptSummaryDto[]>(`/payroll-execution/receipts${query}`);
  },

getPayrollReceiptById: async (id: number): Promise<PayrollReceiptDetailsDto> => {
    return request<PayrollReceiptDetailsDto>(`/payroll-execution/receipts/${id}`);
  },

calculatePayrollReceipt: async (payload: CalculatePayrollReceiptPayload): Promise<number> => {
    return request<number>('/payroll-execution/receipts/calculate', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizePayrollReceipt: async (id: number, authorizedBy: string): Promise<boolean> => {
    return request<boolean>(`/payroll-execution/receipts/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify({ id, authorizedBy }),
    });
  },

stampPayrollReceipt: async (id: number): Promise<PayrollReceiptStampDto> => {
    return request<PayrollReceiptStampDto>(`/payroll-execution/receipts/${id}/stamp`, {
      method: 'POST',
    });
  },

getEmployeeLoans: async (params?: { companyId?: number; employeeId?: number; status?: string }): Promise<EmployeeLoanSummaryDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.employeeId) q.set('employeeId', String(params.employeeId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<EmployeeLoanSummaryDto[]>(`/payroll-execution/loans${query}`);
  },

createEmployeeLoan: async (payload: CreateEmployeeLoanPayload): Promise<number> => {
    return request<number>('/payroll-execution/loans', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPayrollDashboardSummary: async (companyId?: number): Promise<PayrollExecutionDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PayrollExecutionDashboardSummaryDto>(`/payroll-execution/dashboard-summary${q}`);
  },

getYards: async (companyId: number = getActiveCompanyId(), pageNumber: number = 1, pageSize: number = 10): Promise<PagedResult<YardLocationDto>> => {
    return request<PagedResult<YardLocationDto>>(`/yard-management/yards?companyId=${companyId}&pageNumber=${pageNumber}&pageSize=${pageSize}`);
  },

getYardById: async (id: number): Promise<YardLocationDto> => {
    return request<YardLocationDto>(`/yard-management/yards/${id}`);
  },

createYard: async (payload: CreateYardLocationPayload): Promise<YardLocationDto> => {
    return request<YardLocationDto>('/yard-management/yards', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getGateEvents: async (params?: { companyId?: number; yardId?: number; eventType?: string; pageNumber?: number; pageSize?: number }): Promise<PagedResult<YardGateEventDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.yardId) q.set('yardId', String(params.yardId));
    if (params?.eventType) q.set('eventType', params.eventType);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<YardGateEventDto>>(`/yard-management/gates${query}`);
  },

registerGateEvent: async (payload: RegisterGateEventPayload): Promise<YardGateEventDto> => {
    return request<YardGateEventDto>('/yard-management/gates', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

validateGateOut: async (gateEventId: number): Promise<GateOutValidationResult> => {
    return request<GateOutValidationResult>(`/yard-management/gates/${gateEventId}/validate-out`, {
      method: 'POST',
    });
  },

getPhysicalInspections: async (params?: { companyId?: number; yardId?: number; pageNumber?: number; pageSize?: number }): Promise<PagedResult<PhysicalInspectionRecordDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.yardId) q.set('yardId', String(params.yardId));
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<PhysicalInspectionRecordDto>>(`/yard-management/nom068${query}`);
  },

getPhysicalInspectionById: async (id: number): Promise<PhysicalInspectionRecordDto> => {
    return request<PhysicalInspectionRecordDto>(`/yard-management/nom068/${id}`);
  },

createPhysicalInspection: async (payload: CreatePhysicalInspectionPayload): Promise<PhysicalInspectionRecordDto> => {
    return request<PhysicalInspectionRecordDto>('/yard-management/nom068', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCtpatInspections: async (params?: { companyId?: number; yardId?: number; pageNumber?: number; pageSize?: number }): Promise<PagedResult<CtpatInspectionRecordDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.yardId) q.set('yardId', String(params.yardId));
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CtpatInspectionRecordDto>>(`/yard-management/ctpat${query}`);
  },

getCtpatInspectionById: async (id: number): Promise<CtpatInspectionRecordDto> => {
    return request<CtpatInspectionRecordDto>(`/yard-management/ctpat/${id}`);
  },

createCtpatInspection: async (payload: CreateCtpatInspectionPayload): Promise<CtpatInspectionRecordDto> => {
    return request<CtpatInspectionRecordDto>('/yard-management/ctpat', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardMovements: async (params?: { companyId?: number; yardId?: number; pageNumber?: number; pageSize?: number }): Promise<PagedResult<YardMovementDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.yardId) q.set('yardId', String(params.yardId));
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<YardMovementDto>>(`/yard-management/movements${query}`);
  },

createYardMovement: async (payload: CreateYardMovementPayload): Promise<YardMovementDto> => {
    return request<YardMovementDto>('/yard-management/movements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateYardMovementStatus: async (id: number, newStatus: string): Promise<YardMovementDto> => {
    return request<YardMovementDto>(`/yard-management/movements/${id}/status?newStatus=${encodeURIComponent(newStatus)}`, {
      method: 'POST',
    });
  },

getYardDashboardSummary: async (companyId?: number): Promise<YardDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardDashboardSummaryDto>(`/yard-management/dashboard-summary${q}`);
  },

createVendorPortalAccount: async (payload: CreateVendorPortalAccountPayload): Promise<VendorPortalAccountDto> => {
    return request<VendorPortalAccountDto>('/vendor-portal/accounts', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

uploadVendorComplianceDocument: async (payload: UploadComplianceDocumentPayload): Promise<VendorComplianceDocumentDto> => {
    return request<VendorComplianceDocumentDto>('/vendor-portal/compliance/upload', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

verifyVendorComplianceDocument: async (payload: VerifyComplianceDocumentPayload): Promise<VendorComplianceDocumentDto> => {
    return request<VendorComplianceDocumentDto>('/vendor-portal/compliance/verify', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

checkVendorComplianceStatus: async (companyId?: number, vendorId?: number): Promise<VendorComplianceEvaluationResultDto> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (vendorId) q.set('vendorId', String(vendorId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<VendorComplianceEvaluationResultDto>(`/vendor-portal/compliance/status${query}`);
  },

scheduleDockAppointment: async (payload: ScheduleDockAppointmentPayload): Promise<DockAppointmentDto> => {
    return request<DockAppointmentDto>('/vendor-portal/dock-appointments', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

checkInDockAppointment: async (payload: CheckInDockAppointmentPayload): Promise<DockAppointmentDto> => {
    return request<DockAppointmentDto>('/vendor-portal/dock-appointments/check-in', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDockAppointments: async (companyId?: number, vendorId?: number): Promise<DockAppointmentDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (vendorId) q.set('vendorId', String(vendorId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<DockAppointmentDto[]>(`/vendor-portal/dock-appointments${query}`);
  },

submitPreInvoice: async (payload: SubmitPreInvoicePayload): Promise<VendorPreInvoiceSubmissionDto> => {
    return request<VendorPreInvoiceSubmissionDto>('/vendor-portal/pre-invoices', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPreInvoices: async (companyId?: number, vendorId?: number): Promise<VendorPreInvoiceSubmissionDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (vendorId) q.set('vendorId', String(vendorId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<VendorPreInvoiceSubmissionDto[]>(`/vendor-portal/pre-invoices${query}`);
  },

authorizePreInvoice: async (id: number, authorizedBy?: string): Promise<VendorPreInvoiceSubmissionDto> => {
    const q = authorizedBy ? `?authorizedBy=${encodeURIComponent(authorizedBy)}` : '';
    return request<VendorPreInvoiceSubmissionDto>(`/vendor-portal/pre-invoices/${id}/authorize${q}`, {
      method: 'POST',
    });
  },

addPreInvoiceObservation: async (payload: AddSubmissionObservationPayload): Promise<VendorSubmissionObservationDto> => {
    return request<VendorSubmissionObservationDto>('/vendor-portal/pre-invoices/observations', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
