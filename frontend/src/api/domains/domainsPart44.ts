// Vortex ERP - API domainsPart44
// Clean Code & SOLID modularity (< 400 lines)

import { request, getActiveCompanyId } from '../baseClient';

export const domainsPart44 = {
tripSettlements: {
    getSettlements: async (companyId = getActiveCompanyId(), status?: string) => {
      const q = new URLSearchParams({ companyId: companyId.toString() });
      if (status) q.set('status', status);
      return request<import('../../types/modular-engine').PartnerTripSettlementDto[]>(`/settlements?${q}`);
    },
    getSettlementById: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').PartnerTripSettlementDto>(`/settlements/${id}?companyId=${companyId}`);
    },
    createSettlement: async (payload: import('../../types/modular-engine').CreatePartnerTripSettlementRequest) => {
      return request<import('../../types/modular-engine').PartnerTripSettlementDto>('/settlements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeSettlement: async (payload: import('../../types/modular-engine').AuthorizePartnerTripSettlementRequest) => {
      return request<import('../../types/modular-engine').PartnerTripSettlementDto>('/settlements/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    cancelSettlement: async (id: number, reason: string, companyId = getActiveCompanyId()) => {
      return request<{ message: string }>(`/settlements/${id}/cancel?companyId=${companyId}`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(reason),
      });
    },
    getLasherReceipts: async (companyId = getActiveCompanyId(), status?: string) => {
      const q = new URLSearchParams({ companyId: companyId.toString() });
      if (status) q.set('status', status);
      return request<import('../../types/modular-engine').CargoLasherReceiptDto[]>(`/settlements/lasher-receipts?${q}`);
    },
    createLasherReceipt: async (payload: import('../../types/modular-engine').CreateCargoLasherReceiptRequest) => {
      return request<import('../../types/modular-engine').CargoLasherReceiptDto>('/settlements/lasher-receipts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    groupLasherReceipts: async (payload: import('../../types/modular-engine').GroupCargoLasherReceiptsRequest) => {
      return request<import('../../types/modular-engine').CargoLasherReceiptGroupDto>('/settlements/lasher-receipts/group', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTreasuryLayouts: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').TreasurySettlementBankLayoutDto[]>(`/settlements/treasury-layouts?companyId=${companyId}`);
    },
    generateTreasuryLayout: async (payload: import('../../types/modular-engine').GenerateTreasuryLayoutRequest) => {
      return request<import('../../types/modular-engine').TreasurySettlementBankLayoutDto>('/settlements/treasury-layouts/generate', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

beneficiaries: {
    getBeneficiaries: async (companyId = getActiveCompanyId(), search?: string, status?: string, page = 1, pageSize = 20) => {
      const q = new URLSearchParams({
        companyId: companyId.toString(),
        page: page.toString(),
        pageSize: pageSize.toString(),
      });
      if (search) q.set('search', search);
      if (status) q.set('status', status);
      return request<import('../../types/modular-engine').PagedBeneficiariesDto>(`/accounts-payable/beneficiaries?${q}`);
    },
    getById: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').BeneficiaryMasterDto>(`/accounts-payable/beneficiaries/${id}?companyId=${companyId}`);
    },
    getByTaxId: async (taxId: string, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').BeneficiaryMasterDto>(`/accounts-payable/beneficiaries/rfc/${taxId}?companyId=${companyId}`);
    },
    create: async (payload: import('../../types/modular-engine').CreateBeneficiaryMasterRequest) => {
      return request<import('../../types/modular-engine').BeneficiaryMasterDto>('/accounts-payable/beneficiaries', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    update: async (id: number, payload: Partial<import('../../types/modular-engine').CreateBeneficiaryMasterRequest> & { id: number; companyId: number }) => {
      return request<import('../../types/modular-engine').BeneficiaryMasterDto>(`/accounts-payable/beneficiaries/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    delete: async (id: number, companyId = getActiveCompanyId()) => {
      return request<{ message: string }>(`/accounts-payable/beneficiaries/${id}?companyId=${companyId}`, {
        method: 'DELETE',
      });
    },
    addBankAccount: async (payload: import('../../types/modular-engine').CreateBeneficiaryBankAccountRequest) => {
      return request<import('../../types/modular-engine').BeneficiaryDisbursementAccountDto>('/accounts-payable/beneficiaries/bank-accounts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    verifyBankAccount: async (payload: import('../../types/modular-engine').VerifyBeneficiaryBankAccountRequest) => {
      return request<import('../../types/modular-engine').BeneficiaryDisbursementAccountDto>('/accounts-payable/beneficiaries/bank-accounts/verify', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    addContact: async (payload: import('../../types/modular-engine').CreateBeneficiaryContactRequest) => {
      return request<import('../../types/modular-engine').BeneficiaryContactDto>('/accounts-payable/beneficiaries/contacts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    addDocument: async (payload: import('../../types/modular-engine').CreateBeneficiaryDocumentRequest) => {
      return request<import('../../types/modular-engine').BeneficiaryDocumentAttachmentDto>('/accounts-payable/beneficiaries/documents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    validateTaxStatus: async (beneficiaryId: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').BeneficiaryTaxAndFiscalProfileDto>('/accounts-payable/beneficiaries/tax-status', {
        method: 'POST',
        body: JSON.stringify({ beneficiaryId, companyId }),
      });
    },
  },

vendorPayableMatching: {
    getInvoices: async (params?: { page?: number; pageSize?: number; status?: string; vendorSearch?: string; fromDate?: string; toDate?: string; companyId?: number }) => {
      const q = new URLSearchParams();
      if (params?.page) q.append('page', params.page.toString());
      if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
      if (params?.status) q.append('status', params.status);
      if (params?.vendorSearch) q.append('vendorSearch', params.vendorSearch);
      if (params?.fromDate) q.append('fromDate', params.fromDate);
      if (params?.toDate) q.append('toDate', params.toDate);
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').VendorPayableInvoiceDto[]; totalCount: number; pageNumber: number; pageSize: number }>(
        `/accounts-payable/invoices${queryStr}`,
        { headers: { 'X-Company-Id': (params?.companyId ?? 1).toString() } }
      );
    },
    getInvoiceById: async (id: number, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayableInvoiceDto>(`/accounts-payable/invoices/${id}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createInvoice: async (payload: import('../../types/modular-engine').CreateVendorPayableInvoiceRequest, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayableInvoiceDto>('/accounts-payable/invoices', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload),
      });
    },
    validateInvoice: async (payload: import('../../types/modular-engine').ValidateVendorInvoiceRequest, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayableInvoiceDto>('/accounts-payable/invoices/validate', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload),
      });
    },
    linkTrip: async (payload: import('../../types/modular-engine').LinkTripToInvoiceRequest, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayableTripAssociationDto>('/accounts-payable/invoices/link-trip', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload),
      });
    },
    matchPurchaseOrder: async (payload: import('../../types/modular-engine').MatchPurchaseOrderRequest, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayablePurchaseOrderMatchDto>('/accounts-payable/invoices/match-po', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload),
      });
    },
    applyPayment: async (payload: import('../../types/modular-engine').ApplyPaymentToInvoiceRequest, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayablePaymentApplicationDto>('/accounts-payable/invoices/apply-payment', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload),
      });
    },
    createCustomerNetting: async (payload: import('../../types/modular-engine').CreateCustomerNettingRequest, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayableCustomerNettingDto>('/accounts-payable/invoices/customer-netting', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload),
      });
    },
    splitInvoice: async (payload: import('../../types/modular-engine').SplitInvoiceRequest, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayableSplitRecordDto[]>('/accounts-payable/invoices/split', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload),
      });
    },
    getAgingSummary: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').AccountsPayableAgingSummaryDto>('/accounts-payable/invoices/aging-summary', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getExpenseConcepts: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').VendorPayableExpenseConceptDto[]>('/accounts-payable/invoices/expense-concepts', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    seed: async (companyId = getActiveCompanyId()) => {
      return request<boolean>('/accounts-payable/invoices/seed', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
  },
};
