// Vortex ERP - API methodsPart28
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddSettlementBonusDto, AddSettlementExpenseDto, AuditSettlementDocumentDto, AuthorizeDriverPayrollSettlementDto, AuthorizeFuelVoucherDto, CancelDriverPayrollSettlementDto, CancelFuelVoucherDto, CommercialPricingSummaryKpiDto, CreateDriverPayrollSettlementDto, CreateFuelStationDto, CreateFuelVoucherDto, DisperseFuelToSettlementDto, DriverPayrollSettlementDto, DriverSettlementBankBatchDto, DriverSettlementBonusDetailDto, DriverSettlementDocumentAuditDto, DriverSettlementExpenseLineDto, DriverSettlementSummaryKpiDto, FuelChargeDto, FuelLayoutImportBatchDto, FuelStationConvenioDto, FuelSummaryKpiDto, FuelVoucherChargeReconciliationDto, FuelVoucherDto, GenerateBankBatchDto, ImportFuelLayoutBatchDto, ReconcileFuelChargeDto, RegisterFuelChargeDto, RegisterYardExpressDepartureDto, ReportDispatchExceptionDto, ResolveDispatchExceptionDto, RevokeDriverPayrollSettlementDto, TripDispatchExceptionDto, YardExpressDepartureDto } from '../../types/modular-engine';

