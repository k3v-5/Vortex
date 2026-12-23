// Vortex ERP - Modular Engine Types Part 98
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface DepositReturnRecordDto {
  id: number;
  companyId: number;
  folio: string;
  returnDateUtc: string;
  originalDepositId?: number;
  entityType: string;
  beneficiaryId: number;
  beneficiaryName: string;
  originalDepositAmount: number;
  returnedAmount: number;
  remainingBalance: number;
  returnReason: string;
  returnMethod: string;
  bankReference?: string;
  destinationBankName?: string;
  destinationClabe?: string;
  status: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  createdAtUtc: string;
}

export interface CreateDepositReturnRecordDto {
  originalDepositId?: number;
  entityType: string;
  beneficiaryId: number;
  beneficiaryName: string;
  originalDepositAmount: number;
  returnedAmount: number;
  returnReason: string;
  returnMethod: string;
  bankReference?: string;
  destinationBankName?: string;
  destinationClabe?: string;
}

export interface AdditionalViaticoDepositDto {
  id: number;
  companyId: number;
  folio: string;
  requestDateUtc: string;
  tripAssignmentId: number;
  waybillNumber: string;
  operatorId: number;
  operatorName: string;
  tractorUnitCode: string;
  contingencyReason: string;
  justification: string;
  requestedAmount: number;
  authorizedAmount: number;
  status: string;
  bankReference?: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  createdAtUtc: string;
}

export interface CreateAdditionalViaticoDepositDto {
  tripAssignmentId: number;
  waybillNumber: string;
  operatorId: number;
  operatorName: string;
  tractorUnitCode: string;
  contingencyReason: string;
  justification: string;
  requestedAmount: number;
}

export interface AuthorizeAdditionalViaticoDepositDto {
  id: number;
  approved: boolean;
  authorizedAmount: number;
  comments?: string;
}

export interface PettyCashTreasuryDisbursementDto {
  id: number;
  companyId: number;
  folio: string;
  pettyCashBoxId: number;
  pettyCashBoxName: string;
  custodianUserId: number;
  custodianName: string;
  disbursementAmount: number;
  paymentMethod: string;
  bankId: number;
  bankName: string;
  bankAccountNumber: string;
  bankLayoutFormat: string;
  bankLayoutToken?: string;
  requestToken?: string;
  layoutGeneratedAtUtc?: string;
  layoutGeneratedBy?: string;
  referenceNumber?: string;
  status: string;
  dispersalDateUtc?: string;
  dispersedBy?: string;
  createdAtUtc: string;
}

export interface CreatePettyCashTreasuryDisbursementDto {
  pettyCashBoxId: number;
  pettyCashBoxName: string;
  custodianUserId: number;
  custodianName: string;
  disbursementAmount: number;
  paymentMethod: string;
  bankId: number;
  bankName: string;
  bankAccountNumber: string;
  bankLayoutFormat: string;
}

export interface GeneratePettyCashLayoutDto {
  id: number;
  securityToken?: string;
  dualTokenSignature?: string;
}

export interface BankDepositAgreementDto {
  id: number;
  companyId: number;
  agreementCode: string;
  bankCode: string;
  bankName: string;
  agreementNumber: string;
  dispersalAccount: string;
  dispersalClabe: string;
  dailyDispersalLimit: number;
  singleTransactionLimit: number;
  requiresTokenValidation: boolean;
  isActive: boolean;
  supportedServiceType: string;
  createdAtUtc: string;
}

export interface CreateBankDepositAgreementDto {
  agreementCode: string;
  bankCode: string;
  bankName: string;
  agreementNumber: string;
  dispersalAccount: string;
  dispersalClabe: string;
  dailyDispersalLimit: number;
  singleTransactionLimit: number;
  requiresTokenValidation: boolean;
  supportedServiceType: string;
}

export interface DirectDepositSummaryDto {
  totalDirectDepositsCount: number;
  totalDirectDepositsAmount: number;
  pendingDirectDepositsCount: number;
  pendingDirectDepositsAmount: number;
  totalReimbursementsCount: number;
  totalReimbursementsAmount: number;
  pendingReimbursementsCount: number;
  pendingReimbursementsAmount: number;
  additionalViaticosCount: number;
  additionalViaticosAmount: number;
  pettyCashDisbursementsCount: number;
  pettyCashDisbursementsAmount: number;
}

export interface DirectDepositAuditLogDto {
  id: number;
  companyId: number;
  entityType: string;
  entityId: number;
  folio: string;
  actionType: string;
  eventTimestampUtc: string;
  performedByUser: string;
  detailsJson: string;
  securityVerificationDigest: string;
}

export interface ElectronicFuelCardDto {
  id: number;
  companyId: number;
  cardNumber: string;
  cardProvider: string;
  cardAlias: string;
  assignedOperatorId?: number;
  assignedOperatorName?: string;
  assignedUnitCode?: string;
  dedicatedAccountName: string;
  cardStatus: string;
  creditLimit: number;
  dailyLimit: number;
  balanceAvailable: number;
  expirationDateUtc?: string;
  assignmentDateUtc?: string;
  tokenId?: string;
  cardNotes?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateElectronicFuelCardRequest {
  cardNumber: string;
  cardProvider: string;
  cardAlias: string;
  assignedOperatorId?: number;
  assignedOperatorName?: string;
  assignedUnitCode?: string;
  dedicatedAccountName: string;
  creditLimit: number;
  dailyLimit: number;
  expirationDateUtc?: string;
  cardNotes?: string;
}

export interface AssignFuelCardRequest {
  assignedOperatorId?: number;
  assignedOperatorName?: string;
  assignedUnitCode?: string;
  dedicatedAccountName: string;
}

export interface UpdateFuelCardStatusRequest {
  status: string;
  notes?: string;
}
