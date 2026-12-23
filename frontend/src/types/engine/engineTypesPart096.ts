// Vortex ERP - Modular Engine Types Part 96
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface SpecializedPartnerTripItemDto {
  id: number;
  companyId: number;
  specializedPartnerSettlementId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  routeName: string;
  tripCompletedDateUtc: string;
  totalDistanceKm: number;
  freightAmount: number;
  fuelExpenseAmount: number;
  tollExpenseAmount: number;
  operatorWageAmount: number;
  netContributionAmount: number;
  isExcludedFromSettlement: boolean;
  exclusionReason?: string;
  excludedBy?: string;
  excludedAtUtc?: string;
}

export interface SpecializedPartnerExpenseItemDto {
  id: number;
  companyId: number;
  specializedPartnerSettlementId: number;
  expenseConceptCode: string;
  conceptDescription: string;
  expenseAmount: number;
  deductionType: string;
  receiptFolio?: string;
  invoiceUuid?: string;
  isAuthorized: boolean;
  notes?: string;
}

export interface AllyCarrierSettlementDto {
  id: number;
  companyId: number;
  folio: string;
  allyCarrierId: number;
  carrierName: string;
  carrierRfc: string;
  periodStartUtc: string;
  periodEndUtc: string;
  totalTripsCompleted: number;
  totalAgreedFreight: number;
  retentionTaxPercentage: number;
  retentionTaxAmount: number;
  advanceDeductionsAmount: number;
  maneuverExpensesAmount: number;
  netDisbursementAmount: number;
  settlementStatus: string;
  isAuthorized: boolean;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  approvalToken?: string;
  bankBatchDispersed: boolean;
}

export interface YardMovementSettlementDto {
  id: number;
  companyId: number;
  folio: string;
  yardFacilityId: number;
  yardFacilityName: string;
  movementDateUtc: string;
  tractorCode: string;
  trailerCode: string;
  movementTypeCode: string;
  shunterOperatorId: number;
  shunterOperatorName: string;
  ratePerMovement: number;
  movementsCount: number;
  totalAmountPayable: number;
  receiptNumber: string;
  settlementStatus: string;
}

export interface TieDownCrewSettlementDto {
  id: number;
  companyId: number;
  folio: string;
  crewLeaderId: number;
  crewLeaderName: string;
  serviceDateUtc: string;
  tractorCode: string;
  trailerCode: string;
  waybillNumber: string;
  tieDownType: string;
  rateAmount: number;
  receiptNumber: string;
  settlementStatus: string;
}

export interface PartnerSettlementAuditLogDto {
  id: number;
  companyId: number;
  specializedPartnerSettlementId: number;
  folio: string;
  actionType: string;
  performedBy: string;
  eventTimestampUtc: string;
  comments: string;
  integrityHash: string;
  digitalSeal: string;
}

export interface PartnerSettlementSummaryKpisDto {
  totalSettlementsCount: number;
  pendingApprovalCount: number;
  authorizedCount: number;
  totalFreightRevenueMxn: number;
  totalDeductionsMxn: number;
  totalNetDisbursedMxn: number;
  allySettlementsCount: number;
  totalAllyDisbursementMxn: number;
  yardMovementsCount: number;
  totalYardMovementsAmountMxn: number;
  tieDownServicesCount: number;
  totalTieDownAmountMxn: number;
}

export interface GeneratePartnerTreasuryLayoutResult {
  batchId: number;
  batchFolio: string;
  totalRecords: number;
  totalAmountMxn: number;
  layoutContentBase64: string;
  fileName: string;
  digitalSignatureSha256: string;
}

export interface FinancialFactoringContractDto {
  id: number;
  companyId: number;
  folio: string;
  factoringInstitutionId: number;
  factoringInstitutionName: string;
  factoringInstitutionRfc: string;
  factoringType: string;
  contractNumber: string;
  discountRatePercentage: number;
  retentionReservePercentage: number;
  bankCommissionPercentage: number;
  totalAssignedInvoicesAmount: number;
  totalFinancedAmount: number;
  totalInterestAmount: number;
  totalBankCommissionAmount: number;
  totalReserveAmount: number;
  ownBankAccountId: number;
  ownBankAccountNumber: string;
  factoringBankAccountId: number;
  factoringBankAccountNumber: string;
  contractStatus: string;
  contractDateUtc: string;
  settlementDateUtc?: string;
  isAuthorized: boolean;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  auditDigestSha256: string;
  assignedInvoicesCount: number;
  createdAtUtc: string;
}

export interface FactoringInvoiceAssignmentDto {
  id: number;
  companyId: number;
  financialFactoringContractId: number;
  invoiceId: number;
  invoiceSeries: string;
  invoiceFolio: string;
  invoiceUuid: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  invoiceTotal: number;
  financedAmount: number;
  interestAmount: number;
  reserveAmount: number;
  assignmentDateUtc: string;
  status: string;
  parcialidadNumber: number;
}

export interface ClientBankDepositDto {
  id: number;
  companyId: number;
  depositFolio: string;
  bankMovementReference: string;
  depositDateUtc: string;
  bankAccountId: number;
  bankName: string;
  bankAccountNumber: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  totalDepositAmount: number;
  availableBalance: number;
  appliedAmount: number;
  depositType: string;
  currency: string;
  exchangeRate: number;
  reconciliationStatus: string;
  digitalSignatureSha256: string;
  token: string;
  notes?: string;
  applicationsCount: number;
  documentsCount: number;
  createdAtUtc: string;
}

export interface ClientPaymentApplicationDto {
  id: number;
  companyId: number;
  clientBankDepositId: number;
  invoiceId: number;
  invoiceUuid: string;
  invoiceSeries: string;
  invoiceFolio: string;
  paymentReceiptComplementId?: number;
  installmentNumber: number;
  previousBalanceAmount: number;
  amountPaid: number;
  outstandingBalance: number;
  commissionDeductionAmount: number;
  taxTreatmentCode: string;
  applicationDateUtc: string;
  currency: string;
  exchangeRate: number;
  status: string;
  fiscalReceiptUuid?: string;
  auditSha256: string;
}
