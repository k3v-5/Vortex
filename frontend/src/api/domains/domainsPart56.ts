// Vortex ERP - API domainsPart56
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart56 = {
fuelDiesel: {
    getKpis: async () => {
      return request<import('../../types/modular-engine').FuelDieselSummaryKpisDto>('/fuel-diesel/kpis');
    },
    getVouchers: async (status?: string, vehicleCode?: string, driverId?: number) => {
      const params = new URLSearchParams();
      if (status) params.append('status', status);
      if (vehicleCode) params.append('vehicleCode', vehicleCode);
      if (driverId) params.append('driverId', driverId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').FuelDispatchVoucherDto[]>(`/fuel-diesel/vouchers${query}`);
    },
    getVoucherById: async (id: number) => {
      return request<import('../../types/modular-engine').FuelDispatchVoucherDto>(`/fuel-diesel/vouchers/${id}`);
    },
    createVoucher: async (payload: import('../../types/modular-engine').CreateFuelDispatchVoucherRequest) => {
      return request<import('../../types/modular-engine').FuelDispatchVoucherDto>('/fuel-diesel/vouchers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeVoucher: async (payload: import('../../types/modular-engine').AuthorizeFuelVoucherRequest) => {
      return request<import('../../types/modular-engine').FuelDispatchVoucherDto>('/fuel-diesel/vouchers/authorize', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    cancelVoucher: async (id: number, cancelledBy: string, reason: string) => {
      return request<import('../../types/modular-engine').FuelDispatchVoucherDto>(
        `/fuel-diesel/vouchers/${id}/cancel?cancelledBy=${encodeURIComponent(cancelledBy)}&reason=${encodeURIComponent(reason)}`,
        { method: 'PUT' }
      );
    },
    getLoadings: async (status?: string, tripFolio?: string) => {
      const params = new URLSearchParams();
      if (status) params.append('status', status);
      if (tripFolio) params.append('tripFolio', tripFolio);
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').FuelLoadingEventDto[]>(`/fuel-diesel/loadings${query}`);
    },
    registerLoading: async (payload: import('../../types/modular-engine').RegisterFuelLoadingEventRequest) => {
      return request<import('../../types/modular-engine').FuelLoadingEventDto>('/fuel-diesel/loadings', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getStations: async (onlyActive?: boolean) => {
      const q = onlyActive !== undefined ? `?onlyActive=${onlyActive}` : '';
      return request<import('../../types/modular-engine').FuelGasStationDispensaryDto[]>(`/fuel-diesel/stations${q}`);
    },
    createStation: async (payload: import('../../types/modular-engine').CreateGasStationRequest) => {
      return request<import('../../types/modular-engine').FuelGasStationDispensaryDto>('/fuel-diesel/stations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAgreements: async (gasStationId?: number) => {
      const q = gasStationId ? `?gasStationId=${gasStationId}` : '';
      return request<import('../../types/modular-engine').FuelPriceAgreementDto[]>(`/fuel-diesel/agreements${q}`);
    },
    createAgreement: async (payload: import('../../types/modular-engine').CreatePriceAgreementRequest) => {
      return request<import('../../types/modular-engine').FuelPriceAgreementDto>('/fuel-diesel/agreements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getConciliations: async (matchStatus?: string) => {
      const q = matchStatus ? `?matchStatus=${encodeURIComponent(matchStatus)}` : '';
      return request<import('../../types/modular-engine').FuelInvoiceConciliationMatchDto[]>(`/fuel-diesel/conciliations${q}`);
    },
    conciliateInvoice: async (payload: import('../../types/modular-engine').ConciliateFuelInvoiceRequest) => {
      return request<import('../../types/modular-engine').FuelInvoiceConciliationMatchDto>('/fuel-diesel/conciliations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    passToAccountsPayable: async (payload: import('../../types/modular-engine').PassToAccountsPayableRequest) => {
      return request<import('../../types/modular-engine').FuelInvoiceConciliationMatchDto>('/fuel-diesel/conciliations/pass-cxp', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTelemetryEcm: async (vehicleCode?: string, tripFolio?: string) => {
      const params = new URLSearchParams();
      if (vehicleCode) params.append('vehicleCode', vehicleCode);
      if (tripFolio) params.append('tripFolio', tripFolio);
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').FuelTelemetryEcmComparisonDto[]>(`/fuel-diesel/telemetry-ecm${query}`);
    },
    registerTelemetryEcm: async (payload: import('../../types/modular-engine').RegisterEcmTelemetryComparisonRequest) => {
      return request<import('../../types/modular-engine').FuelTelemetryEcmComparisonDto>('/fuel-diesel/telemetry-ecm', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

advancedBilling: {
    getKpis: async () => {
      return request<import('../../types/modular-engine').AdvancedBillingSummaryKpisDto>('/advanced-billing/kpis');
    },
    getInvoices: async (search?: string, status?: string, fromDate?: string, toDate?: string) => {
      const params = new URLSearchParams();
      if (search) params.append('search', search);
      if (status) params.append('status', status);
      if (fromDate) params.append('fromDate', fromDate);
      if (toDate) params.append('toDate', toDate);
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').BillingInvoiceMasterDto[]>(`/advanced-billing/invoices${query}`);
    },
    getInvoiceById: async (id: number) => {
      return request<import('../../types/modular-engine').BillingInvoiceMasterDto>(`/advanced-billing/invoices/${id}`);
    },
    createInvoice: async (payload: import('../../types/modular-engine').CreateBillingInvoiceRequest) => {
      return request<import('../../types/modular-engine').BillingInvoiceMasterDto>('/advanced-billing/invoices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    stampInvoice: async (id: number) => {
      return request<import('../../types/modular-engine').BillingInvoiceMasterDto>(`/advanced-billing/invoices/${id}/stamp`, {
        method: 'POST',
      });
    },
    addOrdersToInvoice: async (id: number, payload: import('../../types/modular-engine').AddOrdersToInvoiceRequest) => {
      return request<import('../../types/modular-engine').BillingInvoiceMasterDto>(`/advanced-billing/invoices/${id}/add-orders`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    cancelInvoiceSat: async (id: number, payload: import('../../types/modular-engine').CancelInvoiceSatRequest) => {
      return request<import('../../types/modular-engine').BillingCancellationRecordDto>(`/advanced-billing/invoices/${id}/cancel`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    releaseRetainedInvoice: async (id: number, payload: import('../../types/modular-engine').ReleaseRetainedInvoiceRequest) => {
      return request<import('../../types/modular-engine').BillingInvoiceMasterDto>(`/advanced-billing/invoices/${id}/release`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPendingOrders: async (search?: string) => {
      const q = search ? `?search=${encodeURIComponent(search)}` : '';
      return request<import('../../types/modular-engine').BillingOrderLinkDto[]>(`/advanced-billing/pending-orders${q}`);
    },
    getConceptGroups: async (search?: string) => {
      const q = search ? `?search=${encodeURIComponent(search)}` : '';
      return request<import('../../types/modular-engine').BillingConceptGroupDto[]>(`/advanced-billing/concept-groups${q}`);
    },
    createConceptGroup: async (payload: import('../../types/modular-engine').CreateConceptGroupRequest) => {
      return request<import('../../types/modular-engine').BillingConceptGroupDto>('/advanced-billing/concept-groups', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getClientFrequencies: async (search?: string) => {
      const q = search ? `?search=${encodeURIComponent(search)}` : '';
      return request<import('../../types/modular-engine').BillingClientFrequencyConfigDto[]>(`/advanced-billing/client-frequencies${q}`);
    },
    setClientFrequency: async (payload: import('../../types/modular-engine').SetClientFrequencyRequest) => {
      return request<import('../../types/modular-engine').BillingClientFrequencyConfigDto>('/advanced-billing/client-frequencies', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVaultDocuments: async (docType?: string, search?: string) => {
      const params = new URLSearchParams();
      if (docType) params.append('docType', docType);
      if (search) params.append('search', search);
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').BillingVaultDocumentDto[]>(`/advanced-billing/vault-documents${query}`);
    },
    uploadVaultDocument: async (payload: import('../../types/modular-engine').UploadVaultDocumentRequest) => {
      return request<import('../../types/modular-engine').BillingVaultDocumentDto>('/advanced-billing/vault-documents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCancellations: async (search?: string) => {
      const q = search ? `?search=${encodeURIComponent(search)}` : '';
      return request<import('../../types/modular-engine').BillingCancellationRecordDto[]>(`/advanced-billing/cancellations${q}`);
    },
  },
};
