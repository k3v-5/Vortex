// Vortex ERP - API methodsPart27
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddTripRouteStretchDto, AuditTripFinancialsRequestDto, AuthorizeExtraordinaryExpenseDto, AuthorizeExtraordinaryManeuverVoucherDto, AuthorizeTripDispatchDto, BatchAuthorizeExpensesDto, CalculateTripProfitabilityRequestDto, CreateExtraordinaryExpenseDto, CreateManeuverReconciliationDto, CreateManeuverVoucherDto, CreateTripDispatchAuthorizationDto, DispatchDocumentRequirementDto, ExpenseConceptCatalogDto, ExpenseSettlementReceiptDto, ExtraordinaryExpenseDto, ExtraordinaryExpensesSummaryDto, GenerateExpenseReceiptDto, ManeuverInvoiceReconciliationDto, ManeuverVoucherDto, RecordCheckpointArrivalDto, RegisterTripClosureRequestDto, ReleaseTripDispatchDto, SaveDispatchDocumentRequirementDto, SaveExpenseConceptCatalogDto, TripDispatchAuthorizationDto, TripDispatchExceptionDto, TripDispatchSummaryDto, TripHistoricalAuditLogDto, TripProfitabilityAnalysisDto, TripRouteStretchLogDto } from '../../types/modular-engine';

