import { useState } from 'react';
import type {
  VendorPayableInvoiceDto,
  AccountsPayableAgingSummaryDto,
  CreateVendorPayableInvoiceRequest,
  LinkTripToInvoiceRequest,
  MatchPurchaseOrderRequest,
  ApplyPaymentToInvoiceRequest,
  CreateCustomerNettingRequest,
} from '../../types/modular-engine';

export type VendorAccountsPayableTabKey = 'invoices' | 'matching' | 'payments' | 'aging' | 'browsers' | 'lookups';

const defaultNewInvoiceForm: CreateVendorPayableInvoiceRequest = {
  beneficiaryId: 0,
  vendorRfc: '',
  vendorName: '',
  invoiceSeries: '',
  invoiceFolio: '',
  uuidFiscal: '',
  issueDate: new Date().toISOString().split('T')[0],
  dueDate: new Date(Date.now() + 30 * 86400000).toISOString().split('T')[0],
  currency: 'MXN',
  exchangeRate: 1.0,
  subtotal: 0,
  taxIva: 0,
  taxRetIva: 0,
  taxRetIsr: 0,
  totalAmount: 0,
  expenseConceptName: '',
  hasXml: true,
  hasPdf: true,
  isWithoutXml: false,
  isConsignment: false,
  isLeasing: false,
  isExternalMaintenance: false,
  paymentMethodSat: 'PPD',
  paymentFormSat: '03',
  notes: '',
};

const defaultPaymentForm: ApplyPaymentToInvoiceRequest = {
  invoiceId: 0,
  disbursementAccountId: 0,
  paymentReference: '',
  paymentDate: new Date().toISOString().split('T')[0],
  appliedAmount: 0,
  exchangeRate: 1.0,
  paymentType: 'TRANSFER',
  treasuryTransactionFolio: '',
  notes: '',
};

const defaultNettingForm: CreateCustomerNettingRequest = {
  vendorPayableInvoiceId: 0,
  customerReceivableInvoiceId: 0,
  customerFolio: '',
  customerRfc: '',
  customerName: '',
  nettingAmount: 0,
  currency: 'MXN',
  exchangeRate: 1.0,
  notes: '',
};

const defaultLinkTripForm: LinkTripToInvoiceRequest = {
  invoiceId: 0,
  tripId: 0,
  tripFolio: '',
  operatorName: '',
  tractorUnitCode: '',
  allocatedAmount: 0,
  currency: 'MXN',
  associationType: 'FREIGHT',
};

const defaultMatchPoForm: MatchPurchaseOrderRequest = {
  invoiceId: 0,
  purchaseOrderId: 0,
  purchaseOrderFolio: '',
  warehouseReceptionFolio: '',
  matchedAmount: 0,
};

export const useVendorAccountsPayableState = () => {
  const [activeTab, setActiveTab] = useState<VendorAccountsPayableTabKey>('invoices');
  const [invoices, setInvoices] = useState<VendorPayableInvoiceDto[]>([]);
  const [agingSummary, setAgingSummary] = useState<AccountsPayableAgingSummaryDto | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [statusFilter, setStatusFilter] = useState('');

  const [isNewInvoiceOpen, setIsNewInvoiceOpen] = useState(false);
  const [isDetailOpen, setIsDetailOpen] = useState(false);
  const [selectedInvoice, setSelectedInvoice] = useState<VendorPayableInvoiceDto | null>(null);
  const [isValidateModalOpen, setIsValidateModalOpen] = useState(false);
  const [isLinkTripOpen, setIsLinkTripOpen] = useState(false);
  const [isMatchPoOpen, setIsMatchPoOpen] = useState(false);
  const [isApplyPaymentOpen, setIsApplyPaymentOpen] = useState(false);
  const [isNettingOpen, setIsNettingOpen] = useState(false);

  const [newInvoiceForm, setNewInvoiceForm] = useState<CreateVendorPayableInvoiceRequest>(defaultNewInvoiceForm);
  const [paymentForm, setPaymentForm] = useState<ApplyPaymentToInvoiceRequest>(defaultPaymentForm);
  const [nettingForm, setNettingForm] = useState<CreateCustomerNettingRequest>(defaultNettingForm);
  const [linkTripForm, setLinkTripForm] = useState<LinkTripToInvoiceRequest>(defaultLinkTripForm);
  const [matchPoForm, setMatchPoForm] = useState<MatchPurchaseOrderRequest>(defaultMatchPoForm);
  const [validateNotes, setValidateNotes] = useState('');

  return {
    activeTab,
    setActiveTab,
    invoices,
    setInvoices,
    agingSummary,
    setAgingSummary,
    loading,
    setLoading,
    error,
    setError,
    actionError,
    setActionError,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    isNewInvoiceOpen,
    setIsNewInvoiceOpen,
    isDetailOpen,
    setIsDetailOpen,
    selectedInvoice,
    setSelectedInvoice,
    isValidateModalOpen,
    setIsValidateModalOpen,
    isLinkTripOpen,
    setIsLinkTripOpen,
    isMatchPoOpen,
    setIsMatchPoOpen,
    isApplyPaymentOpen,
    setIsApplyPaymentOpen,
    isNettingOpen,
    setIsNettingOpen,
    newInvoiceForm,
    setNewInvoiceForm,
    paymentForm,
    setPaymentForm,
    nettingForm,
    setNettingForm,
    linkTripForm,
    setLinkTripForm,
    matchPoForm,
    setMatchPoForm,
    validateNotes,
    setValidateNotes,
  };
};

export type VendorAccountsPayableState = ReturnType<typeof useVendorAccountsPayableState>;
