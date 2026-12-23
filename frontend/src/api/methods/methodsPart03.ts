// Vortex ERP - API methodsPart03
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddSettlementAdvancePayload, AddSettlementExpensePayload, AgingSummaryKpis, ApplyCustomerPaymentPayload, AuthorizeSettlementPayload, BankAccountDetails, BankAccountSummary, BankMovementDetails, BankMovementSummary, CreateBankAccountPayload, CreateBankMovementPayload, CreateCustomerPayload, CreateFuelLoadPayload, CreatePaymentComplementPayload, CreateTripSettlementPayload, CreditAvailabilityCheckResult, CustomerAgingReportItem, CustomerPaymentApplicationItem, CustomerSummary, FleetLiveSummary, FuelAuditResultDto, FuelLoadDetails, FuelLoadSummary, GeofenceItem, PaymentComplementDetails, PaymentComplementSummary, PendingCustomerInvoice, ReconcileBankMovementPayload, RecordPositionFixPayload, ToggleCreditBlockPayload, TreasuryHealthResult, TripSettlementDetails, UpdateCreditProfilePayload, VehiclePositionFixItem } from '../../types/modular-engine';

export const methodsPart03 = {
createTripSettlement: async (payload: CreateTripSettlementPayload): Promise<TripSettlementDetails> => {
    return request<TripSettlementDetails>('/settlement/trips', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addSettlementExpense: async (id: number, payload: AddSettlementExpensePayload): Promise<TripSettlementDetails> => {
    return request<TripSettlementDetails>(`/settlement/trips/${id}/expenses`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

addSettlementAdvance: async (id: number, payload: AddSettlementAdvancePayload): Promise<TripSettlementDetails> => {
    return request<TripSettlementDetails>(`/settlement/trips/${id}/advances`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeSettlement: async (id: number, payload: AuthorizeSettlementPayload): Promise<TripSettlementDetails> => {
    return request<TripSettlementDetails>(`/settlement/trips/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

paySettlement: async (id: number, bankDepositReference: string): Promise<TripSettlementDetails> => {
    return request<TripSettlementDetails>(`/settlement/trips/${id}/pay`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(bankDepositReference),
    });
  },

auditSettlementFuel: async (id: number, fuelPricePerLiter: number = 24.50): Promise<FuelAuditResultDto> => {
    return request<FuelAuditResultDto>(`/settlement/trips/${id}/audit-fuel?fuelPricePerLiter=${fuelPricePerLiter}`, {
      method: 'POST',
    });
  },

getFuelLoads: async (params?: { companyId?: number; unitId?: number }): Promise<FuelLoadSummary[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', params.companyId.toString());
    if (params?.unitId) q.set('unitId', params.unitId.toString());
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<FuelLoadSummary[]>(`/settlement/fuel${query}`);
  },

getFuelLoadById: async (id: number): Promise<FuelLoadDetails> => {
    return request<FuelLoadDetails>(`/settlement/fuel/${id}`);
  },

createFuelLoad: async (payload: CreateFuelLoadPayload): Promise<FuelLoadDetails> => {
    return request<FuelLoadDetails>('/settlement/fuel', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getBankAccounts: async (companyId?: number): Promise<BankAccountSummary[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<BankAccountSummary[]>(`/treasury/accounts${q}`);
  },

getBankAccountById: async (id: number): Promise<BankAccountDetails> => {
    return request<BankAccountDetails>(`/treasury/accounts/${id}`);
  },

createBankAccount: async (payload: CreateBankAccountPayload): Promise<BankAccountDetails> => {
    return request<BankAccountDetails>('/treasury/accounts', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getAccountHealth: async (id: number): Promise<TreasuryHealthResult> => {
    return request<TreasuryHealthResult>(`/treasury/accounts/${id}/health`);
  },

getBankMovements: async (params?: { companyId?: number; bankAccountId?: number; status?: string }): Promise<BankMovementSummary[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.bankAccountId) q.set('bankAccountId', String(params.bankAccountId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<BankMovementSummary[]>(`/treasury/movements${query}`);
  },

getBankMovementById: async (id: number): Promise<BankMovementDetails> => {
    return request<BankMovementDetails>(`/treasury/movements/${id}`);
  },

createBankMovement: async (payload: CreateBankMovementPayload): Promise<BankMovementDetails> => {
    return request<BankMovementDetails>('/treasury/movements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reconcileBankMovement: async (id: number, payload: ReconcileBankMovementPayload): Promise<BankMovementDetails> => {
    return request<BankMovementDetails>(`/treasury/movements/${id}/reconcile`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPaymentComplements: async (params?: { companyId?: number; status?: string }): Promise<PaymentComplementSummary[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PaymentComplementSummary[]>(`/treasury/payment-complements${query}`);
  },

getPaymentComplementById: async (id: number): Promise<PaymentComplementDetails> => {
    return request<PaymentComplementDetails>(`/treasury/payment-complements/${id}`);
  },

createPaymentComplement: async (payload: CreatePaymentComplementPayload): Promise<PaymentComplementDetails> => {
    return request<PaymentComplementDetails>('/treasury/payment-complements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

stampPaymentComplement: async (id: number): Promise<PaymentComplementDetails> => {
    return request<PaymentComplementDetails>(`/treasury/payment-complements/${id}/stamp`, {
      method: 'POST',
    });
  },

cancelPaymentComplement: async (id: number, motive?: string): Promise<PaymentComplementDetails> => {
    const q = motive ? `?motive=${encodeURIComponent(motive)}` : '';
    return request<PaymentComplementDetails>(`/treasury/payment-complements/${id}/cancel${q}`, {
      method: 'POST',
    });
  },

getCreditCustomers: async (params?: { companyId?: number; search?: string; onlyBlocked?: boolean }): Promise<CustomerSummary[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.search) q.set('search', params.search);
    if (params?.onlyBlocked !== undefined) q.set('onlyBlocked', String(params.onlyBlocked));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CustomerSummary[]>(`/credit/customers${query}`);
  },

getCreditCustomerById: async (id: number, companyId?: number): Promise<CustomerSummary> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CustomerSummary>(`/credit/customers/${id}${q}`);
  },

createCreditCustomer: async (payload: CreateCustomerPayload): Promise<CustomerSummary> => {
    return request<CustomerSummary>('/credit/customers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateCreditProfile: async (id: number, payload: UpdateCreditProfilePayload): Promise<CustomerSummary['creditProfile']> => {
    return request<CustomerSummary['creditProfile']>(`/credit/customers/${id}/credit-profile`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

toggleCreditBlock: async (id: number, payload: ToggleCreditBlockPayload): Promise<CustomerSummary['creditProfile']> => {
    return request<CustomerSummary['creditProfile']>(`/credit/customers/${id}/toggle-block`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCustomerAgingReport: async (params?: { companyId?: number; asOfDate?: string }): Promise<CustomerAgingReportItem[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.asOfDate) q.set('asOfDate', params.asOfDate);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CustomerAgingReportItem[]>(`/credit/aging${query}`);
  },

getAgingKpis: async (companyId?: number): Promise<AgingSummaryKpis> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AgingSummaryKpis>(`/credit/aging/kpis${q}`);
  },

getPendingCustomerInvoices: async (customerId: number, companyId?: number): Promise<PendingCustomerInvoice[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<PendingCustomerInvoice[]>(`/credit/customers/${customerId}/pending-invoices${q}`);
  },

applyCustomerPayment: async (payload: ApplyCustomerPaymentPayload): Promise<CustomerPaymentApplicationItem> => {
    return request<CustomerPaymentApplicationItem>('/credit/payments/apply', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPaymentApplications: async (params?: { companyId?: number; customerId?: number; invoiceId?: number }): Promise<CustomerPaymentApplicationItem[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.customerId) q.set('customerId', String(params.customerId));
    if (params?.invoiceId) q.set('invoiceId', String(params.invoiceId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CustomerPaymentApplicationItem[]>(`/credit/payments${query}`);
  },

validateCreditForOrder: async (payload: { companyId: number; customerId: number; orderAmount: number }): Promise<CreditAvailabilityCheckResult> => {
    const q = new URLSearchParams({
      companyId: String(payload.companyId),
      customerId: String(payload.customerId),
      orderAmount: String(payload.orderAmount),
    });
    return request<CreditAvailabilityCheckResult>(`/credit/validate-order?${q.toString()}`, {
      method: 'POST',
    });
  },

getFleetLiveSummary: async (companyId?: number): Promise<FleetLiveSummary> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<FleetLiveSummary>(`/telemetry/fleet-live${q}`);
  },

getUnitHistory: async (unitId: number, companyId?: number, limit?: number): Promise<VehiclePositionFixItem[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (limit) q.set('limit', String(limit));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<VehiclePositionFixItem[]>(`/telemetry/units/${unitId}/history${query}`);
  },

recordPositionFix: async (payload: RecordPositionFixPayload, companyId?: number): Promise<VehiclePositionFixItem> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<VehiclePositionFixItem>(`/telemetry/fixes${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getGeofences: async (companyId?: number): Promise<GeofenceItem[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<GeofenceItem[]>(`/telemetry/geofences${q}`);
  },
};