export const methodsPart28 = {
reportTripDispatchException: async (dto: ReportDispatchExceptionDto): Promise<TripDispatchExceptionDto> => {
    return request<TripDispatchExceptionDto>('/trip-dispatch/exceptions', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

resolveTripDispatchException: async (dto: ResolveDispatchExceptionDto): Promise<TripDispatchExceptionDto> => {
    return request<TripDispatchExceptionDto>('/trip-dispatch/exceptions/resolve', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getYardExpressDepartures: async (companyId?: number): Promise<YardExpressDepartureDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardExpressDepartureDto[]>(`/trip-dispatch/express-departures${q}`);
  },

registerYardExpressDeparture: async (dto: RegisterYardExpressDepartureDto): Promise<YardExpressDepartureDto> => {
    return request<YardExpressDepartureDto>('/trip-dispatch/express-departures', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFuelSummary: async (companyId?: number): Promise<FuelSummaryKpiDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FuelSummaryKpiDto>(`/fuel-and-diesel/summary${q}`);
  },

getFuelVouchers: async (params?: { companyId?: number; filtro?: string; unitCode?: string; driverId?: number; status?: number }): Promise<FuelVoucherDto[]> => {
    const query = new URLSearchParams();
    if (params?.companyId) query.set('companyId', String(params.companyId));
    if (params?.filtro) query.set('filtro', params.filtro);
    if (params?.unitCode) query.set('unitCode', params.unitCode);
    if (params?.driverId) query.set('driverId', String(params.driverId));
    if (params?.status) query.set('status', String(params.status));
    const qs = query.toString() ? `?${query.toString()}` : '';
    return request<FuelVoucherDto[]>(`/fuel-and-diesel/vouchers${qs}`);
  },

getFuelVoucherById: async (id: number, companyId?: number): Promise<FuelVoucherDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FuelVoucherDto>(`/fuel-and-diesel/vouchers/${id}${q}`);
  },

createFuelVoucher: async (dto: CreateFuelVoucherDto): Promise<FuelVoucherDto> => {
    return request<FuelVoucherDto>('/fuel-and-diesel/vouchers', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

authorizeFuelVoucher: async (id: number, dto: AuthorizeFuelVoucherDto): Promise<FuelVoucherDto> => {
    return request<FuelVoucherDto>(`/fuel-and-diesel/vouchers/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cancelFuelVoucher: async (id: number, dto: CancelFuelVoucherDto): Promise<{ success: boolean }> => {
    return request<{ success: boolean }>(`/fuel-and-diesel/vouchers/${id}/cancel`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFuelCharges: async (params?: { companyId?: number; filtro?: string; unitCode?: string; stationId?: number; status?: number }): Promise<FuelChargeDto[]> => {
    const query = new URLSearchParams();
    if (params?.companyId) query.set('companyId', String(params.companyId));
    if (params?.filtro) query.set('filtro', params.filtro);
    if (params?.unitCode) query.set('unitCode', params.unitCode);
    if (params?.stationId) query.set('stationId', String(params.stationId));
    if (params?.status) query.set('status', String(params.status));
    const qs = query.toString() ? `?${query.toString()}` : '';
    return request<FuelChargeDto[]>(`/fuel-and-diesel/charges${qs}`);
  },

registerFuelCharge: async (dto: RegisterFuelChargeDto): Promise<FuelChargeDto> => {
    return request<FuelChargeDto>('/fuel-and-diesel/charges', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFuelLayoutBatches: async (companyId?: number): Promise<FuelLayoutImportBatchDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FuelLayoutImportBatchDto[]>(`/fuel-and-diesel/layouts${q}`);
  },

importFuelLayoutBatch: async (dto: ImportFuelLayoutBatchDto): Promise<FuelLayoutImportBatchDto> => {
    return request<FuelLayoutImportBatchDto>('/fuel-and-diesel/layouts/import', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFuelVoucherReconciliations: async (companyId?: number): Promise<FuelVoucherChargeReconciliationDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FuelVoucherChargeReconciliationDto[]>(`/fuel-and-diesel/reconciliations${q}`);
  },

reconcileFuelCharge: async (dto: ReconcileFuelChargeDto): Promise<FuelVoucherChargeReconciliationDto> => {
    return request<FuelVoucherChargeReconciliationDto>('/fuel-and-diesel/reconcile', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

disperseFuelToSettlement: async (dto: DisperseFuelToSettlementDto): Promise<{ dispersedCount: number }> => {
    return request<{ dispersedCount: number }>('/fuel-and-diesel/disperse-settlement', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFuelStations: async (companyId?: number, activeOnly?: boolean): Promise<FuelStationConvenioDto[]> => {
    const query = new URLSearchParams();
    if (companyId) query.set('companyId', String(companyId));
    if (activeOnly !== undefined) query.set('activeOnly', String(activeOnly));
    const qs = query.toString() ? `?${query.toString()}` : '';
    return request<FuelStationConvenioDto[]>(`/fuel-and-diesel/stations${qs}`);
  },

createFuelStation: async (dto: CreateFuelStationDto): Promise<FuelStationConvenioDto> => {
    return request<FuelStationConvenioDto>('/fuel-and-diesel/stations', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

updateFuelStation: async (id: number, dto: CreateFuelStationDto, companyId?: number): Promise<FuelStationConvenioDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FuelStationConvenioDto>(`/fuel-and-diesel/stations/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(dto),
    });
  },

getDriverSettlementSummary: async (companyId?: number): Promise<DriverSettlementSummaryKpiDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverSettlementSummaryKpiDto>(`/driver-settlement-payroll/summary${q}`);
  },

getDriverSettlements: async (params?: { companyId?: number; filtro?: string; driverId?: number; status?: string }): Promise<DriverPayrollSettlementDto[]> => {
    const query = new URLSearchParams();
    if (params?.companyId) query.set('companyId', String(params.companyId));
    if (params?.filtro) query.set('filtro', params.filtro);
    if (params?.driverId) query.set('driverId', String(params.driverId));
    if (params?.status) query.set('status', params.status);
    const qs = query.toString() ? `?${query.toString()}` : '';
    return request<DriverPayrollSettlementDto[]>(`/driver-settlement-payroll/settlements${qs}`);
  },

getDriverSettlementById: async (id: number, companyId?: number): Promise<DriverPayrollSettlementDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverPayrollSettlementDto>(`/driver-settlement-payroll/settlements/${id}${q}`);
  },

createDriverSettlement: async (dto: CreateDriverPayrollSettlementDto): Promise<DriverPayrollSettlementDto> => {
    return request<DriverPayrollSettlementDto>('/driver-settlement-payroll/settlements', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

authorizeDriverSettlement: async (dto: AuthorizeDriverPayrollSettlementDto): Promise<DriverPayrollSettlementDto> => {
    return request<DriverPayrollSettlementDto>(`/driver-settlement-payroll/settlements/${dto.settlementId}/authorize`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

revokeDriverSettlement: async (dto: RevokeDriverPayrollSettlementDto): Promise<DriverPayrollSettlementDto> => {
    return request<DriverPayrollSettlementDto>(`/driver-settlement-payroll/settlements/${dto.settlementId}/revoke`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cancelDriverSettlement: async (dto: CancelDriverPayrollSettlementDto): Promise<{ success: boolean }> => {
    return request<{ success: boolean }>(`/driver-settlement-payroll/settlements/${dto.settlementId}/cancel`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

addDriverSettlementBonus: async (dto: AddSettlementBonusDto): Promise<DriverSettlementBonusDetailDto> => {
    return request<DriverSettlementBonusDetailDto>('/driver-settlement-payroll/bonuses', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

addDriverSettlementExpense: async (dto: AddSettlementExpenseDto): Promise<DriverSettlementExpenseLineDto> => {
    return request<DriverSettlementExpenseLineDto>('/driver-settlement-payroll/expenses', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

auditDriverSettlementDocument: async (dto: AuditSettlementDocumentDto): Promise<DriverSettlementDocumentAuditDto> => {
    return request<DriverSettlementDocumentAuditDto>('/driver-settlement-payroll/document-audits', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

generateDriverSettlementBankBatch: async (dto: GenerateBankBatchDto): Promise<DriverSettlementBankBatchDto> => {
    return request<DriverSettlementBankBatchDto>('/driver-settlement-payroll/bank-batches', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getDriverSettlementBankBatches: async (companyId?: number): Promise<DriverSettlementBankBatchDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DriverSettlementBankBatchDto[]>(`/driver-settlement-payroll/bank-batches${q}`);
  },

stampDriverSettlementCfdi: async (id: number, companyId: number, stampedByUser: string): Promise<DriverPayrollSettlementDto> => {
    const query = new URLSearchParams({
      companyId: String(companyId),
      user: stampedByUser,
    });
    return request<DriverPayrollSettlementDto>(`/driver-settlement-payroll/settlements/${id}/stamp?${query.toString()}`, {
      method: 'POST',
    });
  },

getCommercialPricingSummary: async (companyId?: number): Promise<CommercialPricingSummaryKpiDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CommercialPricingSummaryKpiDto>(`/commercial-pricing/summary${q}`);
  },
};
