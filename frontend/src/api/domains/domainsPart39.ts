// Vortex ERP - API domainsPart39
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart39 = {
operatorCompensation: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorCompensationDashboardKpis>(
        `/operator-compensation/kpis${q}`
      );
    },
    getCategories: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorWageCategoryDto[]>(
        `/operator-compensation/categories${q}`
      );
    },
    createCategory: async (payload: import('../../types/modular-engine').CreateWageCategoryPayload) => {
      return request<import('../../types/modular-engine').OperatorWageCategoryDto>(
        '/operator-compensation/categories',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getWageScales: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorWageScaleDto[]>(
        `/operator-compensation/wage-scales${q}`
      );
    },
    createWageScale: async (payload: import('../../types/modular-engine').CreateWageScalePayload) => {
      return request<import('../../types/modular-engine').OperatorWageScaleDto>(
        '/operator-compensation/wage-scales',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getMatrixRules: async (params?: { companyId?: number; wageScaleId?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.wageScaleId) q.set('wageScaleId', String(params.wageScaleId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperatorWageMatrixRuleDto[]>(
        `/operator-compensation/matrix-rules${query}`
      );
    },
    createMatrixRule: async (payload: import('../../types/modular-engine').CreateMatrixRulePayload) => {
      return request<import('../../types/modular-engine').OperatorWageMatrixRuleDto>(
        '/operator-compensation/matrix-rules',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getAgreements: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorAgreementCompensationRuleDto[]>(
        `/operator-compensation/agreements${q}`
      );
    },
    createAgreement: async (payload: import('../../types/modular-engine').CreateAgreementCompensationRulePayload) => {
      return request<import('../../types/modular-engine').OperatorAgreementCompensationRuleDto>(
        '/operator-compensation/agreements',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getBaseConfigs: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorBaseSalaryConfigurationDto[]>(
        `/operator-compensation/base-configs${q}`
      );
    },
    updateBaseConfig: async (payload: import('../../types/modular-engine').UpdateBaseSalaryConfigPayload) => {
      return request<import('../../types/modular-engine').OperatorBaseSalaryConfigurationDto>(
        '/operator-compensation/base-configs',
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    getSuaMovements: async (params?: { companyId?: number; status?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperatorSuaAffiliationMovementDto[]>(
        `/operator-compensation/sua-movements${query}`
      );
    },
    registerSuaMovement: async (payload: import('../../types/modular-engine').RegisterSuaMovementPayload) => {
      return request<import('../../types/modular-engine').OperatorSuaAffiliationMovementDto>(
        '/operator-compensation/sua-movements',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    exportSuaBatch: async (companyId: number, movementIds: number[]) => {
      return request<string>(
        `/operator-compensation/sua-movements/export-batch?companyId=${companyId}`,
        {
          method: 'POST',
          body: JSON.stringify(movementIds),
        }
      );
    },
    getDebts: async (params?: { companyId?: number; employeeId?: number; status?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.employeeId) q.set('employeeId', String(params.employeeId));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperatorDebtBalanceDto[]>(
        `/operator-compensation/debts${query}`
      );
    },
    registerDebt: async (payload: import('../../types/modular-engine').RegisterOperatorDebtPayload) => {
      return request<import('../../types/modular-engine').OperatorDebtBalanceDto>(
        '/operator-compensation/debts',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    applyDebtPayment: async (payload: import('../../types/modular-engine').ApplyDebtPaymentPayload) => {
      return request<import('../../types/modular-engine').OperatorDebtBalanceDto>(
        '/operator-compensation/debts/payment',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    calculateTripPay: async (payload: import('../../types/modular-engine').CalculateOperatorTripPayPayload) => {
      return request<import('../../types/modular-engine').TripCompensationResultDto>(
        '/operator-compensation/calculate-trip-pay',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
  },
};
