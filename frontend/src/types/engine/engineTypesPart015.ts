// Vortex ERP - Modular Engine Types Part 15
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateVoucherFiscalSupportPayload {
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

export interface CreateAccountingVoucherEntryPayload {
  chartOfAccountId: number;
  accountNumber: string;
  accountName: string;
  concept: string;
  debit: number;
  credit: number;
  entryOrder: number;
  fiscalSupports?: CreateVoucherFiscalSupportPayload[];
}

export interface CreateAccountingVoucherPayload {
  voucherType: string;
  accountingDateUtc: string;
  concept: string;
  referenceOrigin?: string;
  referenceId?: number;
  entries: CreateAccountingVoucherEntryPayload[];
}

export interface VoucherValidationResultDto {
  isValid: boolean;
  status: string;
  totalDebit: number;
  totalCredit: number;
  difference: number;
  validationErrors: string[];
  requiresSpeiProof: boolean;
  requiresCfdiUuid: boolean;
}

export interface AccountingFiscalPeriodDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  periodStatus: string; 
  closedAtUtc?: string;
  closedBy?: string;
  reopenedBy?: string;
  reopenedAtUtc?: string;
}

export interface ClosePeriodPayload {
  fiscalYear: number;
  fiscalMonth: number;
  isDefinitiveClosure: boolean;
}

export interface ReopenPeriodPayload {
  fiscalYear: number;
  fiscalMonth: number;
  reason: string;
}

export interface PeriodClosureValidationResultDto {
  canClose: boolean;
  status: string;
  blockingReasons: string[];
  isReopeningAllowed: boolean;
  reopeningConditions: string;
}

export interface SatDownloadRequestDto {
  id: number;
  companyId: number;
  requestSatId: string;
  requestType: string;
  direction: string;
  startDateUtc: string;
  endDateUtc: string;
  issuerRfc: string;
  receiverRfc: string;
  status: string;
  satStatusCode: number;
  satStatusMessage?: string;
  packagesCount: number;
  packageIds?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateSatDownloadRequestPayload {
  companyId: number;
  requestType: string; 
  direction: string;   
  startDateUtc: string;
  endDateUtc: string;
  issuerRfc?: string;
  receiverRfc?: string;
  createdBy: string;
}

export interface SatMetadataRecordDto {
  id: number;
  companyId: number;
  downloadRequestId?: number;
  uuid: string;
  issuerRfc: string;
  issuerName: string;
  receiverRfc: string;
  receiverName: string;
  pacRfc: string;
  issueDateUtc: string;
  certificationDateUtc: string;
  totalAmount: number;
  voucherType: string;
  satStatus: string; 
  cancellationDateUtc?: string;
  cancellationStatus?: string;
  currency: string;
  series?: string;
  folio?: string;
  createdAtUtc: string;
}

export interface MetadataPackageItemPayload {
  uuid: string;
  issuerRfc: string;
  issuerName: string;
  receiverRfc: string;
  receiverName: string;
  pacRfc: string;
  issueDateUtc: string;
  certificationDateUtc: string;
  totalAmount: number;
  voucherType: string;
  satStatus: string;
  cancellationDateUtc?: string;
  cancellationStatus?: string;
  currency: string;
  series?: string;
  folio?: string;
}

export interface ImportMetadataPackagePayload {
  companyId: number;
  downloadRequestId?: number;
  records: MetadataPackageItemPayload[];
  importedBy: string;
}

export interface FiscalReconciliationItemDto {
  id: number;
  fiscalReconciliationId: number;
  uuid: string;
  issuerRfc: string;
  issuerName: string;
  receiverRfc: string;
  receiverName: string;
  voucherType: string;
  satAmount: number;
  erpAmount: number;
  differenceAmount: number;
  satStatus: string;
  erpStatus: string;
  satCancellationDateUtc?: string;
  discrepancyType: string;
  riskLevel: string; 
  blacklistSituation?: string;
  remediationRecommendation: string;
  isResolved: boolean;
  resolutionNotes?: string;
}

export interface FiscalReconciliationDto {
  id: number;
  companyId: number;
  folio: string;
  fiscalYear: number;
  fiscalMonth: number;
  direction: string;
  executionDateUtc: string;
  status: string;
  totalSatRecords: number;
  totalErpRecords: number;
  matchedRecordsCount: number;
  discrepanciesCount: number;
  criticalRiskCount: number;
  totalAmountSat: number;
  totalAmountErp: number;
  netDiscrepancyAmount: number;
  overallRiskLevel: string;
  policyEvaluationRemarks?: string;
  executedBy?: string;
  items: FiscalReconciliationItemDto[];
}

export interface RunFiscalReconciliationPayload {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  direction: string;
  executedBy: string;
}

export interface SatBlacklistRecordDto {
  id: number;
  rfc: string;
  legalName: string;
  listType: string;
  taxpayerSituation: string; 
  officialNoticeNumberPresumed?: string;
  noticeDatePresumedUtc?: string;
  officialNoticeNumberDefinitive?: string;
  noticeDateDefinitiveUtc?: string;
  dofPublicationDateUtc: string;
  satPortalPublicationDateUtc: string;
  dofPublicationUrl?: string;
  legalClearanceFileNumber?: string;
  isActiveRisk: boolean;
  createdAtUtc: string;
}

export interface RegisterBlacklistRecordPayload {
  rfc: string;
  legalName: string;
  listType: string;
  taxpayerSituation: string;
  officialNoticeNumberPresumed?: string;
  noticeDatePresumedUtc?: string;
  officialNoticeNumberDefinitive?: string;
  noticeDateDefinitiveUtc?: string;
  dofPublicationDateUtc: string;
  satPortalPublicationDateUtc: string;
  dofPublicationUrl?: string;
  legalClearanceFileNumber?: string;
  createdBy: string;
}
