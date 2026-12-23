// Vortex ERP - API domainsPart65
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart65 = {
costAccounting: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CostAccountingKpiDto>(`/cost-accounting/kpis${q}`);
    },
    getCostCenters: async (companyId?: number, pageNumber = 1, pageSize = 20, status?: string) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      if (status) params.append('status', status);
      return request<{ items: import('../../types/modular-engine').CostCenterDto[]; totalCount: number }>(`/cost-accounting/cost-centers?${params.toString()}`);
    },
    getCostCenterById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CostCenterDto>(`/cost-accounting/cost-centers/${id}${q}`);
    },
    createCostCenter: async (payload: import('../../types/modular-engine').CreateCostCenterRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CostCenterDto>(`/cost-accounting/cost-centers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateCostCenter: async (id: number, payload: import('../../types/modular-engine').UpdateCostCenterRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CostCenterDto>(`/cost-accounting/cost-centers/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getAnnualBudgets: async (companyId?: number, fiscalYear?: number, pageNumber = 1, pageSize = 20) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (fiscalYear) params.append('fiscalYear', fiscalYear.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').AnnualBudgetDto[]; totalCount: number }>(`/cost-accounting/annual-budgets?${params.toString()}`);
    },
    createAnnualBudget: async (payload: import('../../types/modular-engine').CreateAnnualBudgetRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AnnualBudgetDto>(`/cost-accounting/annual-budgets${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    recordBudgetExecution: async (id: number, executedAmount: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AnnualBudgetDto>(`/cost-accounting/annual-budgets/${id}/execution${q}`, {
        method: 'POST',
        body: JSON.stringify(executedAmount),
      });
    },
    getBudgetGoals: async (companyId?: number, fiscalYear?: number, pageNumber = 1, pageSize = 20) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (fiscalYear) params.append('fiscalYear', fiscalYear.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').BudgetOperationalGoalDto[]; totalCount: number }>(`/cost-accounting/budget-goals?${params.toString()}`);
    },
    createBudgetGoal: async (payload: import('../../types/modular-engine').CreateBudgetGoalRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BudgetOperationalGoalDto>(`/cost-accounting/budget-goals${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getFinancialRatios: async (companyId?: number, fiscalPeriod?: string, pageNumber = 1, pageSize = 20) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (fiscalPeriod) params.append('fiscalPeriod', fiscalPeriod);
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').FinancialRatioAnalysisDto[]; totalCount: number }>(`/cost-accounting/financial-ratios?${params.toString()}`);
    },
    calculateFinancialRatios: async (payload: import('../../types/modular-engine').CalculateFinancialRatiosRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FinancialRatioAnalysisDto>(`/cost-accounting/financial-ratios/calculate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCashFlowForecasts: async (companyId?: number, forecastType?: string, pageNumber = 1, pageSize = 20) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (forecastType) params.append('forecastType', forecastType);
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').CashFlowForecastScheduleDto[]; totalCount: number }>(`/cost-accounting/cash-flow-forecasts?${params.toString()}`);
    },
    createCashFlowForecast: async (payload: import('../../types/modular-engine').CreateCashFlowForecastRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CashFlowForecastScheduleDto>(`/cost-accounting/cash-flow-forecasts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    reconcileCashFlowForecast: async (id: number, payload: import('../../types/modular-engine').ReconcileCashFlowForecastRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CashFlowForecastScheduleDto>(`/cost-accounting/cash-flow-forecasts/${id}/reconcile${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTaxFuelIeps: async (companyId?: number, pageNumber = 1, pageSize = 20) => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      params.append('pageNumber', pageNumber.toString());
      params.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').TaxFuelIepsCostParameterDto[]; totalCount: number }>(`/cost-accounting/tax-fuel-ieps?${params.toString()}`);
    },
    createTaxFuelIeps: async (payload: import('../../types/modular-engine').CreateTaxFuelIepsCostParameterRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TaxFuelIepsCostParameterDto>(`/cost-accounting/tax-fuel-ieps${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
