// Vortex ERP - API domainsPart60
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart60 = {
treasuryReconciliation: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TreasurySummaryKpiDto>(`/treasury-reconciliation/kpis${q}`);
    },
    getAccounts: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateBankAccountDto[]>(`/treasury-reconciliation/accounts${q}`);
    },
    createAccount: async (payload: import('../../types/modular-engine').CreateCorporateBankAccountPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateBankAccountDto>(`/treasury-reconciliation/accounts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateAccount: async (id: number, payload: import('../../types/modular-engine').UpdateCorporateBankAccountPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateBankAccountDto>(`/treasury-reconciliation/accounts/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getMovements: async (accountId?: number, fromDate?: string, toDate?: string, companyId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (accountId) q.set('accountId', accountId.toString());
      if (fromDate) q.set('fromDate', fromDate);
      if (toDate) q.set('toDate', toDate);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').BankMovementTransactionDto[]>(`/treasury-reconciliation/movements${query}`);
    },
    registerMovement: async (payload: import('../../types/modular-engine').RegisterBankMovementPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BankMovementTransactionDto>(`/treasury-reconciliation/movements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    transferBetweenAccounts: async (payload: import('../../types/modular-engine').TransferBetweenAccountsPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BankMovementTransactionDto>(`/treasury-reconciliation/transfers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReconciliationBatches: async (accountId?: number, fiscalYear?: number, companyId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (accountId) q.set('accountId', accountId.toString());
      if (fiscalYear) q.set('fiscalYear', fiscalYear.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ManualBankReconciliationBatchDto[]>(`/treasury-reconciliation/reconciliation-batches${query}`);
    },
    createReconciliationBatch: async (payload: import('../../types/modular-engine').CreateReconciliationBatchPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ManualBankReconciliationBatchDto>(`/treasury-reconciliation/reconciliation-batches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    approveReconciliationBatch: async (id: number, payload: import('../../types/modular-engine').ApproveReconciliationBatchPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ManualBankReconciliationBatchDto>(`/treasury-reconciliation/reconciliation-batches/${id}/approve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    matchBankMovements: async (id: number, movementIds: number[], isMatched: boolean, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ matched: boolean }>(`/treasury-reconciliation/reconciliation-batches/${id}/match${q}`, {
        method: 'POST',
        body: JSON.stringify({ batchId: id, movementIds, isMatched }),
      });
    },
    getCashFlow: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CashFlowCategoryBudgetDto[]>(`/treasury-reconciliation/cash-flow${q}`);
    },
    upsertCashFlow: async (payload: import('../../types/modular-engine').UpsertCashFlowBudgetPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CashFlowCategoryBudgetDto>(`/treasury-reconciliation/cash-flow${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLayouts: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TreasuryLayOutBatchDto[]>(`/treasury-reconciliation/layouts${q}`);
    },
    generateLayout: async (payload: import('../../types/modular-engine').GenerateTreasuryDispersalLayoutPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TreasuryLayOutBatchDto>(`/treasury-reconciliation/layouts/generate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    disperseLayout: async (id: number, payload: import('../../types/modular-engine').DisperseTreasuryLayoutPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TreasuryLayOutBatchDto>(`/treasury-reconciliation/layouts/${id}/disperse${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDisabilities: async (employeeId?: number, companyId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (employeeId) q.set('employeeId', employeeId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').WorkerMedicalDisabilityDto[]>(`/treasury-reconciliation/disabilities${query}`);
    },
    registerDisability: async (payload: import('../../types/modular-engine').RegisterWorkerDisabilityPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerMedicalDisabilityDto>(`/treasury-reconciliation/disabilities${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    registerSuaIncident: async (id: number, payload: import('../../types/modular-engine').RegisterSuaDisabilityIncidentPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkerMedicalDisabilityDto>(`/treasury-reconciliation/disabilities/${id}/sua${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    linkDepositToTrip: async (id: number, tripLogisticsId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BankMovementTransactionDto>(`/treasury-reconciliation/movements/${id}/link-trip${q}`, {
        method: 'POST',
        body: JSON.stringify({ movementId: id, tripLogisticsId }),
      });
    },
    authorizePension: async (id: number, authorizedBy: string, notes: string, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BankMovementTransactionDto>(`/treasury-reconciliation/movements/${id}/authorize-pension${q}`, {
        method: 'POST',
        body: JSON.stringify({ movementId: id, authorizedBy, notes }),
      });
    },
    resolveSpeiReturn: async (id: number, investigationFolio: string, resolutionNotes: string, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BankMovementTransactionDto>(`/treasury-reconciliation/movements/${id}/resolve-spei${q}`, {
        method: 'POST',
        body: JSON.stringify({ movementId: id, investigationFolio, resolutionNotes }),
      });
    },
  },
};
