// Vortex ERP - API domainsPart03
// Clean Code & SOLID modularity (< 400 lines)

import { request, getActiveCompanyId } from '../baseClient';
import type { AuditEcmPerformancePayload, AutoReconcileResult, AutoReconcileStatementRequest, BankBeneficiaryAccount, BankConciliationAuditRecord, BankDisbursementLayout, BankElectronicStatementBatch, BankInternalTransfer, BankMovementSummary, BankingTreasuryDashboardSummary, CloseBankConciliationRequest, CompanyBankAccount, CreateBankInternalTransferRequest, CreateFuelVoucherPayload, ExternalFuelCardTransaction, FuelDieselDashboardSummary, FuelDispensationSummary, FuelEcmPerformanceAudit, FuelReconciliationResult, FuelTerminalPricing, FuelVoucherSummary, GenerateDisbursementLayoutRequest, ImportBankStatementRequest, ImportExternalCardBatchPayload, InvestigateFuelAnomalyPayload, ReconcileFuelWithVendorInvoicePayload, RegisterBankBeneficiaryAccountRequest, RegisterFuelDispensationPayload, UpsertFuelPricingPayload } from '../../types/modular-engine';

export const domainsPart03 = {
bankingTreasury: {
    getDashboardSummary: async (): Promise<BankingTreasuryDashboardSummary> => {
      return request<BankingTreasuryDashboardSummary>('/banking-treasury/dashboard-summary');
    },

    getAccounts: async (companyId?: number): Promise<CompanyBankAccount[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<CompanyBankAccount[]>(`/banking-treasury/accounts${q}`);
    },

    getMovements: async (params?: { accountId?: number; status?: string; fromDate?: string; toDate?: string }): Promise<BankMovementSummary[]> => {
      const q = new URLSearchParams();
      if (params?.accountId) q.set('accountId', String(params.accountId));
      if (params?.status) q.set('status', params.status);
      if (params?.fromDate) q.set('fromDate', params.fromDate);
      if (params?.toDate) q.set('toDate', params.toDate);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<BankMovementSummary[]>(`/banking-treasury/movements${query}`);
    },

    getTransfers: async (params?: { sourceAccountId?: number; destAccountId?: number; status?: string }): Promise<BankInternalTransfer[]> => {
      const q = new URLSearchParams();
      if (params?.sourceAccountId) q.set('sourceAccountId', String(params.sourceAccountId));
      if (params?.destAccountId) q.set('destAccountId', String(params.destAccountId));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<BankInternalTransfer[]>(`/banking-treasury/transfers${query}`);
    },

    createTransfer: async (payload: CreateBankInternalTransferRequest): Promise<BankInternalTransfer> => {
      return request<BankInternalTransfer>('/banking-treasury/transfers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    importStatement: async (payload: ImportBankStatementRequest): Promise<BankElectronicStatementBatch> => {
      return request<BankElectronicStatementBatch>('/banking-treasury/statement-batches', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    autoReconcile: async (payload: AutoReconcileStatementRequest): Promise<AutoReconcileResult> => {
      return request<AutoReconcileResult>('/banking-treasury/auto-reconcile', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getBeneficiaries: async (beneficiaryType?: string): Promise<BankBeneficiaryAccount[]> => {
      const q = beneficiaryType ? `?beneficiaryType=${encodeURIComponent(beneficiaryType)}` : '';
      return request<BankBeneficiaryAccount[]>(`/banking-treasury/beneficiary-accounts${q}`);
    },

    registerBeneficiary: async (payload: RegisterBankBeneficiaryAccountRequest): Promise<BankBeneficiaryAccount> => {
      return request<BankBeneficiaryAccount>('/banking-treasury/beneficiary-accounts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    generateDisbursementLayout: async (payload: GenerateDisbursementLayoutRequest): Promise<BankDisbursementLayout> => {
      return request<BankDisbursementLayout>('/banking-treasury/disbursement-layouts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    closeConciliation: async (payload: CloseBankConciliationRequest): Promise<BankConciliationAuditRecord> => {
      return request<BankConciliationAuditRecord>('/banking-treasury/close-conciliation', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getConciliationAuditRecords: async (params?: { accountId?: number; periodCode?: string }): Promise<BankConciliationAuditRecord[]> => {
      const q = new URLSearchParams();
      if (params?.accountId) q.set('accountId', String(params.accountId));
      if (params?.periodCode) q.set('periodCode', params.periodCode);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<BankConciliationAuditRecord[]>(`/banking-treasury/conciliation-audit-records${query}`);
    },
  },

fuelDieselAudit: {
    getDashboardSummary: async (companyId: number = getActiveCompanyId()): Promise<FuelDieselDashboardSummary> => {
      return request<FuelDieselDashboardSummary>(`/fuel-diesel-audit/dashboard-summary?companyId=${companyId}`);
    },

    getVouchers: async (companyId: number = getActiveCompanyId(), status?: string): Promise<FuelVoucherSummary[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (status) q.set('status', status);
      return request<FuelVoucherSummary[]>(`/fuel-diesel-audit/vouchers?${q.toString()}`);
    },

    getVoucherById: async (id: number): Promise<FuelVoucherSummary> => {
      return request<FuelVoucherSummary>(`/fuel-diesel-audit/vouchers/${id}`);
    },

    createVoucher: async (payload: CreateFuelVoucherPayload): Promise<FuelVoucherSummary> => {
      return request<FuelVoucherSummary>('/fuel-diesel-audit/vouchers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDispensations: async (companyId: number = getActiveCompanyId(), status?: string): Promise<FuelDispensationSummary[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (status) q.set('status', status);
      return request<FuelDispensationSummary[]>(`/fuel-diesel-audit/dispensations?${q.toString()}`);
    },

    registerDispensation: async (payload: RegisterFuelDispensationPayload): Promise<FuelDispensationSummary> => {
      return request<FuelDispensationSummary>('/fuel-diesel-audit/dispensations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getEcmAudits: async (companyId: number = getActiveCompanyId(), onlyAnomalies?: boolean): Promise<FuelEcmPerformanceAudit[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (onlyAnomalies !== undefined) q.set('onlyAnomalies', String(onlyAnomalies));
      return request<FuelEcmPerformanceAudit[]>(`/fuel-diesel-audit/ecm-audits?${q.toString()}`);
    },

    auditEcmPerformance: async (payload: AuditEcmPerformancePayload): Promise<FuelEcmPerformanceAudit> => {
      return request<FuelEcmPerformanceAudit>('/fuel-diesel-audit/ecm-audits', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    investigateAnomaly: async (payload: InvestigateFuelAnomalyPayload): Promise<FuelEcmPerformanceAudit> => {
      return request<FuelEcmPerformanceAudit>('/fuel-diesel-audit/investigate-anomaly', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reconcileInvoice: async (payload: ReconcileFuelWithVendorInvoicePayload): Promise<FuelReconciliationResult> => {
      return request<FuelReconciliationResult>('/fuel-diesel-audit/reconcile-invoice', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getExternalCards: async (companyId: number = getActiveCompanyId()): Promise<ExternalFuelCardTransaction[]> => {
      return request<ExternalFuelCardTransaction[]>(`/fuel-diesel-audit/external-cards?companyId=${companyId}`);
    },

    importExternalCards: async (payload: ImportExternalCardBatchPayload): Promise<number> => {
      return request<number>('/fuel-diesel-audit/import-external-cards', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTerminalPricings: async (companyId: number = getActiveCompanyId()): Promise<FuelTerminalPricing[]> => {
      return request<FuelTerminalPricing[]>(`/fuel-diesel-audit/terminal-pricings?companyId=${companyId}`);
    },

    upsertTerminalPricing: async (payload: UpsertFuelPricingPayload): Promise<FuelTerminalPricing> => {
      return request<FuelTerminalPricing>('/fuel-diesel-audit/terminal-pricings', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
