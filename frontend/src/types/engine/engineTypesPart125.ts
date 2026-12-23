// Vortex ERP - Modular Engine Types Part 125
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TripCompensationResultDto {
  totalPay: number;
  ratePerKmLoaded: number;
  ratePerKmEmpty: number;
  hazMatBonus: number;
  fullDoubleBonus: number;
  borderTransferBonus: number;
  hasDebtHold: boolean;
  debtHoldMessage?: string;
  auditDigest: string;
}

export interface CreateWageCategoryPayload {
  companyId: number;
  categoryCode: string;
  name: string;
  description?: string;
  generalLedgerAccountId?: number;
}

export interface CreateWageScalePayload {
  companyId: number;
  code: string;
  name: string;
  description?: string;
  scaleType: string;
  effectiveDate: string;
}

export interface CreateMatrixRulePayload {
  companyId: number;
  wageScaleId: number;
  wageCategoryId?: number;
  ruleName: string;
  minKilometers: number;
  maxKilometers: number;
  loadedRatePerKmPrimaryOperator: number;
  emptyRatePerKmPrimaryOperator: number;
  loadedRatePerKmSecondaryOperator: number;
  emptyRatePerKmSecondaryOperator: number;
  hazMatLoadedSurchargePerKm: number;
  fullDoubleTrailerSurchargePerKm: number;
  borderTransferFixedBonus: number;
  effectiveFrom: string;
}

export interface CreateAgreementCompensationRulePayload {
  companyId: number;
  agreementId: number;
  agreementFolio: string;
  customerName: string;
  orderClassificationId: number;
  primaryPaymentMethod: string;
  primaryPaymentValue: number;
  primaryReferenceAmount: number;
  secondaryPaymentMethod: string;
  secondaryPaymentValue: number;
  secondaryReferenceAmount: number;
  requiresProofOfDeliveryPod: boolean;
}

export interface UpdateBaseSalaryConfigPayload {
  companyId: number;
  workerType: string;
  tripType: string;
  guaranteedWeeklySalary: number;
  minimumDailyWage: number;
  punctualityBonusWeekly: number;
  safetyFuelPerformanceBonusPerKm: number;
}

export interface RegisterSuaMovementPayload {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  fullName: string;
  socialSecurityNumber: string;
  curp: string;
  movementType: string;
  previousContributionWageSbc: number;
  newContributionWageSbc: number;
  movementDate: string;
  notes?: string;
}

export interface RegisterOperatorDebtPayload {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  debtType: string;
  folioReference: string;
  amount: number;
  maxDeductionPerSettlement: number;
  isRestructured: boolean;
  settlementHoldReason?: string;
}

export interface ApplyDebtPaymentPayload {
  companyId: number;
  debtId: number;
  paymentAmount: number;
  paymentReference: string;
}

export interface CalculateOperatorTripPayPayload {
  companyId: number;
  wageScaleId: number;
  loadedKilometers: number;
  emptyKilometers: number;
  isHazMat: boolean;
  isFullDouble: boolean;
  isBorderTransfer: boolean;
  isPrimaryOperator: boolean;
  employeeId?: number;
}

export interface CommercialCrmDashboardKpis {
  totalActiveAccounts: number;
  openQuotationsCount: number;
  pipelineQuotationVolumeMxn: number;
  activeSalesAgreementsCount: number;
  pendingAgreementsApprovalCount: number;
  scheduledActivitiesCount: number;
}

export interface CrmCompanyAccountDto {
  id: number;
  companyId: number;
  accountCode: string;
  taxIdRfc: string;
  legalName: string;
  tradeName: string;
  industryGiro: string;
  website: string;
  mainPhoneNumber: string;
  mainEmail: string;
  assignedExecutiveId?: number | null;
  assignedExecutiveName?: string | null;
  accountStatus: string;
  creditTermsDays: number;
  creditLimitAmount: number;
  operationalNotes: string;
  createdAtUtc: string;
}

export interface CreateCrmCompanyAccountRequest {
  companyId?: number;
  accountCode: string;
  taxIdRfc: string;
  legalName: string;
  tradeName: string;
  industryGiro: string;
  website?: string;
  mainPhoneNumber: string;
  mainEmail: string;
  assignedExecutiveId?: number | null;
  creditTermsDays: number;
  creditLimitAmount: number;
  operationalNotes?: string;
}

export interface UpdateCrmCompanyAccountRequest {
  id: number;
  legalName: string;
  tradeName: string;
  industryGiro: string;
  website?: string;
  mainPhoneNumber: string;
  mainEmail: string;
  assignedExecutiveId?: number | null;
  accountStatus: string;
  creditTermsDays: number;
  creditLimitAmount: number;
  operationalNotes?: string;
}

export interface CrmContactPersonDto {
  id: number;
  companyId: number;
  crmCompanyAccountId: number;
  firstName: string;
  lastName: string;
  jobTitle: string;
  department: string;
  emailAddress: string;
  phoneNumber: string;
  mobileNumber: string;
  decisionLevel: string;
  isPrimaryContact: boolean;
}

export interface RegisterCrmContactRequest {
  crmCompanyAccountId: number;
  firstName: string;
  lastName: string;
  jobTitle: string;
  department: string;
  emailAddress: string;
  phoneNumber: string;
  mobileNumber: string;
  decisionLevel: string;
  isPrimaryContact: boolean;
}

export interface CrmExecutiveAccountDto {
  id: number;
  companyId: number;
  employeeNumber: string;
  fullName: string;
  corporateEmail: string;
  phoneNumber: string;
  monthlySalesQuota: number;
  commissionPercentage: number;
  isActive: boolean;
}

export interface RegisterCrmExecutiveRequest {
  employeeNumber: string;
  fullName: string;
  corporateEmail: string;
  phoneNumber: string;
  monthlySalesQuota: number;
  commissionPercentage: number;
}

export interface CommercialQuotationItemDto {
  id: number;
  commercialFreightQuotationId: number;
  itemCode: string;
  description: string;
  quantity: number;
  unitOfMeasure: string;
  unitPrice: number;
  totalLineAmount: number;
  isTaxable: boolean;
}
