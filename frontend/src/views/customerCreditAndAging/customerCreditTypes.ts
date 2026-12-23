import {
  CustomerSummary,
  CreateCustomerPayload,
  CustomerAgingReportItem,
  AgingSummaryKpis,
  PendingCustomerInvoice,
  CustomerPaymentApplicationItem,
  CreditAvailabilityCheckResult,
} from '../../types/modular-engine';

export type CustomerCreditTabId = 'customers' | 'aging' | 'payments';

export interface CustomerCreditState {
  activeTab: CustomerCreditTabId;
  setActiveTab: (tab: CustomerCreditTabId) => void;
  selectedCompanyId: number;
  setSelectedCompanyId: (id: number) => void;
  loading: boolean;
  errorMsg: string | null;
  setErrorMsg: (msg: string | null) => void;
  successMsg: string | null;
  setSuccessMsg: (msg: string | null) => void;
  kpis: AgingSummaryKpis | null;
  customers: CustomerSummary[];
  searchFilter: string;
  setSearchFilter: (search: string) => void;
  onlyBlockedFilter: boolean;
  setOnlyBlockedFilter: (blocked: boolean) => void;
  agingReports: CustomerAgingReportItem[];
  paymentApplications: CustomerPaymentApplicationItem[];
  loadData: () => Promise<void>;
  handleSearch: () => Promise<void>;
  handleCompanyChange: (newCompanyId: number) => void;
}

export interface CustomerCreditOperations {
  showCreateModal: boolean;
  setShowCreateModal: (show: boolean) => void;
  newCustomer: CreateCustomerPayload;
  setNewCustomer: React.Dispatch<React.SetStateAction<CreateCustomerPayload>>;
  handleCreateCustomer: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;

  showBlockModal: boolean;
  setShowBlockModal: (show: boolean) => void;
  selectedCustomerForBlock: CustomerSummary | null;
  setSelectedCustomerForBlock: (cust: CustomerSummary | null) => void;
  blockReason: string;
  setBlockReason: (reason: string) => void;
  handleToggleBlock: () => Promise<void>;

  showValidateModal: boolean;
  setShowValidateModal: (show: boolean) => void;
  validateCustomerId: number;
  setValidateCustomerId: (id: number) => void;
  validateAmount: number;
  setValidateAmount: (amt: number) => void;
  validationResult: CreditAvailabilityCheckResult | null;
  setValidationResult: (res: CreditAvailabilityCheckResult | null) => void;
  handleValidateCredit: () => Promise<void>;

  showInvoicesModal: boolean;
  setShowInvoicesModal: (show: boolean) => void;
  selectedCustomerInvoices: PendingCustomerInvoice[];
  selectedCustomerName: string;
  handleViewCustomerInvoices: (customerId: number, name: string) => Promise<void>;

  pendingInvoicesForPay: PendingCustomerInvoice[];
  payCustomerId: number;
  payInvoiceId: number;
  setPayInvoiceId: (id: number) => void;
  payAmount: number;
  setPayAmount: (amt: number) => void;
  payMethod: string;
  setPayMethod: (method: string) => void;
  payReference: string;
  setPayReference: (ref: string) => void;
  payNotes: string;
  setPayNotes: (notes: string) => void;
  handleCustomerSelectForPayment: (cid: number) => Promise<void>;
  handleApplyPayment: (e?: React.FormEvent | React.MouseEvent) => Promise<void>;
}
