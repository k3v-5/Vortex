import { useState } from 'react';
import { getActiveCompanyId } from '../../api/client';
import type {
  FreightCommercialKpis,
  CreateCustomerFreightDepositRequest,
  CreateCustomerFreightDepositRefundRequest,
  CreateCommercialFreightCreditNoteRequest,
  CreateFreightInvoicePaymentApplicationRequest,
  CreateFreightInvoicePaymentApplicationDetailRequest,
} from '../../types/modular-engine';

export function useFreightCommercialState(initialCompanyId?: number) {
  const companyId = initialCompanyId || getActiveCompanyId() || 1;
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId);
  const [activeTab, setActiveTab] = useState<string>('convenios');

  const [kpis, setKpis] = useState<FreightCommercialKpis>({
    activeAgreementsCount: 0,
    totalAvailableDepositsMxn: 0,
    pendingAuthorizationsCount: 0,
    totalCreditNotesAvailableMxn: 0,
    totalAppliedThisMonthMxn: 0,
  });
  const [loadingKpis, setLoadingKpis] = useState<boolean>(true);
  const [gridRefreshKey, setGridRefreshKey] = useState<number>(0);

  const [showDepositModal, setShowDepositModal] = useState<boolean>(false);
  const [showRefundModal, setShowRefundModal] = useState<boolean>(false);
  const [showCreditNoteModal, setShowCreditNoteModal] = useState<boolean>(false);
  const [showPaymentAppModal, setShowPaymentAppModal] = useState<boolean>(false);
  const [actionLoading, setActionLoading] = useState<boolean>(false);
  const [actionFeedback, setActionFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [depositForm, setDepositForm] = useState<CreateCustomerFreightDepositRequest>({
    depositFolio: '',
    customerId: 0,
    customerName: '',
    customerRfc: '',
    depositType: '',
    bankAccountName: '',
    bankReferenceTrackingCode: '',
    paymentMethod: 'TRANSFERENCIA_SPEI',
    currency: 'MXN',
    totalDepositAmountMxn: 0,
    depositDateUtc: new Date().toISOString().split('T')[0],
    notes: '',
  });

  const [refundForm, setRefundForm] = useState<CreateCustomerFreightDepositRefundRequest>({
    customerFreightDepositId: 0,
    refundFolio: '',
    customerId: 0,
    customerName: '',
    refundAmountMxn: 0,
    sourceBankAccountName: '',
    customerDestinationAccountClabe: '',
    speiTrackingKey: '',
    refundReason: '',
  });

  const [creditNoteForm, setCreditNoteForm] = useState<CreateCommercialFreightCreditNoteRequest>({
    creditNoteFolio: '',
    serie: 'NC',
    customerId: 0,
    customerName: '',
    customerRfc: '',
    reasonId: 0,
    reasonCode: '',
    reasonDescription: '',
    relatedInvoiceId: null,
    relatedInvoiceFolio: '',
    subtotalMxn: 0,
    vatAmountMxn: 0,
    retentionVatAmountMxn: 0,
    totalAmountMxn: 0,
  });

  const [paymentAppForm, setPaymentAppForm] = useState<CreateFreightInvoicePaymentApplicationRequest>({
    applicationFolio: '',
    customerId: 0,
    customerName: '',
    sourceType: '',
    sourceDepositId: null,
    sourceCreditNoteId: null,
    sourceFolio: '',
    totalAppliedAmountMxn: 0,
    applicationDateUtc: new Date().toISOString().split('T')[0],
    bankReferenceTrackingCode: '',
    notes: '',
    details: [],
  });

  const [detailLine, setDetailLine] = useState<CreateFreightInvoicePaymentApplicationDetailRequest>({
    freightInvoiceId: 0,
    invoiceFolio: '',
    invoiceFiscalUuid: '',
    previousInvoiceBalanceMxn: 0,
    appliedAmountMxn: 0,
    installmentNumber: 1,
  });

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    kpis,
    setKpis,
    loadingKpis,
    setLoadingKpis,
    gridRefreshKey,
    setGridRefreshKey,
    showDepositModal,
    setShowDepositModal,
    showRefundModal,
    setShowRefundModal,
    showCreditNoteModal,
    setShowCreditNoteModal,
    showPaymentAppModal,
    setShowPaymentAppModal,
    actionLoading,
    setActionLoading,
    actionFeedback,
    setActionFeedback,
    depositForm,
    setDepositForm,
    refundForm,
    setRefundForm,
    creditNoteForm,
    setCreditNoteForm,
    paymentAppForm,
    setPaymentAppForm,
    detailLine,
    setDetailLine,
  };
}

export type FreightCommercialState = ReturnType<typeof useFreightCommercialState>;
