// Vortex ERP - API methodsPart26
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddCartaPorteGoodItemDto, AddCartaPorteLocationDto, AddCartaPorteStretchDto, AddFreightOrderAttachmentDto, AddFreightOrderChargeDto, AddFreightOrderProductDto, CancelCartaPorte31Dto, CartaPorte31ComprobanteDto, CartaPorteCancellationLogDto, CartaPorteGoodItemDto, CartaPorteHighwayStretchDto, CartaPorteLocationDetailDto, CartaPorteSummaryDto, CloneFreightOrderDto, CreateCartaPorteComprobanteDto, CustomerFreightOrderDto, FreightOrderAttachmentDto, FreightOrderCloningLogDto, FreightOrderCommercialChargeDto, FreightOrderItemProductDto, InvoiceFreightOrderDto, MarkFreightOrderDeliveredDto, ReorderCartaPorteStretchesDto, SaveTripClosureTypeDto, SaveTripCostMatrixDto, SaveTripCostParametersDto, StampCartaPorte31Dto, TripClosureTypeDto, TripCostMatrixDto, TripCostParametersDto, TripCostsSummaryDto, TripProfitabilityAnalysisDto, UpdateCartaPorteStatusDto } from '../../types/modular-engine';

export const methodsPart26 = {
markFreightOrderDelivered: async (id: number, dto: MarkFreightOrderDeliveredDto): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>(`/freight-orders/orders/${id}/deliver`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

invoiceFreightOrder: async (id: number, dto: InvoiceFreightOrderDto): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>(`/freight-orders/orders/${id}/invoice`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cancelFreightOrder: async (id: number, cancelReason: string, cancelledByUser: string): Promise<CustomerFreightOrderDto> => {
    const q = new URLSearchParams({ cancelReason, cancelledByUser });
    return request<CustomerFreightOrderDto>(`/freight-orders/orders/${id}/cancel?${q.toString()}`, {
      method: 'POST',
    });
  },

getFreightOrderProducts: async (orderId: number): Promise<FreightOrderItemProductDto[]> => {
    return request<FreightOrderItemProductDto[]>(`/freight-orders/orders/${orderId}/products`);
  },

addFreightOrderProduct: async (orderId: number, dto: AddFreightOrderProductDto): Promise<FreightOrderItemProductDto> => {
    return request<FreightOrderItemProductDto>(`/freight-orders/orders/${orderId}/products`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

removeFreightOrderProduct: async (productId: number): Promise<boolean> => {
    return request<boolean>(`/freight-orders/products/${productId}`, {
      method: 'DELETE',
    });
  },

getFreightOrderCharges: async (orderId: number): Promise<FreightOrderCommercialChargeDto[]> => {
    return request<FreightOrderCommercialChargeDto[]>(`/freight-orders/orders/${orderId}/charges`);
  },

addFreightOrderCharge: async (orderId: number, dto: AddFreightOrderChargeDto): Promise<FreightOrderCommercialChargeDto> => {
    return request<FreightOrderCommercialChargeDto>(`/freight-orders/orders/${orderId}/charges`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFreightOrderAttachments: async (orderId: number): Promise<FreightOrderAttachmentDto[]> => {
    return request<FreightOrderAttachmentDto[]>(`/freight-orders/orders/${orderId}/attachments`);
  },

addFreightOrderAttachment: async (orderId: number, dto: AddFreightOrderAttachmentDto): Promise<FreightOrderAttachmentDto> => {
    return request<FreightOrderAttachmentDto>(`/freight-orders/orders/${orderId}/attachments`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cloneFreightOrder: async (dto: CloneFreightOrderDto): Promise<CustomerFreightOrderDto> => {
    return request<CustomerFreightOrderDto>('/freight-orders/orders/clone', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFreightOrderCloningLogs: async (companyId?: number): Promise<FreightOrderCloningLogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FreightOrderCloningLogDto[]>(`/freight-orders/cloning-logs${q}`);
  },

getCartaPorte31Summary: async (companyId?: number): Promise<CartaPorteSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CartaPorteSummaryDto>(`/carta-porte/summary${q}`);
  },

getCartaPorte31Comprobantes: async (companyId?: number, filter?: string, status?: string): Promise<CartaPorte31ComprobanteDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (filter) params.append('filter', filter);
    if (status) params.append('status', status);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<CartaPorte31ComprobanteDto[]>(`/carta-porte/comprobantes${q}`);
  },

getCartaPorte31ComprobanteById: async (id: number): Promise<CartaPorte31ComprobanteDto> => {
    return request<CartaPorte31ComprobanteDto>(`/carta-porte/comprobantes/${id}`);
  },

createCartaPorte31Comprobante: async (dto: CreateCartaPorteComprobanteDto): Promise<CartaPorte31ComprobanteDto> => {
    return request<CartaPorte31ComprobanteDto>('/carta-porte/comprobantes', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

updateCartaPorte31Status: async (id: number, dto: UpdateCartaPorteStatusDto): Promise<CartaPorte31ComprobanteDto> => {
    return request<CartaPorte31ComprobanteDto>(`/carta-porte/comprobantes/${id}/status`, {
      method: 'PUT',
      body: JSON.stringify(dto),
    });
  },

getCartaPorte31Locations: async (id: number): Promise<CartaPorteLocationDetailDto[]> => {
    return request<CartaPorteLocationDetailDto[]>(`/carta-porte/comprobantes/${id}/locations`);
  },

addCartaPorte31Location: async (id: number, dto: AddCartaPorteLocationDto): Promise<CartaPorteLocationDetailDto> => {
    return request<CartaPorteLocationDetailDto>(`/carta-porte/comprobantes/${id}/locations`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

deleteCartaPorte31Location: async (id: number): Promise<boolean> => {
    return request<boolean>(`/carta-porte/locations/${id}`, {
      method: 'DELETE',
    });
  },

getCartaPorte31Stretches: async (id: number): Promise<CartaPorteHighwayStretchDto[]> => {
    return request<CartaPorteHighwayStretchDto[]>(`/carta-porte/comprobantes/${id}/stretches`);
  },

addCartaPorte31Stretch: async (id: number, dto: AddCartaPorteStretchDto): Promise<CartaPorteHighwayStretchDto> => {
    return request<CartaPorteHighwayStretchDto>(`/carta-porte/comprobantes/${id}/stretches`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

deleteCartaPorte31Stretch: async (id: number): Promise<boolean> => {
    return request<boolean>(`/carta-porte/stretches/${id}`, {
      method: 'DELETE',
    });
  },

reorderCartaPorte31Stretches: async (id: number, dto: ReorderCartaPorteStretchesDto): Promise<CartaPorteHighwayStretchDto[]> => {
    return request<CartaPorteHighwayStretchDto[]>(`/carta-porte/comprobantes/${id}/stretches/reorder`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getCartaPorte31Goods: async (id: number): Promise<CartaPorteGoodItemDto[]> => {
    return request<CartaPorteGoodItemDto[]>(`/carta-porte/comprobantes/${id}/goods`);
  },

addCartaPorte31GoodItem: async (id: number, dto: AddCartaPorteGoodItemDto): Promise<CartaPorteGoodItemDto> => {
    return request<CartaPorteGoodItemDto>(`/carta-porte/comprobantes/${id}/goods`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

deleteCartaPorte31GoodItem: async (id: number): Promise<boolean> => {
    return request<boolean>(`/carta-porte/goods/${id}`, {
      method: 'DELETE',
    });
  },

validateCartaPorte31ForStamping: async (id: number): Promise<CartaPorte31ComprobanteDto> => {
    return request<CartaPorte31ComprobanteDto>(`/carta-porte/comprobantes/${id}/validate`, {
      method: 'POST',
    });
  },

stampCartaPorte31WithPac: async (id: number, dto: StampCartaPorte31Dto): Promise<CartaPorte31ComprobanteDto> => {
    return request<CartaPorte31ComprobanteDto>(`/carta-porte/comprobantes/${id}/stamp`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cancelCartaPorte31: async (id: number, dto: CancelCartaPorte31Dto): Promise<CartaPorte31ComprobanteDto> => {
    return request<CartaPorte31ComprobanteDto>(`/carta-porte/comprobantes/${id}/cancel`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getCartaPorte31CancellationLogs: async (companyId?: number): Promise<CartaPorteCancellationLogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CartaPorteCancellationLogDto[]>(`/carta-porte/cancellation-logs${q}`);
  },

getTripCostsSummary: async (companyId?: number): Promise<TripCostsSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripCostsSummaryDto>(`/trip-costs/summary${q}`);
  },

getTripCostParameters: async (companyId?: number): Promise<TripCostParametersDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripCostParametersDto>(`/trip-costs/parameters${q}`);
  },

saveTripCostParameters: async (dto: SaveTripCostParametersDto, companyId?: number): Promise<TripCostParametersDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripCostParametersDto>(`/trip-costs/parameters${q}`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getTripCostMatrices: async (companyId?: number): Promise<TripCostMatrixDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripCostMatrixDto[]>(`/trip-costs/matrices${q}`);
  },

saveTripCostMatrix: async (dto: SaveTripCostMatrixDto, companyId?: number): Promise<TripCostMatrixDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripCostMatrixDto>(`/trip-costs/matrices${q}`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

deleteTripCostMatrix: async (id: number): Promise<boolean> => {
    return request<boolean>(`/trip-costs/matrices/${id}`, {
      method: 'DELETE',
    });
  },

getTripClosureTypes: async (companyId?: number): Promise<TripClosureTypeDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripClosureTypeDto[]>(`/trip-costs/closure-types${q}`);
  },

saveTripClosureType: async (dto: SaveTripClosureTypeDto, companyId?: number): Promise<TripClosureTypeDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripClosureTypeDto>(`/trip-costs/closure-types${q}`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getPendingTariffTrips: async (companyId?: number): Promise<TripProfitabilityAnalysisDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripProfitabilityAnalysisDto[]>(`/trip-costs/pending-tariff${q}`);
  },

getAllTripsProfitability: async (companyId?: number): Promise<TripProfitabilityAnalysisDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripProfitabilityAnalysisDto[]>(`/trip-costs/trips${q}`);
  },

getTripProfitabilityById: async (id: number): Promise<TripProfitabilityAnalysisDto> => {
    return request<TripProfitabilityAnalysisDto>(`/trip-costs/trips/${id}`);
  },
};
