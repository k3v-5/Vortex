// Vortex ERP - API methodsPart30
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AccountingAccountDto, AccountingPeriodDto, AccountsPayableStatsDto, ApplyJournalEntryCommand, ApplyNeteoCommand, ApplyNeteoResult, AssignSubcontractorVehicleRequest, AuthorizeVendorAdvanceCommand, AuthorizeVendorPaymentCommand, AuthorizeVendorPaymentResult, CancelJournalEntryCommand, CreateAccountingAccountCommand, CreateJournalEntryCommand, CreateLogisticsTrackingRequest, CreateSubcontractorBankAccountRequest, CreateSubcontractorCarrierRequest, CreateSubcontractorTripAgreementRequest, CreateTollBoothCommand, CreateVendorAdvanceCommand, CustomerVendorNeteoSummaryDto, DiotLayoutResultDto, DiotRecordDto, ElectronicTollBoothDto, GeneralLedgerStatsDto, GenerateDiotLayoutCommand, JournalEntryDetailDto, JournalEntrySummaryDto, JournalEntryType, ReconcileTripInvoiceRequest, RequestSubcontractorAdvanceRequest, SubcontractorBankAccountDto, SubcontractorCarrierDto, SubcontractorDashboardKpisDto, SubcontractorLogisticsTrackingDto, SubcontractorTripAdvanceDto, SubcontractorTripAgreementDto, SubcontractorVehicleAssignmentDto, TrialBalanceAccountDto, UpdatePeriodStatusAndLocksCommand, UpdateTollBoothCommand, VendorAdvancePaymentDto, VendorInvoiceSummaryDto } from '../../types/modular-engine';

