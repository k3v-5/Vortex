// Vortex ERP - API methodsPart18
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AssociateSatInvoiceUuidDto, AuthorizeSavingsLoanDto, CreateSavingsBeneficiaryDto, CreateSavingsContributionDto, CreateSavingsFundCycleDto, CreateTollCrossRecordDto, CreateTollDisputeClaimDto, DisburseSavingsLoanDto, EmployeeSavingsAccountDto, EmployeeSavingsDashboardSummaryDto, EnrollEmployeeSavingsAccountDto, ReconcileTollCrossDto, RecordSavingsLoanPaymentDto, RequestSavingsLoanDto, ResolveTollDisputeClaimDto, SavingsBeneficiaryDto, SavingsContributionDto, SavingsFundCycleDto, SavingsLoanDto, SavingsLoanPaymentDto, TollCrossRecordDto, TollDisputeClaimDto, TollRouteConfigDto, UpdateEmployeeSavingsAccountDto, UpdateSavingsFundCycleDto, UpdateTollRouteConfigDto, YardTireDashboardSummaryDto } from '../../types/modular-engine';

export const methodsPart18 = {
updateTollRouteConfig: async (id: number, payload: UpdateTollRouteConfigDto, companyId?: number): Promise<TollRouteConfigDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollRouteConfigDto>(`/tolls-and-tags/routes/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getTollCrossRecords: async (params?: { companyId?: number; matchedStatus?: string; tagNumber?: string }): Promise<TollCrossRecordDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.matchedStatus) q.set('matchedStatus', params.matchedStatus);
    if (params?.tagNumber) q.set('tagNumber', params.tagNumber);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TollCrossRecordDto[]>(`/tolls-and-tags/crosses${query}`);
  },

getTollCrossRecordById: async (id: number, companyId?: number): Promise<TollCrossRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollCrossRecordDto>(`/tolls-and-tags/crosses/${id}${q}`);
  },

createTollCrossRecord: async (payload: CreateTollCrossRecordDto, companyId?: number): Promise<TollCrossRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollCrossRecordDto>(`/tolls-and-tags/crosses${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reconcileTollCross: async (id: number, payload: ReconcileTollCrossDto, companyId?: number): Promise<TollCrossRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollCrossRecordDto>(`/tolls-and-tags/crosses/${id}/reconcile${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

associateSatInvoiceUuid: async (id: number, payload: AssociateSatInvoiceUuidDto, companyId?: number): Promise<TollCrossRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollCrossRecordDto>(`/tolls-and-tags/crosses/${id}/associate-invoice${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

approveTollCrossForSettlement: async (id: number, companyId?: number): Promise<TollCrossRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollCrossRecordDto>(`/tolls-and-tags/crosses/${id}/approve${q}`, {
      method: 'POST',
    });
  },

getTollDisputeClaims: async (params?: { companyId?: number; claimStatus?: string }): Promise<TollDisputeClaimDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.claimStatus) q.set('claimStatus', params.claimStatus);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TollDisputeClaimDto[]>(`/tolls-and-tags/disputes${query}`);
  },

getTollDisputeClaimById: async (id: number, companyId?: number): Promise<TollDisputeClaimDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollDisputeClaimDto>(`/tolls-and-tags/disputes/${id}${q}`);
  },

createTollDisputeClaim: async (payload: CreateTollDisputeClaimDto, companyId?: number): Promise<TollDisputeClaimDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollDisputeClaimDto>(`/tolls-and-tags/disputes${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

resolveTollDisputeClaim: async (id: number, payload: ResolveTollDisputeClaimDto, companyId?: number): Promise<TollDisputeClaimDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollDisputeClaimDto>(`/tolls-and-tags/disputes/${id}/resolve${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSavingsDashboardSummary: async (companyId?: number): Promise<EmployeeSavingsDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSavingsDashboardSummaryDto>(`/employee-savings/summary${q}`);
  },

getSavingsCycles: async (companyId?: number, status?: string): Promise<SavingsFundCycleDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (status) q.set('status', status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SavingsFundCycleDto[]>(`/employee-savings/cycles${query}`);
  },

getSavingsCycleById: async (id: number, companyId?: number): Promise<SavingsFundCycleDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsFundCycleDto>(`/employee-savings/cycles/${id}${q}`);
  },

createSavingsCycle: async (payload: CreateSavingsFundCycleDto, companyId?: number): Promise<SavingsFundCycleDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsFundCycleDto>(`/employee-savings/cycles${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateSavingsCycle: async (id: number, payload: UpdateSavingsFundCycleDto, companyId?: number): Promise<SavingsFundCycleDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsFundCycleDto>(`/employee-savings/cycles/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getSavingsAccounts: async (params?: { companyId?: number; cycleId?: number; status?: string }): Promise<EmployeeSavingsAccountDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.cycleId) q.set('cycleId', String(params.cycleId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<EmployeeSavingsAccountDto[]>(`/employee-savings/accounts${query}`);
  },

getSavingsAccountById: async (id: number, companyId?: number): Promise<EmployeeSavingsAccountDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSavingsAccountDto>(`/employee-savings/accounts/${id}${q}`);
  },

enrollSavingsAccount: async (payload: EnrollEmployeeSavingsAccountDto, companyId?: number): Promise<EmployeeSavingsAccountDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSavingsAccountDto>(`/employee-savings/accounts${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateSavingsAccount: async (id: number, payload: UpdateEmployeeSavingsAccountDto, companyId?: number): Promise<EmployeeSavingsAccountDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<EmployeeSavingsAccountDto>(`/employee-savings/accounts/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getSavingsBeneficiaries: async (accountId: number, companyId?: number): Promise<SavingsBeneficiaryDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsBeneficiaryDto[]>(`/employee-savings/accounts/${accountId}/beneficiaries${q}`);
  },

createSavingsBeneficiary: async (payload: CreateSavingsBeneficiaryDto, companyId?: number): Promise<SavingsBeneficiaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsBeneficiaryDto>(`/employee-savings/beneficiaries${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

removeSavingsBeneficiary: async (id: number, companyId?: number): Promise<{ message: string }> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<{ message: string }>(`/employee-savings/beneficiaries/${id}${q}`, {
      method: 'DELETE',
    });
  },

getSavingsContributions: async (params?: { companyId?: number; savingsAccountId?: number; contributionType?: string }): Promise<SavingsContributionDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.savingsAccountId) q.set('savingsAccountId', String(params.savingsAccountId));
    if (params?.contributionType) q.set('contributionType', params.contributionType);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SavingsContributionDto[]>(`/employee-savings/contributions${query}`);
  },

createSavingsContribution: async (payload: CreateSavingsContributionDto, companyId?: number): Promise<SavingsContributionDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsContributionDto>(`/employee-savings/contributions${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSavingsLoans: async (params?: { companyId?: number; savingsAccountId?: number; status?: string }): Promise<SavingsLoanDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.savingsAccountId) q.set('savingsAccountId', String(params.savingsAccountId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SavingsLoanDto[]>(`/employee-savings/loans${query}`);
  },

getSavingsLoanById: async (id: number, companyId?: number): Promise<SavingsLoanDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsLoanDto>(`/employee-savings/loans/${id}${q}`);
  },

requestSavingsLoan: async (payload: RequestSavingsLoanDto, companyId?: number): Promise<SavingsLoanDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsLoanDto>(`/employee-savings/loans${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeSavingsLoan: async (id: number, payload: AuthorizeSavingsLoanDto, companyId?: number): Promise<SavingsLoanDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsLoanDto>(`/employee-savings/loans/${id}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

disburseSavingsLoan: async (id: number, payload: DisburseSavingsLoanDto, companyId?: number): Promise<SavingsLoanDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsLoanDto>(`/employee-savings/loans/${id}/disburse${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSavingsLoanPayments: async (loanId: number, companyId?: number): Promise<SavingsLoanPaymentDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsLoanPaymentDto[]>(`/employee-savings/loans/${loanId}/payments${q}`);
  },

recordSavingsLoanPayment: async (payload: RecordSavingsLoanPaymentDto, companyId?: number): Promise<SavingsLoanPaymentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SavingsLoanPaymentDto>(`/employee-savings/loans/payments${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardTiresSummary: async (companyId?: number): Promise<YardTireDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardTireDashboardSummaryDto>(`/yard-tires/summary${q}`);
  },
};
