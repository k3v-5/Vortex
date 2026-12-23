// Vortex ERP - API domainsPart23
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AccountingAnnualBudgetDto, AccountingBudgetAndXmlLedgerSummaryDto, AccountingPeriodBalanceRecordDto, CompanyAccountingParameterRecordDto, CreateAccountingAnnualBudgetDto, CreateEmployerContributionMappingDto, CreateOrUpdatePeriodBalanceDto, EmployerContributionAccountMappingDto, ExecutePolicyRegenerationBatchDto, GenerateSatElectronicXmlDto, JournalPolicyRegenerationBatchDto, PagedResult, SatElectronicAccountingXmlSubmissionDto, UpsertCompanyAccountingParameterDto } from '../../types/modular-engine';

export const domainsPart23 = {
accountingBudgetAndXmlLedger: {
    getSummary: async (companyId: number): Promise<AccountingBudgetAndXmlLedgerSummaryDto> => {
      return request<AccountingBudgetAndXmlLedgerSummaryDto>(`/accounting-budget-and-xml-ledger/summary?companyId=${companyId}`);
    },

    getAnnualBudgets: async (companyId: number, page: number = 1, pageSize: number = 50, fiscalYear?: number, search?: string): Promise<PagedResult<AccountingAnnualBudgetDto>> => {
      const q = new URLSearchParams({ companyId: String(companyId), page: String(page), pageSize: String(pageSize) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      if (search) q.set('search', search);
      return request<PagedResult<AccountingAnnualBudgetDto>>(`/accounting-budget-and-xml-ledger/annual-budgets?${q.toString()}`);
    },

    createAnnualBudget: async (payload: CreateAccountingAnnualBudgetDto): Promise<AccountingAnnualBudgetDto> => {
      return request<AccountingAnnualBudgetDto>('/accounting-budget-and-xml-ledger/annual-budgets', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPeriodBalances: async (companyId: number, page: number = 1, pageSize: number = 50, fiscalYear?: number, fiscalMonth?: number): Promise<PagedResult<AccountingPeriodBalanceRecordDto>> => {
      const q = new URLSearchParams({ companyId: String(companyId), page: String(page), pageSize: String(pageSize) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      if (fiscalMonth) q.set('fiscalMonth', String(fiscalMonth));
      return request<PagedResult<AccountingPeriodBalanceRecordDto>>(`/accounting-budget-and-xml-ledger/period-balances?${q.toString()}`);
    },

    upsertPeriodBalance: async (payload: CreateOrUpdatePeriodBalanceDto): Promise<AccountingPeriodBalanceRecordDto> => {
      return request<AccountingPeriodBalanceRecordDto>('/accounting-budget-and-xml-ledger/period-balances', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAccountingParameters: async (companyId: number, page: number = 1, pageSize: number = 50): Promise<PagedResult<CompanyAccountingParameterRecordDto>> => {
      return request<PagedResult<CompanyAccountingParameterRecordDto>>(`/accounting-budget-and-xml-ledger/parameters?companyId=${companyId}&page=${page}&pageSize=${pageSize}`);
    },

    upsertAccountingParameter: async (payload: UpsertCompanyAccountingParameterDto): Promise<CompanyAccountingParameterRecordDto> => {
      return request<CompanyAccountingParameterRecordDto>('/accounting-budget-and-xml-ledger/parameters', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getContributionMappings: async (companyId: number, page: number = 1, pageSize: number = 50): Promise<PagedResult<EmployerContributionAccountMappingDto>> => {
      return request<PagedResult<EmployerContributionAccountMappingDto>>(`/accounting-budget-and-xml-ledger/contribution-mappings?companyId=${companyId}&page=${page}&pageSize=${pageSize}`);
    },

    createContributionMapping: async (payload: CreateEmployerContributionMappingDto): Promise<EmployerContributionAccountMappingDto> => {
      return request<EmployerContributionAccountMappingDto>('/accounting-budget-and-xml-ledger/contribution-mappings', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSatXmlSubmissions: async (companyId: number, page: number = 1, pageSize: number = 50, documentType?: string): Promise<PagedResult<SatElectronicAccountingXmlSubmissionDto>> => {
      const q = new URLSearchParams({ companyId: String(companyId), page: String(page), pageSize: String(pageSize) });
      if (documentType) q.set('documentType', documentType);
      return request<PagedResult<SatElectronicAccountingXmlSubmissionDto>>(`/accounting-budget-and-xml-ledger/sat-xml-submissions?${q.toString()}`);
    },

    generateSatXmlSubmission: async (payload: GenerateSatElectronicXmlDto): Promise<SatElectronicAccountingXmlSubmissionDto> => {
      return request<SatElectronicAccountingXmlSubmissionDto>('/accounting-budget-and-xml-ledger/sat-xml-submissions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getRegenerationBatches: async (companyId: number, page: number = 1, pageSize: number = 50, operationType?: string): Promise<PagedResult<JournalPolicyRegenerationBatchDto>> => {
      const q = new URLSearchParams({ companyId: String(companyId), page: String(page), pageSize: String(pageSize) });
      if (operationType) q.set('operationType', operationType);
      return request<PagedResult<JournalPolicyRegenerationBatchDto>>(`/accounting-budget-and-xml-ledger/regeneration-batches?${q.toString()}`);
    },

    executePolicyRegenerationBatch: async (payload: ExecutePolicyRegenerationBatchDto): Promise<JournalPolicyRegenerationBatchDto> => {
      return request<JournalPolicyRegenerationBatchDto>('/accounting-budget-and-xml-ledger/regeneration-batches', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
