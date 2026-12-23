// Vortex ERP - API domainsPart75
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart75 = {
dealerNetwork: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').DealerNetworkKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DealerNetworkKpisDto>(`/dealer-network/kpis${q}`);
    },
    getDealers: async (companyId?: number): Promise<import('../../types/modular-engine').AutomotiveDealerDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AutomotiveDealerDto[]>(`/dealer-network/dealers${q}`);
    },
    createDealer: async (payload: import('../../types/modular-engine').CreateAutomotiveDealerRequest, companyId?: number): Promise<import('../../types/modular-engine').AutomotiveDealerDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AutomotiveDealerDto>(`/dealer-network/dealers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRelationships: async (companyId?: number, dealerId?: number): Promise<import('../../types/modular-engine').DealerClientRelationshipDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (dealerId) params.append('dealerId', dealerId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').DealerClientRelationshipDto[]>(`/dealer-network/relationships${q}`);
    },
    createRelationship: async (payload: import('../../types/modular-engine').CreateDealerClientRelationshipRequest, companyId?: number): Promise<import('../../types/modular-engine').DealerClientRelationshipDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DealerClientRelationshipDto>(`/dealer-network/relationships${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTransitUnits: async (companyId?: number, dealerId?: number): Promise<import('../../types/modular-engine').DealerTransitUnitDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (dealerId) params.append('dealerId', dealerId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').DealerTransitUnitDto[]>(`/dealer-network/transit-units${q}`);
    },
    registerTransitUnit: async (payload: import('../../types/modular-engine').RegisterDealerTransitUnitRequest, companyId?: number): Promise<import('../../types/modular-engine').DealerTransitUnitDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DealerTransitUnitDto>(`/dealer-network/transit-units${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateTransitStatus: async (payload: import('../../types/modular-engine').UpdateTransitStatusRequest, companyId?: number): Promise<import('../../types/modular-engine').DealerTransitUnitDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DealerTransitUnitDto>(`/dealer-network/transit-units/status${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getOrderPricings: async (companyId?: number, orderId?: number): Promise<import('../../types/modular-engine').FreightOrderPricingDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (orderId) params.append('orderId', orderId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').FreightOrderPricingDto[]>(`/dealer-network/order-pricings${q}`);
    },
    createOrderPricing: async (payload: import('../../types/modular-engine').CreateFreightOrderPricingRequest, companyId?: number): Promise<import('../../types/modular-engine').FreightOrderPricingDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FreightOrderPricingDto>(`/dealer-network/order-pricings${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    modifyOrderPricing: async (payload: import('../../types/modular-engine').ModifyFreightOrderPricingRequest, companyId?: number): Promise<import('../../types/modular-engine').FreightOrderPricingDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FreightOrderPricingDto>(`/dealer-network/order-pricings/modify${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPricingHistories: async (orderId: number, companyId?: number): Promise<import('../../types/modular-engine').FreightOrderPricingHistoryDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FreightOrderPricingHistoryDto[]>(`/dealer-network/order-pricings/${orderId}/histories${q}`);
    },
    getAgreementPricings: async (companyId?: number): Promise<import('../../types/modular-engine').CommercialAgreementPricingDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialAgreementPricingDto[]>(`/dealer-network/agreement-pricings${q}`);
    },
    createAgreementPricing: async (payload: import('../../types/modular-engine').CreateCommercialAgreementPricingRequest, companyId?: number): Promise<import('../../types/modular-engine').CommercialAgreementPricingDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialAgreementPricingDto>(`/dealer-network/agreement-pricings${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDirectPaymentAgreements: async (companyId?: number): Promise<import('../../types/modular-engine').DirectPaymentAgreementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DirectPaymentAgreementDto[]>(`/dealer-network/direct-payment-agreements${q}`);
    },
    createDirectPaymentAgreement: async (payload: import('../../types/modular-engine').CreateDirectPaymentAgreementRequest, companyId?: number): Promise<import('../../types/modular-engine').DirectPaymentAgreementDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DirectPaymentAgreementDto>(`/dealer-network/direct-payment-agreements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getProjects: async (companyId?: number): Promise<import('../../types/modular-engine').LogisticsProjectDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsProjectDto[]>(`/dealer-network/projects${q}`);
    },
    createProject: async (payload: import('../../types/modular-engine').CreateLogisticsProjectRequest, companyId?: number): Promise<import('../../types/modular-engine').LogisticsProjectDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsProjectDto>(`/dealer-network/projects${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPlacements: async (companyId?: number): Promise<import('../../types/modular-engine').DistributionPlacementOrderDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DistributionPlacementOrderDto[]>(`/dealer-network/placements${q}`);
    },
    createPlacement: async (payload: import('../../types/modular-engine').CreateDistributionPlacementOrderRequest, companyId?: number): Promise<import('../../types/modular-engine').DistributionPlacementOrderDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DistributionPlacementOrderDto>(`/dealer-network/placements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
