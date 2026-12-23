// Vortex ERP - API domainsPart49
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart49 = {
fixedAssets: {
    getSummary: async () => {
      return request<import('../../types/modular-engine').FixedAssetsSummaryDto>('/fixed-assets/summary');
    },
    getAssets: async (categoryId?: number, status?: number, searchTerm?: string) => {
      const q = new URLSearchParams();
      if (categoryId) q.set('categoryId', String(categoryId));
      if (status !== undefined) q.set('status', String(status));
      if (searchTerm) q.set('searchTerm', searchTerm);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CapitalizableAssetDto[]>(`/fixed-assets/assets${query}`);
    },
    getAssetDetail: async (id: number) => {
      return request<import('../../types/modular-engine').CapitalizableAssetDetailDto>(`/fixed-assets/assets/${id}`);
    },
    createAsset: async (payload: import('../../types/modular-engine').CreateOrUpdateAssetPayload) => {
      return request<import('../../types/modular-engine').CapitalizableAssetDto>('/fixed-assets/assets', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateAsset: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateAssetPayload) => {
      return request<import('../../types/modular-engine').CapitalizableAssetDto>(`/fixed-assets/assets/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getCategories: async () => {
      return request<import('../../types/modular-engine').FixedAssetCategoryDto[]>('/fixed-assets/categories');
    },
    createCategory: async (payload: import('../../types/modular-engine').CreateAssetCategoryPayload) => {
      return request<import('../../types/modular-engine').FixedAssetCategoryDto>('/fixed-assets/categories', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getFleetPositions: async () => {
      return request<import('../../types/modular-engine').AssetTelemetryPositionDto[]>('/fixed-assets/telemetry/positions');
    },
    ingestTelemetryPosition: async (payload: import('../../types/modular-engine').IngestTelemetryPositionPayload) => {
      return request<import('../../types/modular-engine').AssetTelemetryPositionDto>('/fixed-assets/telemetry/positions', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getInvoices: async (isExportUsa?: boolean) => {
      const q = isExportUsa !== undefined ? `?isExportUsa=${isExportUsa}` : '';
      return request<import('../../types/modular-engine').AssetBillingInvoiceDto[]>(`/fixed-assets/invoices${q}`);
    },
    registerInvoice: async (payload: import('../../types/modular-engine').RegisterAssetInvoicePayload) => {
      return request<import('../../types/modular-engine').AssetBillingInvoiceDto>('/fixed-assets/invoices', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    calculateDepreciation: async (payload: import('../../types/modular-engine').CalculateAssetDepreciationPayload) => {
      return request<import('../../types/modular-engine').AssetDepreciationPeriodDto>('/fixed-assets/depreciation/calculate', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
  },

pettyCash: {
    getFunds: async () => {
      return request<import('../../types/modular-engine').PettyCashFundDto[]>('/operational-cash/funds');
    },
    getFundDetail: async (id: number) => {
      return request<import('../../types/modular-engine').PettyCashFundDetailDto>(`/operational-cash/funds/${id}`);
    },
    createFund: async (payload: import('../../types/modular-engine').CreateOrUpdatePettyCashFundPayload) => {
      return request<import('../../types/modular-engine').PettyCashFundDto>('/operational-cash/funds', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateFund: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdatePettyCashFundPayload) => {
      return request<import('../../types/modular-engine').PettyCashFundDto>(`/operational-cash/funds/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getMovements: async (fundId?: number) => {
      const q = fundId ? `?fundId=${fundId}` : '';
      return request<import('../../types/modular-engine').PettyCashMovementDto[]>(`/operational-cash/movements${q}`);
    },
    createMovement: async (payload: import('../../types/modular-engine').CreatePettyCashMovementPayload) => {
      return request<import('../../types/modular-engine').PettyCashMovementDto>('/operational-cash/movements', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getVouchers: async (movementId: number) => {
      return request<import('../../types/modular-engine').PettyCashVoucherDetailDto[]>(`/operational-cash/movements/${movementId}/vouchers`);
    },
    addVoucher: async (movementId: number, payload: import('../../types/modular-engine').AddVoucherDetailPayload) => {
      return request<import('../../types/modular-engine').PettyCashVoucherDetailDto>(`/operational-cash/movements/${movementId}/vouchers`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getExtraordinaryExpenses: async (status?: string) => {
      const q = status ? `?status=${status}` : '';
      return request<import('../../types/modular-engine').ExtraordinaryTripExpenseDto[]>(`/operational-cash/extraordinary-expenses${q}`);
    },
    registerExtraordinaryExpense: async (payload: import('../../types/modular-engine').RegisterExtraordinaryExpensePayload) => {
      return request<import('../../types/modular-engine').ExtraordinaryTripExpenseDto>('/operational-cash/extraordinary-expenses', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    authorizeTransaction: async (payload: import('../../types/modular-engine').AuthorizeMovementOrExpensePayload) => {
      return request<{ success: boolean }>('/operational-cash/authorize', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    transferFunds: async (payload: import('../../types/modular-engine').InterFundTransferPayload) => {
      return request<{ success: boolean }>('/operational-cash/transfer', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getSummary: async () => {
      return request<import('../../types/modular-engine').PettyCashSummaryDto>('/operational-cash/summary');
    },
  },

routePlanning: {
    getSegments: async (isCritical?: boolean) => {
      const q = isCritical !== undefined ? `?isCritical=${isCritical}` : '';
      return request<import('../../types/modular-engine').HighwaySegmentDto[]>(`/route-planning/segments${q}`);
    },
    getSegmentById: async (id: number) => {
      return request<import('../../types/modular-engine').HighwaySegmentDto>(`/route-planning/segments/${id}`);
    },
    createSegment: async (payload: import('../../types/modular-engine').CreateOrUpdateHighwaySegmentPayload) => {
      return request<import('../../types/modular-engine').HighwaySegmentDto>('/route-planning/segments', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateSegment: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateHighwaySegmentPayload) => {
      return request<import('../../types/modular-engine').HighwaySegmentDto>(`/route-planning/segments/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getLocalities: async (state?: string) => {
      const q = state ? `?state=${encodeURIComponent(state)}` : '';
      return request<import('../../types/modular-engine').GeographicLocalityDto[]>(`/route-planning/localities${q}`);
    },
    createLocality: async (payload: import('../../types/modular-engine').CreateOrUpdateGeographicLocalityPayload) => {
      return request<import('../../types/modular-engine').GeographicLocalityDto>('/route-planning/localities', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateLocality: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateGeographicLocalityPayload) => {
      return request<import('../../types/modular-engine').GeographicLocalityDto>(`/route-planning/localities/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getMovementClassifications: async () => {
      return request<import('../../types/modular-engine').SegmentMovementClassificationDto[]>('/route-planning/movement-classifications');
    },
    createMovementClassification: async (payload: import('../../types/modular-engine').RegisterMovementClassificationPayload) => {
      return request<import('../../types/modular-engine').SegmentMovementClassificationDto>('/route-planning/movement-classifications', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getTrajectories: async (segmentId?: number) => {
      const q = segmentId ? `?segmentId=${segmentId}` : '';
      return request<import('../../types/modular-engine').RouteTrajectoryGeometryDto[]>(`/route-planning/trajectories${q}`);
    },
    registerTrajectory: async (payload: import('../../types/modular-engine').RegisterTrajectoryGeometryPayload) => {
      return request<import('../../types/modular-engine').RouteTrajectoryGeometryDto>('/route-planning/trajectories', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getCheckpoints: async (segmentId?: number) => {
      const q = segmentId ? `?segmentId=${segmentId}` : '';
      return request<import('../../types/modular-engine').RouteMapCheckpointDto[]>(`/route-planning/checkpoints${q}`);
    },
    createCheckpoint: async (payload: import('../../types/modular-engine').CreateRouteCheckpointPayload) => {
      return request<import('../../types/modular-engine').RouteMapCheckpointDto>('/route-planning/checkpoints', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getSummary: async () => {
      return request<import('../../types/modular-engine').RoutePlanningSummaryDto>('/route-planning/summary');
    },
  },
};