export const methodsPart30 = {
validateVendorInvoiceSat: async (id: number): Promise<VendorInvoiceSummaryDto> => {
    return request<VendorInvoiceSummaryDto>(`/vendor-accounts-payable/invoices/${id}/validate-sat`, {
      method: 'POST',
    });
  },

authorizeVendorPayment: async (id: number, cmd: AuthorizeVendorPaymentCommand): Promise<AuthorizeVendorPaymentResult> => {
    return request<AuthorizeVendorPaymentResult>(`/vendor-accounts-payable/invoices/${id}/authorize-payment`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getCustomerVendorNeteos: async (companyId: number): Promise<CustomerVendorNeteoSummaryDto[]> => {
    return request<CustomerVendorNeteoSummaryDto[]>(`/vendor-accounts-payable/neteos?companyId=${companyId}`);
  },

applyCustomerVendorNeteo: async (cmd: ApplyNeteoCommand): Promise<ApplyNeteoResult> => {
    return request<ApplyNeteoResult>('/vendor-accounts-payable/neteos', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getVendorAdvances: async (companyId: number, vendorId?: number): Promise<VendorAdvancePaymentDto[]> => {
    const q = vendorId ? `?companyId=${companyId}&vendorId=${vendorId}` : `?companyId=${companyId}`;
    return request<VendorAdvancePaymentDto[]>(`/vendor-accounts-payable/advances${q}`);
  },

createVendorAdvance: async (cmd: CreateVendorAdvanceCommand): Promise<VendorAdvancePaymentDto> => {
    return request<VendorAdvancePaymentDto>('/vendor-accounts-payable/advances', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

authorizeVendorAdvance: async (id: number, cmd: AuthorizeVendorAdvanceCommand): Promise<VendorAdvancePaymentDto> => {
    return request<VendorAdvancePaymentDto>(`/vendor-accounts-payable/advances/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getVendorAccountsPayableStats: async (companyId: number): Promise<AccountsPayableStatsDto> => {
    return request<AccountsPayableStatsDto>(`/vendor-accounts-payable/stats?companyId=${companyId}`);
  },

getGeneralLedgerEntries: async (params: {
    companyId: number;
    fiscalYear?: number;
    fiscalMonth?: number;
    entryType?: JournalEntryType;
  }): Promise<JournalEntrySummaryDto[]> => {
    const q = new URLSearchParams();
    q.set('companyId', params.companyId.toString());
    if (params.fiscalYear) q.set('fiscalYear', params.fiscalYear.toString());
    if (params.fiscalMonth) q.set('fiscalMonth', params.fiscalMonth.toString());
    if (params.entryType) q.set('entryType', params.entryType.toString());
    return request<JournalEntrySummaryDto[]>(`/general-ledger/entries?${q.toString()}`);
  },

getGeneralLedgerEntryById: async (id: number): Promise<JournalEntryDetailDto> => {
    return request<JournalEntryDetailDto>(`/general-ledger/entries/${id}`);
  },

createGeneralLedgerEntry: async (cmd: CreateJournalEntryCommand): Promise<JournalEntryDetailDto> => {
    return request<JournalEntryDetailDto>('/general-ledger/entries', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

applyGeneralLedgerEntry: async (id: number, cmd: ApplyJournalEntryCommand): Promise<JournalEntrySummaryDto> => {
    return request<JournalEntrySummaryDto>(`/general-ledger/entries/${id}/apply`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

cancelGeneralLedgerEntry: async (id: number, cmd: CancelJournalEntryCommand): Promise<JournalEntrySummaryDto> => {
    return request<JournalEntrySummaryDto>(`/general-ledger/entries/${id}/cancel`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getGeneralLedgerAccounts: async (companyId: number): Promise<AccountingAccountDto[]> => {
    return request<AccountingAccountDto[]>(`/general-ledger/accounts?companyId=${companyId}`);
  },

createGeneralLedgerAccount: async (cmd: CreateAccountingAccountCommand): Promise<AccountingAccountDto> => {
    return request<AccountingAccountDto>('/general-ledger/accounts', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getAccountingPeriods: async (companyId: number, fiscalYear?: number): Promise<AccountingPeriodDto[]> => {
    const q = fiscalYear ? `&fiscalYear=${fiscalYear}` : '';
    return request<AccountingPeriodDto[]>(`/general-ledger/periods?companyId=${companyId}${q}`);
  },

updatePeriodStatusAndLocks: async (cmd: UpdatePeriodStatusAndLocksCommand): Promise<AccountingPeriodDto> => {
    return request<AccountingPeriodDto>('/general-ledger/periods/locks', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getGeneralLedgerTrialBalance: async (companyId: number, fiscalYear: number, fiscalMonth: number): Promise<TrialBalanceAccountDto[]> => {
    return request<TrialBalanceAccountDto[]>(`/general-ledger/trial-balance?companyId=${companyId}&fiscalYear=${fiscalYear}&fiscalMonth=${fiscalMonth}`);
  },

getGeneralLedgerDiotRecords: async (companyId: number, fiscalYear: number, fiscalMonth: number): Promise<DiotRecordDto[]> => {
    return request<DiotRecordDto[]>(`/general-ledger/diot?companyId=${companyId}&fiscalYear=${fiscalYear}&fiscalMonth=${fiscalMonth}`);
  },

generateDiotLayout: async (cmd: GenerateDiotLayoutCommand): Promise<DiotLayoutResultDto> => {
    return request<DiotLayoutResultDto>('/general-ledger/diot/layout', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getGeneralLedgerStats: async (companyId: number): Promise<GeneralLedgerStatsDto> => {
    return request<GeneralLedgerStatsDto>(`/general-ledger/stats?companyId=${companyId}`);
  },

getSubcontractorCarriers: async (companyId?: number): Promise<SubcontractorCarrierDto[]> => {
    const q = companyId !== undefined ? `?companyId=${companyId}` : '';
    return request<SubcontractorCarrierDto[]>(`/subcontractor-carriers/carriers${q}`);
  },

getSubcontractorCarrierById: async (id: number): Promise<SubcontractorCarrierDto> => {
    return request<SubcontractorCarrierDto>(`/subcontractor-carriers/carriers/${id}`);
  },

createSubcontractorCarrier: async (payload: CreateSubcontractorCarrierRequest): Promise<SubcontractorCarrierDto> => {
    return request<SubcontractorCarrierDto>('/subcontractor-carriers/carriers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateSubcontractorCarrier: async (id: number, payload: any): Promise<SubcontractorCarrierDto> => {
    return request<SubcontractorCarrierDto>(`/subcontractor-carriers/carriers/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getSubcontractorBankAccounts: async (carrierId: number): Promise<SubcontractorBankAccountDto[]> => {
    return request<SubcontractorBankAccountDto[]>(`/subcontractor-carriers/carriers/${carrierId}/bank-accounts`);
  },

addSubcontractorBankAccount: async (payload: CreateSubcontractorBankAccountRequest): Promise<SubcontractorBankAccountDto> => {
    return request<SubcontractorBankAccountDto>('/subcontractor-carriers/carriers/bank-accounts', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

assignSubcontractorVehicle: async (payload: AssignSubcontractorVehicleRequest): Promise<SubcontractorVehicleAssignmentDto> => {
    return request<SubcontractorVehicleAssignmentDto>('/subcontractor-carriers/carriers/assign-vehicle', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSubcontractorTripAgreements: async (companyId?: number): Promise<SubcontractorTripAgreementDto[]> => {
    const q = companyId !== undefined ? `?companyId=${companyId}` : '';
    return request<SubcontractorTripAgreementDto[]>(`/subcontractor-carriers/agreements${q}`);
  },

getSubcontractorTripAgreementById: async (id: number): Promise<SubcontractorTripAgreementDto> => {
    return request<SubcontractorTripAgreementDto>(`/subcontractor-carriers/agreements/${id}`);
  },

createSubcontractorTripAgreement: async (payload: CreateSubcontractorTripAgreementRequest): Promise<SubcontractorTripAgreementDto> => {
    return request<SubcontractorTripAgreementDto>('/subcontractor-carriers/agreements', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSubcontractorAdvances: async (agreementId: number): Promise<SubcontractorTripAdvanceDto[]> => {
    return request<SubcontractorTripAdvanceDto[]>(`/subcontractor-carriers/agreements/${agreementId}/advances`);
  },

requestSubcontractorAdvance: async (payload: RequestSubcontractorAdvanceRequest): Promise<SubcontractorTripAdvanceDto> => {
    return request<SubcontractorTripAdvanceDto>('/subcontractor-carriers/advances', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeSubcontractorAdvance: async (advanceId: number, authorizedByUser?: string): Promise<SubcontractorTripAdvanceDto> => {
    const q = authorizedByUser ? `?authorizedByUser=${encodeURIComponent(authorizedByUser)}` : '';
    return request<SubcontractorTripAdvanceDto>(`/subcontractor-carriers/advances/${advanceId}/authorize${q}`, {
      method: 'POST',
    });
  },

reconcileSubcontractorTripInvoice: async (payload: ReconcileTripInvoiceRequest): Promise<SubcontractorTripAgreementDto> => {
    return request<SubcontractorTripAgreementDto>('/subcontractor-carriers/agreements/reconcile-invoice', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSubcontractorTracking: async (carrierId?: number, orderId?: number): Promise<SubcontractorLogisticsTrackingDto[]> => {
    const q = new URLSearchParams();
    if (carrierId) q.set('carrierId', String(carrierId));
    if (orderId) q.set('orderId', String(orderId));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<SubcontractorLogisticsTrackingDto[]>(`/subcontractor-carriers/tracking${query}`);
  },

addSubcontractorTrackingEvent: async (payload: CreateLogisticsTrackingRequest): Promise<SubcontractorLogisticsTrackingDto> => {
    return request<SubcontractorLogisticsTrackingDto>('/subcontractor-carriers/tracking', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSubcontractorKpis: async (companyId?: number): Promise<SubcontractorDashboardKpisDto> => {
    const q = companyId !== undefined ? `?companyId=${companyId}` : '';
    return request<SubcontractorDashboardKpisDto>(`/subcontractor-carriers/kpis${q}`);
  },

getElectronicTollBooths: async (): Promise<ElectronicTollBoothDto[]> => {
    return request<ElectronicTollBoothDto[]>('/toll-audit/booths');
  },

getElectronicTollBoothById: async (id: number): Promise<ElectronicTollBoothDto> => {
    return request<ElectronicTollBoothDto>(`/toll-audit/booths/${id}`);
  },

createElectronicTollBooth: async (payload: CreateTollBoothCommand): Promise<ElectronicTollBoothDto> => {
    return request<ElectronicTollBoothDto>('/toll-audit/booths', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateElectronicTollBooth: async (id: number, payload: UpdateTollBoothCommand): Promise<ElectronicTollBoothDto> => {
    return request<ElectronicTollBoothDto>(`/toll-audit/booths/${id}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },
};
