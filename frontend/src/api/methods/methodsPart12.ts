// Vortex ERP - API methodsPart12
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddCargoItemDto, AddLocationStopDto, AttachCorporateAddendaDto, AuthorizeCarrierSettlementDto, CancelCartaPorteDto, CarrierFreightSettlementDto, CarrierInvoiceReconciliationDto, CartaPorteCargoItemDto, CartaPorteDashboardSummaryDto, CartaPorteDocumentDto, CartaPorteLocationStopDto, CorporateAddendaLayoutConfigDto, CreateCarrierFreightSettlementDto, CreateCartaPorteDocumentDto, CreateInvoiceReconciliationDto, CreateWarehouseInboundReceiptDto, CreateWarehouseStockItemDto, CreateWarehouseStoreDto, CustomerCorporateAddendaDto, DisburseSettlementDto, MassDownloadPackageDto, MassDownloadRequestDto, PagedResult, StampCartaPorteDto, ThirdPartyCartaPorteValidationDto, ValidateThirdPartyCartaPorteDto, WarehouseDashboardSummaryDto, WarehouseInboundReceiptDto, WarehouseStockItemDto, WarehouseStoreDto } from '../../types/modular-engine';

export const methodsPart12 = {
createCarrierFreightSettlement: async (payload: CreateCarrierFreightSettlementDto): Promise<CarrierFreightSettlementDto> => {
    return request<CarrierFreightSettlementDto>('/third-party-carriers/settlements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeCarrierSettlement: async (id: number, payload: AuthorizeCarrierSettlementDto): Promise<CarrierFreightSettlementDto> => {
    return request<CarrierFreightSettlementDto>(`/third-party-carriers/settlements/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

disburseCarrierSettlement: async (id: number, payload: DisburseSettlementDto): Promise<CarrierFreightSettlementDto> => {
    return request<CarrierFreightSettlementDto>(`/third-party-carriers/settlements/${id}/disburse`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCarrierInvoiceReconciliations: async (params?: { page?: number; pageSize?: number }): Promise<PagedResult<CarrierInvoiceReconciliationDto>> => {
    const q = new URLSearchParams();
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CarrierInvoiceReconciliationDto>>(`/third-party-carriers/invoices${query}`);
  },

reconcileCarrierInvoice: async (payload: CreateInvoiceReconciliationDto): Promise<CarrierInvoiceReconciliationDto> => {
    return request<CarrierInvoiceReconciliationDto>('/third-party-carriers/invoices/reconcile', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCartaPorteDashboard: async (companyId?: number): Promise<CartaPorteDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CartaPorteDashboardSummaryDto>(`/carta-porte-addendas/dashboard${q}`);
  },

getCartaPorteDocuments: async (params?: {
    companyId?: number;
    pageNumber?: number;
    pageSize?: number;
    search?: string;
    status?: string;
    cfdiType?: string;
  }): Promise<PagedResult<CartaPorteDocumentDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.search) q.set('search', params.search);
    if (params?.status) q.set('status', params.status);
    if (params?.cfdiType) q.set('cfdiType', params.cfdiType);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CartaPorteDocumentDto>>(`/carta-porte-addendas/documents${query}`);
  },

getCartaPorteById: async (id: number): Promise<CartaPorteDocumentDto> => {
    return request<CartaPorteDocumentDto>(`/carta-porte-addendas/documents/${id}`);
  },

createCartaPorteDocument: async (payload: CreateCartaPorteDocumentDto): Promise<CartaPorteDocumentDto> => {
    return request<CartaPorteDocumentDto>('/carta-porte-addendas/documents', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addCartaPorteCargoItem: async (id: number, payload: AddCargoItemDto): Promise<CartaPorteCargoItemDto> => {
    return request<CartaPorteCargoItemDto>(`/carta-porte-addendas/documents/${id}/cargo-items`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addCartaPorteLocationStop: async (id: number, payload: AddLocationStopDto): Promise<CartaPorteLocationStopDto> => {
    return request<CartaPorteLocationStopDto>(`/carta-porte-addendas/documents/${id}/stops`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

attachCorporateAddenda: async (id: number, payload: AttachCorporateAddendaDto): Promise<CustomerCorporateAddendaDto> => {
    return request<CustomerCorporateAddendaDto>(`/carta-porte-addendas/documents/${id}/addenda`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

stampCartaPorte: async (id: number, payload: StampCartaPorteDto): Promise<CartaPorteDocumentDto> => {
    return request<CartaPorteDocumentDto>(`/carta-porte-addendas/documents/${id}/stamp`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

cancelCartaPorte: async (id: number, payload: CancelCartaPorteDto): Promise<CartaPorteDocumentDto> => {
    return request<CartaPorteDocumentDto>(`/carta-porte-addendas/documents/${id}/cancel`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

validateThirdPartyCartaPorte: async (payload: ValidateThirdPartyCartaPorteDto): Promise<ThirdPartyCartaPorteValidationDto> => {
    return request<ThirdPartyCartaPorteValidationDto>('/carta-porte-addendas/third-party-validations', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

approveThirdPartyCartaPorte: async (id: number, approvedBy: string): Promise<ThirdPartyCartaPorteValidationDto> => {
    return request<ThirdPartyCartaPorteValidationDto>(`/carta-porte-addendas/third-party-validations/${id}/approve`, {
      method: 'POST',
      body: JSON.stringify({ validationId: id, approvedBy }),
    });
  },

getThirdPartyCartaPorteValidations: async (params?: {
    companyId?: number;
    pageNumber?: number;
    pageSize?: number;
    search?: string;
  }): Promise<PagedResult<ThirdPartyCartaPorteValidationDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.search) q.set('search', params.search);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<ThirdPartyCartaPorteValidationDto>>(`/carta-porte-addendas/third-party-validations${query}`);
  },

generateMassDownloadPackage: async (payload: MassDownloadRequestDto): Promise<MassDownloadPackageDto> => {
    return request<MassDownloadPackageDto>('/carta-porte-addendas/mass-download', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCorporateAddendaLayouts: async (companyId?: number): Promise<CorporateAddendaLayoutConfigDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CorporateAddendaLayoutConfigDto[]>(`/carta-porte-addendas/addenda-layouts${q}`);
  },

getWarehouseDashboardSummary: async (companyId?: number): Promise<WarehouseDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WarehouseDashboardSummaryDto>(`/warehouse-inventory/dashboard${q}`);
  },

getWarehouseStores: async (params?: {
    companyId?: number;
    search?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<WarehouseStoreDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.search) q.set('search', params.search);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<WarehouseStoreDto>>(`/warehouse-inventory/stores${query}`);
  },

getWarehouseStoreById: async (id: number, companyId?: number): Promise<WarehouseStoreDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WarehouseStoreDto>(`/warehouse-inventory/stores/${id}${q}`);
  },

createWarehouseStore: async (payload: CreateWarehouseStoreDto): Promise<WarehouseStoreDto> => {
    return request<WarehouseStoreDto>('/warehouse-inventory/stores', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getWarehouseStockItems: async (params?: {
    companyId?: number;
    warehouseStoreId?: number;
    search?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<WarehouseStockItemDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.warehouseStoreId) q.set('warehouseStoreId', String(params.warehouseStoreId));
    if (params?.search) q.set('search', params.search);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<WarehouseStockItemDto>>(`/warehouse-inventory/stock-items${query}`);
  },

createWarehouseStockItem: async (payload: CreateWarehouseStockItemDto): Promise<WarehouseStockItemDto> => {
    return request<WarehouseStockItemDto>('/warehouse-inventory/stock-items', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getWarehouseInboundReceipts: async (params?: {
    companyId?: number;
    warehouseStoreId?: number;
    status?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<WarehouseInboundReceiptDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.warehouseStoreId) q.set('warehouseStoreId', String(params.warehouseStoreId));
    if (params?.status) q.set('status', params.status);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<WarehouseInboundReceiptDto>>(`/warehouse-inventory/inbound-receipts${query}`);
  },

getWarehouseInboundReceiptById: async (id: number, companyId?: number): Promise<WarehouseInboundReceiptDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WarehouseInboundReceiptDto>(`/warehouse-inventory/inbound-receipts/${id}${q}`);
  },

createWarehouseInboundReceipt: async (payload: CreateWarehouseInboundReceiptDto): Promise<WarehouseInboundReceiptDto> => {
    return request<WarehouseInboundReceiptDto>('/warehouse-inventory/inbound-receipts', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
