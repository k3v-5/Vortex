// Vortex ERP - API domainsPart25
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AssetIdleUnitMonitoringDto, AuthorizeIdleUnitDispatchDto, CancelMonthlyDepreciationPolicyRequest, CreateFixedAssetDisposalInvoiceRequest, CreateFixedAssetInvoiceConceptRequest, CreateFixedAssetTypeRequest, FixedAssetAcquisitionInvoiceDto, FixedAssetDepreciationLedgerDto, FixedAssetDisposalInvoiceDto, FixedAssetInvoiceConceptDto, FixedAssetKpiSummaryDto, FixedAssetTypeDto, GenerateMonthlyDepreciationRequest, MobileAssetTelemetryPositionDto, RegisterFixedAssetAcquisitionInvoiceRequest, UpdateAssetTelemetryRequest } from '../../types/modular-engine';

export const domainsPart25 = {
fixedAssetsAndDepreciation: {
    getKpiSummary: async (companyId: number): Promise<FixedAssetKpiSummaryDto> => {
      return request<FixedAssetKpiSummaryDto>(`/fixed-assets-and-depreciation/kpi-summary?companyId=${companyId}`);
    },

    getAssetTypes: async (companyId: number): Promise<FixedAssetTypeDto[]> => {
      return request<FixedAssetTypeDto[]>(`/fixed-assets-and-depreciation/asset-types?companyId=${companyId}`);
    },

    createAssetType: async (companyId: number, payload: CreateFixedAssetTypeRequest, user?: string): Promise<FixedAssetTypeDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<FixedAssetTypeDto>(`/fixed-assets-and-depreciation/asset-types?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getInvoiceConcepts: async (companyId: number): Promise<FixedAssetInvoiceConceptDto[]> => {
      return request<FixedAssetInvoiceConceptDto[]>(`/fixed-assets-and-depreciation/invoice-concepts?companyId=${companyId}`);
    },

    createInvoiceConcept: async (companyId: number, payload: CreateFixedAssetInvoiceConceptRequest, user?: string): Promise<FixedAssetInvoiceConceptDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<FixedAssetInvoiceConceptDto>(`/fixed-assets-and-depreciation/invoice-concepts?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDisposalInvoices: async (companyId: number): Promise<FixedAssetDisposalInvoiceDto[]> => {
      return request<FixedAssetDisposalInvoiceDto[]>(`/fixed-assets-and-depreciation/disposal-invoices?companyId=${companyId}`);
    },

    getDisposalInvoiceById: async (id: number, companyId: number): Promise<FixedAssetDisposalInvoiceDto> => {
      return request<FixedAssetDisposalInvoiceDto>(`/fixed-assets-and-depreciation/disposal-invoices/${id}?companyId=${companyId}`);
    },

    createDisposalInvoice: async (companyId: number, payload: CreateFixedAssetDisposalInvoiceRequest, user?: string): Promise<FixedAssetDisposalInvoiceDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<FixedAssetDisposalInvoiceDto>(`/fixed-assets-and-depreciation/disposal-invoices?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    stampDisposalInvoice: async (id: number, companyId: number, user?: string): Promise<FixedAssetDisposalInvoiceDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<FixedAssetDisposalInvoiceDto>(`/fixed-assets-and-depreciation/disposal-invoices/${id}/stamp?${q.toString()}`, {
        method: 'POST',
      });
    },

    cancelDisposalInvoice: async (companyId: number, payload: CancelMonthlyDepreciationPolicyRequest, user?: string): Promise<{ canceled: boolean }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ canceled: boolean }>(`/fixed-assets-and-depreciation/disposal-invoices/cancel?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAcquisitionInvoices: async (companyId: number): Promise<FixedAssetAcquisitionInvoiceDto[]> => {
      return request<FixedAssetAcquisitionInvoiceDto[]>(`/fixed-assets-and-depreciation/acquisition-invoices?companyId=${companyId}`);
    },

    registerAcquisitionInvoice: async (companyId: number, payload: RegisterFixedAssetAcquisitionInvoiceRequest, user?: string): Promise<FixedAssetAcquisitionInvoiceDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<FixedAssetAcquisitionInvoiceDto>(`/fixed-assets-and-depreciation/acquisition-invoices?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDepreciationLedger: async (companyId: number, params?: { year?: number; month?: number; assetId?: number }): Promise<FixedAssetDepreciationLedgerDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (params?.year) q.set('year', String(params.year));
      if (params?.month) q.set('month', String(params.month));
      if (params?.assetId) q.set('assetId', String(params.assetId));
      return request<FixedAssetDepreciationLedgerDto[]>(`/fixed-assets-and-depreciation/depreciation-ledger?${q.toString()}`);
    },

    generateMonthlyDepreciation: async (companyId: number, payload: GenerateMonthlyDepreciationRequest, user?: string): Promise<FixedAssetDepreciationLedgerDto[]> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<FixedAssetDepreciationLedgerDto[]>(`/fixed-assets-and-depreciation/depreciation-ledger/generate?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    cancelDepreciationPolicy: async (companyId: number, payload: CancelMonthlyDepreciationPolicyRequest, user?: string): Promise<{ canceled: boolean }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ canceled: boolean }>(`/fixed-assets-and-depreciation/depreciation-ledger/cancel?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTelemetryPositions: async (companyId: number): Promise<MobileAssetTelemetryPositionDto[]> => {
      return request<MobileAssetTelemetryPositionDto[]>(`/fixed-assets-and-depreciation/telemetry?companyId=${companyId}`);
    },

    updateTelemetryPosition: async (companyId: number, payload: UpdateAssetTelemetryRequest, user?: string): Promise<MobileAssetTelemetryPositionDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<MobileAssetTelemetryPositionDto>(`/fixed-assets-and-depreciation/telemetry/update?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getIdleUnits: async (companyId: number): Promise<AssetIdleUnitMonitoringDto[]> => {
      return request<AssetIdleUnitMonitoringDto[]>(`/fixed-assets-and-depreciation/idle-units?companyId=${companyId}`);
    },

    authorizeIdleUnitDispatch: async (companyId: number, payload: AuthorizeIdleUnitDispatchDto, user?: string): Promise<{ authorized: boolean }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ authorized: boolean }>(`/fixed-assets-and-depreciation/idle-units/authorize-dispatch?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
