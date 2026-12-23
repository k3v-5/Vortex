// Vortex ERP - API domainsPart58
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart58 = {
advancedFreightOrders: {
    getKpis: async (companyId?: number) => {
      const query = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AdvancedFreightOrdersKpiDto>(`/advanced-freight-orders/kpis${query}`);
    },
    getEdiBatches: async (transactionType?: number, status?: number, companyId?: number) => {
      const params = new URLSearchParams();
      if (transactionType) params.append('transactionType', transactionType.toString());
      if (status) params.append('status', status.toString());
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').EdiTransactionBatchDto[]>(`/advanced-freight-orders/edi/batches${query}`);
    },
    uploadEdiBatch: async (payload: import('../../types/modular-engine').UploadEdiBatchRequest) => {
      return request<import('../../types/modular-engine').EdiTransactionBatchDto>('/advanced-freight-orders/edi/batches', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEdiErrors: async (batchId?: number, isResolved?: boolean, companyId?: number) => {
      const params = new URLSearchParams();
      if (batchId) params.append('batchId', batchId.toString());
      if (isResolved !== undefined) params.append('isResolved', isResolved.toString());
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').EdiTransactionErrorDto[]>(`/advanced-freight-orders/edi/errors${query}`);
    },
    resolveEdiError: async (errorId: number, payload: import('../../types/modular-engine').ResolveEdiErrorRequest) => {
      return request<import('../../types/modular-engine').EdiTransactionErrorDto>(`/advanced-freight-orders/edi/errors/${errorId}/resolve`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPlans: async (status?: number, companyId?: number) => {
      const params = new URLSearchParams();
      if (status) params.append('status', status.toString());
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').FreightOrderPlanHeaderDto[]>(`/advanced-freight-orders/plans${query}`);
    },
    createPlan: async (payload: import('../../types/modular-engine').CreateFreightOrderPlanRequest) => {
      return request<import('../../types/modular-engine').FreightOrderPlanHeaderDto>('/advanced-freight-orders/plans', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    executePlan: async (planId: number, executedBy: string) => {
      return request<import('../../types/modular-engine').FreightOrderPlanHeaderDto>(`/advanced-freight-orders/plans/${planId}/execute`, {
        method: 'POST',
        body: JSON.stringify({ planHeaderId: planId, executedBy }),
      });
    },
    getAdditionalCharges: async (status?: number, companyId?: number) => {
      const params = new URLSearchParams();
      if (status) params.append('status', status.toString());
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').FreightOrderAdditionalChargeRequestDto[]>(`/advanced-freight-orders/additional-charges${query}`);
    },
    createAdditionalCharge: async (payload: import('../../types/modular-engine').CreateAdditionalChargeRequest) => {
      return request<import('../../types/modular-engine').FreightOrderAdditionalChargeRequestDto>('/advanced-freight-orders/additional-charges', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    evaluateAdditionalCharge: async (id: number, payload: import('../../types/modular-engine').EvaluateAdditionalChargeDecisionRequest) => {
      return request<import('../../types/modular-engine').FreightOrderAdditionalChargeRequestDto>(`/advanced-freight-orders/additional-charges/${id}/evaluate`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDispatchAudit: async (category?: string, isRegularized?: boolean, companyId?: number) => {
      const params = new URLSearchParams();
      if (category) params.append('category', category);
      if (isRegularized !== undefined) params.append('isRegularized', isRegularized.toString());
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').FreightOrderDispatchAuditItemDto[]>(`/advanced-freight-orders/dispatch-audit${query}`);
    },
    registerDispatchAudit: async (payload: import('../../types/modular-engine').RegisterDispatchAuditItemRequest) => {
      return request<import('../../types/modular-engine').FreightOrderDispatchAuditItemDto>('/advanced-freight-orders/dispatch-audit', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    regularizeDispatchAudit: async (id: number, payload: import('../../types/modular-engine').RegularizeDispatchAuditItemRequest) => {
      return request<import('../../types/modular-engine').FreightOrderDispatchAuditItemDto>(`/advanced-freight-orders/dispatch-audit/${id}/regularize`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

payrollCompensation: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollCompensationKpiSummary>(`/payroll-compensation/kpi-summary${q}`);
    },
    getBonusBatches: async (companyId?: number, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').AnnualBonusBatchDto>>(`/payroll-compensation/bonuses/batches?${q.toString()}`);
    },
    getBonusReceipts: async (batchId?: number, companyId?: number, page = 1, pageSize = 50) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (batchId) q.set('batchId', batchId.toString());
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').AnnualBonusEmployeeReceiptDto>>(`/payroll-compensation/bonuses/receipts?${q.toString()}`);
    },
    calculateBonusBatch: async (payload: import('../../types/modular-engine').CalculateBonusBatchRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AnnualBonusBatchDto>(`/payroll-compensation/bonuses/calculate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeBonusBatch: async (id: number, approver?: string, companyId?: number) => {
      const q = new URLSearchParams();
      if (approver) q.set('authorizedBy', approver);
      if (companyId) q.set('companyId', companyId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').AnnualBonusBatchDto>(`/payroll-compensation/bonuses/batches/${id}/authorize${query}`, {
        method: 'POST',
      });
    },
    stampBonusBatch: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AnnualBonusBatchDto>(`/payroll-compensation/bonuses/batches/${id}/stamp${q}`, {
        method: 'POST',
      });
    },
    adjustBonusReceipt: async (id: number, payload: import('../../types/modular-engine').AdjustBonusReceiptRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AnnualBonusEmployeeReceiptDto>(`/payroll-compensation/bonuses/receipts/${id}/adjust${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getSeveranceSettlements: async (companyId?: number, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').EmploymentSeveranceSettlementDto>>(`/payroll-compensation/severance/settlements?${q.toString()}`);
    },
    calculateSeverance: async (payload: import('../../types/modular-engine').CalculateSeveranceRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmploymentSeveranceSettlementDto>(`/payroll-compensation/severance/calculate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    approveSeverance: async (id: number, payload: import('../../types/modular-engine').ApproveSeveranceRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmploymentSeveranceSettlementDto>(`/payroll-compensation/severance/settlements/${id}/approve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    disperseSeverance: async (id: number, payload: import('../../types/modular-engine').DisperseSeveranceRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmploymentSeveranceSettlementDto>(`/payroll-compensation/severance/settlements/${id}/disperse${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getScheduledDeductions: async (companyId?: number, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').PayrollScheduledDeductionDto>>(`/payroll-compensation/deductions/scheduled?${q.toString()}`);
    },
    updateDeductionBalance: async (id: number, payload: import('../../types/modular-engine').UpdateDeductionBalanceRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollScheduledDeductionDto>(`/payroll-compensation/deductions/scheduled/${id}/balance${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getAlimonyRetentions: async (companyId?: number, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').ChildSupportAlimonyRetentionDto>>(`/payroll-compensation/retentions/alimony?${q.toString()}`);
    },
    createAlimonyRetention: async (payload: import('../../types/modular-engine').CreateAlimonyRetentionRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ChildSupportAlimonyRetentionDto>(`/payroll-compensation/retentions/alimony${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getFonacotCredits: async (companyId?: number, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').PayrollFonacotCreditDto>>(`/payroll-compensation/fonacot/credits?${q.toString()}`);
    },
    importFonacotLayout: async (payload: import('../../types/modular-engine').ImportFonacotLayoutRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ importedCount: number }>(`/payroll-compensation/fonacot/import-layout${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSeniorityMatrix: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').SeniorityBenefitMatrixDto>>(`/payroll-compensation/seniority-matrix${q}`);
    },
  },
};
