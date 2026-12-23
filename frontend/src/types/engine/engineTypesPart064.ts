// Vortex ERP - Modular Engine Types Part 64
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CollectionForecastRiskLevel } from './engineTypesPart063';

export interface CollectionForecastItem {
  id: number;
  companyId: number;
  customerId: number;
  customerName: string;
  freightInvoiceId: number;
  invoiceFolio: string;
  invoiceIssueDateUtc: string;
  dueDateUtc: string;
  overdueDays: number;
  totalInvoiceAmount: number;
  totalAppliedCreditNotes: number;
  totalPaidAmount: number;
  currentBalance: number;
  projectedCollectionAmount: number;
  customerPromiseDateUtc?: string;
  riskLevel: CollectionForecastRiskLevel;
  collectorNotes: string;
}

export interface CreditNotesAndRepStats {
  companyId: number;
  totalCreditNotesCount: number;
  pendingApprovalCount: number;
  stampedCreditNotesCount: number;
  totalCreditNotesAmount: number;
  totalAvailableBalance: number;
  totalRepReceiptsCount: number;
  stampedRepCount: number;
  totalRepAmountCollected: number;
  totalForecastProjectedAmount: number;
}

export type VendorInvoiceStatus =
  | 'PendingValidation'
  | 'Valid'
  | 'Authorized'
  | 'PartiallyPaid'
  | 'Paid'
  | 'Neteada'
  | 'Cancelled'
  | 'Rejected';

export type SatValidationStatus =
  | 'Unverified'
  | 'ValidActive'
  | 'CancelledInSat'
  | 'ListedInEfosArt69B';

export type NeteoStatus = 'Draft' | 'Applied' | 'Cancelled';

export type VendorAdvanceStatus =
  | 'Requested'
  | 'Authorized'
  | 'Dispersed'
  | 'Amortized'
  | 'Cancelled';

export interface VendorInvoiceSummaryDto {
  id: number;
  companyId: number;
  folio: string;
  serie: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  fiscalUuid: string;
  invoiceDateUtc: string;
  dueDateUtc: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  vatAmount: number;
  vatRetentionAmount: number;
  isrRetentionAmount: number;
  totalAmount: number;
  pendingBalance: number;
  status: VendorInvoiceStatus;
  satStatus: SatValidationStatus;
  expenseCategory: string;
  requiresDualApproval: boolean;
  isPaymentAuthorized: boolean;
  authorizedByUser?: string;
  authorizedAtUtc?: string;
  securityHashSha256: string;
  itemsCount: number;
  createdAtUtc: string;
}

export interface VendorInvoiceItemDto {
  id: number;
  vendorInvoiceId: number;
  satProductCode: string;
  satUnitCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  vatAmount: number;
  totalAmount: number;
  relatedTripAssignmentId?: number;
}

export interface VendorInvoiceDetailDto {
  invoice: VendorInvoiceSummaryDto;
  items: VendorInvoiceItemDto[];
}

export interface CreateVendorInvoiceItemCommand {
  satProductCode: string;
  satUnitCode: string;
  description: string;
  quantity: number;
  unitPrice: number;
  vatRate: number;
  relatedTripAssignmentId?: number;
}

export interface CreateVendorInvoiceCommand {
  companyId: number;
  folio: string;
  serie: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  fiscalUuid: string;
  invoiceDateUtc: string;
  dueDateUtc: string;
  currency: string;
  exchangeRate: number;
  expenseCategory: string;
  paymentMethodSat: string;
  paymentFormSat: string;
  vatRetentionAmount: number;
  isrRetentionAmount: number;
  items: CreateVendorInvoiceItemCommand[];
}

export interface AuthorizeVendorPaymentCommand {
  vendorInvoiceId: number;
  amountToAuthorize: number;
  authorizedByUser: string;
  authorizationNotes: string;
}

export interface AuthorizeVendorPaymentResult {
  vendorInvoiceId: number;
  folio: string;
  authorizedAmount: number;
  requiresDualApproval: boolean;
  approvalReason?: string;
  isFullyAuthorized: boolean;
  authorizedByUser: string;
  authorizedAtUtc: string;
}

export interface CustomerVendorNeteoSummaryDto {
  id: number;
  companyId: number;
  folio: string;
  customerId: number;
  customerName: string;
  vendorId: number;
  vendorName: string;
  customerFreightInvoiceId: number;
  customerInvoiceFolio: string;
  vendorInvoiceId: number;
  vendorInvoiceFolio: string;
  amountNeteado: number;
  customerInvoicePreviousBalance: number;
  customerInvoiceRemainingBalance: number;
  vendorInvoicePreviousBalance: number;
  vendorInvoiceRemainingBalance: number;
  status: NeteoStatus;
  agreementReference: string;
  appliedByUser: string;
  appliedAtUtc: string;
  auditTokenSha256: string;
}

export interface ApplyNeteoCommand {
  companyId: number;
  customerFreightInvoiceId: number;
  vendorInvoiceId: number;
  amountToNeteo: number;
  agreementReference: string;
  appliedByUser: string;
  notes?: string;
}

export interface ApplyNeteoResult {
  neteoId: number;
  folio: string;
  amountNeteado: number;
  customerRemainingBalance: number;
  vendorRemainingBalance: number;
  auditTokenSha256: string;
  appliedAtUtc: string;
}

export interface VendorAdvancePaymentDto {
  id: number;
  companyId: number;
  folio: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  bankName: string;
  accountOrClabe: string;
  requestedAmount: number;
  amortizedAmount: number;
  remainingBalance: number;
  status: VendorAdvanceStatus;
  reason: string;
  requestedByUser: string;
  authorizedByUser?: string;
  authorizedAtUtc?: string;
  disbursementReference?: string;
  dispersedAtUtc?: string;
  createdAtUtc: string;
}

export interface CreateVendorAdvanceCommand {
  companyId: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  bankName: string;
  accountOrClabe: string;
  requestedAmount: number;
  reason: string;
  requestedByUser: string;
}

export interface AuthorizeVendorAdvanceCommand {
  advanceId: number;
  authorizedByUser: string;
  disbursementReference: string;
}
