// Vortex ERP - API domainsPart31
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuthorizeSavingsContributionRequest, BatchAuthorizeContributionsRequest, CafeteriaMealTicketDto, CafeteriaMenuItemDto, CalculateOperatorAnnualDeductionRequest, ConfirmMealTicketConsumptionRequest, CreateCafeteriaMenuItemRequest, CreateSavingsContributionRequest, CreateSavingsPeriodCycleRequest, EnrollAllEmployeesToSavingsCycleRequest, FinancialRunProjectionDto, IssueMealTicketRequest, OperatorAnnualSocialSecurityDeductionDto, RecordLoanPaymentRequest, RequestSavingsLoanApplication, SavingsContributionRecordDto, SavingsLoanApplicationDto, SavingsPeriodCycleDto, TripartiteApproveLoanRequest, UpdateCafeteriaMenuItemRequest } from '../../types/modular-engine';

export const domainsPart31 = {
savingsAndCafeteria: {
    getContributions: async (companyId?: number, status?: string): Promise<SavingsContributionRecordDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (status) q.append('status', status);
      return request<SavingsContributionRecordDto[]>(`/savings-and-cafeteria/contributions?${q.toString()}`);
    },

    createContribution: async (payload: CreateSavingsContributionRequest, companyId?: number): Promise<SavingsContributionRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsContributionRecordDto>(`/savings-and-cafeteria/contributions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeContribution: async (id: number, payload: AuthorizeSavingsContributionRequest, companyId?: number): Promise<SavingsContributionRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsContributionRecordDto>(`/savings-and-cafeteria/contributions/${id}/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    batchAuthorizeContributions: async (payload: BatchAuthorizeContributionsRequest, companyId?: number): Promise<{ authorizedCount: number }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ authorizedCount: number }>(`/savings-and-cafeteria/contributions/batch-authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getCycles: async (companyId?: number, status?: string): Promise<SavingsPeriodCycleDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (status) q.append('status', status);
      return request<SavingsPeriodCycleDto[]>(`/savings-and-cafeteria/cycles?${q.toString()}`);
    },

    getCycleById: async (id: number, companyId?: number): Promise<SavingsPeriodCycleDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsPeriodCycleDto>(`/savings-and-cafeteria/cycles/${id}${q}`);
    },

    createCycle: async (payload: CreateSavingsPeriodCycleRequest, companyId?: number): Promise<SavingsPeriodCycleDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsPeriodCycleDto>(`/savings-and-cafeteria/cycles${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    enrollAllEmployees: async (payload: EnrollAllEmployeesToSavingsCycleRequest, companyId?: number): Promise<{ enrolledCount: number }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ enrolledCount: number }>(`/savings-and-cafeteria/cycles/enroll-all-employees${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getLoans: async (companyId?: number, status?: string): Promise<SavingsLoanApplicationDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (status) q.append('status', status);
      return request<SavingsLoanApplicationDto[]>(`/savings-and-cafeteria/loans?${q.toString()}`);
    },

    getLoanById: async (id: number, companyId?: number): Promise<SavingsLoanApplicationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsLoanApplicationDto>(`/savings-and-cafeteria/loans/${id}${q}`);
    },

    requestLoan: async (payload: RequestSavingsLoanApplication, companyId?: number): Promise<SavingsLoanApplicationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsLoanApplicationDto>(`/savings-and-cafeteria/loans/request${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    tripartiteApproveLoan: async (id: number, payload: TripartiteApproveLoanRequest, companyId?: number): Promise<SavingsLoanApplicationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsLoanApplicationDto>(`/savings-and-cafeteria/loans/${id}/tripartite-approve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    recordLoanPayment: async (id: number, payload: RecordLoanPaymentRequest, companyId?: number): Promise<SavingsLoanApplicationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<SavingsLoanApplicationDto>(`/savings-and-cafeteria/loans/${id}/payments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getFinancialRuns: async (savingsPeriodId: number, companyId?: number): Promise<FinancialRunProjectionDto[]> => {
      const q = new URLSearchParams({ savingsPeriodId: savingsPeriodId.toString() });
      if (companyId) q.append('companyId', companyId.toString());
      return request<FinancialRunProjectionDto[]>(`/savings-and-cafeteria/financial-runs?${q.toString()}`);
    },

    generateFinancialRun: async (savingsAccountId: number, companyId?: number): Promise<FinancialRunProjectionDto> => {
      const q = new URLSearchParams({ savingsAccountId: savingsAccountId.toString() });
      if (companyId) q.append('companyId', companyId.toString());
      return request<FinancialRunProjectionDto>(`/savings-and-cafeteria/financial-runs/generate?${q.toString()}`, {
        method: 'POST',
      });
    },

    getMenuItems: async (companyId?: number, onlyAvailable?: boolean): Promise<CafeteriaMenuItemDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (onlyAvailable !== undefined) q.append('onlyAvailable', onlyAvailable.toString());
      return request<CafeteriaMenuItemDto[]>(`/savings-and-cafeteria/cafeteria/menu-items?${q.toString()}`);
    },

    createMenuItem: async (payload: CreateCafeteriaMenuItemRequest, companyId?: number): Promise<CafeteriaMenuItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<CafeteriaMenuItemDto>(`/savings-and-cafeteria/cafeteria/menu-items${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateMenuItem: async (id: number, payload: UpdateCafeteriaMenuItemRequest, companyId?: number): Promise<CafeteriaMenuItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<CafeteriaMenuItemDto>(`/savings-and-cafeteria/cafeteria/menu-items/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    deleteMenuItem: async (id: number, companyId?: number): Promise<void> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<void>(`/savings-and-cafeteria/cafeteria/menu-items/${id}${q}`, {
        method: 'DELETE',
      });
    },

    getMealTickets: async (companyId?: number, status?: string): Promise<CafeteriaMealTicketDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (status) q.append('status', status);
      return request<CafeteriaMealTicketDto[]>(`/savings-and-cafeteria/cafeteria/tickets?${q.toString()}`);
    },

    issueMealTicket: async (payload: IssueMealTicketRequest, companyId?: number): Promise<CafeteriaMealTicketDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<CafeteriaMealTicketDto>(`/savings-and-cafeteria/cafeteria/tickets/issue${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    confirmMealTicket: async (payload: ConfirmMealTicketConsumptionRequest, companyId?: number): Promise<CafeteriaMealTicketDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<CafeteriaMealTicketDto>(`/savings-and-cafeteria/cafeteria/tickets/confirm${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getOperatorAnnualDeductions: async (fiscalYear: number, companyId?: number): Promise<OperatorAnnualSocialSecurityDeductionDto[]> => {
      const q = new URLSearchParams({ fiscalYear: fiscalYear.toString() });
      if (companyId) q.append('companyId', companyId.toString());
      return request<OperatorAnnualSocialSecurityDeductionDto[]>(`/savings-and-cafeteria/operator-annual-deductions?${q.toString()}`);
    },

    calculateOperatorAnnualDeduction: async (payload: CalculateOperatorAnnualDeductionRequest, companyId?: number): Promise<OperatorAnnualSocialSecurityDeductionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<OperatorAnnualSocialSecurityDeductionDto>(`/savings-and-cafeteria/operator-annual-deductions/calculate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
