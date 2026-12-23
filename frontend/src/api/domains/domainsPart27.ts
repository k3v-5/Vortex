// Vortex ERP - API domainsPart27
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApplyBimonthlySbcRequest, BimonthlyVariableSbcDto, CalculateBimonthlyVariabilityRequest, CanacarTariffDto, GenerateSuaMovementBatchRequest, PayrollFiscalKpiSummaryDto, SalaryCalculationBreakdownDto, SalaryCalculatorRequest, SeniorityFactorDto, SocialSecurityRateDto, StatutoryReferenceDto, SuaBatchExportResultDto, SuaMovementDto, TaxWithholdingBracketDto, UpdateSocialSecurityRateRequest, UpsertStatutoryReferenceRequest, UpsertTaxBracketRequest } from '../../types/modular-engine';

export const domainsPart27 = {
payrollFiscal: {
    getDashboardSummary: async (companyId: number): Promise<PayrollFiscalKpiSummaryDto> => {
      return request<PayrollFiscalKpiSummaryDto>(`/payroll-fiscal/dashboard-summary?companyId=${companyId}`);
    },

    getTaxBrackets: async (companyId: number, fiscalYear: number = 2026, bracketType?: string, periodicity?: string): Promise<TaxWithholdingBracketDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId), fiscalYear: String(fiscalYear) });
      if (bracketType) q.set('bracketType', bracketType);
      if (periodicity) q.set('periodicity', periodicity);
      return request<TaxWithholdingBracketDto[]>(`/payroll-fiscal/tax-brackets?${q.toString()}`);
    },

    upsertTaxBracket: async (companyId: number, payload: UpsertTaxBracketRequest, user?: string): Promise<TaxWithholdingBracketDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<TaxWithholdingBracketDto>(`/payroll-fiscal/tax-brackets?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSocialSecurityRates: async (companyId: number, fiscalYear: number = 2026): Promise<SocialSecurityRateDto[]> => {
      return request<SocialSecurityRateDto[]>(`/payroll-fiscal/imss-rates?companyId=${companyId}&fiscalYear=${fiscalYear}`);
    },

    updateSocialSecurityRate: async (companyId: number, rateId: number, payload: UpdateSocialSecurityRateRequest, user?: string): Promise<SocialSecurityRateDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<SocialSecurityRateDto>(`/payroll-fiscal/imss-rates/${rateId}?${q.toString()}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getCanacarTariffs: async (companyId: number, fiscalYear: number = 2026): Promise<CanacarTariffDto[]> => {
      return request<CanacarTariffDto[]>(`/payroll-fiscal/canacar-tariffs?companyId=${companyId}&fiscalYear=${fiscalYear}`);
    },

    getStatutoryReferences: async (companyId: number, fiscalYear: number = 2026): Promise<StatutoryReferenceDto[]> => {
      return request<StatutoryReferenceDto[]>(`/payroll-fiscal/statutory-references?companyId=${companyId}&fiscalYear=${fiscalYear}`);
    },

    upsertStatutoryReference: async (companyId: number, payload: UpsertStatutoryReferenceRequest, user?: string): Promise<StatutoryReferenceDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<StatutoryReferenceDto>(`/payroll-fiscal/statutory-references?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSeniorityFactors: async (companyId: number, fiscalYear: number = 2026): Promise<SeniorityFactorDto[]> => {
      return request<SeniorityFactorDto[]>(`/payroll-fiscal/seniority-factors?companyId=${companyId}&fiscalYear=${fiscalYear}`);
    },

    getBimonthlyVariability: async (companyId: number, fiscalYear: number = 2026, bimesterNumber?: number): Promise<BimonthlyVariableSbcDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId), fiscalYear: String(fiscalYear) });
      if (bimesterNumber) q.set('bimesterNumber', String(bimesterNumber));
      return request<BimonthlyVariableSbcDto[]>(`/payroll-fiscal/bimonthly-variability?${q.toString()}`);
    },

    calculateBimonthlyVariability: async (companyId: number, payload: CalculateBimonthlyVariabilityRequest, user?: string): Promise<BimonthlyVariableSbcDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<BimonthlyVariableSbcDto[]>(`/payroll-fiscal/bimonthly-variability/calculate?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    applyBimonthlySbc: async (companyId: number, payload: ApplyBimonthlySbcRequest, user?: string): Promise<{ appliedCount: number }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ appliedCount: number }>(`/payroll-fiscal/bimonthly-variability/apply?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSuaMovements: async (companyId: number, movementTypeCode?: string, exportStatus?: string): Promise<SuaMovementDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (movementTypeCode) q.set('movementTypeCode', movementTypeCode);
      if (exportStatus) q.set('exportStatus', exportStatus);
      return request<SuaMovementDto[]>(`/payroll-fiscal/sua-movements?${q.toString()}`);
    },

    generateSuaBatch: async (companyId: number, payload: GenerateSuaMovementBatchRequest, user?: string): Promise<SuaBatchExportResultDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<SuaBatchExportResultDto>(`/payroll-fiscal/sua-movements/generate-batch?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    calculateSalaryTaxes: async (payload: SalaryCalculatorRequest): Promise<SalaryCalculationBreakdownDto> => {
      return request<SalaryCalculationBreakdownDto>('/payroll-fiscal/salary-calculator', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    seedDefaultTables: async (companyId: number, fiscalYear: number = 2026): Promise<TaxWithholdingBracketDto[]> => {
      return request<TaxWithholdingBracketDto[]>(`/payroll-fiscal/seed-default-tables?companyId=${companyId}&fiscalYear=${fiscalYear}`, {
        method: 'POST',
      });
    },
  },
};
