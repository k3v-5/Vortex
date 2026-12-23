// Vortex ERP - Modular Engine Types Part 30
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { ContraReceiptStatus, DiotVendorOperationType, VendorContraReceiptInvoiceItemDto } from './engineTypesPart029';

export interface VendorContraReceiptDto {
  id: number;
  companyId: number;
  contraReceiptFolio: string;
  vendorId: number;
  vendorRfc: string;
  vendorBusinessName: string;
  receptionDateUtc: string;
  scheduledPaymentDateUtc: string;
  status: ContraReceiptStatus;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  vatTransferred16Amount: number;
  vatTransferred8BorderAmount: number;
  vatRetainedAmount: number;
  isrRetainedAmount: number;
  totalAmount: number;
  totalPaidAmount: number;
  balanceRemainingAmount: number;
  paymentMethodPreferred: string;
  paymentTermsNotes: string;
  receptionNotes: string;
  receivedByEmployeeName: string;
  approvedBySupervisorName?: string;
  approvedAtUtc?: string;
  invoices: VendorContraReceiptInvoiceItemDto[];
}

export interface AddInvoiceItemToContraReceiptDto {
  purchaseOrderId?: number;
  purchaseOrderFolio?: string;
  invoiceSeries?: string;
  invoiceFolio: string;
  satUuid: string;
  invoiceDateUtc: string;
  dueDateUtc: string;
  subtotal: number;
  vatAmount: number;
  vatRetainedAmount: number;
  isrRetainedAmount: number;
  accountingExpenseAccountCode?: string;
  expenseConceptDescription?: string;
}

export interface CreateVendorContraReceiptDto {
  companyId: number;
  contraReceiptFolio: string;
  vendorId: number;
  vendorRfc: string;
  vendorBusinessName: string;
  scheduledPaymentDateUtc: string;
  currency: string;
  exchangeRate: number;
  paymentMethodPreferred: string;
  paymentTermsNotes: string;
  receptionNotes?: string;
  receivedByEmployeeName: string;
  invoices: AddInvoiceItemToContraReceiptDto[];
}

export interface VendorTaxInvoiceValidationDto {
  id: number;
  companyId: number;
  satUuid: string;
  series: string;
  folio: string;
  stampedDateUtc: string;
  issuerRfc: string;
  issuerBusinessName: string;
  receiverRfc: string;
  cfdiType: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  vatTransferred16: number;
  vatTransferred8: number;
  vatRetained: number;
  isrRetained: number;
  total: number;
  paymentMethod: string;
  paymentForm: string;
  satStatus: string;
  isEfosBlacklisted: boolean;
  efosStatusDescription: string;
  isAssignedToContraReceipt: boolean;
  assignedContraReceiptId?: number;
}

export interface RegisterVendorTaxInvoiceDto {
  companyId: number;
  satUuid: string;
  series?: string;
  folio: string;
  stampedDateUtc: string;
  issuerRfc: string;
  issuerBusinessName: string;
  receiverRfc: string;
  cfdiType?: string;
  currency?: string;
  exchangeRate?: number;
  subtotal: number;
  vatTransferred16: number;
  vatTransferred8?: number;
  vatRetained?: number;
  isrRetained?: number;
  total: number;
  paymentMethod?: string;
  paymentForm?: string;
  rawXmlContent?: string;
}

export interface DiotTaxTransactionRecordDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  batchFolio: string;
  operationType: DiotVendorOperationType;
  vendorType: string;
  vendorRfc: string;
  vendorBusinessName: string;
  foreignTaxIdNumber?: string;
  countryCode: string;
  invoiceSeriesAndFolio: string;
  satUuid: string;
  paymentDisbursedDateUtc: string;
  electronicPaymentFolioOrSpei: string;
  baseAmount16Vat: number;
  paidVat16Amount: number;
  baseAmount8VatBorder: number;
  paidVat8BorderAmount: number;
  baseAmount0Vat: number;
  exemptAmount: number;
  retainedVatAmount: number;
  retainedIsrAmount: number;
  totalDisbursedPaymentAmount: number;
  expenseAccountCode: string;
  conceptNotes: string;
  isIncludedInOfficialDeclarationFile: boolean;
}

export interface GenerateDiotBatchFileDto {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  generatedByUser: string;
}

export interface DiotBatchPackageDto {
  batchFolio: string;
  fiscalYear: number;
  fiscalMonth: number;
  totalRecordsCount: number;
  totalDisbursedAmount: number;
  totalVatPaid16: number;
  totalVatRetained: number;
  officialTxtContent: string;
  generatedAtUtc: string;
  downloadFileName: string;
}

export interface DisbursementPaymentBeneficiaryDto {
  id: number;
  companyId: number;
  beneficiaryCode: string;
  rfc: string;
  businessName: string;
  contactName: string;
  email: string;
  telephone: string;
  bankName: string;
  bankClabe: string;
  bankAccountNumber: string;
  currency: string;
  creditDaysDefault: number;
  creditLimitAmount: number;
  isActive: boolean;
  defaultAccountingAccountCode: string;
  notes: string;
}

export interface CreateDisbursementPaymentBeneficiaryDto {
  companyId: number;
  beneficiaryCode: string;
  rfc: string;
  businessName: string;
  contactName?: string;
  email?: string;
  telephone?: string;
  bankName: string;
  bankClabe: string;
  bankAccountNumber?: string;
  currency?: string;
  creditDaysDefault?: number;
  creditLimitAmount?: number;
  defaultAccountingAccountCode?: string;
  notes?: string;
}

export interface VendorContraReceiptDashboardSummaryDto {
  totalActiveContraReceipts: number;
  totalPayableBalanceAmount: number;
  totalPendingReviewInvoices: number;
  totalValidatedCfdisThisMonth: number;
  totalDisbursedThisMonth: number;
  totalEfosAlertsDetected: number;
  totalDiotRecordsCurrentPeriod: number;
  totalDiotVatCreditableAmount: number;
}

export type FirstMilePickupStatus =
  | 'Scheduled'
  | 'EnRouteToOrigin'
  | 'AtOriginLoading'
  | 'Completed'
  | 'IncidentDelayed'
  | 'Cancelled';

export type CrossDockStatus =
  | 'SortingInProcess'
  | 'Consolidated'
  | 'LoadedOnTrunk'
  | 'DispatchedInTransit'
  | 'ReceivedAtDestHub';

export type PickupIncidentType =
  | 'ClientClosedOrAbsent'
  | 'CargoNotReady'
  | 'ExcessWeightOrVolume'
  | 'DamagedPackagingPreExisting'
  | 'IncompleteFiscalDocuments'
  | 'AccessRestrictedNoPermit'
  | 'Other';
