// Vortex ERP - Modular Engine Types Part 97
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ClientDepositDocumentDto {
  id: number;
  companyId: number;
  clientBankDepositId: number;
  fileName: string;
  fileExtension: string;
  storagePath: string;
  documentType: string;
  fileSizeBytes: number;
  fileSha256: string;
  contentType: string;
  createdAtUtc: string;
}

export interface FactoringAuditLogDto {
  id: number;
  companyId: number;
  financialFactoringContractId?: number;
  clientBankDepositId?: number;
  clientPaymentApplicationId?: number;
  actionType: string;
  description: string;
  eventTimestampUtc: string;
  integrityHash: string;
  performedBy: string;
}

export interface FactoringSummaryMetricsDto {
  totalActiveContracts: number;
  totalFinancedPortfolioAmount: number;
  totalRetainedReservesAmount: number;
  totalPendingDepositsCount: number;
  totalUnallocatedDepositBalance: number;
  totalPaymentApplicationsMonthCount: number;
  totalCollectedMonthAmount: number;
}

export interface AssignInvoiceItemDto {
  invoiceId: number;
  invoiceSeries: string;
  invoiceFolio: string;
  invoiceUuid: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  invoiceTotal: number;
}

export interface CreateFactoringContractRequest {
  factoringInstitutionId: number;
  factoringInstitutionName: string;
  factoringInstitutionRfc: string;
  factoringType: string;
  contractNumber: string;
  discountRatePercentage: number;
  retentionReservePercentage: number;
  bankCommissionPercentage: number;
  ownBankAccountId: number;
  ownBankAccountNumber: string;
  factoringBankAccountId: number;
  factoringBankAccountNumber: string;
  invoices: AssignInvoiceItemDto[];
}

export interface AuthorizeFactoringContractRequest {
  contractId: number;
  notes?: string;
}

export interface CreateClientBankDepositRequest {
  bankMovementReference: string;
  depositDate: string;
  bankAccountId: number;
  bankName: string;
  bankAccountNumber: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  totalDepositAmount: number;
  depositType: string;
  currency: string;
  exchangeRate: number;
  notes?: string;
}

export interface ApplyInvoicePaymentItemDto {
  invoiceId: number;
  invoiceUuid: string;
  invoiceSeries: string;
  invoiceFolio: string;
  previousBalance: number;
  amountToApply: number;
  commissionDeduction: number;
}

export interface ApplyPaymentToInvoicesRequest {
  clientBankDepositId: number;
  invoicesToApply: ApplyInvoicePaymentItemDto[];
}

export interface AttachDepositDocumentRequest {
  clientBankDepositId: number;
  fileName: string;
  documentType: string;
  fileSizeBytes: number;
  fileSha256: string;
  storagePath: string;
  contentType: string;
}

export interface DirectDepositRequestDto {
  id: number;
  companyId: number;
  folio: string;
  requestDateUtc: string;
  applicantUserId: number;
  applicantName: string;
  beneficiaryId: number;
  beneficiaryName: string;
  beneficiaryCategory: string;
  beneficiaryBankName: string;
  beneficiaryAccountNumber: string;
  beneficiaryClabe: string;
  beneficiaryRfc: string;
  amount: number;
  currency: string;
  concept: string;
  paymentType: string;
  tractorUnitCode?: string;
  status: string;
  bankReference?: string;
  dispersalDateUtc?: string;
  dispersedByUser?: string;
  requiresPriorAudit: boolean;
  isAuthorized: boolean;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  cancellationReason?: string;
  securityHash: string;
  createdAtUtc: string;
}

export interface CreateDirectDepositRequestDto {
  applicantUserId: number;
  applicantName: string;
  beneficiaryId: number;
  beneficiaryName: string;
  beneficiaryCategory: string;
  beneficiaryBankName: string;
  beneficiaryAccountNumber: string;
  beneficiaryClabe: string;
  beneficiaryRfc: string;
  beneficiaryAccountingAccount: string;
  amount: number;
  currency: string;
  concept: string;
  paymentType: string;
  tripAssignmentId?: number;
  tractorUnitCode?: string;
  bankAgreementId?: number;
}

export interface AuthorizeDirectDepositRequestDto {
  id: number;
  approved: boolean;
  comments?: string;
  digitalSignature?: string;
}

export interface DisperseDirectDepositRequestDto {
  id: number;
  bankReference: string;
  dispersalAccount?: string;
  token?: string;
}

export interface RouteExpenseReimbursementDto {
  id: number;
  companyId: number;
  folio: string;
  expenseDateUtc: string;
  requestDateUtc: string;
  operatorId: number;
  operatorName: string;
  operatorRfc: string;
  tripAssignmentId?: number;
  waybillFolio?: string;
  unitCode?: string;
  reimbursementCategory: string;
  description: string;
  claimedAmount: number;
  approvedAmount: number;
  hasFiscalInvoice: boolean;
  invoiceFolioOrReceiptNumber?: string;
  fiscalUuid?: string;
  supplierName?: string;
  supplierRfc?: string;
  status: string;
  reviewComments?: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  directDepositRequestId?: number;
  createdAtUtc: string;
}

export interface CreateRouteExpenseReimbursementDto {
  operatorId: number;
  operatorName: string;
  operatorRfc: string;
  tripAssignmentId?: number;
  waybillFolio?: string;
  unitCode?: string;
  expenseDateUtc: string;
  reimbursementCategory: string;
  description: string;
  claimedAmount: number;
  hasFiscalInvoice: boolean;
  invoiceFolioOrReceiptNumber?: string;
  fiscalUuid?: string;
  supplierName?: string;
  supplierRfc?: string;
}

export interface ReviewRouteExpenseReimbursementDto {
  id: number;
  approved: boolean;
  approvedAmount: number;
  comments?: string;
}
