// Vortex ERP - API domainsPart33
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart33 = {
operationalExpenseVerification: {
    getSummary: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperationalExpenseVerificationSummaryDto>(
        `/operational-expense-verification/summary${q}`
      );
    },
    getVouchers: async (companyId?: number, category?: string, status?: string) => {
      const params = new URLSearchParams();
      if (companyId) params.set('companyId', String(companyId));
      if (category) params.set('category', category);
      if (status) params.set('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ExpenseToVerifyVoucherDto[]>(
        `/operational-expense-verification/vouchers${q}`
      );
    },
    createVoucher: async (payload: import('../../types/modular-engine').CreateExpenseToVerifyVoucherRequest) => {
      return request<import('../../types/modular-engine').ExpenseToVerifyVoucherDto>(
        '/operational-expense-verification/vouchers',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getReceipts: async (companyId?: number, voucherId?: string) => {
      const params = new URLSearchParams();
      if (companyId) params.set('companyId', String(companyId));
      if (voucherId) params.set('voucherId', voucherId);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').VerifiedExpenseReceiptDto[]>(
        `/operational-expense-verification/receipts${q}`
      );
    },
    registerReceipt: async (payload: import('../../types/modular-engine').RegisterVerifiedExpenseReceiptRequest) => {
      return request<import('../../types/modular-engine').VerifiedExpenseReceiptDto>(
        '/operational-expense-verification/receipts',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    authorizeReceipt: async (
      receiptId: string,
      payload: import('../../types/modular-engine').AuthorizeVerifiedExpenseReceiptRequest
    ) => {
      return request<import('../../types/modular-engine').VerifiedExpenseReceiptDto>(
        `/operational-expense-verification/receipts/${receiptId}/authorize`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getKeywords: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CfdiAutoKeywordRuleDto[]>(
        `/operational-expense-verification/keywords${q}`
      );
    },
    upsertKeyword: async (payload: import('../../types/modular-engine').UpsertCfdiAutoKeywordRuleRequest) => {
      return request<import('../../types/modular-engine').CfdiAutoKeywordRuleDto>(
        '/operational-expense-verification/keywords',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getYardTypes: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').YardMovementExpenseTypeDto[]>(
        `/operational-expense-verification/yard-types${q}`
      );
    },
    createYardType: async (payload: import('../../types/modular-engine').CreateYardMovementExpenseTypeRequest) => {
      return request<import('../../types/modular-engine').YardMovementExpenseTypeDto>(
        '/operational-expense-verification/yard-types',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getAgreements: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmployeeExpenseBalanceAgreementDto[]>(
        `/operational-expense-verification/agreements${q}`
      );
    },
    convertBalanceToAgreement: async (
      payload: import('../../types/modular-engine').ConvertPendingBalanceToAgreementRequest
    ) => {
      return request<import('../../types/modular-engine').EmployeeExpenseBalanceAgreementDto>(
        '/operational-expense-verification/agreements',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    payAgreementInstallment: async (agreementId: string, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmployeeExpenseBalanceAgreementDto>(
        `/operational-expense-verification/agreements/${agreementId}/pay-installment${q}`,
        {
          method: 'POST',
        }
      );
    },
  },
};
