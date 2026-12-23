// Vortex ERP - API domainsPart08
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { BulkFuelFilterDto, BulkFuelReceptionDto, BulkFuelStorageKpisDto, BulkFuelStorageTankDto, BulkFuelTransferDto, CalibrateDispensaryPumpRequest, ConfirmBulkFuelTransferRequest, CreateBulkFuelReceptionRequest, CreateBulkFuelStorageTankRequest, CreateBulkFuelTransferRequest, CreateFuelDispensaryPumpRequest, CreateYardFuelDispensationRequest, ExecuteAnnex30ReconciliationRequest, FuelDispensaryPumpDto, PagedResult, RejectBulkFuelTransferRequest, VeederRootAnnex30ReconciliationDto, YardFuelDispensationDto } from '../../types/modular-engine';

export const domainsPart08 = {
bulkFuelStorage: {
    getKpis: async (): Promise<BulkFuelStorageKpisDto> => {
      return request<BulkFuelStorageKpisDto>('/bulk-fuel-storage/kpis-summary');
    },

    getTanksPaged: async (params?: BulkFuelFilterDto): Promise<PagedResult<BulkFuelStorageTankDto>> => {
      const q = new URLSearchParams();
      if (params?.yardLocation) q.set('yardLocation', params.yardLocation);
      if (params?.fuelType) q.set('fuelType', params.fuelType);
      if (params?.status) q.set('status', params.status);
      if (params?.pageIndex) q.set('pageIndex', String(params.pageIndex));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<BulkFuelStorageTankDto>>(`/bulk-fuel-storage/tanks${query}`);
    },

    getTankById: async (id: number): Promise<BulkFuelStorageTankDto> => {
      return request<BulkFuelStorageTankDto>(`/bulk-fuel-storage/tanks/${id}`);
    },

    createTank: async (payload: CreateBulkFuelStorageTankRequest): Promise<BulkFuelStorageTankDto> => {
      return request<BulkFuelStorageTankDto>('/bulk-fuel-storage/tanks', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    syncVeederRoot: async (id: number, payload: { probeVolumeLiters: number; waterLevelMm: number; temperatureCelsius: number }): Promise<BulkFuelStorageTankDto> => {
      const q = new URLSearchParams({
        physicalVolume: String(payload.probeVolumeLiters),
        temperature: String(payload.temperatureCelsius),
        waterLevel: String(payload.waterLevelMm),
      });
      return request<BulkFuelStorageTankDto>(`/bulk-fuel-storage/tanks/${id}/sync-veeder-root?${q.toString()}`, {
        method: 'POST',
      });
    },

    getReceptionsPaged: async (params?: BulkFuelFilterDto): Promise<PagedResult<BulkFuelReceptionDto>> => {
      const q = new URLSearchParams();
      if (params?.status) q.set('status', params.status);
      if (params?.pageIndex) q.set('pageIndex', String(params.pageIndex));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<BulkFuelReceptionDto>>(`/bulk-fuel-storage/receptions${query}`);
    },

    getReceptionById: async (id: number): Promise<BulkFuelReceptionDto> => {
      return request<BulkFuelReceptionDto>(`/bulk-fuel-storage/receptions/${id}`);
    },

    createReception: async (payload: CreateBulkFuelReceptionRequest): Promise<BulkFuelReceptionDto> => {
      return request<BulkFuelReceptionDto>('/bulk-fuel-storage/receptions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPumpsPaged: async (params?: BulkFuelFilterDto): Promise<PagedResult<FuelDispensaryPumpDto>> => {
      const q = new URLSearchParams();
      if (params?.status) q.set('status', params.status);
      if (params?.pageIndex) q.set('pageIndex', String(params.pageIndex));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<FuelDispensaryPumpDto>>(`/bulk-fuel-storage/dispensary-pumps${query}`);
    },

    getPumpById: async (id: number): Promise<FuelDispensaryPumpDto> => {
      return request<FuelDispensaryPumpDto>(`/bulk-fuel-storage/dispensary-pumps/${id}`);
    },

    createPump: async (payload: CreateFuelDispensaryPumpRequest): Promise<FuelDispensaryPumpDto> => {
      return request<FuelDispensaryPumpDto>('/bulk-fuel-storage/dispensary-pumps', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    calibratePump: async (id: number, payload: CalibrateDispensaryPumpRequest): Promise<FuelDispensaryPumpDto> => {
      return request<FuelDispensaryPumpDto>('/bulk-fuel-storage/dispensary-pumps/calibrate', {
        method: 'POST',
        body: JSON.stringify({ ...payload, dispensaryPumpId: payload.dispensaryPumpId || id }),
      });
    },

    getDispensationsPaged: async (params?: BulkFuelFilterDto): Promise<PagedResult<YardFuelDispensationDto>> => {
      const q = new URLSearchParams();
      if (params?.status) q.set('status', params.status);
      if (params?.pageIndex) q.set('pageIndex', String(params.pageIndex));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<YardFuelDispensationDto>>(`/bulk-fuel-storage/dispensations${query}`);
    },

    createDispensation: async (payload: CreateYardFuelDispensationRequest): Promise<YardFuelDispensationDto> => {
      return request<YardFuelDispensationDto>('/bulk-fuel-storage/dispensations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTransfersPaged: async (params?: BulkFuelFilterDto): Promise<PagedResult<BulkFuelTransferDto>> => {
      const q = new URLSearchParams();
      if (params?.status) q.set('status', params.status);
      if (params?.pageIndex) q.set('pageIndex', String(params.pageIndex));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<BulkFuelTransferDto>>(`/bulk-fuel-storage/transfers${query}`);
    },

    createTransfer: async (payload: CreateBulkFuelTransferRequest): Promise<BulkFuelTransferDto> => {
      return request<BulkFuelTransferDto>('/bulk-fuel-storage/transfers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    confirmTransfer: async (id: number, payload: ConfirmBulkFuelTransferRequest): Promise<BulkFuelTransferDto> => {
      return request<BulkFuelTransferDto>('/bulk-fuel-storage/transfers/confirm', {
        method: 'POST',
        body: JSON.stringify({ ...payload, transferId: payload.transferId || id }),
      });
    },

    rejectTransfer: async (id: number, payload: RejectBulkFuelTransferRequest): Promise<BulkFuelTransferDto> => {
      return request<BulkFuelTransferDto>('/bulk-fuel-storage/transfers/reject', {
        method: 'POST',
        body: JSON.stringify({ ...payload, transferId: payload.transferId || id }),
      });
    },

    getReconciliationsPaged: async (params?: BulkFuelFilterDto): Promise<PagedResult<VeederRootAnnex30ReconciliationDto>> => {
      const q = new URLSearchParams();
      if (params?.status) q.set('status', params.status);
      if (params?.pageIndex) q.set('pageIndex', String(params.pageIndex));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<VeederRootAnnex30ReconciliationDto>>(`/bulk-fuel-storage/reconciliations${query}`);
    },

    executeAnnex30Reconciliation: async (payload: ExecuteAnnex30ReconciliationRequest): Promise<VeederRootAnnex30ReconciliationDto> => {
      return request<VeederRootAnnex30ReconciliationDto>('/bulk-fuel-storage/reconciliations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
