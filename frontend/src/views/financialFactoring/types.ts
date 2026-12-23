export type {
  BankAccountSummary,
  FinancialFactoringContractDto,
  ClientBankDepositDto,
  FactoringAuditLogDto,
  FactoringSummaryMetricsDto,
  CreateFactoringContractRequest,
  CreateClientBankDepositRequest,
  ApplyPaymentToInvoicesRequest,
  AttachDepositDocumentRequest,
} from '../../types/modular-engine';

export interface FinancialFactoringViewProps {
  companyId?: number;
}

export interface NewContractFormState {
  institutionId: number;
  institutionName: string;
  institutionRfc: string;
  factoringType: string;
  contractNumber: string;
  discountRate: number;
  retentionReserve: number;
  bankCommission: number;
  ownAccount: string;
  ownAccountId: number;
  factoringAccount: string;
  factoringAccountId: number;
  invoiceId: number;
  invoiceSeries: string;
  invoiceFolio: string;
  invoiceUuid: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  invoiceTotal: number;
}

export interface NewDepositFormState {
  reference: string;
  depositDate: string;
  bankAccountId: number;
  bankName: string;
  accountNumber: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  totalAmount: number;
  depositType: string;
  currency: string;
  notes: string;
}

export interface PaymentApplicationFormState {
  selectedDepositId: number | '';
  appInvoiceId: number;
  appInvoiceUuid: string;
  appInvoiceSeries: string;
  appInvoiceFolio: string;
  appPreviousBalance: number;
  appAmountToApply: number;
}

export interface DocumentAttachmentFormState {
  docFileName: string;
  docType: string;
}

export const formatCurrency = (val?: number): string => {
  return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(val || 0);
};

export type FactoringTabKey = 'contratos' | 'depositos' | 'aplicacion' | 'navegadores' | 'auditoria';
