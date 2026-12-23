// Vortex ERP - API methodsPart10
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AccidentSiniestroRecordDto, AddDeductionDto, AddPerceptionDto, AddRouteLegPaymentDto, AuthorizeSettlementDto, CalculateFuelEconomyDto, CargoInsuranceDashboardSummaryDto, ColdChainTripOrderDto, CreateColdChainTripOrderDto, CreateDriverTripSettlementDto, CreatePreCoolingInspectionCertificateDto, CreateReeferUnitAssetDto, CreateVehicleCargoInsurancePolicyDto, DriverRouteLegPaymentDto, DriverSettlementDashboardSummaryDto, DriverSettlementDeductionDto, DriverSettlementFiscalStampDto, DriverSettlementPerceptionDto, DriverTripSettlementDto, IngestReeferTelemetryDto, PagedResult, PreCoolingInspectionCertificateDto, ReeferFuelVoucherAndEfficiencyDto, ReeferTemperatureTelemetryDto, ReeferUnitAssetDto, RegisterReeferFuelVoucherDto, VehicleCargoInsurancePolicyDto } from '../../types/modular-engine';

export const methodsPart10 = {
getReeferUnitAssets: async (companyId?: number, page: number = 1, pageSize: number = 20, search?: string): Promise<PagedResult<ReeferUnitAssetDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    if (search) params.append('search', search);
    return request<PagedResult<ReeferUnitAssetDto>>(`/reefer-cold-chain/assets?${params.toString()}`);
  },

getReeferUnitAssetById: async (id: number, companyId?: number): Promise<ReeferUnitAssetDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ReeferUnitAssetDto>(`/reefer-cold-chain/assets/${id}${q}`);
  },

