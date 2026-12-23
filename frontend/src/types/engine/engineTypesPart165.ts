// Vortex ERP - Modular Engine Types Part 165
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ImssAfiliatoryMovementDto {
  id: number;
  companyId: number;
  workerId: number;
  workerFullName: string;
  employerRegistrationNumber: string;
  employerRegistrationCheckDigit: string;
  socialSecurityNumber: string;
  nssCheckDigit: string;
  curp: string;
  rfc: string;
  movementType: string;
  integratedDailySalary: number;
  movementDate: string;
  medicalUnitClinic: string;
  subdelegationGuide: string;
  workerTypeCode: number;
  salaryTypeCode: number;
  workingDayTypeCode: number;
  status: string;
  batchHeaderId?: number | null;
  dispmagFormattedLine: string;
  digitalSignatureHash: string;
  idseReceiptFolio?: string | null;
  createdAtUtc: string;
}

export interface RegisterAfiliatoryMovementPayload {
  companyId: number;
  workerId: number;
  workerFullName: string;
  employerRegistrationNumber: string;
  socialSecurityNumber: string;
  curp: string;
  rfc: string;
  movementType: string;
  integratedDailySalary: number;
  movementDate: string;
  medicalUnitClinic: string;
  subdelegationGuide: string;
  workerTypeCode?: number;
  salaryTypeCode?: number;
  workingDayTypeCode?: number;
}

export interface GenerateDispmagBatchPayload {
  companyId: number;
  movementIds: number[];
  movementType: string;
}

export interface ImssIdseBatchResultDto {
  id: number;
  batchFolio: string;
  batchMovementType: string;
  totalRecords: number;
  totalSdiSum: number;
  dispmagFileName: string;
  fileSha256Checksum: string;
  rawFileContent: string;
  status: string;
  createdAtUtc: string;
}

export interface AppUserDto {
  id: number;
  companyId: number;
  username: string;
  email: string;
  fullName: string;
  profileRole: string;
  isActive: boolean;
  passwordExpiresAtUtc: string;
  mustChangePassword: boolean;
  requiresTwoFactor: boolean;
  lastLoginUtc?: string | null;
  departmentName: string;
  linkedWorkerId?: string | null;
}

export interface CreateOrUpdateAppUserPayload {
  id?: number | null;
  companyId: number;
  username: string;
  email: string;
  fullName: string;
  profileRole: string;
  password?: string | null;
  departmentName: string;
  linkedWorkerId?: string | null;
  requiresTwoFactor?: boolean;
  isActive?: boolean;
}

export interface UserAutomaticReportScheduleDto {
  id: number;
  companyId: number;
  userId: number;
  username: string;
  reportKey: string;
  reportTitle: string;
  cronExpression: string;
  cronDescription: string;
  outputFormat: string;
  recipientEmails: string;
  lastRunAtUtc?: string | null;
  nextRunAtUtc?: string | null;
  isActive: boolean;
  eventTriggerType: string;
}

export interface CreateReportSchedulePayload {
  companyId: number;
  userId: number;
  username: string;
  reportKey: string;
  reportTitle: string;
  cronExpression: string;
  cronDescription: string;
  outputFormat: string;
  recipientEmails: string;
  eventTriggerType?: string;
}

export interface UserOperationalKpiMetricDto {
  id: number;
  companyId: number;
  userId: number;
  username: string;
  metricCategory: string;
  operationsHandledCount: number;
  averageProcessingTimeMinutes: number;
  slaComplianceRatePercentage: number;
  evaluationPeriod: string;
}

export interface GenericReportExecutionDto {
  id: number;
  companyId: number;
  reportKey: string;
  reportName: string;
  executedBy: string;
  executedAtUtc: string;
  outputFormat: string;
  documentSha256Hash: string;
  fileSizeBytes: number;
  executionDurationMs: number;
  status: string;
}

export interface MonthlyCollectionCutoffDto {
  executiveUserId: number;
  executiveName: string;
  period: string;
  totalAssignedInvoices: number;
  totalAmountReceivable: number;
  collectedAmount: number;
  outstandingBalance: number;
  collectionEfficiencyRate: number;
}

export interface CreditDebitNoteDto {
  id: number;
  companyId: number;
  folio: string;
  noteType: string;
  customerId: number;
  customerRfc: string;
  customerBusinessName: string;
  relatedInvoiceUuid: string;
  relatedInvoiceFolio: string;
  cfdiRelationType: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  taxVatAmount: number;
  taxRetentionAmount: number;
  totalAmount: number;
  conceptReason: string;
  status: string;
  pacUuid?: string | null;
  pacStampDateUtc?: string | null;
  digitalSealSha256: string;
  createdAtUtc: string;
}

export interface CreateCreditDebitNotePayload {
  noteType: string;
  customerId: number;
  customerRfc: string;
  customerBusinessName: string;
  relatedInvoiceUuid: string;
  relatedInvoiceFolio: string;
  cfdiRelationType: string;
  currency: string;
  exchangeRate: number;
  subtotal: number;
  taxVatAmount: number;
  taxRetentionAmount: number;
  totalAmount: number;
  conceptReason: string;
}

export interface BillingConceptItemDto {
  id: number;
  companyId: number;
  conceptCode: string;
  conceptName: string;
  conceptGroupName: string;
  satProductServiceCode: string;
  satUnitCode: string;
  defaultUnitPrice: number;
  vatRate: number;
  vatRetentionRate: number;
  isCashBillable: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateBillingConceptPayload {
  conceptCode: string;
  conceptName: string;
  conceptGroupName: string;
  satProductServiceCode: string;
  satUnitCode: string;
  defaultUnitPrice: number;
  vatRate: number;
  vatRetentionRate: number;
  isCashBillable: boolean;
}

export interface SatPaymentMethodTermDto {
  id: number;
  companyId: number;
  code: string;
  description: string;
  termType: string;
  isElectronic: boolean;
  requiresVoucher: boolean;
  defaultDays: number;
  isActive: boolean;
  createdAtUtc: string;
}
