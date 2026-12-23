// Vortex ERP - API domainsPart77
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart77 = {
erpAccounting: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').ErpAccountingKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ErpAccountingKpisDto>(`/erp-accounting/kpis${q}`);
    },
    getSapConcepts: async (companyId?: number): Promise<import('../../types/modular-engine').SapAccountConceptDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SapAccountConceptDto[]>(`/erp-accounting/sap-concepts${q}`);
    },
    createSapConcept: async (payload: import('../../types/modular-engine').CreateSapAccountConceptRequest, companyId?: number): Promise<import('../../types/modular-engine').SapAccountConceptDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SapAccountConceptDto>(`/erp-accounting/sap-concepts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAccountingPeriods: async (companyId?: number): Promise<import('../../types/modular-engine').AccountingPeriodDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AccountingPeriodDto[]>(`/erp-accounting/accounting-periods${q}`);
    },
    createAccountingPeriod: async (payload: import('../../types/modular-engine').CreateAccountingPeriodRequest, companyId?: number): Promise<import('../../types/modular-engine').AccountingPeriodDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AccountingPeriodDto>(`/erp-accounting/accounting-periods${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    closeAccountingPeriod: async (payload: import('../../types/modular-engine').CloseAccountingPeriodRequest, companyId?: number): Promise<import('../../types/modular-engine').AccountingPeriodDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AccountingPeriodDto>(`/erp-accounting/accounting-periods/close${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInProcessVouchers: async (companyId?: number): Promise<import('../../types/modular-engine').InProcessAccountingVoucherDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InProcessAccountingVoucherDto[]>(`/erp-accounting/in-process-vouchers${q}`);
    },
    createInProcessVoucher: async (payload: import('../../types/modular-engine').CreateInProcessVoucherRequest, companyId?: number): Promise<import('../../types/modular-engine').InProcessAccountingVoucherDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InProcessAccountingVoucherDto>(`/erp-accounting/in-process-vouchers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    postVoucher: async (payload: import('../../types/modular-engine').PostAccountingVoucherRequest, companyId?: number): Promise<import('../../types/modular-engine').InProcessAccountingVoucherDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InProcessAccountingVoucherDto>(`/erp-accounting/in-process-vouchers/post${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCorporateBudgets: async (companyId?: number): Promise<import('../../types/modular-engine').CorporateBudgetPlanningDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateBudgetPlanningDto[]>(`/erp-accounting/corporate-budgets${q}`);
    },
    createCorporateBudget: async (payload: import('../../types/modular-engine').CreateCorporateBudgetRequest, companyId?: number): Promise<import('../../types/modular-engine').CorporateBudgetPlanningDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateBudgetPlanningDto>(`/erp-accounting/corporate-budgets${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInterAccountTransfers: async (companyId?: number): Promise<import('../../types/modular-engine').InterAccountFundTransferDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InterAccountFundTransferDto[]>(`/erp-accounting/inter-account-transfers${q}`);
    },
    executeInterAccountTransfer: async (payload: import('../../types/modular-engine').ExecuteInterAccountTransferRequest, companyId?: number): Promise<import('../../types/modular-engine').InterAccountFundTransferDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InterAccountFundTransferDto>(`/erp-accounting/inter-account-transfers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getFinancialCutoffs: async (companyId?: number): Promise<import('../../types/modular-engine').FinancialBillingCutoffDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FinancialBillingCutoffDto[]>(`/erp-accounting/financial-cutoffs${q}`);
    },
    createFinancialCutoff: async (payload: import('../../types/modular-engine').CreateFinancialBillingCutoffRequest, companyId?: number): Promise<import('../../types/modular-engine').FinancialBillingCutoffDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FinancialBillingCutoffDto>(`/erp-accounting/financial-cutoffs${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLogisticsAgingBalances: async (companyId?: number): Promise<import('../../types/modular-engine').LogisticsAgingBalanceItemDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsAgingBalanceItemDto[]>(`/erp-accounting/logistics-aging-balances${q}`);
    },
    registerLogisticsAgingBalance: async (payload: import('../../types/modular-engine').RegisterLogisticsAgingBalanceRequest, companyId?: number): Promise<import('../../types/modular-engine').LogisticsAgingBalanceItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsAgingBalanceItemDto>(`/erp-accounting/logistics-aging-balances${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getExpenseCards: async (companyId?: number): Promise<import('../../types/modular-engine').CorporateExpenseCardDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateExpenseCardDto[]>(`/erp-accounting/expense-cards${q}`);
    },
    createExpenseCard: async (payload: import('../../types/modular-engine').CreateCorporateExpenseCardRequest, companyId?: number): Promise<import('../../types/modular-engine').CorporateExpenseCardDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateExpenseCardDto>(`/erp-accounting/expense-cards${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCardAssignments: async (cardId: number, companyId?: number): Promise<import('../../types/modular-engine').ExpenseCardAssignmentDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ExpenseCardAssignmentDto[]>(`/erp-accounting/expense-cards/${cardId}/assignments${q}`);
    },
    assignExpenseCard: async (payload: import('../../types/modular-engine').AssignExpenseCardRequest, companyId?: number): Promise<import('../../types/modular-engine').ExpenseCardAssignmentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ExpenseCardAssignmentDto>(`/erp-accounting/expense-cards/assignments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
