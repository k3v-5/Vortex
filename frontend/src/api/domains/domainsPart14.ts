// Vortex ERP - API domainsPart14
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AdditionalViaticoDepositDto, AuthorizeAdditionalViaticoDepositDto, AuthorizeDirectDepositRequestDto, BankDepositAgreementDto, CreateAdditionalViaticoDepositDto, CreateBankDepositAgreementDto, CreateDepositReturnRecordDto, CreateDirectDepositRequestDto, CreatePettyCashTreasuryDisbursementDto, CreateRouteExpenseReimbursementDto, DepositReturnRecordDto, DirectDepositAuditLogDto, DirectDepositRequestDto, DirectDepositSummaryDto, DisperseDirectDepositRequestDto, GeneratePettyCashLayoutDto, PettyCashTreasuryDisbursementDto, ReviewRouteExpenseReimbursementDto, RouteExpenseReimbursementDto } from '../../types/modular-engine';

export const domainsPart14 = {
directDepositReimbursements: {
    getMetrics: async (companyId?: number): Promise<DirectDepositSummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<DirectDepositSummaryDto>(`/direct-deposit-reimbursements/metrics${q}`);
    },

    getDirectDeposits: async (companyId?: number, status?: string, beneficiaryId?: number, search?: string): Promise<DirectDepositRequestDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      if (beneficiaryId) params.append('beneficiaryId', beneficiaryId.toString());
      if (search) params.append('search', search);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<DirectDepositRequestDto[]>(`/direct-deposit-reimbursements/deposits${q}`);
    },

    getDirectDepositById: async (id: number): Promise<DirectDepositRequestDto> => {
      return request<DirectDepositRequestDto>(`/direct-deposit-reimbursements/deposits/${id}`);
    },

    createDirectDeposit: async (payload: CreateDirectDepositRequestDto, companyId?: number, user?: string): Promise<DirectDepositRequestDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<DirectDepositRequestDto>(`/direct-deposit-reimbursements/deposits${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeDirectDeposit: async (payload: AuthorizeDirectDepositRequestDto, companyId?: number, user?: string): Promise<DirectDepositRequestDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<DirectDepositRequestDto>(`/direct-deposit-reimbursements/deposits/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    disperseDirectDeposit: async (payload: DisperseDirectDepositRequestDto, companyId?: number, user?: string): Promise<DirectDepositRequestDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<DirectDepositRequestDto>(`/direct-deposit-reimbursements/deposits/disperse${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getReimbursements: async (companyId?: number, status?: string, operatorId?: number, search?: string): Promise<RouteExpenseReimbursementDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      if (operatorId) params.append('operatorId', operatorId.toString());
      if (search) params.append('search', search);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<RouteExpenseReimbursementDto[]>(`/direct-deposit-reimbursements/reimbursements${q}`);
    },

    createReimbursement: async (payload: CreateRouteExpenseReimbursementDto, companyId?: number, user?: string): Promise<RouteExpenseReimbursementDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<RouteExpenseReimbursementDto>(`/direct-deposit-reimbursements/reimbursements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reviewReimbursement: async (payload: ReviewRouteExpenseReimbursementDto, companyId?: number, user?: string): Promise<RouteExpenseReimbursementDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<RouteExpenseReimbursementDto>(`/direct-deposit-reimbursements/reimbursements/review${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    purgeUnfundedExpenses: async (reimbursementIds: number[], companyId?: number, user?: string): Promise<{ purgedCount: number }> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<{ purgedCount: number }>(`/direct-deposit-reimbursements/reimbursements/purge-unfunded${q}`, {
        method: 'POST',
        body: JSON.stringify(reimbursementIds),
      });
    },

    getReturns: async (companyId?: number, status?: string, entityType?: string): Promise<DepositReturnRecordDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      if (entityType) params.append('entityType', entityType);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<DepositReturnRecordDto[]>(`/direct-deposit-reimbursements/returns${q}`);
    },

    createReturn: async (payload: CreateDepositReturnRecordDto, companyId?: number, user?: string): Promise<DepositReturnRecordDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<DepositReturnRecordDto>(`/direct-deposit-reimbursements/returns${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAdditionalViaticos: async (companyId?: number, status?: string, operatorId?: number): Promise<AdditionalViaticoDepositDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      if (operatorId) params.append('operatorId', operatorId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<AdditionalViaticoDepositDto[]>(`/direct-deposit-reimbursements/additional-viaticos${q}`);
    },

    createAdditionalViatico: async (payload: CreateAdditionalViaticoDepositDto, companyId?: number, user?: string): Promise<AdditionalViaticoDepositDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<AdditionalViaticoDepositDto>(`/direct-deposit-reimbursements/additional-viaticos${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeAdditionalViatico: async (payload: AuthorizeAdditionalViaticoDepositDto, companyId?: number, user?: string): Promise<AdditionalViaticoDepositDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<AdditionalViaticoDepositDto>(`/direct-deposit-reimbursements/additional-viaticos/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPettyCashDisbursements: async (companyId?: number, status?: string): Promise<PettyCashTreasuryDisbursementDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<PettyCashTreasuryDisbursementDto[]>(`/direct-deposit-reimbursements/petty-cash${q}`);
    },

    createPettyCashDisbursement: async (payload: CreatePettyCashTreasuryDisbursementDto, companyId?: number, user?: string): Promise<PettyCashTreasuryDisbursementDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<PettyCashTreasuryDisbursementDto>(`/direct-deposit-reimbursements/petty-cash${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    generatePettyCashLayout: async (payload: GeneratePettyCashLayoutDto, companyId?: number, user?: string): Promise<PettyCashTreasuryDisbursementDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<PettyCashTreasuryDisbursementDto>(`/direct-deposit-reimbursements/petty-cash/layout${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAgreements: async (companyId?: number, onlyActive?: boolean): Promise<BankDepositAgreementDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (onlyActive !== undefined) params.append('onlyActive', onlyActive.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<BankDepositAgreementDto[]>(`/direct-deposit-reimbursements/agreements${q}`);
    },

    createAgreement: async (payload: CreateBankDepositAgreementDto, companyId?: number, user?: string): Promise<BankDepositAgreementDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<BankDepositAgreementDto>(`/direct-deposit-reimbursements/agreements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuditLogs: async (companyId?: number, entityType?: string, entityId?: number): Promise<DirectDepositAuditLogDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (entityType) params.append('entityType', entityType);
      if (entityId) params.append('entityId', entityId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<DirectDepositAuditLogDto[]>(`/direct-deposit-reimbursements/audit-logs${q}`);
    },
  },
};
