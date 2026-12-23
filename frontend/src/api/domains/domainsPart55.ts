// Vortex ERP - API domainsPart55
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart55 = {
imssAffiliation: {
    getSummary: async () => {
      return request<import('../../types/modular-engine').ImssAffiliationSummaryDto>('/imss-affiliation/summary');
    },
    getMovements: async (movementType?: string, status?: string) => {
      const params = new URLSearchParams();
      if (movementType) params.append('movementType', movementType);
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ImssAffiliationMovementDto[]>(`/imss-affiliation/movements${q}`);
    },
    getMovementById: async (id: number) => {
      return request<import('../../types/modular-engine').ImssAffiliationMovementDto>(`/imss-affiliation/movements/${id}`);
    },
    createMovement: async (payload: import('../../types/modular-engine').CreateImssAffiliationMovementRequest) => {
      return request<import('../../types/modular-engine').ImssAffiliationMovementDto>('/imss-affiliation/movements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateMovementStatus: async (id: number, payload: import('../../types/modular-engine').UpdateImssMovementStatusRequest) => {
      return request<import('../../types/modular-engine').ImssAffiliationMovementDto>(`/imss-affiliation/movements/${id}/status`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    generateIdseBatch: async (movementIds: number[]) => {
      return request<{ batchFolio: string }>('/imss-affiliation/movements/generate-idse', {
        method: 'POST',
        body: JSON.stringify(movementIds),
      });
    },
    getDisabilities: async (branch?: string, status?: string) => {
      const params = new URLSearchParams();
      if (branch) params.append('branch', branch);
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').EmployeeMedicalDisabilityDto[]>(`/imss-affiliation/disabilities${q}`);
    },
    getDisabilityById: async (id: number) => {
      return request<import('../../types/modular-engine').EmployeeMedicalDisabilityDto>(`/imss-affiliation/disabilities/${id}`);
    },
    createDisability: async (payload: import('../../types/modular-engine').CreateMedicalDisabilityRequest) => {
      return request<import('../../types/modular-engine').EmployeeMedicalDisabilityDto>('/imss-affiliation/disabilities', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    auditDisability: async (id: number, payload: import('../../types/modular-engine').AuditMedicalDisabilityRequest) => {
      return request<import('../../types/modular-engine').EmployeeMedicalDisabilityDto>(`/imss-affiliation/disabilities/${id}/audit`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getSalaryCategories: async () => {
      return request<import('../../types/modular-engine').OperatorSalaryCategoryDto[]>('/imss-affiliation/salary-categories');
    },
    createSalaryCategory: async (payload: import('../../types/modular-engine').CreateOperatorSalaryCategoryRequest) => {
      return request<import('../../types/modular-engine').OperatorSalaryCategoryDto>('/imss-affiliation/salary-categories', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDeductionConcepts: async () => {
      return request<import('../../types/modular-engine').PayrollDeductionConceptDto[]>('/imss-affiliation/deduction-concepts');
    },
    createDeductionConcept: async (payload: import('../../types/modular-engine').CreatePayrollDeductionConceptRequest) => {
      return request<import('../../types/modular-engine').PayrollDeductionConceptDto>('/imss-affiliation/deduction-concepts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getGroupDeductionRules: async (targetGroup?: string) => {
      const q = targetGroup ? `?targetGroup=${encodeURIComponent(targetGroup)}` : '';
      return request<import('../../types/modular-engine').GroupDeductionRuleDto[]>(`/imss-affiliation/group-deduction-rules${q}`);
    },
    createGroupDeductionRule: async (payload: import('../../types/modular-engine').CreateGroupDeductionRuleRequest) => {
      return request<import('../../types/modular-engine').GroupDeductionRuleDto>('/imss-affiliation/group-deduction-rules', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMinimumWages: async (year?: number) => {
      const q = year ? `?year=${year}` : '';
      return request<import('../../types/modular-engine').MinimumWageRateDto[]>(`/imss-affiliation/minimum-wages${q}`);
    },
    createMinimumWage: async (payload: import('../../types/modular-engine').CreateMinimumWageRateRequest) => {
      return request<import('../../types/modular-engine').MinimumWageRateDto>('/imss-affiliation/minimum-wages', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAlimonyOrders: async (status?: string) => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').AlimonyPensionOrderDto[]>(`/imss-affiliation/alimony-orders${q}`);
    },
    getAlimonyOrderById: async (id: number) => {
      return request<import('../../types/modular-engine').AlimonyPensionOrderDto>(`/imss-affiliation/alimony-orders/${id}`);
    },
    createAlimonyOrder: async (payload: import('../../types/modular-engine').CreateAlimonyPensionOrderRequest) => {
      return request<import('../../types/modular-engine').AlimonyPensionOrderDto>('/imss-affiliation/alimony-orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateAlimonyOrderStatus: async (id: number, payload: import('../../types/modular-engine').UpdateAlimonyPensionStatusRequest) => {
      return request<import('../../types/modular-engine').AlimonyPensionOrderDto>(`/imss-affiliation/alimony-orders/${id}/status`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
  },

travelExpenseAudit: {
    getKpis: async () => {
      return request<import('../../types/modular-engine').ExpenseVoucherSummaryKpisDto>('/travel-expense-audit/kpis');
    },
    getHeaders: async (status?: string, employeeId?: number) => {
      const params = new URLSearchParams();
      if (status) params.append('status', status);
      if (employeeId) params.append('employeeId', employeeId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ExpenseVoucherAuditHeaderDto[]>(`/travel-expense-audit/headers${q}`);
    },
    getHeaderById: async (id: number) => {
      return request<import('../../types/modular-engine').ExpenseVoucherAuditHeaderDto>(`/travel-expense-audit/headers/${id}`);
    },
    createExpenseVoucher: async (payload: import('../../types/modular-engine').CreateExpenseVoucherRequest) => {
      return request<import('../../types/modular-engine').ExpenseVoucherAuditHeaderDto>('/travel-expense-audit/headers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeExpenseVoucher: async (id: number, authorizedById: number, authorizedByName: string, disbursedAmount: number) => {
      return request<import('../../types/modular-engine').ExpenseVoucherAuditHeaderDto>(
        `/travel-expense-audit/headers/${id}/authorize?authorizedById=${authorizedById}&authorizedByName=${encodeURIComponent(authorizedByName)}&disbursedAmount=${disbursedAmount}`,
        { method: 'PUT' }
      );
    },
    addDetail: async (payload: import('../../types/modular-engine').AddExpenseVoucherDetailRequest) => {
      return request<import('../../types/modular-engine').ExpenseVoucherAuditDetailDto>('/travel-expense-audit/details', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    auditDetail: async (id: number, payload: import('../../types/modular-engine').AuditExpenseVoucherDetailRequest) => {
      return request<import('../../types/modular-engine').ExpenseVoucherAuditDetailDto>(`/travel-expense-audit/details/${id}/audit`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    finalizeVerification: async (payload: import('../../types/modular-engine').FinalizeExpenseVerificationRequest) => {
      return request<import('../../types/modular-engine').ExpenseVoucherAuditHeaderDto>('/travel-expense-audit/headers/finalize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    uploadAttachment: async (payload: import('../../types/modular-engine').UploadDigitalAttachmentRequest) => {
      return request<import('../../types/modular-engine').ExpenseDigitalAttachmentDto>('/travel-expense-audit/attachments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAttachments: async (headerId: number) => {
      return request<import('../../types/modular-engine').ExpenseDigitalAttachmentDto[]>(`/travel-expense-audit/headers/${headerId}/attachments`);
    },
    consolidateBatches: async (payload: import('../../types/modular-engine').ConsolidateExpenseRequestsPayload) => {
      return request<import('../../types/modular-engine').ExpenseConsolidatedBatchDto>('/travel-expense-audit/batches/consolidate', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBatches: async () => {
      return request<import('../../types/modular-engine').ExpenseConsolidatedBatchDto[]>('/travel-expense-audit/batches');
    },
    createExtraordinary: async (payload: import('../../types/modular-engine').CreateExtraordinaryExpenseRequest) => {
      return request<import('../../types/modular-engine').ExtraordinaryExpenseAuthorizationDto>('/travel-expense-audit/extraordinary', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeExtraordinary: async (id: number, payload: import('../../types/modular-engine').AuthorizeExtraordinaryExpenseRequest) => {
      return request<import('../../types/modular-engine').ExtraordinaryExpenseAuthorizationDto>(`/travel-expense-audit/extraordinary/${id}/authorize`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getExtraordinary: async (approvalStatus?: string) => {
      const q = approvalStatus ? `?approvalStatus=${encodeURIComponent(approvalStatus)}` : '';
      return request<import('../../types/modular-engine').ExtraordinaryExpenseAuthorizationDto[]>(`/travel-expense-audit/extraordinary${q}`);
    },
  },
};