createReeferUnitAsset: async (payload: CreateReeferUnitAssetDto, companyId?: number): Promise<ReeferUnitAssetDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ReeferUnitAssetDto>(`/reefer-cold-chain/assets${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getColdChainTripOrders: async (companyId?: number, page: number = 1, pageSize: number = 20, status?: string, cargoType?: string): Promise<PagedResult<ColdChainTripOrderDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    if (status) params.append('status', status);
    if (cargoType) params.append('cargoType', cargoType);
    return request<PagedResult<ColdChainTripOrderDto>>(`/reefer-cold-chain/trips?${params.toString()}`);
  },

getColdChainTripOrderById: async (id: number, companyId?: number): Promise<ColdChainTripOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ColdChainTripOrderDto>(`/reefer-cold-chain/trips/${id}${q}`);
  },

createColdChainTripOrder: async (payload: CreateColdChainTripOrderDto, companyId?: number): Promise<ColdChainTripOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ColdChainTripOrderDto>(`/reefer-cold-chain/trips${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

certifyTripPreCooling: async (id: number, companyId?: number, certifiedBy?: string): Promise<ColdChainTripOrderDto> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (certifiedBy) params.append('certifiedBy', certifiedBy);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<ColdChainTripOrderDto>(`/reefer-cold-chain/trips/${id}/certify-precool${q}`, {
      method: 'POST',
    });
  },

ingestReeferTelemetry: async (payload: IngestReeferTelemetryDto, companyId?: number): Promise<ReeferTemperatureTelemetryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ReeferTemperatureTelemetryDto>(`/reefer-cold-chain/telemetry${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getReeferTripTelemetryHistory: async (id: number, companyId?: number, page: number = 1, pageSize: number = 50): Promise<PagedResult<ReeferTemperatureTelemetryDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<ReeferTemperatureTelemetryDto>>(`/reefer-cold-chain/trips/${id}/telemetry?${params.toString()}`);
  },

getReeferFuelVouchers: async (companyId?: number, page: number = 1, pageSize: number = 20): Promise<PagedResult<ReeferFuelVoucherAndEfficiencyDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<ReeferFuelVoucherAndEfficiencyDto>>(`/reefer-cold-chain/fuel-vouchers?${params.toString()}`);
  },

registerReeferFuelVoucher: async (payload: RegisterReeferFuelVoucherDto, companyId?: number): Promise<ReeferFuelVoucherAndEfficiencyDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ReeferFuelVoucherAndEfficiencyDto>(`/reefer-cold-chain/fuel-vouchers${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPreCoolingCertificates: async (companyId?: number, page: number = 1, pageSize: number = 20): Promise<PagedResult<PreCoolingInspectionCertificateDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    return request<PagedResult<PreCoolingInspectionCertificateDto>>(`/reefer-cold-chain/precool-certificates?${params.toString()}`);
  },

createPreCoolingCertificate: async (payload: CreatePreCoolingInspectionCertificateDto, companyId?: number): Promise<PreCoolingInspectionCertificateDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PreCoolingInspectionCertificateDto>(`/reefer-cold-chain/precool-certificates${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDriverSettlementDashboardSummary: async (companyId?: number): Promise<DriverSettlementDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverSettlementDashboardSummaryDto>(`/driver-settlements/summary${q}`);
  },

getDriverTripSettlements: async (
    companyId?: number,
    page: number = 1,
    pageSize: number = 20,
    status?: string,
    operatorId?: number
  ): Promise<PagedResult<DriverTripSettlementDto>> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    params.append('page', page.toString());
    params.append('pageSize', pageSize.toString());
    if (status) params.append('status', status);
    if (operatorId) params.append('operatorId', operatorId.toString());
    return request<PagedResult<DriverTripSettlementDto>>(`/driver-settlements?${params.toString()}`);
  },

getDriverTripSettlementById: async (id: number, companyId?: number): Promise<DriverTripSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverTripSettlementDto>(`/driver-settlements/${id}${q}`);
  },

createDriverTripSettlement: async (payload: CreateDriverTripSettlementDto, companyId?: number): Promise<DriverTripSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverTripSettlementDto>(`/driver-settlements${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addDriverRouteLegPayment: async (id: number, payload: AddRouteLegPaymentDto, companyId?: number): Promise<DriverRouteLegPaymentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverRouteLegPaymentDto>(`/driver-settlements/${id}/route-legs${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addDriverSettlementPerception: async (id: number, payload: AddPerceptionDto, companyId?: number): Promise<DriverSettlementPerceptionDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverSettlementPerceptionDto>(`/driver-settlements/${id}/perceptions${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addDriverSettlementDeduction: async (id: number, payload: AddDeductionDto, companyId?: number): Promise<DriverSettlementDeductionDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverSettlementDeductionDto>(`/driver-settlements/${id}/deductions${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

calculateDriverFuelEconomy: async (id: number, payload: CalculateFuelEconomyDto, companyId?: number): Promise<DriverTripSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverTripSettlementDto>(`/driver-settlements/${id}/fuel-economy${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeDriverTripSettlement: async (id: number, payload: AuthorizeSettlementDto, companyId?: number): Promise<DriverTripSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverTripSettlementDto>(`/driver-settlements/${id}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

stampDriverSettlementFiscalCfdi: async (id: number, companyId?: number): Promise<DriverSettlementFiscalStampDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverSettlementFiscalStampDto>(`/driver-settlements/${id}/stamp${q}`, {
      method: 'POST',
    });
  },

disburseDriverTripSettlement: async (id: number, bankReference: string, companyId?: number): Promise<DriverTripSettlementDto> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    params.append('bankReference', bankReference);
    return request<DriverTripSettlementDto>(`/driver-settlements/${id}/disburse?${params.toString()}`, {
      method: 'POST',
    });
  },

getCargoInsuranceDashboard: async (companyId?: number): Promise<CargoInsuranceDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CargoInsuranceDashboardSummaryDto>(`/cargo-insurance/dashboard${q}`);
  },

getCargoInsurancePolicies: async (params?: { companyId?: number; page?: number; pageSize?: number; status?: string }): Promise<PagedResult<VehicleCargoInsurancePolicyDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<VehicleCargoInsurancePolicyDto>>(`/cargo-insurance/policies${query}`);
  },

getVehicleCargoInsurancePolicyById: async (id: number, companyId?: number): Promise<VehicleCargoInsurancePolicyDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VehicleCargoInsurancePolicyDto>(`/cargo-insurance/policies/${id}${q}`);
  },

createVehicleCargoInsurancePolicy: async (payload: CreateVehicleCargoInsurancePolicyDto, companyId?: number): Promise<VehicleCargoInsurancePolicyDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VehicleCargoInsurancePolicyDto>(`/cargo-insurance/policies${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getAccidentSiniestroRecords: async (params?: { companyId?: number; page?: number; pageSize?: number; status?: string }): Promise<PagedResult<AccidentSiniestroRecordDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<AccidentSiniestroRecordDto>>(`/cargo-insurance/siniestros${query}`);
  },

getAccidentSiniestroRecordById: async (id: number, companyId?: number): Promise<AccidentSiniestroRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AccidentSiniestroRecordDto>(`/cargo-insurance/siniestros/${id}${q}`);
  },
};
