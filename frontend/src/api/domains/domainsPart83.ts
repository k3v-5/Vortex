// Vortex ERP - API domainsPart83
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart83 = {
customerPortalTracking: {
    getKpis: async (): Promise<import('../../types/modular-engine').CustomerPortalKpisDto> => {
      return request<import('../../types/modular-engine').CustomerPortalKpisDto>('/customer-portal-tracking/kpis');
    },
    getShipments: async (params?: { customerId?: number; status?: string; search?: string; pageNumber?: number; pageSize?: number }): Promise<{ items: import('../../types/modular-engine').FreightShipmentTrackingDto[]; totalCount: number }> => {
      const sp = new URLSearchParams();
      if (params?.customerId) sp.append('customerId', params.customerId.toString());
      if (params?.status) sp.append('status', params.status);
      if (params?.search) sp.append('search', params.search);
      if (params?.pageNumber) sp.append('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) sp.append('pageSize', params.pageSize.toString());
      const query = sp.toString() ? `?${sp.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').FreightShipmentTrackingDto[]; totalCount: number }>(`/customer-portal-tracking/shipments${query}`);
    },
    getShipmentByFolio: async (folio: string): Promise<import('../../types/modular-engine').FreightShipmentTrackingDto> => {
      return request<import('../../types/modular-engine').FreightShipmentTrackingDto>(`/customer-portal-tracking/shipments/${encodeURIComponent(folio)}`);
    },
    createShipment: async (payload: import('../../types/modular-engine').CreateFreightShipmentRequest): Promise<import('../../types/modular-engine').FreightShipmentTrackingDto> => {
      return request<import('../../types/modular-engine').FreightShipmentTrackingDto>('/customer-portal-tracking/shipments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    recordGpsPosition: async (payload: import('../../types/modular-engine').RecordGpsPositionRequest): Promise<import('../../types/modular-engine').GpsAssetPositionDto> => {
      return request<import('../../types/modular-engine').GpsAssetPositionDto>('/customer-portal-tracking/positions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRecentPositions: async (vehicleEconomic?: string, limit: number = 50): Promise<import('../../types/modular-engine').GpsAssetPositionDto[]> => {
      const sp = new URLSearchParams();
      if (vehicleEconomic) sp.append('vehicleEconomic', vehicleEconomic);
      sp.append('limit', limit.toString());
      return request<import('../../types/modular-engine').GpsAssetPositionDto[]>(`/customer-portal-tracking/positions/recent?${sp.toString()}`);
    },
    recordCheckpoint: async (payload: import('../../types/modular-engine').RecordCheckpointEventRequest): Promise<import('../../types/modular-engine').FreightCheckpointEventDto> => {
      return request<import('../../types/modular-engine').FreightCheckpointEventDto>('/customer-portal-tracking/checkpoints', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getShipmentCheckpoints: async (shipmentId: number): Promise<import('../../types/modular-engine').FreightCheckpointEventDto[]> => {
      return request<import('../../types/modular-engine').FreightCheckpointEventDto[]>(`/customer-portal-tracking/checkpoints/${shipmentId}`);
    },
    registerEvidence: async (payload: import('../../types/modular-engine').RegisterDeliveryProofRequest): Promise<import('../../types/modular-engine').DeliveryProofEvidenceDto> => {
      return request<import('../../types/modular-engine').DeliveryProofEvidenceDto>('/customer-portal-tracking/evidence', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEvidences: async (shipmentId?: number, customerId?: number): Promise<import('../../types/modular-engine').DeliveryProofEvidenceDto[]> => {
      const sp = new URLSearchParams();
      if (shipmentId) sp.append('shipmentId', shipmentId.toString());
      if (customerId) sp.append('customerId', customerId.toString());
      const query = sp.toString() ? `?${sp.toString()}` : '';
      return request<import('../../types/modular-engine').DeliveryProofEvidenceDto[]>(`/customer-portal-tracking/evidence${query}`);
    },
    resolveAlert: async (payload: import('../../types/modular-engine').ResolveSuatAlertRequest): Promise<import('../../types/modular-engine').SuatSecurityAlertDto> => {
      return request<import('../../types/modular-engine').SuatSecurityAlertDto>('/customer-portal-tracking/alerts/resolve', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getActiveAlerts: async (): Promise<import('../../types/modular-engine').SuatSecurityAlertDto[]> => {
      return request<import('../../types/modular-engine').SuatSecurityAlertDto[]>('/customer-portal-tracking/alerts/active');
    },
    getAccountStatements: async (params?: { customerId?: number; status?: string; pageNumber?: number; pageSize?: number }): Promise<{ items: import('../../types/modular-engine').CustomerAccountStatementItemDto[]; totalCount: number }> => {
      const sp = new URLSearchParams();
      if (params?.customerId) sp.append('customerId', params.customerId.toString());
      if (params?.status) sp.append('status', params.status);
      if (params?.pageNumber) sp.append('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) sp.append('pageSize', params.pageSize.toString());
      const query = sp.toString() ? `?${sp.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').CustomerAccountStatementItemDto[]; totalCount: number }>(`/customer-portal-tracking/account-statements${query}`);
    },
    getPayments: async (customerId: number): Promise<import('../../types/modular-engine').CustomerPaymentReceiptDto[]> => {
      return request<import('../../types/modular-engine').CustomerPaymentReceiptDto[]>(`/customer-portal-tracking/payments/${customerId}`);
    },
    createGeofence: async (payload: import('../../types/modular-engine').CreateCustomerGeofenceRequest): Promise<import('../../types/modular-engine').CustomerGeofenceLocationDto> => {
      return request<import('../../types/modular-engine').CustomerGeofenceLocationDto>('/customer-portal-tracking/geofences', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getGeofences: async (customerId?: number): Promise<import('../../types/modular-engine').CustomerGeofenceLocationDto[]> => {
      const q = customerId ? `?customerId=${customerId}` : '';
      return request<import('../../types/modular-engine').CustomerGeofenceLocationDto[]>(`/customer-portal-tracking/geofences${q}`);
    },
    createPortalAccount: async (payload: import('../../types/modular-engine').CreateCustomerPortalAccountRequest): Promise<import('../../types/modular-engine').CustomerPortalAccountDto> => {
      return request<import('../../types/modular-engine').CustomerPortalAccountDto>('/customer-portal-tracking/accounts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPortalAccounts: async (customerId?: number, pageNumber: number = 1, pageSize: number = 20): Promise<{ items: import('../../types/modular-engine').CustomerPortalAccountDto[]; totalCount: number }> => {
      const sp = new URLSearchParams();
      if (customerId) sp.append('customerId', customerId.toString());
      sp.append('pageNumber', pageNumber.toString());
      sp.append('pageSize', pageSize.toString());
      return request<{ items: import('../../types/modular-engine').CustomerPortalAccountDto[]; totalCount: number }>(`/customer-portal-tracking/accounts?${sp.toString()}`);
    },
  },

commercialAgreementsPricing: {
    getKpis: async (): Promise<import('../../types/modular-engine').PricingAgreementKpisDto> => {
      return request<import('../../types/modular-engine').PricingAgreementKpisDto>('/commercial-agreements-pricing/kpis');
    },
    getAgreements: async (status?: string): Promise<import('../../types/modular-engine').CommercialFreightAgreementDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').CommercialFreightAgreementDto[]>(`/commercial-agreements-pricing/agreements${q}`);
    },
    getAgreementById: async (id: number): Promise<import('../../types/modular-engine').CommercialFreightAgreementDto> => {
      return request<import('../../types/modular-engine').CommercialFreightAgreementDto>(`/commercial-agreements-pricing/agreements/${id}`);
    },
    createAgreement: async (payload: import('../../types/modular-engine').CreateCommercialFreightAgreementRequest): Promise<import('../../types/modular-engine').CommercialFreightAgreementDto> => {
      return request<import('../../types/modular-engine').CommercialFreightAgreementDto>('/commercial-agreements-pricing/agreements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    addAgreementRoute: async (id: number, payload: import('../../types/modular-engine').CreateAgreementRouteTariffItemRequest): Promise<import('../../types/modular-engine').AgreementRouteTariffItemDto> => {
      return request<import('../../types/modular-engine').AgreementRouteTariffItemDto>(`/commercial-agreements-pricing/agreements/${id}/routes`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    processApproval: async (id: number, payload: import('../../types/modular-engine').ProcessAgreementApprovalRequest): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>(`/commercial-agreements-pricing/agreements/${id}/approval`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getQuotes: async (status?: string): Promise<import('../../types/modular-engine').FreightPricingQuoteDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').FreightPricingQuoteDto[]>(`/commercial-agreements-pricing/quotes${q}`);
    },
    getQuoteById: async (id: number): Promise<import('../../types/modular-engine').FreightPricingQuoteDto> => {
      return request<import('../../types/modular-engine').FreightPricingQuoteDto>(`/commercial-agreements-pricing/quotes/${id}`);
    },
    createQuote: async (payload: import('../../types/modular-engine').CreateFreightPricingQuoteRequest): Promise<import('../../types/modular-engine').FreightPricingQuoteDto> => {
      return request<import('../../types/modular-engine').FreightPricingQuoteDto>('/commercial-agreements-pricing/quotes', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    acceptQuote: async (id: number, user?: string): Promise<{ success: boolean }> => {
      const q = user ? `?user=${encodeURIComponent(user)}` : '';
      return request<{ success: boolean }>(`/commercial-agreements-pricing/quotes/${id}/accept${q}`, {
        method: 'POST',
      });
    },
    rejectQuote: async (id: number, reason?: string, user?: string): Promise<{ success: boolean }> => {
      const sp = new URLSearchParams();
      if (reason) sp.append('reason', reason);
      if (user) sp.append('user', user);
      return request<{ success: boolean }>(`/commercial-agreements-pricing/quotes/${id}/reject?${sp.toString()}`, {
        method: 'POST',
      });
    },
    runSimulation: async (payload: import('../../types/modular-engine').RunFreightPricingSimulationRequest): Promise<import('../../types/modular-engine').FreightPricingSimulationDto> => {
      return request<import('../../types/modular-engine').FreightPricingSimulationDto>('/commercial-agreements-pricing/quotes/simulate', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getKmTariffs: async (vehicleType?: string): Promise<import('../../types/modular-engine').DynamicKmTariffMatrixDto[]> => {
      const q = vehicleType ? `?vehicleType=${encodeURIComponent(vehicleType)}` : '';
      return request<import('../../types/modular-engine').DynamicKmTariffMatrixDto[]>(`/commercial-agreements-pricing/tariffs/km${q}`);
    },
    upsertKmTariff: async (payload: import('../../types/modular-engine').UpsertDynamicKmTariffRequest): Promise<import('../../types/modular-engine').DynamicKmTariffMatrixDto> => {
      return request<import('../../types/modular-engine').DynamicKmTariffMatrixDto>('/commercial-agreements-pricing/tariffs/km', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getManueverTariffs: async (): Promise<import('../../types/modular-engine').ManueverChargeTariffDto[]> => {
      return request<import('../../types/modular-engine').ManueverChargeTariffDto[]>('/commercial-agreements-pricing/tariffs/manuevers');
    },
    upsertManueverTariff: async (payload: import('../../types/modular-engine').UpsertManueverChargeTariffRequest): Promise<import('../../types/modular-engine').ManueverChargeTariffDto> => {
      return request<import('../../types/modular-engine').ManueverChargeTariffDto>('/commercial-agreements-pricing/tariffs/manuevers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getClauses: async (): Promise<import('../../types/modular-engine').FreightQuoteClauseDto[]> => {
      return request<import('../../types/modular-engine').FreightQuoteClauseDto[]>('/commercial-agreements-pricing/clauses');
    },
    getParameters: async (): Promise<import('../../types/modular-engine').PricingSystemParameterDto[]> => {
      return request<import('../../types/modular-engine').PricingSystemParameterDto[]>('/commercial-agreements-pricing/parameters');
    },
    sendQuoteEmail: async (payload: import('../../types/modular-engine').SendQuoteEmailRequest): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>('/commercial-agreements-pricing/quotes/send-email', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
