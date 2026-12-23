// Vortex ERP - API domainsPart13
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AllyCarrierSettlementDto, ApplyPaymentToInvoicesRequest, AttachDepositDocumentRequest, AuthorizeFactoringContractRequest, ClientBankDepositDto, ClientDepositDocumentDto, ClientPaymentApplicationDto, CreateClientBankDepositRequest, CreateFactoringContractRequest, FactoringAuditLogDto, FactoringSummaryMetricsDto, FinancialFactoringContractDto, GeneratePartnerTreasuryLayoutResult, PartnerSettlementAuditLogDto, PartnerSettlementSummaryKpisDto, SpecializedPartnerExpenseItemDto, SpecializedPartnerSettlementDto, SpecializedPartnerTripItemDto, TieDownCrewSettlementDto, YardMovementSettlementDto } from '../../types/modular-engine';

export const domainsPart13 = {
partnerSettlement: {
    getSummary: async (companyId?: number): Promise<PartnerSettlementSummaryKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<PartnerSettlementSummaryKpisDto>(`/partner-settlement/summary${q}`);
    },

    getSettlements: async (companyId?: number, status?: string): Promise<SpecializedPartnerSettlementDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<SpecializedPartnerSettlementDto[]>(`/partner-settlement/settlements${q}`);
    },

    getSettlementById: async (id: number): Promise<SpecializedPartnerSettlementDto> => {
      return request<SpecializedPartnerSettlementDto>(`/partner-settlement/settlements/${id}`);
    },

    createSettlement: async (payload: any, user?: string): Promise<SpecializedPartnerSettlementDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<SpecializedPartnerSettlementDto>(`/partner-settlement/settlements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeSettlement: async (payload: { settlementId: number; approve: boolean; performedBy: string; rejectionReason?: string }): Promise<SpecializedPartnerSettlementDto> => {
      return request<SpecializedPartnerSettlementDto>('/partner-settlement/settlements/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    deauthorizeSettlement: async (payload: { settlementId: number; performedBy: string; deauthorizationReason: string }): Promise<SpecializedPartnerSettlementDto> => {
      return request<SpecializedPartnerSettlementDto>('/partner-settlement/settlements/deauthorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    excludeTrip: async (payload: { tripItemId: number; excludedBy: string; exclusionReason: string }): Promise<SpecializedPartnerTripItemDto> => {
      return request<SpecializedPartnerTripItemDto>('/partner-settlement/settlements/exclude-trip', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    addExpense: async (payload: any, user?: string): Promise<SpecializedPartnerExpenseItemDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<SpecializedPartnerExpenseItemDto>(`/partner-settlement/settlements/expenses${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAllies: async (companyId?: number): Promise<AllyCarrierSettlementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<AllyCarrierSettlementDto[]>(`/partner-settlement/allies${q}`);
    },

    createAlly: async (payload: any, user?: string): Promise<AllyCarrierSettlementDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<AllyCarrierSettlementDto>(`/partner-settlement/allies${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getYardMovements: async (companyId?: number): Promise<YardMovementSettlementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<YardMovementSettlementDto[]>(`/partner-settlement/yard-movements${q}`);
    },

    createYardMovement: async (payload: any, user?: string): Promise<YardMovementSettlementDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<YardMovementSettlementDto>(`/partner-settlement/yard-movements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTieDownCrew: async (companyId?: number): Promise<TieDownCrewSettlementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TieDownCrewSettlementDto[]>(`/partner-settlement/tie-down-crew${q}`);
    },

    createTieDownCrew: async (payload: any, user?: string): Promise<TieDownCrewSettlementDto> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<TieDownCrewSettlementDto>(`/partner-settlement/tie-down-crew${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuditLogs: async (companyId?: number, settlementId?: number): Promise<PartnerSettlementAuditLogDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (settlementId) params.append('settlementId', settlementId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<PartnerSettlementAuditLogDto[]>(`/partner-settlement/audit-logs${q}`);
    },

    generateTreasuryLayout: async (payload: { companyId: number; settlementIds: number[]; bankCode: string; performedBy: string }): Promise<GeneratePartnerTreasuryLayoutResult> => {
      return request<GeneratePartnerTreasuryLayoutResult>('/partner-settlement/treasury-layout', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

financialFactoring: {
    getMetrics: async (companyId?: number): Promise<FactoringSummaryMetricsDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<FactoringSummaryMetricsDto>(`/financial-factoring/metrics${q}`);
    },

    getContracts: async (companyId?: number, status?: string, search?: string): Promise<FinancialFactoringContractDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      if (search) params.append('search', search);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<FinancialFactoringContractDto[]>(`/financial-factoring/contracts${q}`);
    },

    getContractById: async (id: number): Promise<FinancialFactoringContractDto> => {
      return request<FinancialFactoringContractDto>(`/financial-factoring/contracts/${id}`);
    },

    createContract: async (payload: CreateFactoringContractRequest, companyId?: number, user?: string): Promise<FinancialFactoringContractDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<FinancialFactoringContractDto>(`/financial-factoring/contracts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeContract: async (payload: AuthorizeFactoringContractRequest, companyId?: number, user?: string): Promise<FinancialFactoringContractDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<FinancialFactoringContractDto>(`/financial-factoring/contracts/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDeposits: async (companyId?: number, status?: string, customerId?: number, search?: string): Promise<ClientBankDepositDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (status) params.append('status', status);
      if (customerId) params.append('customerId', customerId.toString());
      if (search) params.append('search', search);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<ClientBankDepositDto[]>(`/financial-factoring/deposits${q}`);
    },

    getDepositById: async (id: number): Promise<ClientBankDepositDto> => {
      return request<ClientBankDepositDto>(`/financial-factoring/deposits/${id}`);
    },

    createDeposit: async (payload: CreateClientBankDepositRequest, companyId?: number, user?: string): Promise<ClientBankDepositDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<ClientBankDepositDto>(`/financial-factoring/deposits${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    applyPayment: async (payload: ApplyPaymentToInvoicesRequest, companyId?: number, user?: string): Promise<ClientPaymentApplicationDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<ClientPaymentApplicationDto[]>(`/financial-factoring/payments/apply${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    attachDocument: async (payload: AttachDepositDocumentRequest, companyId?: number, user?: string): Promise<ClientDepositDocumentDto> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (user) params.append('user', user);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<ClientDepositDocumentDto>(`/financial-factoring/deposits/documents${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuditLogs: async (companyId?: number, contractId?: number, depositId?: number): Promise<FactoringAuditLogDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (contractId) params.append('contractId', contractId.toString());
      if (depositId) params.append('depositId', depositId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<FactoringAuditLogDto[]>(`/financial-factoring/audit-logs${q}`);
    },
  },
};
