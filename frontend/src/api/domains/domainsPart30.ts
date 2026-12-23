// Vortex ERP - API domainsPart30
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddSeveranceConceptItemRequest, AuthorizeEmployeeSeveranceRequest, AuthorizeEmployeeTerminationRequest, CalculateEmployeeSeveranceRequest, CreateEmployeeTerminationCauseRequest, CreateEmployeeTerminationRequest, CreateSeveranceDisbursementRequest, EmployeeTerminationCauseDto, EmployeeTerminationRequestDto, PayrollEmployeeSeveranceDto, SeveranceDepartmentSummaryDto, SeveranceEmployerObligationItemDto, SeveranceKpiSummaryDto, SeverancePayrollListReportDto, SeveranceSettlementConceptItemDto, SeveranceTreasuryDisbursementDto, StampSeveranceSettlementRequest } from '../../types/modular-engine';

export const domainsPart30 = {
severanceSettlements: {
    getKpiSummary: async (companyId: number): Promise<SeveranceKpiSummaryDto> => {
      return request<SeveranceKpiSummaryDto>(`/severance-settlements/kpi-summary?companyId=${companyId}`);
    },

    getTerminationCauses: async (companyId: number): Promise<EmployeeTerminationCauseDto[]> => {
      return request<EmployeeTerminationCauseDto[]>(`/severance-settlements/termination-causes?companyId=${companyId}`);
    },

    createTerminationCause: async (companyId: number, payload: CreateEmployeeTerminationCauseRequest): Promise<EmployeeTerminationCauseDto> => {
      return request<EmployeeTerminationCauseDto>(`/severance-settlements/termination-causes?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTerminationRequests: async (companyId: number): Promise<EmployeeTerminationRequestDto[]> => {
      return request<EmployeeTerminationRequestDto[]>(`/severance-settlements/termination-requests?companyId=${companyId}`);
    },

    createTerminationRequest: async (companyId: number, payload: CreateEmployeeTerminationRequest): Promise<EmployeeTerminationRequestDto> => {
      return request<EmployeeTerminationRequestDto>(`/severance-settlements/termination-requests?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeTerminationRequest: async (companyId: number, id: number, payload: AuthorizeEmployeeTerminationRequest): Promise<EmployeeTerminationRequestDto> => {
      return request<EmployeeTerminationRequestDto>(`/severance-settlements/termination-requests/${id}/authorize?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSettlements: async (companyId: number): Promise<PayrollEmployeeSeveranceDto[]> => {
      return request<PayrollEmployeeSeveranceDto[]>(`/severance-settlements/settlements?companyId=${companyId}`);
    },

    getSettlementById: async (companyId: number, id: number): Promise<PayrollEmployeeSeveranceDto> => {
      return request<PayrollEmployeeSeveranceDto>(`/severance-settlements/settlements/${id}?companyId=${companyId}`);
    },

    calculateSettlement: async (companyId: number, payload: CalculateEmployeeSeveranceRequest): Promise<PayrollEmployeeSeveranceDto> => {
      return request<PayrollEmployeeSeveranceDto>(`/severance-settlements/settlements/calculate?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeSettlement: async (companyId: number, id: number, payload: AuthorizeEmployeeSeveranceRequest): Promise<PayrollEmployeeSeveranceDto> => {
      return request<PayrollEmployeeSeveranceDto>(`/severance-settlements/settlements/${id}/authorize?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    stampCfdi: async (companyId: number, id: number, payload: StampSeveranceSettlementRequest): Promise<PayrollEmployeeSeveranceDto> => {
      return request<PayrollEmployeeSeveranceDto>(`/severance-settlements/settlements/${id}/stamp-cfdi?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSettlementConcepts: async (companyId: number, id: number): Promise<SeveranceSettlementConceptItemDto[]> => {
      return request<SeveranceSettlementConceptItemDto[]>(`/severance-settlements/settlements/${id}/concepts?companyId=${companyId}`);
    },

    addSettlementConcept: async (companyId: number, payload: AddSeveranceConceptItemRequest): Promise<SeveranceSettlementConceptItemDto> => {
      return request<SeveranceSettlementConceptItemDto>(`/severance-settlements/concepts?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTreasuryDisbursements: async (companyId: number): Promise<SeveranceTreasuryDisbursementDto[]> => {
      return request<SeveranceTreasuryDisbursementDto[]>(`/severance-settlements/treasury-disbursements?companyId=${companyId}`);
    },

    createTreasuryDisbursement: async (companyId: number, payload: CreateSeveranceDisbursementRequest): Promise<SeveranceTreasuryDisbursementDto> => {
      return request<SeveranceTreasuryDisbursementDto>(`/severance-settlements/treasury-disbursements?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getEmployerObligations: async (companyId: number, id: number): Promise<SeveranceEmployerObligationItemDto[]> => {
      return request<SeveranceEmployerObligationItemDto[]>(`/severance-settlements/settlements/${id}/employer-obligations?companyId=${companyId}`);
    },

    getDepartmentSummaries: async (companyId: number): Promise<SeveranceDepartmentSummaryDto[]> => {
      return request<SeveranceDepartmentSummaryDto[]>(`/severance-settlements/reports/department-summaries?companyId=${companyId}`);
    },

    getPayrollList: async (companyId: number): Promise<SeverancePayrollListReportDto[]> => {
      return request<SeverancePayrollListReportDto[]>(`/severance-settlements/reports/payroll-list?companyId=${companyId}`);
    },
  },
};
