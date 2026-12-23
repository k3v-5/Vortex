// Vortex ERP - API domainsPart46
// Clean Code & SOLID modularity (< 400 lines)

import { request, getActiveCompanyId } from '../baseClient';

export const domainsPart46 = {
procurementWorkflow: {
    getPurchaseOrders: async (status?: string, vendorId?: number, companyId = getActiveCompanyId()) => {
      const params = new URLSearchParams();
      if (status) params.append('status', status);
      if (vendorId) params.append('vendorId', vendorId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ProcurementPurchaseOrderDto[]>(`/procurement/workflow/purchase-orders${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getPurchaseOrderById: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementPurchaseOrderDto>(`/procurement/workflow/purchase-orders/${id}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createPurchaseOrder: async (payload: import('../../types/modular-engine').CreateProcurementWorkflowOrderPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementPurchaseOrderDto>('/procurement/workflow/purchase-orders', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    authorizePurchaseOrder: async (id: number, payload: import('../../types/modular-engine').AuthorizePurchaseOrderPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementPurchaseOrderDto>(`/procurement/workflow/purchase-orders/${id}/authorize`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    rejectPurchaseOrder: async (id: number, payload: import('../../types/modular-engine').AuthorizePurchaseOrderPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementPurchaseOrderDto>(`/procurement/workflow/purchase-orders/${id}/reject`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getPurchaseOrderItems: async (id: number) => {
      return request<import('../../types/modular-engine').ProcurementPurchaseOrderItemDto[]>(`/procurement/workflow/purchase-orders/${id}/items`);
    },
    getVendorInvoices: async (purchaseOrderId?: number, vendorId?: number, companyId = getActiveCompanyId()) => {
      const params = new URLSearchParams();
      if (purchaseOrderId) params.append('purchaseOrderId', purchaseOrderId.toString());
      if (vendorId) params.append('vendorId', vendorId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ProcurementVendorInvoiceDto[]>(`/procurement/workflow/invoices${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    registerVendorInvoice: async (payload: import('../../types/modular-engine').RegisterProcurementInvoicePayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementVendorInvoiceDto>('/procurement/workflow/invoices', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getPurchasePayments: async (invoiceId?: number, companyId = getActiveCompanyId()) => {
      const q = invoiceId ? `?invoiceId=${invoiceId}` : '';
      return request<import('../../types/modular-engine').ProcurementPurchasePaymentDto[]>(`/procurement/workflow/payments${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    registerPurchasePayment: async (payload: import('../../types/modular-engine').RegisterPurchasePaymentPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementPurchasePaymentDto>('/procurement/workflow/payments', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    confirmPurchasePayment: async (id: number, confirmedBy: string, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementPurchasePaymentDto>(`/procurement/workflow/payments/${id}/confirm`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(confirmedBy)
      });
    },
    getVendorPriceLists: async (vendorId?: number, companyId = getActiveCompanyId()) => {
      const q = vendorId ? `?vendorId=${vendorId}` : '';
      return request<import('../../types/modular-engine').ProcurementVendorPriceListDto[]>(`/procurement/workflow/price-lists${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createVendorPriceList: async (payload: import('../../types/modular-engine').CreateVendorPriceListPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementVendorPriceListDto>('/procurement/workflow/price-lists', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getWarrantyProviders: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementWarrantyProviderDto[]>('/procurement/workflow/warranty-providers', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    registerWarrantyProvider: async (payload: import('../../types/modular-engine').RegisterWarrantyProviderPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementWarrantyProviderDto>('/procurement/workflow/warranty-providers', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getKpiSummary: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ProcurementKpiSummaryDto>('/procurement/workflow/kpi-summary', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
  },

electronicAccounting: {
    getAccounts: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicAccountDto[]>('/accounting/electronic/accounts', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createAccount: async (payload: import('../../types/modular-engine').CreateElectronicAccountPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicAccountDto>('/accounting/electronic/accounts', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getJournalVouchers: async (params?: { fiscalYear?: number; periodNumber?: number; voucherType?: string }, companyId = getActiveCompanyId()) => {
      const q = new URLSearchParams();
      if (params?.fiscalYear) q.set('fiscalYear', params.fiscalYear.toString());
      if (params?.periodNumber) q.set('periodNumber', params.periodNumber.toString());
      if (params?.voucherType) q.set('voucherType', params.voucherType);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ElectronicJournalVoucherDto[]>(`/accounting/electronic/vouchers${query}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getJournalVoucherById: async (id: number) => {
      return request<import('../../types/modular-engine').ElectronicJournalVoucherDto>(`/accounting/electronic/vouchers/${id}`);
    },
    createJournalVoucher: async (payload: import('../../types/modular-engine').CreateElectronicJournalVoucherPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicJournalVoucherDto>('/accounting/electronic/vouchers', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getPeriods: async (fiscalYear = new Date().getFullYear(), companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicAccountingPeriodDto[]>(`/accounting/electronic/periods?fiscalYear=${fiscalYear}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    changePeriodStatus: async (payload: import('../../types/modular-engine').ChangeElectronicAccountingPeriodStatusPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicAccountingPeriodDto>('/accounting/electronic/periods/status', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getTrialBalance: async (fiscalYear = new Date().getFullYear(), periodNumber = new Date().getMonth() + 1, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicTrialBalanceReportDto>(`/accounting/electronic/trial-balance?fiscalYear=${fiscalYear}&periodNumber=${periodNumber}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    generateSatXml: async (payload: import('../../types/modular-engine').GenerateElectronicSatXmlPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicSatXmlBatchDto>('/accounting/electronic/sat-xml', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getSatXmlBatches: async (fiscalYear = new Date().getFullYear(), companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicSatXmlBatchDto[]>(`/accounting/electronic/sat-xml?fiscalYear=${fiscalYear}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getSummary: async (fiscalYear = new Date().getFullYear(), companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ElectronicAccountingSummaryDto>(`/accounting/electronic/summary?fiscalYear=${fiscalYear}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
  },
};
