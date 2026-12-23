// Vortex ERP - API domainsPart76
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart76 = {
procurementPayments: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').ProcurementPaymentKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProcurementPaymentKpisDto>(`/procurement-payments/kpis${q}`);
    },
    getAuthorizations: async (companyId?: number): Promise<import('../../types/modular-engine').PurchaseOrderAuthorizationDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PurchaseOrderAuthorizationDto[]>(`/procurement-payments/authorizations${q}`);
    },
    createAuthorization: async (payload: import('../../types/modular-engine').CreatePurchaseOrderAuthorizationRequest, companyId?: number): Promise<import('../../types/modular-engine').PurchaseOrderAuthorizationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PurchaseOrderAuthorizationDto>(`/procurement-payments/authorizations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    decideAuthorization: async (payload: import('../../types/modular-engine').DecidePurchaseOrderAuthorizationRequest, companyId?: number): Promise<import('../../types/modular-engine').PurchaseOrderAuthorizationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PurchaseOrderAuthorizationDto>(`/procurement-payments/authorizations/decide${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLineItems: async (purchaseOrderId: number, companyId?: number): Promise<import('../../types/modular-engine').PurchaseOrderLineItemDto[]> => {
      const q = new URLSearchParams({ purchaseOrderId: String(purchaseOrderId) });
      if (companyId) q.set('companyId', String(companyId));
      return request<import('../../types/modular-engine').PurchaseOrderLineItemDto[]>(`/procurement-payments/line-items?${q.toString()}`);
    },
    createLineItem: async (payload: import('../../types/modular-engine').CreatePurchaseOrderLineItemRequest, companyId?: number): Promise<import('../../types/modular-engine').PurchaseOrderLineItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PurchaseOrderLineItemDto>(`/procurement-payments/line-items${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInvoiceLinks: async (companyId?: number): Promise<import('../../types/modular-engine').InvoicePurchaseOrderLinkDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InvoicePurchaseOrderLinkDto[]>(`/procurement-payments/invoice-links${q}`);
    },
    linkInvoice: async (payload: import('../../types/modular-engine').LinkInvoicePurchaseOrderRequest, companyId?: number): Promise<import('../../types/modular-engine').InvoicePurchaseOrderLinkDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InvoicePurchaseOrderLinkDto>(`/procurement-payments/invoice-links${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInvoiceParts: async (supplierInvoiceId: number, companyId?: number): Promise<import('../../types/modular-engine').InvoicePartRelationshipDto[]> => {
      const q = new URLSearchParams({ invoiceId: String(supplierInvoiceId) });
      if (companyId) q.set('companyId', String(companyId));
      return request<import('../../types/modular-engine').InvoicePartRelationshipDto[]>(`/procurement-payments/invoice-parts?${q.toString()}`);
    },
    createInvoicePart: async (payload: import('../../types/modular-engine').CreateInvoicePartRelationshipRequest, companyId?: number): Promise<import('../../types/modular-engine').InvoicePartRelationshipDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InvoicePartRelationshipDto>(`/procurement-payments/invoice-parts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPaymentBatches: async (companyId?: number): Promise<import('../../types/modular-engine').PaymentSchedulingBatchDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PaymentSchedulingBatchDto[]>(`/procurement-payments/payment-batches${q}`);
    },
    createPaymentBatch: async (payload: import('../../types/modular-engine').CreatePaymentSchedulingBatchRequest, companyId?: number): Promise<import('../../types/modular-engine').PaymentSchedulingBatchDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PaymentSchedulingBatchDto>(`/procurement-payments/payment-batches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBatchItems: async (batchId: number, companyId?: number): Promise<import('../../types/modular-engine').PaymentSchedulingItemDto[]> => {
      const q = new URLSearchParams({ batchId: String(batchId) });
      if (companyId) q.set('companyId', String(companyId));
      return request<import('../../types/modular-engine').PaymentSchedulingItemDto[]>(`/procurement-payments/payment-items?${q.toString()}`);
    },
    addBatchItem: async (payload: import('../../types/modular-engine').AddPaymentSchedulingItemRequest, companyId?: number): Promise<import('../../types/modular-engine').PaymentSchedulingItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PaymentSchedulingItemDto>(`/procurement-payments/payment-items${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDisbursements: async (companyId?: number): Promise<import('../../types/modular-engine').MassivePaymentDisbursementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MassivePaymentDisbursementDto[]>(`/procurement-payments/disbursements${q}`);
    },
    executeDisbursement: async (payload: import('../../types/modular-engine').ExecuteMassivePaymentDisbursementRequest, companyId?: number): Promise<import('../../types/modular-engine').MassivePaymentDisbursementDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MassivePaymentDisbursementDto>(`/procurement-payments/disbursements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRequisitions: async (companyId?: number): Promise<import('../../types/modular-engine').WarehousePurchaseRequisitionDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehousePurchaseRequisitionDto[]>(`/procurement-payments/requisitions${q}`);
    },
    createRequisition: async (payload: import('../../types/modular-engine').CreateWarehousePurchaseRequisitionRequest, companyId?: number): Promise<import('../../types/modular-engine').WarehousePurchaseRequisitionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehousePurchaseRequisitionDto>(`/procurement-payments/requisitions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getGoodsReceipts: async (companyId?: number): Promise<import('../../types/modular-engine').GoodsReceiptConfirmationDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GoodsReceiptConfirmationDto[]>(`/procurement-payments/receipts${q}`);
    },
    createGoodsReceipt: async (payload: import('../../types/modular-engine').CreateGoodsReceiptConfirmationRequest, companyId?: number): Promise<import('../../types/modular-engine').GoodsReceiptConfirmationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GoodsReceiptConfirmationDto>(`/procurement-payments/receipts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    liberateGoodsReceipt: async (receiptId: number, companyId?: number): Promise<import('../../types/modular-engine').GoodsReceiptConfirmationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GoodsReceiptConfirmationDto>(`/procurement-payments/receipts/${receiptId}/liberate${q}`, {
        method: 'POST',
      });
    },
  },
};
