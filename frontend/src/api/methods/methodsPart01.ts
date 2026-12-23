// Vortex ERP - API methodsPart01
// Clean Code & SOLID modularity (< 400 lines)

import { request, fetchWithAuth, getActiveCompanyId } from '../baseClient';
import type { AuthTokenResponseDto, CurrentAuthContextDto, CurrentUserContextDto, LoginRequestDto, MenuNodeDto, RefreshTokenRequestDto } from '../apiTypes';
import type { AddPurchaseOrderItemPayload, AddWorkOrderPartPayload, AddWorkOrderTaskPayload, AssignmentOrderDetails, AssignmentOrderSummary, BrowserMetadata, BrowserQueryParams, CreateAssignmentOrderPayload, CreatePurchaseOrderPayload, CreateWorkOrderPayload, LookupItem, LookupMetadata, PagedResult, PurchaseOrderDetails, PurchaseOrderSummary, WorkOrderDetails, WorkOrderSummary } from '../../types/modular-engine';

export const methodsPart01 = {
login: async (payload: LoginRequestDto): Promise<AuthTokenResponseDto> => {
    return request<AuthTokenResponseDto>('/auth/login', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

refresh: async (payload: RefreshTokenRequestDto): Promise<AuthTokenResponseDto> => {
    return request<AuthTokenResponseDto>('/auth/refresh', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

logout: async (payload?: RefreshTokenRequestDto): Promise<{ message: string }> => {
    return request<{ message: string }>('/auth/logout', {
      method: 'POST',
      body: JSON.stringify(payload || { refreshToken: '' }),
    });
  },

getCurrentUser: async (): Promise<CurrentAuthContextDto> => {
    return request<CurrentAuthContextDto>('/auth/me');
  },

getUserMenu: async (userId?: number, companyId?: number, lang: string = 'en'): Promise<MenuNodeDto[]> => {
    const params = new URLSearchParams();
    if (userId) params.set('userId', userId.toString());
    const cId = companyId || getActiveCompanyId();
    if (cId) params.set('companyId', cId.toString());
    if (lang) params.set('lang', lang);
    return request<MenuNodeDto[]>(`/navigation/user-menu?${params.toString()}`);
  },

getUserContext: async (userId?: number, companyId?: number): Promise<CurrentUserContextDto> => {
    const params = new URLSearchParams();
    if (userId) params.set('userId', userId.toString());
    const cId = companyId || getActiveCompanyId();
    if (cId) params.set('companyId', cId.toString());
    return request<CurrentUserContextDto>(`/navigation/user-context?${params.toString()}`);
  },

getAvailableLookups: async (): Promise<string[]> => {
    return request<string[]>('/lookups');
  },

getLookupMetadata: async (key: string): Promise<LookupMetadata> => {
    return request<LookupMetadata>(`/lookups/${encodeURIComponent(key)}/metadata`);
  },

searchLookup: async (
    key: string,
    filter?: string,
    companyId?: number,
    limit?: number
  ): Promise<LookupItem[]> => {
    const params = new URLSearchParams();
    if (filter) params.set('filter', filter);
    if (companyId) params.set('companyId', companyId.toString());
    if (limit) params.set('limit', limit.toString());

    const query = params.toString() ? `?${params.toString()}` : '';
    return request<LookupItem[]>(`/lookups/${encodeURIComponent(key)}${query}`);
  },

getAvailableBrowsers: async (): Promise<string[]> => {
    return request<string[]>('/browsers');
  },

getBrowserMetadata: async (key: string): Promise<BrowserMetadata> => {
    return request<BrowserMetadata>(`/browsers/${encodeURIComponent(key)}/metadata`);
  },

queryBrowser: async <T = Record<string, unknown>>(
    key: string,
    params: BrowserQueryParams
  ): Promise<PagedResult<T>> => {
    return request<PagedResult<T>>(`/browsers/${encodeURIComponent(key)}/query`, {
      method: 'POST',
      body: JSON.stringify(params),
    });
  },

exportBrowser: async <T = Record<string, unknown>>(
    key: string,
    params: BrowserQueryParams
  ): Promise<{ items?: T[]; csvText?: string }> => {
    const response = await fetchWithAuth(`/browsers/${encodeURIComponent(key)}/export`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Accept: 'application/json, text/csv',
      },
      body: JSON.stringify(params),
    });

    if (!response.ok) {
      let message = `HTTP ${response.status} ${response.statusText}`;
      try {
        const errJson = await response.json();
        message = errJson?.error || errJson?.detail || errJson?.title || message;
      } catch {
        // Non-JSON error response
      }
      const err = new Error(message) as Error & { status?: number };
      err.status = response.status;
      throw err;
    }

    const contentType = response.headers.get('content-type') || '';
    if (contentType.includes('text/csv')) {
      return { csvText: await response.text() };
    }

    const json = await response.json();
    if (Array.isArray(json)) {
      return { items: json as T[] };
    }
    return { items: (json?.items || []) as T[] };
  },

getAssignmentOrders: async (
    companyId: number = getActiveCompanyId(),
    status?: string
  ): Promise<AssignmentOrderSummary[]> => {
    const params = new URLSearchParams({ companyId: companyId.toString() });
    if (status) params.set('status', status);
    return request<AssignmentOrderSummary[]>(`/assignment-orders?${params.toString()}`);
  },

getAssignmentOrderById: async (id: number): Promise<AssignmentOrderDetails> => {
    return request<AssignmentOrderDetails>(`/assignment-orders/${id}`);
  },

createAssignmentOrder: async (payload: CreateAssignmentOrderPayload): Promise<number> => {
    return request<number>('/assignment-orders', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateAssignmentOrderStatus: async (
    id: number,
    newStatus: string,
    reason?: string
  ): Promise<boolean> => {
    return request<boolean>(`/assignment-orders/${id}/status`, {
      method: 'PUT',
      body: JSON.stringify({ newStatus, reason }),
    });
  },

dispatchAssignmentOrder: async (id: number): Promise<boolean> => {
    return request<boolean>(`/assignment-orders/${id}/dispatch`, {
      method: 'POST',
    });
  },

getWorkOrders: async (
    companyId: number = getActiveCompanyId(),
    status?: string
  ): Promise<WorkOrderSummary[]> => {
    const params = new URLSearchParams({ companyId: companyId.toString() });
    if (status) params.set('status', status);
    return request<WorkOrderSummary[]>(`/work-orders?${params.toString()}`);
  },

getWorkOrderById: async (id: number): Promise<WorkOrderDetails> => {
    return request<WorkOrderDetails>(`/work-orders/${id}`);
  },

createWorkOrder: async (payload: CreateWorkOrderPayload): Promise<number> => {
    return request<number>('/work-orders', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateWorkOrderStatus: async (
    id: number,
    newStatus: string,
    reason?: string
  ): Promise<boolean> => {
    return request<boolean>(`/work-orders/${id}/status`, {
      method: 'PUT',
      body: JSON.stringify({ newStatus, reason }),
    });
  },

addWorkOrderTask: async (
    id: number,
    payload: AddWorkOrderTaskPayload
  ): Promise<boolean> => {
    return request<boolean>(`/work-orders/${id}/tasks`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addWorkOrderPart: async (
    id: number,
    payload: AddWorkOrderPartPayload
  ): Promise<boolean> => {
    return request<boolean>(`/work-orders/${id}/parts`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeWorkOrder: async (id: number): Promise<boolean> => {
    return request<boolean>(`/work-orders/${id}/authorize`, {
      method: 'POST',
    });
  },

startWorkOrderExecution: async (id: number): Promise<boolean> => {
    return request<boolean>(`/work-orders/${id}/start`, {
      method: 'POST',
    });
  },

getPurchaseOrders: async (
    companyId: number = getActiveCompanyId(),
    status?: string
  ): Promise<PurchaseOrderSummary[]> => {
    const params = new URLSearchParams({ companyId: companyId.toString() });
    if (status) params.set('status', status);
    return request<PurchaseOrderSummary[]>(`/purchase-orders?${params.toString()}`);
  },

getPurchaseOrderById: async (id: number): Promise<PurchaseOrderDetails> => {
    return request<PurchaseOrderDetails>(`/purchase-orders/${id}`);
  },

createPurchaseOrder: async (payload: CreatePurchaseOrderPayload): Promise<number> => {
    return request<number>('/purchase-orders', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addPurchaseOrderItem: async (
    id: number,
    payload: AddPurchaseOrderItemPayload
  ): Promise<boolean> => {
    return request<boolean>(`/purchase-orders/${id}/items`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizePurchaseOrder: async (id: number): Promise<boolean> => {
    return request<boolean>(`/purchase-orders/${id}/authorize`, {
      method: 'POST',
    });
  },

receivePurchaseOrder: async (id: number): Promise<boolean> => {
    return request<boolean>(`/purchase-orders/${id}/receive`, {
      method: 'POST',
    });
  },

cancelPurchaseOrder: async (id: number, reason?: string): Promise<boolean> => {
    const params = reason ? `?reason=${encodeURIComponent(reason)}` : '';
    return request<boolean>(`/purchase-orders/${id}/cancel${params}`, {
      method: 'POST',
    });
  },

updatePurchaseOrderStatus: async (
    id: number,
    newStatus: string,
    reason?: string
  ): Promise<boolean> => {
    return request<boolean>(`/purchase-orders/${id}/status`, {
      method: 'PUT',
      body: JSON.stringify({ newStatus, reason }),
    });
  },
};
