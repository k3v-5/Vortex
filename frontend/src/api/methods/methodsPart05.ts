// Vortex ERP - API methodsPart05
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AutoMatchResult, BankReconciliationDashboardSummary, BankReconciliationRecordItem, BankStatementItem, CashFlowForecastProjection, CloseReconciliationPayload, CommercialAgreementDto, CommercialPricingDashboardSummaryDto, CommercialQuotationInputPayload, CreateBankReconciliationRecordPayload, CreateBankStatementItemPayload, CreateCashFlowForecastItemPayload, CreateCommercialAgreementPayload, CreateFixedAssetRequest, CreatePayrollPeriodPayload, CreateRouteRateItemPayload, CreateTireAssetRequest, CreateVehicleInsurancePolicyRequest, FixedAssetAndTireDashboardSummaryDto, FixedAssetDepreciationDto, FixedAssetDto, FreightQuotationResultDto, GenerateDepreciationRequest, InspectTireRequest, ManualMatchPayload, MountTireRequest, PayrollPeriodSummaryDto, RetreadTireRequest, RouteRateItemDto, TireAssetDto, TireInspectionDto, TireRetreadLogDto, VehicleInsurancePolicyDto } from '../../types/modular-engine';

export const methodsPart05 = {
getBankStatementItems: async (companyId?: number, bankAccountId?: number, status?: string): Promise<BankStatementItem[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (bankAccountId) params.append('bankAccountId', bankAccountId.toString());
    if (status) params.append('status', status);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<BankStatementItem[]>(`/bank-reconciliation/statements${q}`);
  },

createBankStatementItem: async (payload: CreateBankStatementItemPayload, companyId?: number): Promise<BankStatementItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BankStatementItem>(`/bank-reconciliation/statements${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getBankReconciliationRecords: async (companyId?: number, year?: number): Promise<BankReconciliationRecordItem[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (year) params.append('year', year.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<BankReconciliationRecordItem[]>(`/bank-reconciliation/records${q}`);
  },

getBankReconciliationRecordById: async (id: number, companyId?: number): Promise<BankReconciliationRecordItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BankReconciliationRecordItem>(`/bank-reconciliation/records/${id}${q}`);
  },

createBankReconciliationRecord: async (payload: CreateBankReconciliationRecordPayload, companyId?: number): Promise<BankReconciliationRecordItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BankReconciliationRecordItem>(`/bank-reconciliation/records${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

executeAutoMatch: async (id: number, companyId?: number): Promise<AutoMatchResult> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AutoMatchResult>(`/bank-reconciliation/records/${id}/auto-match${q}`, {
      method: 'POST',
    });
  },

executeManualMatch: async (id: number, payload: ManualMatchPayload, companyId?: number): Promise<any> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<any>(`/bank-reconciliation/records/${id}/manual-match${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

closeBankReconciliation: async (id: number, payload: CloseReconciliationPayload, companyId?: number): Promise<BankReconciliationRecordItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BankReconciliationRecordItem>(`/bank-reconciliation/records/${id}/close${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCashFlowProjection: async (companyId?: number): Promise<CashFlowForecastProjection> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CashFlowForecastProjection>(`/bank-reconciliation/cash-flow/forecast${q}`);
  },

createCashFlowForecastItem: async (payload: CreateCashFlowForecastItemPayload, companyId?: number): Promise<any> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<any>(`/bank-reconciliation/cash-flow/forecast${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getBankReconciliationDashboardSummary: async (companyId?: number): Promise<BankReconciliationDashboardSummary> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BankReconciliationDashboardSummary>(`/bank-reconciliation/dashboard-summary${q}`);
  },

getFixedAssets: async (companyId?: number, assetType?: string): Promise<FixedAssetDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (assetType) q.set('assetType', assetType);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<FixedAssetDto[]>(`/fixed-assets-and-tires/assets${query}`);
  },

getFixedAssetById: async (id: number): Promise<FixedAssetDto> => {
    return request<FixedAssetDto>(`/fixed-assets-and-tires/assets/${id}`);
  },

createFixedAsset: async (payload: CreateFixedAssetRequest): Promise<FixedAssetDto> => {
    return request<FixedAssetDto>('/fixed-assets-and-tires/assets', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

depreciateFixedAsset: async (id: number, payload: GenerateDepreciationRequest): Promise<FixedAssetDepreciationDto> => {
    return request<FixedAssetDepreciationDto>(`/fixed-assets-and-tires/assets/${id}/depreciate`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTireAssets: async (companyId?: number, conditionStatus?: string): Promise<TireAssetDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (conditionStatus) q.set('conditionStatus', conditionStatus);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TireAssetDto[]>(`/fixed-assets-and-tires/tires${query}`);
  },

getTireAssetById: async (id: number): Promise<TireAssetDto> => {
    return request<TireAssetDto>(`/fixed-assets-and-tires/tires/${id}`);
  },

createTireAsset: async (payload: CreateTireAssetRequest): Promise<TireAssetDto> => {
    return request<TireAssetDto>('/fixed-assets-and-tires/tires', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

inspectTireAsset: async (id: number, payload: InspectTireRequest): Promise<TireInspectionDto> => {
    return request<TireInspectionDto>(`/fixed-assets-and-tires/tires/${id}/inspect`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

mountTireAsset: async (id: number, payload: MountTireRequest): Promise<TireAssetDto> => {
    return request<TireAssetDto>(`/fixed-assets-and-tires/tires/${id}/mount`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

retreadTireAsset: async (id: number, payload: RetreadTireRequest): Promise<TireRetreadLogDto> => {
    return request<TireRetreadLogDto>(`/fixed-assets-and-tires/tires/${id}/retread`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getVehicleInsurancePolicies: async (companyId?: number): Promise<VehicleInsurancePolicyDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VehicleInsurancePolicyDto[]>(`/fixed-assets-and-tires/insurance-policies${q}`);
  },

createVehicleInsurancePolicy: async (payload: CreateVehicleInsurancePolicyRequest): Promise<VehicleInsurancePolicyDto> => {
    return request<VehicleInsurancePolicyDto>('/fixed-assets-and-tires/insurance-policies', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFixedAssetAndTireDashboardSummary: async (companyId?: number): Promise<FixedAssetAndTireDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FixedAssetAndTireDashboardSummaryDto>(`/fixed-assets-and-tires/dashboard-summary${q}`);
  },

getCommercialAgreements: async (companyId?: number): Promise<CommercialAgreementDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CommercialAgreementDto[]>(`/commercial-pricing/agreements${q}`);
  },

getCommercialAgreementById: async (id: number, companyId?: number): Promise<CommercialAgreementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CommercialAgreementDto>(`/commercial-pricing/agreements/${id}${q}`);
  },

createCommercialAgreement: async (payload: CreateCommercialAgreementPayload, companyId?: number): Promise<CommercialAgreementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CommercialAgreementDto>(`/commercial-pricing/agreements${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getRouteRates: async (params?: { companyId?: number; agreementId?: number }): Promise<RouteRateItemDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.agreementId) q.set('agreementId', String(params.agreementId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<RouteRateItemDto[]>(`/commercial-pricing/routes${query}`);
  },

createRouteRate: async (payload: CreateRouteRateItemPayload, companyId?: number): Promise<RouteRateItemDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<RouteRateItemDto>(`/commercial-pricing/routes${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

calculateFreightQuote: async (payload: CommercialQuotationInputPayload, companyId?: number): Promise<FreightQuotationResultDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FreightQuotationResultDto>(`/commercial-pricing/quote${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeRouteRate: async (id: number, notes?: string, companyId?: number): Promise<RouteRateItemDto> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (notes) q.set('notes', notes);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<RouteRateItemDto>(`/commercial-pricing/routes/${id}/authorize${query}`, {
      method: 'POST',
    });
  },

getCommercialPricingDashboardSummary: async (companyId?: number): Promise<CommercialPricingDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CommercialPricingDashboardSummaryDto>(`/commercial-pricing/dashboard-summary${q}`);
  },

getPayrollPeriods: async (companyId?: number, year?: number): Promise<PayrollPeriodSummaryDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (year) q.set('year', String(year));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PayrollPeriodSummaryDto[]>(`/payroll-execution/periods${query}`);
  },

createPayrollPeriod: async (payload: CreatePayrollPeriodPayload): Promise<number> => {
    return request<number>('/payroll-execution/periods', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

closePayrollPeriod: async (id: number): Promise<boolean> => {
    return request<boolean>(`/payroll-execution/periods/${id}/close`, {
      method: 'POST',
    });
  },
};
