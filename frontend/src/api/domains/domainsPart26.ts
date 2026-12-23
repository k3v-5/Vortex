// Vortex ERP - API domainsPart26
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AdjustPtuRecordRequest, AdjustYearEndBonusRecordRequest, CalculatePtuBatchRequest, CalculateYearEndBonusRequest, CreatePayrollProvisionRuleRequest, DisbursePtuBatchRequest, DisburseYearEndBonusBatchRequest, EmployeeCourtOrderedAlimonyDto, EmployeeFonacotCreditDto, FonacotLayoutBatchImportDto, ImportFonacotLayoutBatchRequest, PayrollLaborLiabilityProvisionRuleDto, PtuProfitSharingCalculationDto, RegisterCourtOrderedAlimonyRequest, RegisterFonacotCreditRequest, SpecializedPayrollKpiSummaryDto, StatePayrollTaxRateConfigurationDto, UpdateCourtOrderedAlimonyStatusRequest, UpsertStatePayrollTaxRateRequest, YearEndBonusCalculationDto } from '../../types/modular-engine';

export const domainsPart26 = {
specializedPayroll: {
    getDashboardSummary: async (companyId: number): Promise<SpecializedPayrollKpiSummaryDto> => {
      return request<SpecializedPayrollKpiSummaryDto>(`/specialized-payroll/dashboard-summary?companyId=${companyId}`);
    },

    getYearEndBonusRecords: async (companyId: number, fiscalYear?: number): Promise<YearEndBonusCalculationDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      return request<YearEndBonusCalculationDto[]>(`/specialized-payroll/year-end-bonus?${q.toString()}`);
    },

    calculateYearEndBonusBatch: async (companyId: number, payload: CalculateYearEndBonusRequest, user?: string): Promise<YearEndBonusCalculationDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<YearEndBonusCalculationDto[]>(`/specialized-payroll/year-end-bonus/calculate?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    adjustYearEndBonusRecord: async (companyId: number, payload: AdjustYearEndBonusRecordRequest, user?: string): Promise<YearEndBonusCalculationDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<YearEndBonusCalculationDto>(`/specialized-payroll/year-end-bonus/adjust?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    disburseYearEndBonusBatch: async (companyId: number, payload: DisburseYearEndBonusBatchRequest, user?: string): Promise<{ disbursedCount: number }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ disbursedCount: number }>(`/specialized-payroll/year-end-bonus/disburse?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPtuRecords: async (companyId: number, fiscalYear?: number): Promise<PtuProfitSharingCalculationDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      return request<PtuProfitSharingCalculationDto[]>(`/specialized-payroll/ptu?${q.toString()}`);
    },

    calculatePtuBatch: async (companyId: number, payload: CalculatePtuBatchRequest, user?: string): Promise<PtuProfitSharingCalculationDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<PtuProfitSharingCalculationDto[]>(`/specialized-payroll/ptu/calculate?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    adjustPtuRecord: async (companyId: number, payload: AdjustPtuRecordRequest, user?: string): Promise<PtuProfitSharingCalculationDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<PtuProfitSharingCalculationDto>(`/specialized-payroll/ptu/adjust?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    disbursePtuBatch: async (companyId: number, payload: DisbursePtuBatchRequest, user?: string): Promise<{ disbursedCount: number }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ disbursedCount: number }>(`/specialized-payroll/ptu/disburse?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getCourtOrderedAlimonies: async (companyId: number): Promise<EmployeeCourtOrderedAlimonyDto[]> => {
      return request<EmployeeCourtOrderedAlimonyDto[]>(`/specialized-payroll/alimony?companyId=${companyId}`);
    },

    registerCourtOrderedAlimony: async (companyId: number, payload: RegisterCourtOrderedAlimonyRequest, user?: string): Promise<EmployeeCourtOrderedAlimonyDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<EmployeeCourtOrderedAlimonyDto>(`/specialized-payroll/alimony?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateCourtOrderedAlimonyStatus: async (companyId: number, payload: UpdateCourtOrderedAlimonyStatusRequest, user?: string): Promise<EmployeeCourtOrderedAlimonyDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<EmployeeCourtOrderedAlimonyDto>(`/specialized-payroll/alimony/status?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getFonacotCredits: async (companyId: number): Promise<EmployeeFonacotCreditDto[]> => {
      return request<EmployeeFonacotCreditDto[]>(`/specialized-payroll/fonacot/credits?companyId=${companyId}`);
    },

    registerFonacotCredit: async (companyId: number, payload: RegisterFonacotCreditRequest, user?: string): Promise<EmployeeFonacotCreditDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<EmployeeFonacotCreditDto>(`/specialized-payroll/fonacot/credits?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getFonacotLayoutImports: async (companyId: number): Promise<FonacotLayoutBatchImportDto[]> => {
      return request<FonacotLayoutBatchImportDto[]>(`/specialized-payroll/fonacot/layouts?companyId=${companyId}`);
    },

    importFonacotLayoutBatch: async (companyId: number, payload: ImportFonacotLayoutBatchRequest, user?: string): Promise<FonacotLayoutBatchImportDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<FonacotLayoutBatchImportDto>(`/specialized-payroll/fonacot/layouts/import?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPayrollProvisionRules: async (companyId: number): Promise<PayrollLaborLiabilityProvisionRuleDto[]> => {
      return request<PayrollLaborLiabilityProvisionRuleDto[]>(`/specialized-payroll/provisions?companyId=${companyId}`);
    },

    createPayrollProvisionRule: async (companyId: number, payload: CreatePayrollProvisionRuleRequest, user?: string): Promise<PayrollLaborLiabilityProvisionRuleDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<PayrollLaborLiabilityProvisionRuleDto>(`/specialized-payroll/provisions?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getStateTaxRates: async (companyId: number): Promise<StatePayrollTaxRateConfigurationDto[]> => {
      return request<StatePayrollTaxRateConfigurationDto[]>(`/specialized-payroll/state-taxes?companyId=${companyId}`);
    },

    upsertStateTaxRate: async (companyId: number, payload: UpsertStatePayrollTaxRateRequest, user?: string): Promise<StatePayrollTaxRateConfigurationDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<StatePayrollTaxRateConfigurationDto>(`/specialized-payroll/state-taxes?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
