// Vortex ERP - API methodsPart13
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { CreateDisbursementPaymentBeneficiaryDto, CreatePhysicalInventoryAuditDto, CreateVendorContraReceiptDto, CreateWarehouseOutboundDispatchDto, DiotBatchPackageDto, DiotTaxTransactionRecordDto, DisbursementPaymentBeneficiaryDto, FirstMilePickupDashboardSummaryDto, GenerateDiotBatchFileDto, InventoryKardexMovementDto, PagedResult, PhysicalInventoryAuditDto, ReconcilePhysicalAuditDto, RegisterVendorTaxInvoiceDto, VendorContraReceiptDashboardSummaryDto, VendorContraReceiptDto, VendorTaxInvoiceValidationDto, WarehouseInboundReceiptDto, WarehouseOutboundDispatchDto } from '../../types/modular-engine';

export const methodsPart13 = {
receiveAndStockInboundReceipt: async (id: number, receivedByUser: string, inspectionNotes?: string): Promise<WarehouseInboundReceiptDto> => {
    const q = new URLSearchParams();
    q.set('inspectedBy', receivedByUser);
    if (inspectionNotes) q.set('inspectionNotes', inspectionNotes);
    return request<WarehouseInboundReceiptDto>(`/warehouse-inventory/inbound-receipts/${id}/receive?${q.toString()}`, {
      method: 'POST',
    });
  },

getWarehouseOutboundDispatches: async (params?: {
    companyId?: number;
    warehouseStoreId?: number;
    status?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<WarehouseOutboundDispatchDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.warehouseStoreId) q.set('warehouseStoreId', String(params.warehouseStoreId));
    if (params?.status) q.set('status', params.status);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<WarehouseOutboundDispatchDto>>(`/warehouse-inventory/outbound-dispatches${query}`);
  },

getWarehouseOutboundDispatchById: async (id: number, companyId?: number): Promise<WarehouseOutboundDispatchDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<WarehouseOutboundDispatchDto>(`/warehouse-inventory/outbound-dispatches/${id}${q}`);
  },

