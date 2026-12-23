import type { CreditNoteConceptType } from '../../types/modular-engine';

export type CreditNoteAndRepTab = 'notes' | 'applications' | 'receipts' | 'forecast' | 'sat-concepts';

export interface ActionMessage {
  text: string;
  type: 'success' | 'error' | 'info';
}

export interface NewNoteFormState {
  customerId: number;
  customerName: string;
  customerRfc: string;
  customerTaxRegime: string;
  customerZipCode: string;
  currency: string;
  exchangeRate: number;
  conceptType: CreditNoteConceptType;
  reasonNotes: string;
  vatRate: number;
  applyRetention: boolean;
  itemDescription: string;
  itemUnitPrice: number;
  relatedFreightInvoiceId: number;
  relatedInvoiceFolio: string;
}

export interface AuthorizeFormState {
  approvedByUser: string;
  approvalComments: string;
}

export interface ApplyFormState {
  freightInvoiceId: number;
  invoiceFolio: string;
  amountToApply: number;
  appliedByUser: string;
  applicationNotes: string;
}

export interface NewReceiptFormState {
  customerId: number;
  customerName: string;
  customerRfc: string;
  customerTaxRegime: string;
  customerZipCode: string;
  paymentDateUtc: string;
  paymentFormSat: string;
  currency: string;
  exchangeRate: number;
  totalAmountPaid: number;
  operationReference: string;
  senderBankName: string;
  senderAccountOrClabe: string;
  receiverBankName: string;
  receiverAccountOrClabe: string;
  freightInvoiceId: number;
  invoiceFiscalUuid: string;
  invoiceSerie: string;
  invoiceFolio: string;
  previousBalanceAmount: number;
  paidAmount: number;
  installmentNumber: number;
}

export const initialNewNoteForm: NewNoteFormState = {
  customerId: 0,
  customerName: '',
  customerRfc: '',
  customerTaxRegime: '',
  customerZipCode: '',
  currency: 'MXN',
  exchangeRate: 1.0,
  conceptType: 'CommercialDiscount',
  reasonNotes: '',
  vatRate: 0.16,
  applyRetention: true,
  itemDescription: '',
  itemUnitPrice: 0,
  relatedFreightInvoiceId: 0,
  relatedInvoiceFolio: '',
};

export const initialAuthorizeForm: AuthorizeFormState = {
  approvedByUser: '',
  approvalComments: '',
};

export const initialApplyForm: ApplyFormState = {
  freightInvoiceId: 0,
  invoiceFolio: '',
  amountToApply: 0,
  appliedByUser: '',
  applicationNotes: '',
};

export const initialNewReceiptForm: NewReceiptFormState = {
  customerId: 0,
  customerName: '',
  customerRfc: '',
  customerTaxRegime: '',
  customerZipCode: '',
  paymentDateUtc: new Date().toISOString().substring(0, 10),
  paymentFormSat: '03',
  currency: 'MXN',
  exchangeRate: 1.0,
  totalAmountPaid: 0,
  operationReference: '',
  senderBankName: '',
  senderAccountOrClabe: '',
  receiverBankName: '',
  receiverAccountOrClabe: '',
  freightInvoiceId: 0,
  invoiceFiscalUuid: '',
  invoiceSerie: '',
  invoiceFolio: '',
  previousBalanceAmount: 0,
  paidAmount: 0,
  installmentNumber: 1,
};
