// Vortex ERP - API domainsPart34
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart34 = {
financialStatements: {
    getKpis: async (params?: { companyId?: number; year?: number; month?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.year) q.set('year', String(params.year));
      if (params?.month) q.set('month', String(params.month));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FinancialStatementKpisDto>(
        `/financial-statements/kpis${query}`
      );
    },
    getConfigurations: async (params?: { companyId?: number; statementType?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.statementType) q.set('statementType', params.statementType);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FinancialStatementConfigurationDto[]>(
        `/financial-statements/configurations${query}`
      );
    },
    getConfigurationById: async (id: number) => {
      return request<import('../../types/modular-engine').FinancialStatementConfigurationDto>(
        `/financial-statements/configurations/${id}`
      );
    },
    createConfiguration: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FinancialStatementConfigurationDto>(
        `/financial-statements/configurations${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    updateConfiguration: async (id: number, payload: any) => {
      return request<import('../../types/modular-engine').FinancialStatementConfigurationDto>(
        `/financial-statements/configurations/${id}`,
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    deleteConfiguration: async (id: number) => {
      return request<{ success: boolean }>(
        `/financial-statements/configurations/${id}`,
        {
          method: 'DELETE',
        }
      );
    },
    addSection: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FinancialStatementSectionReportDto>(
        `/financial-statements/sections${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    mapAccount: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<any>(
        `/financial-statements/account-mappings${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    removeAccountMapping: async (mappingId: number) => {
      return request<{ success: boolean }>(
        `/financial-statements/account-mappings/${mappingId}`,
        {
          method: 'DELETE',
        }
      );
    },
    generateIncomeStatementReport: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FinancialStatementReportResultDto>(
        `/financial-statements/income-statement/report${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    generateBalanceSheetReport: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FinancialStatementReportResultDto>(
        `/financial-statements/balance-sheet/report${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    generateTrialBalanceReport: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TrialBalanceReportResultDto>(
        `/financial-statements/trial-balance/report${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getPeriods: async (params?: { companyId?: number; fiscalYear?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.fiscalYear) q.set('fiscalYear', String(params.fiscalYear));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').AccountingPeriodControlDto[]>(
        `/financial-statements/periods${query}`
      );
    },
    closePeriod: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AccountingPeriodControlDto>(
        `/financial-statements/periods/close${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getParameters: async (params?: { companyId?: number; grouping?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.grouping) q.set('grouping', params.grouping);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CompanyAccountingParameterDto[]>(
        `/financial-statements/parameters${query}`
      );
    },
    updateParameter: async (id: number, payload: any) => {
      return request<import('../../types/modular-engine').CompanyAccountingParameterDto>(
        `/financial-statements/parameters/${id}`,
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    getAuxiliaryLedger: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AccountingAuxiliaryLedgerResultDto>(
        `/financial-statements/auxiliary-ledger${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    transferMovement: async (payload: any, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean }>(
        `/financial-statements/auxiliary-ledger/transfer${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
  },
};
