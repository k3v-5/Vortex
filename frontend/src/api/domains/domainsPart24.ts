// Vortex ERP - API domainsPart24
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AutoReconciliationExecutionResultDto, BankReconciliationPeriodDto, BankStatementImportItemDto, BankingInstitutionDto, BankingKpiSummaryDto, BeneficiaryBankAccountDto, CloseBankReconciliationPeriodDto, CorporateBankAccountDto, ExecuteInterbankTransferDto, ImportBankStatementRequestDto, InterbankTransferDto, OpenBankReconciliationPeriodDto, RegisterTreasuryMovementDto, TreasuryMovementDto, UpsertBankingInstitutionDto, UpsertBeneficiaryBankAccountDto, UpsertCorporateBankAccountDto } from '../../types/modular-engine';

export const domainsPart24 = {
bankingAndReconciliation: {
    getKpiSummary: async (companyId: number): Promise<BankingKpiSummaryDto> => {
      return request<BankingKpiSummaryDto>(`/banking-treasury-and-bank-reconciliation/kpi-summary?companyId=${companyId}`);
    },

    getInstitutions: async (companyId: number): Promise<BankingInstitutionDto[]> => {
      return request<BankingInstitutionDto[]>(`/banking-treasury-and-bank-reconciliation/institutions?companyId=${companyId}`);
    },

    createInstitution: async (companyId: number, payload: UpsertBankingInstitutionDto): Promise<BankingInstitutionDto> => {
      return request<BankingInstitutionDto>(`/banking-treasury-and-bank-reconciliation/institutions?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateInstitution: async (id: number, companyId: number, payload: UpsertBankingInstitutionDto): Promise<BankingInstitutionDto> => {
      return request<BankingInstitutionDto>(`/banking-treasury-and-bank-reconciliation/institutions/${id}?companyId=${companyId}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getCompanyAccounts: async (companyId: number): Promise<CorporateBankAccountDto[]> => {
      return request<CorporateBankAccountDto[]>(`/banking-treasury-and-bank-reconciliation/company-accounts?companyId=${companyId}`);
    },

    createCompanyAccount: async (companyId: number, payload: UpsertCorporateBankAccountDto): Promise<CorporateBankAccountDto> => {
      return request<CorporateBankAccountDto>(`/banking-treasury-and-bank-reconciliation/company-accounts?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateCompanyAccount: async (id: number, companyId: number, payload: UpsertCorporateBankAccountDto): Promise<CorporateBankAccountDto> => {
      return request<CorporateBankAccountDto>(`/banking-treasury-and-bank-reconciliation/company-accounts/${id}?companyId=${companyId}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getBeneficiaryAccounts: async (companyId: number, beneficiaryType?: string): Promise<BeneficiaryBankAccountDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (beneficiaryType) q.set('beneficiaryType', beneficiaryType);
      return request<BeneficiaryBankAccountDto[]>(`/banking-treasury-and-bank-reconciliation/beneficiary-accounts?${q.toString()}`);
    },

    createBeneficiaryAccount: async (companyId: number, payload: UpsertBeneficiaryBankAccountDto): Promise<BeneficiaryBankAccountDto> => {
      return request<BeneficiaryBankAccountDto>(`/banking-treasury-and-bank-reconciliation/beneficiary-accounts?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTreasuryMovements: async (companyId: number, bankAccountId?: number, year?: number, month?: number): Promise<TreasuryMovementDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (bankAccountId) q.set('bankAccountId', String(bankAccountId));
      if (year) q.set('year', String(year));
      if (month) q.set('month', String(month));
      return request<TreasuryMovementDto[]>(`/banking-treasury-and-bank-reconciliation/treasury-movements?${q.toString()}`);
    },

    registerTreasuryMovement: async (companyId: number, payload: RegisterTreasuryMovementDto, user?: string): Promise<TreasuryMovementDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<TreasuryMovementDto>(`/banking-treasury-and-bank-reconciliation/treasury-movements?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTransfers: async (companyId: number): Promise<InterbankTransferDto[]> => {
      return request<InterbankTransferDto[]>(`/banking-treasury-and-bank-reconciliation/transfers?companyId=${companyId}`);
    },

    executeTransfer: async (companyId: number, payload: ExecuteInterbankTransferDto, user?: string): Promise<InterbankTransferDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<InterbankTransferDto>(`/banking-treasury-and-bank-reconciliation/transfers?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getReconciliationPeriods: async (companyId: number, bankAccountId?: number, year?: number): Promise<BankReconciliationPeriodDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (bankAccountId) q.set('bankAccountId', String(bankAccountId));
      if (year) q.set('year', String(year));
      return request<BankReconciliationPeriodDto[]>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods?${q.toString()}`);
    },

    openReconciliationPeriod: async (companyId: number, payload: OpenBankReconciliationPeriodDto, user?: string): Promise<BankReconciliationPeriodDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<BankReconciliationPeriodDto>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods/open?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    closeReconciliationPeriod: async (companyId: number, payload: CloseBankReconciliationPeriodDto, user?: string): Promise<BankReconciliationPeriodDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<BankReconciliationPeriodDto>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods/close?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reopenReconciliationPeriod: async (id: number, companyId: number, user?: string): Promise<BankReconciliationPeriodDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<BankReconciliationPeriodDto>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods/${id}/reopen?${q.toString()}`, {
        method: 'POST',
      });
    },

    getStatementItems: async (id: number, companyId: number): Promise<BankStatementImportItemDto[]> => {
      return request<BankStatementImportItemDto[]>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods/${id}/statements?companyId=${companyId}`);
    },

    importBankStatement: async (companyId: number, payload: ImportBankStatementRequestDto, user?: string): Promise<{ importedCount: number }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ importedCount: number }>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods/import-statement?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    executeAutoReconciliation: async (id: number, companyId: number, user?: string): Promise<AutoReconciliationExecutionResultDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<AutoReconciliationExecutionResultDto>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods/${id}/auto-reconcile?${q.toString()}`, {
        method: 'POST',
      });
    },

    manualMatch: async (companyId: number, payload: { periodId: number; statementItemId: number; treasuryMovementId: number; notes?: string }, user?: string): Promise<{ matched: boolean }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ matched: boolean }>(`/banking-treasury-and-bank-reconciliation/reconciliation-periods/manual-match?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