createWarehouseOutboundDispatch: async (payload: CreateWarehouseOutboundDispatchDto): Promise<WarehouseOutboundDispatchDto> => {
    return request<WarehouseOutboundDispatchDto>('/warehouse-inventory/outbound-dispatches', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeAndDispatchOutbound: async (id: number, dispatchedByUser: string): Promise<WarehouseOutboundDispatchDto> => {
    const q = new URLSearchParams();
    q.set('dispatchedByUser', dispatchedByUser);
    return request<WarehouseOutboundDispatchDto>(`/warehouse-inventory/outbound-dispatches/${id}/authorize-and-dispatch?${q.toString()}`, {
      method: 'POST',
    });
  },

getPhysicalInventoryAudits: async (params?: {
    companyId?: number;
    warehouseStoreId?: number;
    status?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<PhysicalInventoryAuditDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.warehouseStoreId) q.set('warehouseStoreId', String(params.warehouseStoreId));
    if (params?.status) q.set('status', params.status);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<PhysicalInventoryAuditDto>>(`/warehouse-inventory/physical-audits${query}`);
  },

createPhysicalInventoryAudit: async (payload: CreatePhysicalInventoryAuditDto): Promise<PhysicalInventoryAuditDto> => {
    return request<PhysicalInventoryAuditDto>('/warehouse-inventory/physical-audits', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reconcilePhysicalAudit: async (id: number, payload: ReconcilePhysicalAuditDto): Promise<PhysicalInventoryAuditDto> => {
    return request<PhysicalInventoryAuditDto>('/warehouse-inventory/physical-audits/reconcile', {
      method: 'POST',
      body: JSON.stringify({ ...payload, physicalAuditId: (payload as any).physicalAuditId ?? id }),
    });
  },

getInventoryKardexMovements: async (params?: {
    companyId?: number;
    warehouseStoreId?: number;
    productCode?: string;
    startDate?: string;
    endDate?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<InventoryKardexMovementDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.warehouseStoreId) q.set('warehouseStoreId', String(params.warehouseStoreId));
    if (params?.productCode) q.set('productCode', params.productCode);
    if (params?.startDate) q.set('startDate', params.startDate);
    if (params?.endDate) q.set('endDate', params.endDate);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<InventoryKardexMovementDto>>(`/warehouse-inventory/kardex${query}`);
  },

getVendorContraReceiptsSummary: async (companyId?: number): Promise<VendorContraReceiptDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorContraReceiptDashboardSummaryDto>(`/vendor-contra-receipts/summary${q}`);
  },

getContraReceipts: async (params?: {
    companyId?: number;
    status?: string;
    search?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<VendorContraReceiptDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    if (params?.search) q.set('search', params.search);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<VendorContraReceiptDto>>(`/vendor-contra-receipts/contra-receipts${query}`);
  },

getContraReceiptById: async (id: number, companyId?: number): Promise<VendorContraReceiptDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorContraReceiptDto>(`/vendor-contra-receipts/contra-receipts/${id}${q}`);
  },

createContraReceipt: async (payload: CreateVendorContraReceiptDto): Promise<VendorContraReceiptDto> => {
    return request<VendorContraReceiptDto>('/vendor-contra-receipts/contra-receipts', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

approveContraReceipt: async (id: number, approvedBy: string, companyId?: number): Promise<VendorContraReceiptDto> => {
    const q = new URLSearchParams();
    q.set('approvedBy', approvedBy);
    if (companyId) q.set('companyId', String(companyId));
    return request<VendorContraReceiptDto>(`/vendor-contra-receipts/contra-receipts/${id}/approve?${q.toString()}`, {
      method: 'POST',
    });
  },

cancelContraReceipt: async (id: number, cancelledBy: string, cancellationReason: string, companyId?: number): Promise<VendorContraReceiptDto> => {
    const q = new URLSearchParams();
    q.set('cancelledBy', cancelledBy);
    q.set('cancellationReason', cancellationReason);
    if (companyId) q.set('companyId', String(companyId));
    return request<VendorContraReceiptDto>(`/vendor-contra-receipts/contra-receipts/${id}/cancel?${q.toString()}`, {
      method: 'POST',
    });
  },

getVendorTaxInvoices: async (params?: {
    companyId?: number;
    search?: string;
    onlyUnassigned?: boolean;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<VendorTaxInvoiceValidationDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.search) q.set('search', params.search);
    if (params?.onlyUnassigned !== undefined) q.set('onlyUnassigned', String(params.onlyUnassigned));
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<VendorTaxInvoiceValidationDto>>(`/vendor-contra-receipts/tax-invoices${query}`);
  },

registerVendorTaxInvoice: async (payload: RegisterVendorTaxInvoiceDto): Promise<VendorTaxInvoiceValidationDto> => {
    return request<VendorTaxInvoiceValidationDto>('/vendor-contra-receipts/tax-invoices', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

validateTaxInvoiceSatEfos: async (id: number, companyId?: number): Promise<VendorTaxInvoiceValidationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorTaxInvoiceValidationDto>(`/vendor-contra-receipts/tax-invoices/${id}/validate${q}`, {
      method: 'POST',
    });
  },

getDisbursementBeneficiaries: async (params?: {
    companyId?: number;
    search?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<DisbursementPaymentBeneficiaryDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.search) q.set('search', params.search);
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<DisbursementPaymentBeneficiaryDto>>(`/vendor-contra-receipts/beneficiaries${query}`);
  },

createDisbursementBeneficiary: async (payload: CreateDisbursementPaymentBeneficiaryDto): Promise<DisbursementPaymentBeneficiaryDto> => {
    return request<DisbursementPaymentBeneficiaryDto>('/vendor-contra-receipts/beneficiaries', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getDiotRecords: async (params?: {
    companyId?: number;
    year?: number;
    month?: number;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedResult<DiotTaxTransactionRecordDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.year) q.set('year', String(params.year));
    if (params?.month) q.set('month', String(params.month));
    if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<DiotTaxTransactionRecordDto>>(`/vendor-contra-receipts/diot-records${query}`);
  },

generateDiotBatchFile: async (payload: GenerateDiotBatchFileDto): Promise<DiotBatchPackageDto> => {
    return request<DiotBatchPackageDto>('/vendor-contra-receipts/diot-records/generate-batch', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getFirstMilePickupSummary: async (companyId?: number): Promise<FirstMilePickupDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FirstMilePickupDashboardSummaryDto>(`/first-mile-pickups/summary${q}`);
  },
};
