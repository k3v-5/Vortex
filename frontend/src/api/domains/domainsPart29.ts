// Vortex ERP - API domainsPart29
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AguinaldoIncidentImpactConfigDto, ApplyIndividualAdjustmentRequest, ClientOperationalIncidentTypeDto, CostCenterPayrollSummaryDto, CreateClientOperationalIncidentTypeRequest, CreateIndividualScheduledBonusDeductionRequest, CreateNonFiscalTreasuryDisbursementRequest, CreatePayrollIncidentTypeRequest, DepartmentPayrollSummaryDto, IncidentAuthorizationEmailRuleDto, IndividualBonusDeductionAdjustmentDto, IndividualScheduledBonusDeductionDto, NonFiscalPayrollAccountPayableDto, NonFiscalPayrollTreasuryDisbursementDto, PayrollConceptLayoutBatchDto, PayrollConceptLayoutItemDto, PayrollIncidentTypeDto, PayrollIncidentsKpiSummaryDto, ProcessPayrollLayoutRequest, UpdatePayrollIncidentTypeRequest, UpsertAguinaldoIncidentImpactConfigRequest, UpsertIncidentAuthorizationEmailRuleRequest } from '../../types/modular-engine';

export const domainsPart29 = {
payrollIncidents: {
    getKpiSummary: async (companyId: number): Promise<PayrollIncidentsKpiSummaryDto> => {
      return request<PayrollIncidentsKpiSummaryDto>(`/payroll-incidents/kpi-summary?companyId=${companyId}`);
    },

    getIncidentTypes: async (companyId: number): Promise<PayrollIncidentTypeDto[]> => {
      return request<PayrollIncidentTypeDto[]>(`/payroll-incidents/incident-types?companyId=${companyId}`);
    },

    getIncidentTypeById: async (id: number, companyId: number): Promise<PayrollIncidentTypeDto> => {
      return request<PayrollIncidentTypeDto>(`/payroll-incidents/incident-types/${id}?companyId=${companyId}`);
    },

    createIncidentType: async (companyId: number, payload: CreatePayrollIncidentTypeRequest): Promise<PayrollIncidentTypeDto> => {
      return request<PayrollIncidentTypeDto>(`/payroll-incidents/incident-types?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateIncidentType: async (id: number, companyId: number, payload: UpdatePayrollIncidentTypeRequest): Promise<PayrollIncidentTypeDto> => {
      return request<PayrollIncidentTypeDto>(`/payroll-incidents/incident-types/${id}?companyId=${companyId}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getClientIncidentTypes: async (companyId: number): Promise<ClientOperationalIncidentTypeDto[]> => {
      return request<ClientOperationalIncidentTypeDto[]>(`/payroll-incidents/client-incident-types?companyId=${companyId}`);
    },

    createClientIncidentType: async (companyId: number, payload: CreateClientOperationalIncidentTypeRequest): Promise<ClientOperationalIncidentTypeDto> => {
      return request<ClientOperationalIncidentTypeDto>(`/payroll-incidents/client-incident-types?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getEmailRules: async (companyId: number): Promise<IncidentAuthorizationEmailRuleDto[]> => {
      return request<IncidentAuthorizationEmailRuleDto[]>(`/payroll-incidents/email-rules?companyId=${companyId}`);
    },

    upsertEmailRule: async (companyId: number, payload: UpsertIncidentAuthorizationEmailRuleRequest): Promise<IncidentAuthorizationEmailRuleDto> => {
      return request<IncidentAuthorizationEmailRuleDto>(`/payroll-incidents/email-rules?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAguinaldoImpact: async (companyId: number): Promise<AguinaldoIncidentImpactConfigDto[]> => {
      return request<AguinaldoIncidentImpactConfigDto[]>(`/payroll-incidents/aguinaldo-impact?companyId=${companyId}`);
    },

    upsertAguinaldoImpact: async (companyId: number, payload: UpsertAguinaldoIncidentImpactConfigRequest): Promise<AguinaldoIncidentImpactConfigDto> => {
      return request<AguinaldoIncidentImpactConfigDto>(`/payroll-incidents/aguinaldo-impact?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getScheduledBonusDeductions: async (companyId: number, employeeId?: number, status?: string): Promise<IndividualScheduledBonusDeductionDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (employeeId) q.set('employeeId', String(employeeId));
      if (status) q.set('status', status);
      return request<IndividualScheduledBonusDeductionDto[]>(`/payroll-incidents/scheduled-bonus-deductions?${q.toString()}`);
    },

    getScheduledBonusDeductionById: async (id: number, companyId: number): Promise<IndividualScheduledBonusDeductionDto> => {
      return request<IndividualScheduledBonusDeductionDto>(`/payroll-incidents/scheduled-bonus-deductions/${id}?companyId=${companyId}`);
    },

    createScheduledBonusDeduction: async (companyId: number, payload: CreateIndividualScheduledBonusDeductionRequest): Promise<IndividualScheduledBonusDeductionDto> => {
      return request<IndividualScheduledBonusDeductionDto>(`/payroll-incidents/scheduled-bonus-deductions?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAdjustmentsByScheduledId: async (scheduledId: number, companyId: number): Promise<IndividualBonusDeductionAdjustmentDto[]> => {
      return request<IndividualBonusDeductionAdjustmentDto[]>(`/payroll-incidents/scheduled-bonus-deductions/${scheduledId}/adjustments?companyId=${companyId}`);
    },

    applyAdjustment: async (companyId: number, payload: ApplyIndividualAdjustmentRequest): Promise<IndividualBonusDeductionAdjustmentDto> => {
      return request<IndividualBonusDeductionAdjustmentDto>(`/payroll-incidents/adjustments?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getLayoutBatches: async (companyId: number, periodId?: number): Promise<PayrollConceptLayoutBatchDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (periodId) q.set('periodId', String(periodId));
      return request<PayrollConceptLayoutBatchDto[]>(`/payroll-incidents/layout-batches?${q.toString()}`);
    },

    getLayoutBatchItems: async (batchId: number, companyId: number): Promise<PayrollConceptLayoutItemDto[]> => {
      return request<PayrollConceptLayoutItemDto[]>(`/payroll-incidents/layout-batches/${batchId}/items?companyId=${companyId}`);
    },

    processLayoutBatch: async (companyId: number, payload: ProcessPayrollLayoutRequest): Promise<PayrollConceptLayoutBatchDto> => {
      return request<PayrollConceptLayoutBatchDto>(`/payroll-incidents/layout-batches?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTreasuryDisbursements: async (companyId: number, periodId?: number): Promise<NonFiscalPayrollTreasuryDisbursementDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (periodId) q.set('periodId', String(periodId));
      return request<NonFiscalPayrollTreasuryDisbursementDto[]>(`/payroll-incidents/treasury-disbursements?${q.toString()}`);
    },

    createTreasuryDisbursement: async (companyId: number, payload: CreateNonFiscalTreasuryDisbursementRequest): Promise<NonFiscalPayrollTreasuryDisbursementDto> => {
      return request<NonFiscalPayrollTreasuryDisbursementDto>(`/payroll-incidents/treasury-disbursements?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAccountsPayable: async (companyId: number, periodId?: number): Promise<NonFiscalPayrollAccountPayableDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (periodId) q.set('periodId', String(periodId));
      return request<NonFiscalPayrollAccountPayableDto[]>(`/payroll-incidents/accounts-payable?${q.toString()}`);
    },

    getDepartmentSummaries: async (companyId: number, periodId?: number): Promise<DepartmentPayrollSummaryDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (periodId) q.set('periodId', String(periodId));
      return request<DepartmentPayrollSummaryDto[]>(`/payroll-incidents/department-summaries?${q.toString()}`);
    },

    getCostCenterSummaries: async (companyId: number, periodId?: number): Promise<CostCenterPayrollSummaryDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (periodId) q.set('periodId', String(periodId));
      return request<CostCenterPayrollSummaryDto[]>(`/payroll-incidents/cost-center-summaries?${q.toString()}`);
    },
  },
};
