import { useState } from 'react';
import {
  FinancialFactoringContractDto,
  ClientBankDepositDto,
} from '../../types/modular-engine';
import {
  FactoringTabKey,
  NewContractFormState,
  NewDepositFormState,
} from './types';

const initialContractState: NewContractFormState = {
  institutionId: 0,
  institutionName: '',
  institutionRfc: '',
  factoringType: 'SIN_RECURSO',
  contractNumber: '',
  discountRate: 0,
  retentionReserve: 0,
  bankCommission: 0,
  ownAccount: '',
  ownAccountId: 0,
  factoringAccount: '',
  factoringAccountId: 0,
  invoiceId: 0,
  invoiceSeries: '',
  invoiceFolio: '',
  invoiceUuid: '',
  customerId: 0,
  customerName: '',
  customerRfc: '',
  invoiceTotal: 0,
};

const initialDepositState: NewDepositFormState = {
  reference: '',
  depositDate: new Date().toISOString().substring(0, 10),
  bankAccountId: 0,
  bankName: '',
  accountNumber: '',
  customerId: 0,
  customerName: '',
  customerRfc: '',
  totalAmount: 0,
  depositType: 'SPEI',
  currency: 'MXN',
  notes: '',
};

export const useFinancialFactoringForms = () => {
  const [activeTab, setActiveTab] = useState<FactoringTabKey>('contratos');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('brw-reporte-aplicacion-pagos');
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showCreateContractModal, setShowCreateContractModal] = useState<boolean>(false);
  const [showAuthorizeModal, setShowAuthorizeModal] = useState<boolean>(false);
  const [selectedContractToAuth, setSelectedContractToAuth] = useState<FinancialFactoringContractDto | null>(null);

  const [showCreateDepositModal, setShowCreateDepositModal] = useState<boolean>(false);
  const [showAttachDocModal, setShowAttachDocModal] = useState<boolean>(false);
  const [selectedDepositForDoc, setSelectedDepositForDoc] = useState<ClientBankDepositDto | null>(null);

  const [newContract, setNewContract] = useState<NewContractFormState>(initialContractState);
  const [newDeposit, setNewDeposit] = useState<NewDepositFormState>(initialDepositState);

  const [selectedDepositId, setSelectedDepositId] = useState<number | ''>('');
  const [appInvoiceId, setAppInvoiceId] = useState<number>(0);
  const [appInvoiceUuid, setAppInvoiceUuid] = useState<string>('');
  const [appInvoiceSeries, setAppInvoiceSeries] = useState<string>('');
  const [appInvoiceFolio, setAppInvoiceFolio] = useState<string>('');
  const [appPreviousBalance, setAppPreviousBalance] = useState<number>(0);
  const [appAmountToApply, setAppAmountToApply] = useState<number>(0);

  const [docFileName, setDocFileName] = useState<string>('');
  const [docType, setDocType] = useState<string>('COMPROBANTE_SPEI');

  const resetNewContract = () => setNewContract(initialContractState);
  const resetNewDeposit = () => setNewDeposit(initialDepositState);

  const resetPaymentApplication = () => {
    setSelectedDepositId('');
    setAppInvoiceId(0);
    setAppInvoiceUuid('');
    setAppInvoiceSeries('');
    setAppInvoiceFolio('');
    setAppPreviousBalance(0);
    setAppAmountToApply(0);
  };

  const resetDocAttachment = () => {
    setDocFileName('');
    setDocType('COMPROBANTE_SPEI');
    setSelectedDepositForDoc(null);
  };

  return {
    activeTab,
    setActiveTab,
    activeBrowserKey,
    setActiveBrowserKey,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCreateContractModal,
    setShowCreateContractModal,
    showAuthorizeModal,
    setShowAuthorizeModal,
    selectedContractToAuth,
    setSelectedContractToAuth,
    showCreateDepositModal,
    setShowCreateDepositModal,
    showAttachDocModal,
    setShowAttachDocModal,
    selectedDepositForDoc,
    setSelectedDepositForDoc,
    newContract,
    setNewContract,
    resetNewContract,
    newDeposit,
    setNewDeposit,
    resetNewDeposit,
    selectedDepositId,
    setSelectedDepositId,
    appInvoiceId,
    setAppInvoiceId,
    appInvoiceUuid,
    setAppInvoiceUuid,
    appInvoiceSeries,
    setAppInvoiceSeries,
    appInvoiceFolio,
    setAppInvoiceFolio,
    appPreviousBalance,
    setAppPreviousBalance,
    appAmountToApply,
    setAppAmountToApply,
    resetPaymentApplication,
    docFileName,
    setDocFileName,
    docType,
    setDocType,
    resetDocAttachment,
  };
};
