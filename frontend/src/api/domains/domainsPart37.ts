// Vortex ERP - API domainsPart37
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart37 = {
profitSharing: {
    getKpis: async (companyId?: number, fiscalYear?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ProfitSharingDashboardKpisDto>(
        `/profit-sharing/kpis${query}`
      );
    },
    calculatePreview: async (
      payload: import('../../types/modular-engine').CalculatePtuPreviewRequest
    ) => {
      return request<import('../../types/modular-engine').CalculatePtuPreviewResult>(
        '/profit-sharing/calculate-preview',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getReceipts: async (companyId?: number, fiscalYear?: number, status?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      if (status) q.set('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ProfitSharingReceiptDto[]>(
        `/profit-sharing/receipts${query}`
      );
    },
    getReceiptById: async (id: number) => {
      return request<import('../../types/modular-engine').ProfitSharingReceiptDto>(
        `/profit-sharing/receipts/${id}`
      );
    },
    createReceipt: async (
      payload: import('../../types/modular-engine').CreateProfitSharingReceiptRequest
    ) => {
      return request<import('../../types/modular-engine').ProfitSharingReceiptDto>(
        '/profit-sharing/receipts',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    authorizeReceipt: async (
      id: number,
      payload: import('../../types/modular-engine').AuthorizePtuReceiptRequest
    ) => {
      return request<import('../../types/modular-engine').ProfitSharingReceiptDto>(
        `/profit-sharing/receipts/${id}/authorize`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    editConcept: async (
      id: number,
      payload: import('../../types/modular-engine').EditPtuConceptRequest
    ) => {
      return request<import('../../types/modular-engine').ProfitSharingReceiptDto>(
        `/profit-sharing/receipts/${id}/concepts`,
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    cancelReceipt: async (id: number, cancelledBy: string, cancelReason: string) => {
      const q = new URLSearchParams({ cancelledBy, cancelReason });
      return request<import('../../types/modular-engine').ProfitSharingReceiptDto>(
        `/profit-sharing/receipts/${id}/cancel?${q.toString()}`,
        {
          method: 'POST',
        }
      );
    },
    stampReceipt: async (id: number) => {
      return request<import('../../types/modular-engine').ProfitSharingReceiptDto>(
        `/profit-sharing/receipts/${id}/stamp`,
        {
          method: 'POST',
        }
      );
    },
    getMarbetes: async (companyId?: number, fiscalYear?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ProfitSharingMarbeteDto[]>(
        `/profit-sharing/marbetes${query}`
      );
    },
    registerMarbete: async (
      payload: import('../../types/modular-engine').RegisterMarbeteCaptureRequest
    ) => {
      return request<import('../../types/modular-engine').ProfitSharingMarbeteDto>(
        '/profit-sharing/marbetes',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getProvisions: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollProvisionDto[]>(
        `/profit-sharing/provisions${q}`
      );
    },
    createProvision: async (
      payload: import('../../types/modular-engine').CreatePayrollProvisionRequest
    ) => {
      return request<import('../../types/modular-engine').PayrollProvisionDto>(
        '/profit-sharing/provisions',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getProvisionEntries: async (companyId?: number, fiscalYear?: number, month?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      if (month) q.set('month', String(month));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').PayrollProvisionEntryDto[]>(
        `/profit-sharing/provision-entries${query}`
      );
    },
    postProvisionBatch: async (
      payload: import('../../types/modular-engine').PostProvisionMonthlyBatchRequest
    ) => {
      return request<import('../../types/modular-engine').PayrollProvisionEntryDto[]>(
        '/profit-sharing/provision-entries/post-batch',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getEmployerLiabilities: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollEmployerLiabilityDto[]>(
        `/profit-sharing/employer-liabilities${q}`
      );
    },
    upsertEmployerLiability: async (
      payload: import('../../types/modular-engine').UpsertEmployerLiabilityRequest
    ) => {
      return request<import('../../types/modular-engine').PayrollEmployerLiabilityDto>(
        '/profit-sharing/employer-liabilities',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    disperseTreasuryLayout: async (
      payload: import('../../types/modular-engine').DispersePtuTreasuryLayoutRequest
    ) => {
      return request<import('../../types/modular-engine').DispersePtuTreasuryLayoutResult>(
        '/profit-sharing/disperse-layout',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
  },
};
