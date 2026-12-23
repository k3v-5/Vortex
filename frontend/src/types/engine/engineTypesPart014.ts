// Vortex ERP - Modular Engine Types Part 14
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ScheduleDockAppointmentPayload {
  companyId: number;
  yardLocationId: number;
  vendorId: number;
  vendorPortalAccountId?: number;
  appointmentType: string;
  scheduledStartUtc: string;
  scheduledEndUtc: string;
  assignedDockDoor: string;
  vehiclePlates: string;
  driverName: string;
  driverPhone: string;
  cargoDescription: string;
  palletsOrPackagesCount: number;
  purchaseOrderId?: number;
  assignmentOrderId?: number;
  remarks: string;
}

export interface CheckInDockAppointmentPayload {
  appointmentId: number;
  actualArrivalUtc: string;
  checkInBy: string;
}

export interface VendorSubmissionObservationDto {
  id: number;
  submissionId: number;
  subject: string;
  comment: string;
  isInternalOnly: boolean;
  createdByRole: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface VendorPreInvoiceSubmissionDto {
  id: number;
  companyId: number;
  vendorId: number;
  folio: string;
  purchaseOrderId?: number;
  assignmentOrderId?: number;
  uuid: string;
  serie: string;
  folioFactura: string;
  invoiceDateUtc: string;
  subtotal: number;
  taxAmount: number;
  retainedTaxAmount: number;
  total: number;
  currency: string;
  pdfUrl: string;
  podEvidenceUrl?: string;
  status: string;
  validationMessage: string;
  verifiedBy?: string;
  verifiedAtUtc?: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  observations: VendorSubmissionObservationDto[];
}

export interface SubmitPreInvoicePayload {
  companyId: number;
  vendorId: number;
  vendorPortalAccountId?: number;
  purchaseOrderId?: number;
  assignmentOrderId?: number;
  uuid: string;
  serie: string;
  folioFactura: string;
  invoiceDateUtc: string;
  subtotal: number;
  taxAmount: number;
  retainedTaxAmount: number;
  total: number;
  currency: string;
  xmlContent: string;
  pdfUrl: string;
  podEvidenceUrl?: string;
}

export interface AddSubmissionObservationPayload {
  submissionId: number;
  subject: string;
  comment: string;
  isInternalOnly: boolean;
  createdByRole: string;
}

export interface VendorEvidenceTypeDto {
  id: number;
  companyId: number;
  name: string;
  description: string;
  isMandatoryForPayment: boolean;
  allowedExtensions: string;
  isActive: boolean;
}

export interface VendorPortalDashboardSummaryDto {
  activeAccounts: number;
  pendingDocumentsToVerify: number;
  scheduledAppointmentsToday: number;
  pendingPreInvoices: number;
  approvedPreInvoicesMonth: number;
  totalApprovedAmountMonth: number;
}

export interface VendorComplianceEvaluationResultDto {
  isCompliant: boolean;
  complianceLevel: string;
  missingOrExpiredDocuments: string[];
  canSubmitInvoices: boolean;
  canBookAppointments: boolean;
}

export interface ChartOfAccountDto {
  id: number;
  companyId: number;
  accountNumber: string;
  accountName: string;
  satGroupingCode: string;
  accountLevel: number;
  nature: string; 
  parentAccountNumber?: string;
  isAffectable: boolean;
  isActive: boolean;
}

export interface CreateChartOfAccountPayload {
  accountNumber: string;
  accountName: string;
  satGroupingCode: string;
  accountLevel: number;
  nature: string;
  parentAccountNumber?: string;
  isAffectable: boolean;
}

export interface TrialBalanceItemDto {
  id: number;
  trialBalanceId: number;
  accountNumber: string;
  satGroupingCode: string;
  accountName: string;
  initialDebit: number;
  initialCredit: number;
  periodDebit: number;
  periodCredit: number;
  endingDebit: number;
  endingCredit: number;
}

export interface TrialBalanceDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  balanceType: string;
  deliveryDateUtc: string;
  totalInitialDebit: number;
  totalInitialCredit: number;
  totalPeriodDebit: number;
  totalPeriodCredit: number;
  totalEndingDebit: number;
  totalEndingCredit: number;
  status: string;
  satXmlContent?: string;
  validationRemarks?: string;
  generatedBy?: string;
  items: TrialBalanceItemDto[];
}

export interface GenerateTrialBalancePayload {
  fiscalYear: number;
  fiscalMonth: number;
  balanceType: string;
}

export interface TrialBalanceEvaluationResultDto {
  isValid: boolean;
  status: string;
  totalDebit: number;
  totalCredit: number;
  imbalanceAmount: number;
  observations: string[];
  maximumDeliveryDeadlineUtc: string;
}

export interface VoucherFiscalSupportDto {
  id: number;
  accountingVoucherEntryId: number;
  supportType: string; 
  uuid?: string;
  rfc?: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  sourceBank?: string;
  sourceAccount?: string;
  targetBank?: string;
  targetAccount?: string;
  beneficiaryName?: string;
  paymentDateUtc?: string;
}

export interface AccountingVoucherEntryDto {
  id: number;
  accountingVoucherId: number;
  chartOfAccountId: number;
  accountNumber: string;
  accountName: string;
  concept: string;
  debit: number;
  credit: number;
  entryOrder: number;
  fiscalSupports: VoucherFiscalSupportDto[];
}

export interface AccountingVoucherDto {
  id: number;
  companyId: number;
  folio: string;
  voucherType: string; 
  accountingDateUtc: string;
  concept: string;
  totalDebit: number;
  totalCredit: number;
  isBalanced: boolean;
  status: string;
  accountingFiscalPeriodId?: number;
  referenceOrigin?: string;
  referenceId?: number;
  entries: AccountingVoucherEntryDto[];
}
