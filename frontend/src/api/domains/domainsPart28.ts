// Vortex ERP - API domainsPart28
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuthorizeBatchRequest, CalculateCadetPayrollRequest, CalculateCargoLashingPayrollRequest, CargoLashingPeriodDto, CargoLashingReceiptDto, CargoLashingTariffDto, CorporateBenefitPackageDto, CreateCargoLashingPeriodRequest, CreateExtraordinaryReceiptRequest, CreateOperatorSchoolPeriodRequest, ExtraordinaryReceiptDto, FleetGroupDeductionDto, OperatorSchoolPeriodDto, OperatorSchoolReceiptDto, OperatorSchoolTariffDto, SpecializedBonusRuleDto, SpecializedOperationsKpiSummaryDto, UpsertBenefitPackageRequest, UpsertCargoLashingTariffRequest, UpsertFleetGroupDeductionRequest, UpsertOperatorSchoolTariffRequest, UpsertProductivityBonusRequest } from '../../types/modular-engine';

export const domainsPart28 = {
specializedOperationsPayroll: {
    getDashboardSummary: async (companyId: number): Promise<SpecializedOperationsKpiSummaryDto> => {
      return request<SpecializedOperationsKpiSummaryDto>(`/specialized-operations-payroll/dashboard-summary?companyId=${companyId}`);
    },

    getEscuelitaPeriods: async (companyId: number, fiscalYear?: number): Promise<OperatorSchoolPeriodDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      return request<OperatorSchoolPeriodDto[]>(`/specialized-operations-payroll/escuelita/periods?${q.toString()}`);
    },

    createEscuelitaPeriod: async (companyId: number, payload: CreateOperatorSchoolPeriodRequest): Promise<OperatorSchoolPeriodDto> => {
      return request<OperatorSchoolPeriodDto>(`/specialized-operations-payroll/escuelita/periods?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getEscuelitaTariffs: async (companyId: number, fiscalYear?: number): Promise<OperatorSchoolTariffDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      return request<OperatorSchoolTariffDto[]>(`/specialized-operations-payroll/escuelita/tariffs?${q.toString()}`);
    },

    upsertEscuelitaTariff: async (companyId: number, payload: UpsertOperatorSchoolTariffRequest): Promise<OperatorSchoolTariffDto> => {
      return request<OperatorSchoolTariffDto>(`/specialized-operations-payroll/escuelita/tariffs?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getEscuelitaReceipts: async (companyId: number, periodId: number): Promise<OperatorSchoolReceiptDto[]> => {
      return request<OperatorSchoolReceiptDto[]>(`/specialized-operations-payroll/escuelita/periods/${periodId}/receipts?companyId=${companyId}`);
    },

    calculateCadetPayroll: async (companyId: number, payload: CalculateCadetPayrollRequest): Promise<OperatorSchoolReceiptDto> => {
      return request<OperatorSchoolReceiptDto>(`/specialized-operations-payroll/escuelita/calculate-cadet?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeEscuelitaPeriod: async (companyId: number, payload: AuthorizeBatchRequest): Promise<OperatorSchoolPeriodDto> => {
      return request<OperatorSchoolPeriodDto>(`/specialized-operations-payroll/escuelita/authorize-period?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAmarradoresPeriods: async (companyId: number, fiscalYear?: number): Promise<CargoLashingPeriodDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      return request<CargoLashingPeriodDto[]>(`/specialized-operations-payroll/amarradores/periods?${q.toString()}`);
    },

    createAmarradoresPeriod: async (companyId: number, payload: CreateCargoLashingPeriodRequest): Promise<CargoLashingPeriodDto> => {
      return request<CargoLashingPeriodDto>(`/specialized-operations-payroll/amarradores/periods?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAmarradoresTariffs: async (companyId: number, fiscalYear?: number): Promise<CargoLashingTariffDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      return request<CargoLashingTariffDto[]>(`/specialized-operations-payroll/amarradores/tariffs?${q.toString()}`);
    },

    upsertAmarradoresTariff: async (companyId: number, payload: UpsertCargoLashingTariffRequest): Promise<CargoLashingTariffDto> => {
      return request<CargoLashingTariffDto>(`/specialized-operations-payroll/amarradores/tariffs?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAmarradoresReceipts: async (companyId: number, periodId: number): Promise<CargoLashingReceiptDto[]> => {
      return request<CargoLashingReceiptDto[]>(`/specialized-operations-payroll/amarradores/periods/${periodId}/receipts?companyId=${companyId}`);
    },

    calculateLashingPayroll: async (companyId: number, payload: CalculateCargoLashingPayrollRequest): Promise<CargoLashingReceiptDto> => {
      return request<CargoLashingReceiptDto>(`/specialized-operations-payroll/amarradores/calculate-lashing?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeAmarradoresPeriod: async (companyId: number, payload: AuthorizeBatchRequest): Promise<CargoLashingPeriodDto> => {
      return request<CargoLashingPeriodDto>(`/specialized-operations-payroll/amarradores/authorize-period?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getBonuses: async (companyId: number): Promise<SpecializedBonusRuleDto[]> => {
      return request<SpecializedBonusRuleDto[]>(`/specialized-operations-payroll/bonuses?companyId=${companyId}`);
    },

    upsertBonus: async (companyId: number, payload: UpsertProductivityBonusRequest): Promise<SpecializedBonusRuleDto> => {
      return request<SpecializedBonusRuleDto>(`/specialized-operations-payroll/bonuses?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getBenefits: async (companyId: number): Promise<CorporateBenefitPackageDto[]> => {
      return request<CorporateBenefitPackageDto[]>(`/specialized-operations-payroll/benefits?companyId=${companyId}`);
    },

    upsertBenefit: async (companyId: number, payload: UpsertBenefitPackageRequest): Promise<CorporateBenefitPackageDto> => {
      return request<CorporateBenefitPackageDto>(`/specialized-operations-payroll/benefits?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getFleetDeductions: async (companyId: number): Promise<FleetGroupDeductionDto[]> => {
      return request<FleetGroupDeductionDto[]>(`/specialized-operations-payroll/fleet-deductions?companyId=${companyId}`);
    },

    upsertFleetDeduction: async (companyId: number, payload: UpsertFleetGroupDeductionRequest): Promise<FleetGroupDeductionDto> => {
      return request<FleetGroupDeductionDto>(`/specialized-operations-payroll/fleet-deductions?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getExtraordinaryReceipts: async (companyId: number, status?: string): Promise<ExtraordinaryReceiptDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (status) q.set('status', status);
      return request<ExtraordinaryReceiptDto[]>(`/specialized-operations-payroll/extraordinary-receipts?${q.toString()}`);
    },

    createExtraordinaryReceipt: async (companyId: number, payload: CreateExtraordinaryReceiptRequest): Promise<ExtraordinaryReceiptDto> => {
      return request<ExtraordinaryReceiptDto>(`/specialized-operations-payroll/extraordinary-receipts?companyId=${companyId}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeExtraordinaryReceipt: async (companyId: number, id: number, soxSecurityToken?: string): Promise<ExtraordinaryReceiptDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (soxSecurityToken) q.set('soxSecurityToken', soxSecurityToken);
      return request<ExtraordinaryReceiptDto>(`/specialized-operations-payroll/extraordinary-receipts/${id}/authorize?${q.toString()}`, {
        method: 'POST',
      });
    },
  },
};