export const methodsPart27 = {
calculateTripProfitability: async (dto: CalculateTripProfitabilityRequestDto, companyId?: number): Promise<TripProfitabilityAnalysisDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripProfitabilityAnalysisDto>(`/trip-costs/calculate${q}`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

registerTripClosure: async (dto: RegisterTripClosureRequestDto): Promise<TripProfitabilityAnalysisDto> => {
    return request<TripProfitabilityAnalysisDto>(`/trip-costs/close`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

auditTripFinancials: async (dto: AuditTripFinancialsRequestDto): Promise<TripProfitabilityAnalysisDto> => {
    return request<TripProfitabilityAnalysisDto>(`/trip-costs/audit`, {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getTripHistoricalLogs: async (tripFolio?: string, companyId?: number): Promise<TripHistoricalAuditLogDto[]> => {
    const params = new URLSearchParams();
    if (tripFolio) params.append('tripFolio', tripFolio);
    if (companyId) params.append('companyId', companyId.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<TripHistoricalAuditLogDto[]>(`/trip-costs/history${q}`);
  },

getExtraordinaryExpensesSummary: async (companyId?: number): Promise<ExtraordinaryExpensesSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExtraordinaryExpensesSummaryDto>(`/extraordinary-expenses/summary${q}`);
  },

getExtraordinaryExpenses: async (companyId?: number, status?: number, driverId?: number): Promise<ExtraordinaryExpenseDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status !== undefined) params.append('status', status.toString());
    if (driverId) params.append('driverId', driverId.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<ExtraordinaryExpenseDto[]>(`/extraordinary-expenses/expenses${q}`);
  },

getExtraordinaryExpenseById: async (id: number): Promise<ExtraordinaryExpenseDto> => {
    return request<ExtraordinaryExpenseDto>(`/extraordinary-expenses/expenses/${id}`);
  },

createExtraordinaryExpense: async (dto: CreateExtraordinaryExpenseDto): Promise<ExtraordinaryExpenseDto> => {
    return request<ExtraordinaryExpenseDto>('/extraordinary-expenses/expenses', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

authorizeExtraordinaryExpense: async (dto: AuthorizeExtraordinaryExpenseDto): Promise<ExtraordinaryExpenseDto> => {
    return request<ExtraordinaryExpenseDto>('/extraordinary-expenses/expenses/authorize', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

batchAuthorizeExtraordinaryExpenses: async (dto: BatchAuthorizeExpensesDto): Promise<{ authorizedCount: number }> => {
    return request<{ authorizedCount: number }>('/extraordinary-expenses/expenses/batch-authorize', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

deleteExtraordinaryExpense: async (id: number, user?: string): Promise<{ deleted: boolean }> => {
    const q = user ? `?user=${encodeURIComponent(user)}` : '';
    return request<{ deleted: boolean }>(`/extraordinary-expenses/expenses/${id}${q}`, {
      method: 'DELETE',
    });
  },

getExtraordinaryManeuverVouchers: async (companyId?: number, status?: number, vendorId?: number): Promise<ManeuverVoucherDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status !== undefined) params.append('status', status.toString());
    if (vendorId) params.append('vendorId', vendorId.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<ManeuverVoucherDto[]>(`/extraordinary-expenses/maneuver-vouchers${q}`);
  },

getExtraordinaryManeuverVoucherById: async (id: number): Promise<ManeuverVoucherDto> => {
    return request<ManeuverVoucherDto>(`/extraordinary-expenses/maneuver-vouchers/${id}`);
  },

createExtraordinaryManeuverVoucher: async (dto: CreateManeuverVoucherDto): Promise<ManeuverVoucherDto> => {
    return request<ManeuverVoucherDto>('/extraordinary-expenses/maneuver-vouchers', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

authorizeExtraordinaryManeuverVoucher: async (dto: AuthorizeExtraordinaryManeuverVoucherDto): Promise<ManeuverVoucherDto> => {
    return request<ManeuverVoucherDto>('/extraordinary-expenses/maneuver-vouchers/authorize', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cancelExtraordinaryManeuverVoucher: async (id: number, reason?: string, user?: string): Promise<{ cancelled: boolean }> => {
    const params = new URLSearchParams();
    if (reason) params.append('reason', reason);
    if (user) params.append('user', user);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<{ cancelled: boolean }>(`/extraordinary-expenses/maneuver-vouchers/${id}/cancel${q}`, {
      method: 'POST',
    });
  },

generateExpenseReceipt: async (dto: GenerateExpenseReceiptDto): Promise<ExpenseSettlementReceiptDto> => {
    return request<ExpenseSettlementReceiptDto>('/extraordinary-expenses/receipts/generate', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getExpenseReceipts: async (companyId?: number, driverId?: number): Promise<ExpenseSettlementReceiptDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (driverId) params.append('driverId', driverId.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<ExpenseSettlementReceiptDto[]>(`/extraordinary-expenses/receipts${q}`);
  },

getManeuverReconciliations: async (companyId?: number, invoiceId?: number): Promise<ManeuverInvoiceReconciliationDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (invoiceId) params.append('invoiceId', invoiceId.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<ManeuverInvoiceReconciliationDto[]>(`/extraordinary-expenses/reconciliations${q}`);
  },

createManeuverReconciliation: async (dto: CreateManeuverReconciliationDto): Promise<ManeuverInvoiceReconciliationDto> => {
    return request<ManeuverInvoiceReconciliationDto>('/extraordinary-expenses/reconciliations', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getExpenseConcepts: async (companyId?: number): Promise<ExpenseConceptCatalogDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ExpenseConceptCatalogDto[]>(`/extraordinary-expenses/concepts${q}`);
  },

saveExpenseConcept: async (dto: SaveExpenseConceptCatalogDto): Promise<ExpenseConceptCatalogDto> => {
    return request<ExpenseConceptCatalogDto>('/extraordinary-expenses/concepts', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getTripDispatchSummary: async (companyId?: number): Promise<TripDispatchSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripDispatchSummaryDto>(`/trip-dispatch/summary${q}`);
  },

getTripDispatches: async (companyId?: number, status?: number, driverId?: number): Promise<TripDispatchAuthorizationDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status !== undefined) params.append('status', status.toString());
    if (driverId) params.append('driverId', driverId.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<TripDispatchAuthorizationDto[]>(`/trip-dispatch/dispatches${q}`);
  },

getTripDispatchById: async (id: number): Promise<TripDispatchAuthorizationDto> => {
    return request<TripDispatchAuthorizationDto>(`/trip-dispatch/dispatches/${id}`);
  },

createTripDispatch: async (dto: CreateTripDispatchAuthorizationDto): Promise<TripDispatchAuthorizationDto> => {
    return request<TripDispatchAuthorizationDto>('/trip-dispatch/dispatches', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

authorizeTripDispatch: async (dto: AuthorizeTripDispatchDto): Promise<TripDispatchAuthorizationDto> => {
    return request<TripDispatchAuthorizationDto>('/trip-dispatch/dispatches/authorize', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

releaseTripDispatchAtGate: async (dto: ReleaseTripDispatchDto): Promise<TripDispatchAuthorizationDto> => {
    return request<TripDispatchAuthorizationDto>('/trip-dispatch/dispatches/release', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

cancelTripDispatch: async (id: number, reason?: string, user?: string): Promise<{ cancelled: boolean }> => {
    const params = new URLSearchParams();
    if (reason) params.append('reason', reason);
    if (user) params.append('user', user);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<{ cancelled: boolean }>(`/trip-dispatch/dispatches/${id}/cancel${q}`, {
      method: 'POST',
    });
  },

getDispatchDocumentRequirements: async (companyId?: number): Promise<DispatchDocumentRequirementDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<DispatchDocumentRequirementDto[]>(`/trip-dispatch/requirements${q}`);
  },

saveDispatchDocumentRequirement: async (dto: SaveDispatchDocumentRequirementDto): Promise<DispatchDocumentRequirementDto> => {
    return request<DispatchDocumentRequirementDto>('/trip-dispatch/requirements', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getTripRouteStretches: async (dispatchId: number): Promise<TripRouteStretchLogDto[]> => {
    return request<TripRouteStretchLogDto[]>(`/trip-dispatch/dispatches/${dispatchId}/stretches`);
  },

addTripRouteStretch: async (dto: AddTripRouteStretchDto): Promise<TripRouteStretchLogDto> => {
    return request<TripRouteStretchLogDto>('/trip-dispatch/stretches', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

recordCheckpointArrival: async (dto: RecordCheckpointArrivalDto): Promise<TripRouteStretchLogDto> => {
    return request<TripRouteStretchLogDto>('/trip-dispatch/stretches/checkpoint', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getTripDispatchExceptions: async (companyId?: number, dispatchId?: number, onlyUnresolved?: boolean): Promise<TripDispatchExceptionDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (dispatchId) params.append('dispatchId', dispatchId.toString());
    if (onlyUnresolved !== undefined) params.append('onlyUnresolved', onlyUnresolved.toString());
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<TripDispatchExceptionDto[]>(`/trip-dispatch/exceptions${q}`);
  },
};
