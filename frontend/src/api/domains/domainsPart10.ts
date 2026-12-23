// Vortex ERP - API domainsPart10
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuthorizeDebtWriteOffPayload, CommercialLitigationCase, CreateLitigationCasePayload, CreateRestructuredDebtAgreementPayload, LegalDebtCollectionKpis, PagedResult, PrecautionaryEmbargoAsset, PromissoryNoteInstallment, RecordPromissoryNotePaymentPayload, RegisterPrecautionaryEmbargoPayload, ReleasePrecautionaryEmbargoPayload, RestructuredDebtAgreement, SuspendAgreementPayload, UncollectibleDebtWriteOff, UpdateLitigationStagePayload } from '../../types/modular-engine';

export const domainsPart10 = {
legalDebtCollection: {
    getKpis: async (companyId?: number): Promise<LegalDebtCollectionKpis> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<LegalDebtCollectionKpis>(`/legal-collection/kpis${q}`);
    },

    getLitigationCasesPaged: async (params?: { companyId?: number; page?: number; pageSize?: number; search?: string; stage?: string }): Promise<PagedResult<CommercialLitigationCase>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.search) q.set('search', params.search);
      if (params?.stage) q.set('stage', params.stage);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<CommercialLitigationCase>>(`/legal-collection/litigation-cases${query}`);
    },

    getLitigationCaseById: async (id: number): Promise<CommercialLitigationCase> => {
      return request<CommercialLitigationCase>(`/legal-collection/litigation-cases/${id}`);
    },

    createLitigationCase: async (payload: CreateLitigationCasePayload, companyId?: number): Promise<CommercialLitigationCase> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<CommercialLitigationCase>(`/legal-collection/litigation-cases${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateLitigationStage: async (id: number, payload: UpdateLitigationStagePayload): Promise<CommercialLitigationCase> => {
      return request<CommercialLitigationCase>(`/legal-collection/litigation-cases/${id}/update-stage`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    attachInvoices: async (id: number, invoices: any[]): Promise<CommercialLitigationCase> => {
      return request<CommercialLitigationCase>(`/legal-collection/litigation-cases/${id}/attach-invoices`, {
        method: 'POST',
        body: JSON.stringify(invoices),
      });
    },

    getEmbargoesPaged: async (params?: { companyId?: number; page?: number; pageSize?: number; status?: string }): Promise<PagedResult<PrecautionaryEmbargoAsset>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<PrecautionaryEmbargoAsset>>(`/legal-collection/embargoes${query}`);
    },

    registerEmbargo: async (caseId: number, payload: RegisterPrecautionaryEmbargoPayload): Promise<PrecautionaryEmbargoAsset> => {
      return request<PrecautionaryEmbargoAsset>(`/legal-collection/litigation-cases/${caseId}/embargoes`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    releaseEmbargo: async (id: number, payload: ReleasePrecautionaryEmbargoPayload): Promise<PrecautionaryEmbargoAsset> => {
      return request<PrecautionaryEmbargoAsset>(`/legal-collection/embargoes/${id}/release`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDebtAgreementsPaged: async (params?: { companyId?: number; page?: number; pageSize?: number; status?: string }): Promise<PagedResult<RestructuredDebtAgreement>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<RestructuredDebtAgreement>>(`/legal-collection/debt-agreements${query}`);
    },

    getDebtAgreementById: async (id: number): Promise<RestructuredDebtAgreement> => {
      return request<RestructuredDebtAgreement>(`/legal-collection/debt-agreements/${id}`);
    },

    createDebtAgreement: async (payload: CreateRestructuredDebtAgreementPayload, companyId?: number): Promise<RestructuredDebtAgreement> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<RestructuredDebtAgreement>(`/legal-collection/debt-agreements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    suspendDebtAgreement: async (id: number, payload: SuspendAgreementPayload): Promise<RestructuredDebtAgreement> => {
      return request<RestructuredDebtAgreement>(`/legal-collection/debt-agreements/${id}/suspend`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAgreementInstallmentsPaged: async (agreementId: number, params?: { page?: number; pageSize?: number }): Promise<PagedResult<PromissoryNoteInstallment>> => {
      const q = new URLSearchParams();
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<PromissoryNoteInstallment>>(`/legal-collection/debt-agreements/${agreementId}/installments${query}`);
    },

    recordInstallmentPayment: async (payload: RecordPromissoryNotePaymentPayload): Promise<PromissoryNoteInstallment> => {
      return request<PromissoryNoteInstallment>('/legal-collection/installments/record-payment', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDebtWriteOffsPaged: async (params?: { companyId?: number; page?: number; pageSize?: number }): Promise<PagedResult<UncollectibleDebtWriteOff>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<UncollectibleDebtWriteOff>>(`/legal-collection/debt-write-offs${query}`);
    },

    authorizeDebtWriteOff: async (payload: AuthorizeDebtWriteOffPayload, companyId?: number): Promise<UncollectibleDebtWriteOff> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<UncollectibleDebtWriteOff>(`/legal-collection/debt-write-offs${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
