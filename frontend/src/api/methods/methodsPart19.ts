// Vortex ERP - API methodsPart19
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { CreatePettyCashFundDto, CreateRetreadShipmentDto, CreateSafetyChecklistTemplateDto, CreateVehicleSafetyEquipmentDto, CreateYardTireDto, DismountYardTireDto, ExecuteOperationalSafetyChecklistDto, ExecuteYardTireRotationDto, MountYardTireDto, OperationalSafetyChecklistResponseDto, PettyCashDashboardSummaryDto, PettyCashFundResponseDto, PreTripInspectionDashboardSummaryDto, PreTripVehicleInspectionResponseDto, ReceiveRetreadOrderDto, RecordMillimeterInspectionDto, RecordScrapDisposalDto, RegisterPreTripInspectionDto, RegisterSecurity17PointInspectionDto, SafetyChecklistTemplateResponseDto, Security17PointInspectionResponseDto, UpdateYardTireDto, VehicleSafetyEquipmentResponseDto, YardTireInspectionResponseDto, YardTireMountingResponseDto, YardTireResponseDto, YardTireRetreadResponseDto, YardTireRotationResponseDto, YardTireScrapResponseDto } from '../../types/modular-engine';

export const methodsPart19 = {
getYardTires: async (params?: { companyId?: number; status?: string; yardLocation?: string }): Promise<YardTireResponseDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    if (params?.yardLocation) q.set('yardLocation', params.yardLocation);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardTireResponseDto[]>(`/yard-tires/tires${query}`);
  },

getYardTireById: async (id: number): Promise<YardTireResponseDto> => {
    return request<YardTireResponseDto>(`/yard-tires/tires/${id}`);
  },

