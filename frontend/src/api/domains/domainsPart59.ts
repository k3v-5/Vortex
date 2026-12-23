// Vortex ERP - API domainsPart59
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart59 = {
payrollRuns: {
    getKpiSummary: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollRunKpiSummaryDto>(`/payroll-runs/kpi-summary${q}`);
    },
    getPayrollRuns: async (companyId?: number, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').PayrollRunHeaderDto>>(`/payroll-runs/headers?${q.toString()}`);
    },
    createPayrollRun: async (payload: import('../../types/modular-engine').CreatePayrollRunPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollRunHeaderDto>(`/payroll-runs/headers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    calculatePayrollRun: async (payload: import('../../types/modular-engine').CalculatePayrollRunPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollRunHeaderDto>(`/payroll-runs/headers/${payload.runHeaderId}/calculate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizePayrollRun: async (payload: import('../../types/modular-engine').AuthorizePayrollRunPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollRunHeaderDto>(`/payroll-runs/headers/${payload.runHeaderId}/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    dispersePayrollRun: async (payload: import('../../types/modular-engine').DispersePayrollRunPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollRunHeaderDto>(`/payroll-runs/headers/${payload.runHeaderId}/disperse${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReceiptsByRun: async (runHeaderId: number, companyId?: number, page = 1, pageSize = 50) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').PayrollRunReceiptDto>>(`/payroll-runs/headers/${runHeaderId}/receipts?${q.toString()}`);
    },
    stampReceiptCfdi: async (receiptId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollRunReceiptDto>(`/payroll-runs/receipts/${receiptId}/stamp${q}`, {
        method: 'POST',
      });
    },
    calculateVariability: async (payload: import('../../types/modular-engine').CalculateVariabilityPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollImssVariabilityRecordDto[]>(`/payroll-runs/variability/calculate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVariabilityRecords: async (fiscalYear: number, biMonth: number, companyId?: number, page = 1, pageSize = 50) => {
      const q = new URLSearchParams({ fiscalYear: fiscalYear.toString(), biMonth: biMonth.toString(), page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').PayrollImssVariabilityRecordDto>>(`/payroll-runs/variability?${q.toString()}`);
    },
    importSuaConfronta: async (payload: import('../../types/modular-engine').ImportSuaConfrontaPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<number>(`/payroll-runs/confronta/import${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getConfrontaRecords: async (fiscalYear: number, month: number, companyId?: number, page = 1, pageSize = 50) => {
      const q = new URLSearchParams({ fiscalYear: fiscalYear.toString(), month: month.toString(), page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').PayrollSuaInfonavitConfrontaDto>>(`/payroll-runs/confronta?${q.toString()}`);
    },
    getStateTaxConfigs: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').StatePayrollTaxConfigDto[]>(`/payroll-runs/state-tax-configs${q}`);
    },
    upsertStateTaxConfig: async (payload: import('../../types/modular-engine').UpsertStateTaxConfigPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').StatePayrollTaxConfigDto>(`/payroll-runs/state-tax-configs${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    generateCrossBorderBatch: async (payload: import('../../types/modular-engine').GenerateCrossBorderBatchPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrossBorderPayrollBatchDto>(`/payroll-runs/cross-border/batches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCrossBorderBatches: async (companyId?: number, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({ page: page.toString(), pageSize: pageSize.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').CrossBorderPayrollBatchDto>>(`/payroll-runs/cross-border/batches?${q.toString()}`);
    },
    getOperatorSalaryBands: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorSalaryBandCategoryDto[]>(`/payroll-runs/operator-bands${q}`);
    },
    upsertOperatorSalaryBand: async (payload: import('../../types/modular-engine').UpsertOperatorSalaryBandPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorSalaryBandCategoryDto>(`/payroll-runs/operator-bands${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCostCenterDistribution: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PayrollCostCenterItemDto[]>(`/payroll-runs/cost-centers/distribution${q}`);
    },
  },
};
