// Vortex ERP - API methodsPart04
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AccidentClaimRecordItem, AccountsPayableDashboardSummary, AcknowledgeAlertPayload, AuthorizeContraReciboPayload, BorderCrossingTransferItem, CalculateTripProfitabilityPayload, CreateAccidentClaimPayload, CreateBorderCrossingPayload, CreateGeofencePayload, CreateSecurityEscortPayload, CreateVendorContraReciboPayload, CreateVendorInvoicePayload, CreateVendorPaymentSchedulePayload, GeofenceItem, MarkDryRunPayload, ProfitabilityExecutiveSummary, RemoteEngineCutProtocolItem, RequestEngineCutPayload, RestoreEngineCutPayload, SecurityEscortMissionItem, SecurityRiskDashboardSummary, TelemetryAlertEventItem, TripProfitabilityRecordItem, UpdateAccidentClaimStatusPayload, UpdateSecurityEscortStatusPayload, UpdateVendorInvoiceStatusPayload, VehiclePositionFixItem, VendorContraReciboDto, VendorInvoiceItem, VendorPaymentScheduleItem } from '../../types/modular-engine';

export const methodsPart04 = {
createGeofence: async (payload: CreateGeofencePayload, companyId?: number): Promise<GeofenceItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<GeofenceItem>(`/telemetry/geofences${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTelemetryAlerts: async (params?: { companyId?: number; unacknowledgedOnly?: boolean }): Promise<TelemetryAlertEventItem[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.unacknowledgedOnly !== undefined) q.set('unacknowledgedOnly', String(params.unacknowledgedOnly));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TelemetryAlertEventItem[]>(`/telemetry/alerts${query}`);
  },

acknowledgeAlert: async (payload: AcknowledgeAlertPayload, companyId?: number): Promise<{ acknowledged: boolean }> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<{ acknowledged: boolean }>(`/telemetry/alerts/ack${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

simulateTelemetryPulse: async (params: { unitId: number; companyId?: number; deltaSpeed?: number; triggerPanic?: boolean }): Promise<VehiclePositionFixItem> => {
    const q = new URLSearchParams({
      unitId: String(params.unitId),
    });
    if (params.companyId) q.set('companyId', String(params.companyId));
    if (params.deltaSpeed !== undefined) q.set('deltaSpeed', String(params.deltaSpeed));
    if (params.triggerPanic !== undefined) q.set('triggerPanic', String(params.triggerPanic));
    return request<VehiclePositionFixItem>(`/telemetry/simulate-pulse?${q.toString()}`, {
      method: 'POST',
    });
  },

getBorderCrossingTransfers: async (params?: { companyId?: number; status?: string }): Promise<BorderCrossingTransferItem[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<BorderCrossingTransferItem[]>(`/border-crossing/transfers${query}`);
  },

getBorderCrossingTransferById: async (id: number, companyId?: number): Promise<BorderCrossingTransferItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BorderCrossingTransferItem>(`/border-crossing/transfers/${id}${q}`);
  },

createBorderCrossingTransfer: async (payload: CreateBorderCrossingPayload, companyId?: number): Promise<BorderCrossingTransferItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BorderCrossingTransferItem>(`/border-crossing/transfers${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateBorderCrossingStatus: async (id: number, status: string, companyId?: number): Promise<BorderCrossingTransferItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BorderCrossingTransferItem>(`/border-crossing/transfers/${id}/status${q}`, {
      method: 'POST',
      body: JSON.stringify({ status }),
    });
  },

markBorderCrossingDryRun: async (payload: MarkDryRunPayload, companyId?: number): Promise<BorderCrossingTransferItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BorderCrossingTransferItem>(`/border-crossing/transfers/dry-run${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getProfitabilityExecutiveSummary: async (companyId?: number): Promise<ProfitabilityExecutiveSummary> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ProfitabilityExecutiveSummary>(`/analytics/profitability/summary${q}`);
  },

recordTripProfitability: async (payload: CalculateTripProfitabilityPayload, companyId?: number): Promise<TripProfitabilityRecordItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TripProfitabilityRecordItem>(`/analytics/profitability/records${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getAccidentClaims: async (params?: { companyId?: number; status?: string }): Promise<AccidentClaimRecordItem[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<AccidentClaimRecordItem[]>(`/security/claims${query}`);
  },

getAccidentClaimById: async (id: number, companyId?: number): Promise<AccidentClaimRecordItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AccidentClaimRecordItem>(`/security/claims/${id}${q}`);
  },

createAccidentClaim: async (payload: CreateAccidentClaimPayload, companyId?: number): Promise<AccidentClaimRecordItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AccidentClaimRecordItem>(`/security/claims${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateAccidentClaimStatus: async (id: number, payload: UpdateAccidentClaimStatusPayload, companyId?: number): Promise<AccidentClaimRecordItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AccidentClaimRecordItem>(`/security/claims/${id}/status${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSecurityEscorts: async (params?: { companyId?: number; status?: string }): Promise<SecurityEscortMissionItem[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SecurityEscortMissionItem[]>(`/security/escorts${query}`);
  },

createSecurityEscort: async (payload: CreateSecurityEscortPayload, companyId?: number): Promise<SecurityEscortMissionItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SecurityEscortMissionItem>(`/security/escorts${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateSecurityEscortStatus: async (id: number, payload: UpdateSecurityEscortStatusPayload, companyId?: number): Promise<SecurityEscortMissionItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SecurityEscortMissionItem>(`/security/escorts/${id}/status${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getEngineCutProtocols: async (companyId?: number): Promise<RemoteEngineCutProtocolItem[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<RemoteEngineCutProtocolItem[]>(`/security/engine-cuts${q}`);
  },

requestEngineCut: async (payload: RequestEngineCutPayload, companyId?: number): Promise<RemoteEngineCutProtocolItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<RemoteEngineCutProtocolItem>(`/security/engine-cuts/request${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

restoreEngineCut: async (id: number, payload: RestoreEngineCutPayload, companyId?: number): Promise<RemoteEngineCutProtocolItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<RemoteEngineCutProtocolItem>(`/security/engine-cuts/${id}/restore${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSecurityDashboardSummary: async (companyId?: number): Promise<SecurityRiskDashboardSummary> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SecurityRiskDashboardSummary>(`/security/dashboard-summary${q}`);
  },

getVendorInvoices: async (companyId?: number, status?: string): Promise<VendorInvoiceItem[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status) params.append('status', status);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<VendorInvoiceItem[]>(`/accounts-payable/invoices${q}`);
  },

getVendorInvoiceById: async (id: number, companyId?: number): Promise<VendorInvoiceItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorInvoiceItem>(`/accounts-payable/invoices/${id}${q}`);
  },

createVendorInvoice: async (payload: CreateVendorInvoicePayload, companyId?: number): Promise<VendorInvoiceItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorInvoiceItem>(`/accounts-payable/invoices${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateVendorInvoiceStatus: async (id: number, payload: UpdateVendorInvoiceStatusPayload, companyId?: number): Promise<VendorInvoiceItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorInvoiceItem>(`/accounts-payable/invoices/${id}/status${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getContraRecibos: async (companyId?: number, status?: string): Promise<VendorContraReciboDto[]> => {
    const params = new URLSearchParams();
    if (companyId) params.append('companyId', companyId.toString());
    if (status) params.append('status', status);
    const q = params.toString() ? `?${params.toString()}` : '';
    return request<VendorContraReciboDto[]>(`/accounts-payable/contrarecibos${q}`);
  },

getContraReciboById: async (id: number, companyId?: number): Promise<VendorContraReciboDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorContraReciboDto>(`/accounts-payable/contrarecibos/${id}${q}`);
  },

createContraRecibo: async (payload: CreateVendorContraReciboPayload, companyId?: number): Promise<VendorContraReciboDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorContraReciboDto>(`/accounts-payable/contrarecibos${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeContraRecibo: async (id: number, payload: AuthorizeContraReciboPayload, companyId?: number): Promise<VendorContraReciboDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorContraReciboDto>(`/accounts-payable/contrarecibos/${id}/authorize${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPaymentSchedules: async (companyId?: number): Promise<VendorPaymentScheduleItem[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorPaymentScheduleItem[]>(`/accounts-payable/schedules${q}`);
  },

createPaymentSchedule: async (payload: CreateVendorPaymentSchedulePayload, companyId?: number): Promise<VendorPaymentScheduleItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VendorPaymentScheduleItem>(`/accounts-payable/schedules${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getAccountsPayableDashboardSummary: async (companyId?: number): Promise<AccountsPayableDashboardSummary> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AccountsPayableDashboardSummary>(`/accounts-payable/dashboard-summary${q}`);
  },
};