createYardTire: async (payload: CreateYardTireDto): Promise<YardTireResponseDto> => {
    return request<YardTireResponseDto>('/yard-tires/tires', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateYardTire: async (id: number, payload: UpdateYardTireDto): Promise<YardTireResponseDto> => {
    return request<YardTireResponseDto>(`/yard-tires/tires/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getYardTireMountings: async (params?: { companyId?: number; activeOnly?: boolean; unit?: string }): Promise<YardTireMountingResponseDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.activeOnly !== undefined) q.set('activeOnly', String(params.activeOnly));
    if (params?.unit) q.set('unit', params.unit);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardTireMountingResponseDto[]>(`/yard-tires/mountings${query}`);
  },

mountYardTire: async (payload: MountYardTireDto): Promise<YardTireMountingResponseDto> => {
    return request<YardTireMountingResponseDto>('/yard-tires/mountings', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

dismountYardTire: async (payload: DismountYardTireDto): Promise<YardTireMountingResponseDto> => {
    return request<YardTireMountingResponseDto>('/yard-tires/dismount', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardTireInspections: async (params?: { companyId?: number; unit?: string }): Promise<YardTireInspectionResponseDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.unit) q.set('unit', params.unit);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardTireInspectionResponseDto[]>(`/yard-tires/inspections${query}`);
  },

recordMillimeterInspection: async (payload: RecordMillimeterInspectionDto): Promise<YardTireInspectionResponseDto> => {
    return request<YardTireInspectionResponseDto>('/yard-tires/inspections', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardTiresPendingDismount: async (companyId?: number): Promise<YardTireInspectionResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardTireInspectionResponseDto[]>(`/yard-tires/pending-dismount${q}`);
  },

getYardTireRotations: async (params?: { companyId?: number; unit?: string }): Promise<YardTireRotationResponseDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.unit) q.set('unit', params.unit);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardTireRotationResponseDto[]>(`/yard-tires/rotations${query}`);
  },

executeYardTireRotation: async (payload: ExecuteYardTireRotationDto): Promise<YardTireRotationResponseDto> => {
    return request<YardTireRotationResponseDto>('/yard-tires/rotations', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardTireRetreadOrders: async (params?: { companyId?: number; status?: string }): Promise<YardTireRetreadResponseDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardTireRetreadResponseDto[]>(`/yard-tires/retread-orders${query}`);
  },

createRetreadShipment: async (payload: CreateRetreadShipmentDto): Promise<YardTireRetreadResponseDto> => {
    return request<YardTireRetreadResponseDto>('/yard-tires/retread-shipment', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

receiveRetreadOrder: async (payload: ReceiveRetreadOrderDto): Promise<YardTireRetreadResponseDto> => {
    return request<YardTireRetreadResponseDto>('/yard-tires/retread-reception', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardTireScrapDisposals: async (companyId?: number): Promise<YardTireScrapResponseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardTireScrapResponseDto[]>(`/yard-tires/scrap-disposals${q}`);
  },

recordScrapDisposal: async (payload: RecordScrapDisposalDto): Promise<YardTireScrapResponseDto> => {
    return request<YardTireScrapResponseDto>('/yard-tires/scrap-disposal', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPreTripSummary: async (companyId?: number): Promise<PreTripInspectionDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PreTripInspectionDashboardSummaryDto>(`/pre-trip-inspections/summary${q}`);
  },

getPreTripInspections: async (params?: { companyId?: number; unit?: string; status?: string; page?: number; pageSize?: number }): Promise<{ items: PreTripVehicleInspectionResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.append('companyId', params.companyId.toString());
    if (params?.unit) q.append('unit', params.unit);
    if (params?.status) q.append('status', params.status);
    if (params?.page) q.append('page', params.page.toString());
    if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: PreTripVehicleInspectionResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/pre-trip-inspections/inspections${query}`);
  },

getPreTripInspectionById: async (id: number): Promise<PreTripVehicleInspectionResponseDto> => {
    return request<PreTripVehicleInspectionResponseDto>(`/pre-trip-inspections/inspections/${id}`);
  },

registerPreTripInspection: async (payload: RegisterPreTripInspectionDto): Promise<PreTripVehicleInspectionResponseDto> => {
    return request<PreTripVehicleInspectionResponseDto>('/pre-trip-inspections/inspections', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

validatePreTripDispatch: async (unitId: number, companyId?: number): Promise<PreTripVehicleInspectionResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PreTripVehicleInspectionResponseDto>(`/pre-trip-inspections/inspections/validate-dispatch/${unitId}${q}`);
  },

getSecurity17PointInspections: async (params?: { companyId?: number; trailer?: string; page?: number; pageSize?: number }): Promise<{ items: Security17PointInspectionResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.append('companyId', params.companyId.toString());
    if (params?.trailer) q.append('trailer', params.trailer);
    if (params?.page) q.append('page', params.page.toString());
    if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: Security17PointInspectionResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/pre-trip-inspections/ctpat-inspections${query}`);
  },

registerSecurity17PointInspection: async (payload: RegisterSecurity17PointInspectionDto): Promise<Security17PointInspectionResponseDto> => {
    return request<Security17PointInspectionResponseDto>('/pre-trip-inspections/ctpat-inspections', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSafetyChecklistTemplates: async (companyId?: number, vehicleType?: string): Promise<SafetyChecklistTemplateResponseDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (vehicleType) q.append('vehicleType', vehicleType);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SafetyChecklistTemplateResponseDto[]>(`/pre-trip-inspections/checklist-templates${query}`);
  },

createSafetyChecklistTemplate: async (payload: CreateSafetyChecklistTemplateDto): Promise<SafetyChecklistTemplateResponseDto> => {
    return request<SafetyChecklistTemplateResponseDto>('/pre-trip-inspections/checklist-templates', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getOperationalChecklists: async (params?: { companyId?: number; unit?: string; page?: number; pageSize?: number }): Promise<{ items: OperationalSafetyChecklistResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.append('companyId', params.companyId.toString());
    if (params?.unit) q.append('unit', params.unit);
    if (params?.page) q.append('page', params.page.toString());
    if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: OperationalSafetyChecklistResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/pre-trip-inspections/checklists${query}`);
  },

executeOperationalChecklist: async (payload: ExecuteOperationalSafetyChecklistDto): Promise<OperationalSafetyChecklistResponseDto> => {
    return request<OperationalSafetyChecklistResponseDto>('/pre-trip-inspections/checklists', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSafetyEquipment: async (companyId?: number, category?: string): Promise<VehicleSafetyEquipmentResponseDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (category) q.append('category', category);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<VehicleSafetyEquipmentResponseDto[]>(`/pre-trip-inspections/safety-equipment${query}`);
  },

createSafetyEquipment: async (payload: CreateVehicleSafetyEquipmentDto): Promise<VehicleSafetyEquipmentResponseDto> => {
    return request<VehicleSafetyEquipmentResponseDto>('/pre-trip-inspections/safety-equipment', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPettyCashSummary: async (companyId?: number): Promise<PettyCashDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashDashboardSummaryDto>(`/petty-cash/summary${q}`);
  },

getPettyCashFunds: async (companyId?: number, page?: number, pageSize?: number): Promise<{ items: PettyCashFundResponseDto[]; totalCount: number; page: number; pageSize: number }> => {
    const q = new URLSearchParams();
    if (companyId) q.append('companyId', companyId.toString());
    if (page) q.append('page', page.toString());
    if (pageSize) q.append('pageSize', pageSize.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<{ items: PettyCashFundResponseDto[]; totalCount: number; page: number; pageSize: number }>(`/petty-cash/funds${query}`);
  },

getPettyCashFundById: async (id: number, companyId?: number): Promise<PettyCashFundResponseDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PettyCashFundResponseDto>(`/petty-cash/funds/${id}${q}`);
  },

createPettyCashFund: async (payload: CreatePettyCashFundDto): Promise<PettyCashFundResponseDto> => {
    return request<PettyCashFundResponseDto>('/petty-cash/funds', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
