import { useState } from 'react';
import {
  VendorContraReceiptDto,
  VendorTaxInvoiceValidationDto,
  DiotTaxTransactionRecordDto,
  DisbursementPaymentBeneficiaryDto,
  VendorContraReceiptDashboardSummaryDto,
  DiotBatchPackageDto,
  AddInvoiceItemToContraReceiptDto,
} from '../../types/modular-engine';

export const useVendorContraReceiptState = () => {
  const [activeTab, setActiveTab] = useState<'contrarecibos' | 'boveda' | 'diot' | 'beneficiarios'>('contrarecibos');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);
  const [dashboard, setDashboard] = useState<VendorContraReceiptDashboardSummaryDto | null>(null);

  const [contraReceipts, setContraReceipts] = useState<VendorContraReceiptDto[]>([]);
  const [taxInvoices, setTaxInvoices] = useState<VendorTaxInvoiceValidationDto[]>([]);
  const [diotRecords, setDiotRecords] = useState<DiotTaxTransactionRecordDto[]>([]);
  const [beneficiaries, setBeneficiaries] = useState<DisbursementPaymentBeneficiaryDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [diotYear, setDiotYear] = useState<number>(new Date().getFullYear());
  const [diotMonth, setDiotMonth] = useState<number>(new Date().getMonth() + 1);

  // Modals
  const [showNewContraReceiptModal, setShowNewContraReceiptModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [selectedContraReceipt, setSelectedContraReceipt] = useState<VendorContraReceiptDto | null>(null);
  const [showNewTaxInvoiceModal, setShowNewTaxInvoiceModal] = useState<boolean>(false);
  const [showNewBeneficiaryModal, setShowNewBeneficiaryModal] = useState<boolean>(false);
  const [showDiotBatchModal, setShowDiotBatchModal] = useState<boolean>(false);
  const [generatedBatch, setGeneratedBatch] = useState<DiotBatchPackageDto | null>(null);

  // New Contra-Receipt form
  const [newCrFolio, setNewCrFolio] = useState<string>('');
  const [newCrVendorId, setNewCrVendorId] = useState<number>(0);
  const [newCrVendorRfc, setNewCrVendorRfc] = useState<string>('');
  const [newCrVendorName, setNewCrVendorName] = useState<string>('');
  const [newCrScheduledDate, setNewCrScheduledDate] = useState<string>(
    new Date(Date.now() + 30 * 24 * 3600 * 1000).toISOString().split('T')[0]
  );
  const [newCrCurrency, setNewCrCurrency] = useState<string>('MXN');
  const [newCrPaymentMethod, setNewCrPaymentMethod] = useState<string>('PPD');
  const [newCrPaymentTerms, setNewCrPaymentTerms] = useState<string>('');
  const [newCrReceptionNotes, setNewCrReceptionNotes] = useState<string>('');
  const [newCrReceivedBy, setNewCrReceivedBy] = useState<string>('');
  const [newCrInvoices, setNewCrInvoices] = useState<AddInvoiceItemToContraReceiptDto[]>([
    {
      invoiceSeries: '',
      invoiceFolio: '',
      satUuid: '',
      invoiceDateUtc: new Date().toISOString(),
      dueDateUtc: new Date(Date.now() + 30 * 24 * 3600 * 1000).toISOString(),
      subtotal: 0,
      vatAmount: 0,
      vatRetainedAmount: 0,
      isrRetainedAmount: 0,
      accountingExpenseAccountCode: '',
      expenseConceptDescription: '',
    },
  ]);

  // New Tax Invoice form
  const [newInvoiceUuid, setNewInvoiceUuid] = useState<string>('');
  const [newInvoiceFolio, setNewInvoiceFolio] = useState<string>('');
  const [newInvoiceSeries, setNewInvoiceSeries] = useState<string>('');
  const [newInvoiceIssuerRfc, setNewInvoiceIssuerRfc] = useState<string>('');
  const [newInvoiceIssuerName, setNewInvoiceIssuerName] = useState<string>('');
  const [newInvoiceReceiverRfc, setNewInvoiceReceiverRfc] = useState<string>('');
  const [newInvoiceSubtotal, setNewInvoiceSubtotal] = useState<number>(0);
  const [newInvoiceVat16, setNewInvoiceVat16] = useState<number>(0);
  const [newInvoiceVatRetained, setNewInvoiceVatRetained] = useState<number>(0);
  const [newInvoiceIsrRetained, setNewInvoiceIsrRetained] = useState<number>(0);
  const [newInvoicePaymentMethod, setNewInvoicePaymentMethod] = useState<string>('');
  const [newInvoicePaymentForm, setNewInvoicePaymentForm] = useState<string>('');

  // New Beneficiary form
  const [newBenCode, setNewBenCode] = useState<string>('');
  const [newBenRfc, setNewBenRfc] = useState<string>('');
  const [newBenName, setNewBenName] = useState<string>('');
  const [newBenBank, setNewBenBank] = useState<string>('');
  const [newBenClabe, setNewBenClabe] = useState<string>('');
  const [newBenCreditDays, setNewBenCreditDays] = useState<number>(30);
  const [newBenCreditLimit, setNewBenCreditLimit] = useState<number>(0);
  const [newBenAccountCode, setNewBenAccountCode] = useState<string>('');

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    dashboard,
    setDashboard,
    contraReceipts,
    setContraReceipts,
    taxInvoices,
    setTaxInvoices,
    diotRecords,
    setDiotRecords,
    beneficiaries,
    setBeneficiaries,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    diotYear,
    setDiotYear,
    diotMonth,
    setDiotMonth,
    showNewContraReceiptModal,
    setShowNewContraReceiptModal,
    showDetailModal,
    setShowDetailModal,
    selectedContraReceipt,
    setSelectedContraReceipt,
    showNewTaxInvoiceModal,
    setShowNewTaxInvoiceModal,
    showNewBeneficiaryModal,
    setShowNewBeneficiaryModal,
    showDiotBatchModal,
    setShowDiotBatchModal,
    generatedBatch,
    setGeneratedBatch,
    newCrFolio,
    setNewCrFolio,
    newCrVendorId,
    setNewCrVendorId,
    newCrVendorRfc,
    setNewCrVendorRfc,
    newCrVendorName,
    setNewCrVendorName,
    newCrScheduledDate,
    setNewCrScheduledDate,
    newCrCurrency,
    setNewCrCurrency,
    newCrPaymentMethod,
    setNewCrPaymentMethod,
    newCrPaymentTerms,
    setNewCrPaymentTerms,
    newCrReceptionNotes,
    setNewCrReceptionNotes,
    newCrReceivedBy,
    setNewCrReceivedBy,
    newCrInvoices,
    setNewCrInvoices,
    newInvoiceUuid,
    setNewInvoiceUuid,
    newInvoiceFolio,
    setNewInvoiceFolio,
    newInvoiceSeries,
    setNewInvoiceSeries,
    newInvoiceIssuerRfc,
    setNewInvoiceIssuerRfc,
    newInvoiceIssuerName,
    setNewInvoiceIssuerName,
    newInvoiceReceiverRfc,
    setNewInvoiceReceiverRfc,
    newInvoiceSubtotal,
    setNewInvoiceSubtotal,
    newInvoiceVat16,
    setNewInvoiceVat16,
    newInvoiceVatRetained,
    setNewInvoiceVatRetained,
    newInvoiceIsrRetained,
    setNewInvoiceIsrRetained,
    newInvoicePaymentMethod,
    setNewInvoicePaymentMethod,
    newInvoicePaymentForm,
    setNewInvoicePaymentForm,
    newBenCode,
    setNewBenCode,
    newBenRfc,
    setNewBenRfc,
    newBenName,
    setNewBenName,
    newBenBank,
    setNewBenBank,
    newBenClabe,
    setNewBenClabe,
    newBenCreditDays,
    setNewBenCreditDays,
    newBenCreditLimit,
    setNewBenCreditLimit,
    newBenAccountCode,
    setNewBenAccountCode,
    error,
    setError,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
  };
};

export type VendorContraReceiptState = ReturnType<typeof useVendorContraReceiptState>;
