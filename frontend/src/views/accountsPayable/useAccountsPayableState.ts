import { useState, useMemo } from 'react';
import {
  VendorInvoiceItem,
  VendorContraReciboDto,
  VendorPaymentScheduleItem,
  AccountsPayableDashboardSummary,
  CreateVendorInvoicePayload,
  CreateVendorContraReciboPayload,
  AuthorizeContraReciboPayload,
  CreateVendorPaymentSchedulePayload,
  BankAccountSummary,
} from '../../types/modular-engine';
import { computeVatAmount, computeFreightRetentionAmount, computeResicoRetentionAmount } from '../../utils/fiscalTaxRates';

export type AccountsPayableTab = 'invoices' | 'contrarecibos' | 'schedules';

export interface AccountsPayableNotification {
  text: string;
  type: 'success' | 'error';
}

export function useAccountsPayableState() {
  const [activeTab, setActiveTab] = useState<AccountsPayableTab>('invoices');
  const [loading, setLoading] = useState(false);
  const [bankAccounts, setBankAccounts] = useState<BankAccountSummary[]>([]);
  const [dashboardSummary, setDashboardSummary] = useState<AccountsPayableDashboardSummary | null>(null);
  const [invoices, setInvoices] = useState<VendorInvoiceItem[]>([]);
  const [contrarecibos, setContrarecibos] = useState<VendorContraReciboDto[]>([]);
  const [schedules, setSchedules] = useState<VendorPaymentScheduleItem[]>([]);
  const [statusFilter, setStatusFilter] = useState<string>('ALL');
  const [statusMessage, setStatusMessage] = useState<AccountsPayableNotification | null>(null);

  const [showInvoiceModal, setShowInvoiceModal] = useState(false);
  const [showContraReciboModal, setShowContraReciboModal] = useState(false);
  const [showAuthorizeModal, setShowAuthorizeModal] = useState(false);
  const [showScheduleModal, setShowScheduleModal] = useState(false);
  const [selectedContraReciboForAuth, setSelectedContraReciboForAuth] = useState<VendorContraReciboDto | null>(null);

  const [newInvoice, setNewInvoice] = useState<CreateVendorInvoicePayload>({
    vendorId: 0,
    vendorRfc: '',
    vendorLegalName: '',
    vendorTradeName: '',
    series: 'A',
    folio: '',
    uuid: '',
    issueDateUtc: new Date().toISOString().substring(0, 10),
    currency: 'MXN',
    exchangeRate: 1.0,
    subtotal: 0,
    discountAmount: 0,
    isFreightService: false,
    isResicoVendor: false,
    paymentMethod: 'PPD',
    paymentForm: '03',
    cfdiUsage: 'G03',
    expenseCategory: '',
    creditDays: 30,
    purchaseOrderId: 0,
    purchaseOrderFolio: '',
    orderedQuantity: 0,
    receivedQuantity: 0,
    purchaseOrderTotal: 0,
    hasPositiveSatOpinion32D: true,
    notes: '',
  });

  const [newContraRecibo, setNewContraRecibo] = useState<CreateVendorContraReciboPayload>({
    vendorId: 0,
    vendorLegalName: '',
    vendorRfc: '',
    receptionDateUtc: new Date().toISOString().substring(0, 10),
    receivedBy: '',
    invoiceIds: [],
    notes: '',
  });

  const [authContraReciboForm, setAuthContraReciboForm] = useState<AuthorizeContraReciboPayload>({
    authorizedBy: '',
    paymentReference: '',
    notes: '',
  });

  const [newSchedule, setNewSchedule] = useState<CreateVendorPaymentSchedulePayload>({
    scheduledDateUtc: new Date(Date.now() + 86400000 * 5).toISOString().substring(0, 10),
    bankAccountId: 0,
    bankAccountAlias: '',
    contraReciboIds: [],
    authorizedBy: '',
    notes: '',
  });

  const calcVat = useMemo(() => computeVatAmount(newInvoice.subtotal), [newInvoice.subtotal]);
  const calcVatRet = useMemo(
    () => (newInvoice.isFreightService ? computeFreightRetentionAmount(newInvoice.subtotal) : 0),
    [newInvoice.isFreightService, newInvoice.subtotal]
  );
  const calcIsrRet = useMemo(
    () => (newInvoice.isResicoVendor ? computeResicoRetentionAmount(newInvoice.subtotal) : 0),
    [newInvoice.isResicoVendor, newInvoice.subtotal]
  );
  const calcTotal = useMemo(
    () => newInvoice.subtotal + calcVat - calcVatRet - calcIsrRet,
    [newInvoice.subtotal, calcVat, calcVatRet, calcIsrRet]
  );

  const availableInvoicesForCR = useMemo(
    () => invoices.filter((inv) => inv.status === 'VALIDADA_SAT' || inv.status === 'RECIBIDA'),
    [invoices]
  );

  const availableCRForSchedule = useMemo(
    () => contrarecibos.filter((cr) => cr.status === 'AUTORIZADO_PAGO' || cr.status === 'EMITIDO'),
    [contrarecibos]
  );

  const resetNewInvoice = () => {
    setNewInvoice({
      vendorId: 0,
      vendorRfc: '',
      vendorLegalName: '',
      vendorTradeName: '',
      series: 'A',
      folio: '',
      uuid: '',
      issueDateUtc: new Date().toISOString().substring(0, 10),
      currency: 'MXN',
      exchangeRate: 1.0,
      subtotal: 0,
      discountAmount: 0,
      isFreightService: false,
      isResicoVendor: false,
      paymentMethod: 'PPD',
      paymentForm: '03',
      cfdiUsage: 'G03',
      expenseCategory: '',
      creditDays: 30,
      purchaseOrderId: 0,
      purchaseOrderFolio: '',
      orderedQuantity: 0,
      receivedQuantity: 0,
      purchaseOrderTotal: 0,
      hasPositiveSatOpinion32D: true,
      notes: '',
    });
  };

  const resetNewContraRecibo = () => {
    setNewContraRecibo({
      vendorId: 0,
      vendorLegalName: '',
      vendorRfc: '',
      receptionDateUtc: new Date().toISOString().substring(0, 10),
      receivedBy: '',
      invoiceIds: [],
      notes: '',
    });
  };

  const resetNewSchedule = () => {
    setNewSchedule({
      scheduledDateUtc: new Date(Date.now() + 86400000 * 5).toISOString().substring(0, 10),
      bankAccountId: 0,
      bankAccountAlias: '',
      contraReciboIds: [],
      authorizedBy: '',
      notes: '',
    });
  };

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    bankAccounts,
    setBankAccounts,
    dashboardSummary,
    setDashboardSummary,
    invoices,
    setInvoices,
    contrarecibos,
    setContrarecibos,
    schedules,
    setSchedules,
    statusFilter,
    setStatusFilter,
    statusMessage,
    setStatusMessage,
    showInvoiceModal,
    setShowInvoiceModal,
    showContraReciboModal,
    setShowContraReciboModal,
    showAuthorizeModal,
    setShowAuthorizeModal,
    showScheduleModal,
    setShowScheduleModal,
    selectedContraReciboForAuth,
    setSelectedContraReciboForAuth,
    newInvoice,
    setNewInvoice,
    newContraRecibo,
    setNewContraRecibo,
    authContraReciboForm,
    setAuthContraReciboForm,
    newSchedule,
    setNewSchedule,
    calcVat,
    calcVatRet,
    calcIsrRet,
    calcTotal,
    availableInvoicesForCR,
    availableCRForSchedule,
    resetNewInvoice,
    resetNewContraRecibo,
    resetNewSchedule,
  };
}

export type AccountsPayableState = ReturnType<typeof useAccountsPayableState>;
