// Vortex ERP - API domainsPart53
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart53 = {
savingsAndLoans: {
    getSummary: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansSummaryDto>(`/savings-and-loans/summary${q}`);
    },
    getPeriods: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsPeriodDto[]>(`/savings-and-loans/periods${q}`);
    },
    savePeriod: async (payload: import('../../types/modular-engine').CreateOrUpdateSavingsPeriodRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsPeriodDto>(`/savings-and-loans/periods${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getWorkerAccounts: async (companyId?: number, periodId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (periodId) q.set('periodId', periodId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SavingsWorkerAccountDto[]>(`/savings-and-loans/worker-accounts${query}`);
    },
    enrollWorker: async (payload: import('../../types/modular-engine').EnrollWorkerSavingsRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsWorkerAccountDto>(`/savings-and-loans/worker-accounts/enroll${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getContributions: async (companyId?: number, accountId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (accountId) q.set('accountId', accountId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansContributionDto[]>(`/savings-and-loans/contributions${query}`);
    },
    registerContribution: async (payload: import('../../types/modular-engine').RegisterSavingsContributionRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansContributionDto>(`/savings-and-loans/contributions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLoans: async (companyId?: number, status?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (status) q.set('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansLoanDto[]>(`/savings-and-loans/loans${query}`);
    },
    applyLoan: async (payload: import('../../types/modular-engine').ApplySavingsLoanRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansLoanDto>(`/savings-and-loans/loans/apply${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeLoan: async (payload: import('../../types/modular-engine').AuthorizeSavingsLoanRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansLoanDto>(`/savings-and-loans/loans/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLoanPayments: async (loanId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansPaymentDto[]>(`/savings-and-loans/loans/${loanId}/payments${q}`);
    },
    registerLoanPayment: async (payload: import('../../types/modular-engine').RegisterLoanPaymentRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SavingsAndLoansPaymentDto>(`/savings-and-loans/loans/payments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEconomicSupports: async (companyId?: number, supportType?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (supportType) q.set('supportType', supportType);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperatorEconomicSupportDto[]>(`/savings-and-loans/economic-supports${query}`);
    },
    createEconomicSupport: async (payload: import('../../types/modular-engine').CreateEconomicSupportRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorEconomicSupportDto>(`/savings-and-loans/economic-supports${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSupplierAgreements: async (companyId?: number, category?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (category) q.set('category', category);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SupplierCommercialAgreementDto[]>(`/savings-and-loans/supplier-agreements${query}`);
    },
    saveSupplierAgreement: async (payload: import('../../types/modular-engine').CreateOrUpdateSupplierAgreementRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SupplierCommercialAgreementDto>(`/savings-and-loans/supplier-agreements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVehicleRates: async (agreementId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AgreementVehicleRateDto[]>(`/savings-and-loans/supplier-agreements/${agreementId}/rates${q}`);
    },
    saveVehicleRate: async (payload: import('../../types/modular-engine').CreateOrUpdateVehicleRateRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AgreementVehicleRateDto>(`/savings-and-loans/supplier-agreements/rates${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
