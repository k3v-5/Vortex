// Vortex ERP - Modular Engine Types Part 63
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { BillingPacProvider } from './engineTypesPart061';

export type CreditNoteStatus =
  | 'Draft'
  | 'ReadyToStamp'
  | 'Stamped'
  | 'PartiallyApplied'
  | 'FullyApplied'
  | 'Cancelled';

export type CreditNoteConceptType =
  | 'CommercialDiscount'
  | 'FreightDamageClaim'
  | 'RateOrFuelAdjustment'
  | 'VolumeRebate'
  | 'AdministrativeCorrection';

export type PaymentReceiptStatus =
  | 'Draft'
  | 'PendingPac'
  | 'Stamped'
  | 'Cancelled'
  | 'Rejected';

export type CollectionForecastRiskLevel =
  | 'LowRisk'
  | 'MediumRisk'
  | 'HighRisk'
  | 'InDefault';

export interface CreditNoteSummary {
  id: number;
  companyId: number;
  folio: string;
  serie: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  currency: string;
  subtotal: number;
  vatAmount: number;
  retentionVatAmount: number;
  totalAmount: number;
  availableBalance: number;
  status: CreditNoteStatus;
  conceptType: CreditNoteConceptType;
  fiscalUuid?: string;
  timbradoAtUtc?: string;
  pacProvider: BillingPacProvider;
  requiresDualApproval: boolean;
  isApproved: boolean;
  approvedByUser?: string;
  securityHashSha256: string;
  createdAtUtc: string;
}

export interface CreditNoteItem {
  id: number;
  creditNoteId: number;
  satProductCode: string;
  satUnitCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  vatAmount: number;
  retentionVatAmount: number;
  totalAmount: number;
  relatedFreightInvoiceId?: number;
  relatedInvoiceFolio?: string;
}

export interface CreditNoteApplication {
  id: number;
  creditNoteId: number;
  freightInvoiceId: number;
  invoiceFolio: string;
  invoiceFiscalUuid?: string;
  previousInvoiceBalance: number;
  appliedAmount: number;
  remainingInvoiceBalance: number;
  installmentNumber: number;
  appliedAtUtc: string;
  appliedByUser: string;
  applicationNotes: string;
  securityTokenSha256: string;
}

export interface CreditNoteDetail {
  note: CreditNoteSummary;
  items: CreditNoteItem[];
  applications: CreditNoteApplication[];
}

export interface CreateCreditNoteItemCommand {
  satProductCode: string;
  satUnitCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  relatedFreightInvoiceId?: number;
  relatedInvoiceFolio?: string;
}

export interface CreateCreditNoteCommand {
  companyId: number;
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
  items: CreateCreditNoteItemCommand[];
}

export interface StampCreditNoteCommand {
  creditNoteId: number;
  forceFailoverPac: boolean;
  requestedByUser?: string;
}

export interface StampCreditNoteResult {
  creditNoteId: number;
  fiscalUuid: string;
  satSeal: string;
  cfdiSeal: string;
  timbradoAtUtc: string;
  pacUsed: BillingPacProvider;
  wasFailover: boolean;
  securityHashSha256: string;
}

export interface AuthorizeCreditNoteCommand {
  creditNoteId: number;
  approvedByUser: string;
  approvalComments: string;
}

export interface ApplyCreditNoteToInvoiceCommand {
  creditNoteId: number;
  freightInvoiceId: number;
  amountToApply: number;
  appliedByUser: string;
  applicationNotes: string;
}

export interface CreditNoteApplicationResult {
  applicationId: number;
  creditNoteId: number;
  freightInvoiceId: number;
  invoiceFolio: string;
  appliedAmount: number;
  newAvailableBalance: number;
  newInvoiceRemainingBalance: number;
  securityTokenSha256: string;
}

export interface CreatePaymentReceiptDocRelatedCommand {
  freightInvoiceId: number;
  invoiceFiscalUuid: string;
  invoiceSerie: string;
  invoiceFolio: string;
  previousBalanceAmount: number;
  paidAmount: number;
  installmentNumber: number;
}

export interface CreatePaymentReceiptCommand {
  companyId: number;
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
  operationReference?: string;
  senderBankName?: string;
  senderAccountOrClabe?: string;
  receiverBankName?: string;
  receiverAccountOrClabe?: string;
  relatedDocuments: CreatePaymentReceiptDocRelatedCommand[];
}

export interface PaymentReceiptDocRelated {
  id: number;
  paymentReceiptComplementId: number;
  freightInvoiceId: number;
  invoiceFiscalUuid: string;
  invoiceSerie: string;
  invoiceFolio: string;
  installmentNumber: number;
  previousBalanceAmount: number;
  paidAmount: number;
  remainingBalanceAmount: number;
  baseAmountIva: number;
  taxAmountIva: number;
  retentionTaxAmount: number;
}

export interface PaymentReceiptSummary {
  id: number;
  companyId: number;
  folio: string;
  serie: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  paymentDateUtc: string;
  paymentFormSat: string;
  currency: string;
  totalAmountPaid: number;
  operationReference?: string;
  receiverBankName?: string;
  receiverAccountOrClabe?: string;
  status: PaymentReceiptStatus;
  fiscalUuid?: string;
  timbradoAtUtc?: string;
  pacProvider: BillingPacProvider;
  securityHashSha256: string;
  relatedDocumentsCount: number;
  createdAtUtc: string;
}

export interface PaymentReceiptDetail {
  receipt: PaymentReceiptSummary;
  relatedDocuments: PaymentReceiptDocRelated[];
}

export interface StampPaymentReceiptCommand {
  paymentReceiptId: number;
  forceFailoverPac: boolean;
  requestedByUser?: string;
}

export interface StampPaymentReceiptResult {
  paymentReceiptId: number;
  fiscalUuid: string;
  satSeal: string;
  cfdiSeal: string;
  timbradoAtUtc: string;
  pacUsed: BillingPacProvider;
  wasFailover: boolean;
  securityHashSha256: string;
}
