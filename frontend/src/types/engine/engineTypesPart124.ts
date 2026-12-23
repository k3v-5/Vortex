// Vortex ERP - Modular Engine Types Part 124
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface UpdateEmployeeEmploymentRecordPayload {
  companyId: number;
  employeeId: number;
  contractType: string;
  hireDate: string;
  originalHireDate?: string;
  dailyWage: number;
  integratedDailyWage: number;
  paymentFrequency: string;
  workShift: string;
  workScheduleNotes?: string;
  workLocationOrYard?: string;
  jobDescription?: string;
}

export interface UpdateEmployeeSocialSecurityPayload {
  companyId: number;
  employeeId: number;
  socialSecurityNumber: string;
  baseContributionSalarySbc: number;
  employerRegistrationNumber?: string;
  imssClinicNumber?: string;
  imssDelegation?: string;
  imssSubDelegation?: string;
  imssRegistrationDate?: string;
  hasInfonavitCredit: boolean;
  infonavitCreditNumber?: string;
  infonavitDiscountType?: string;
  infonavitDiscountFactor: number;
  satTaxRegimeCode: string;
}

export interface RegisterDriverLicensePayload {
  companyId: number;
  employeeId: number;
  licenseNumber: string;
  licenseType: string;
  issueDate: string;
  expirationDate: string;
  issuingAuthority: string;
  endorsementHazMat: boolean;
  endorsementDoubleArticulated: boolean;
  medicalCertificateNumber?: string;
  medicalCertificateExpirationDate?: string;
}

export interface RegisterEmployeeBankAccountPayload {
  companyId: number;
  employeeId: number;
  bankId: number;
  bankName: string;
  accountNumber: string;
  clabeNumber: string;
  debitCardNumber?: string;
  accountingAccountCode?: string;
  isPrimaryPayrollAccount: boolean;
}

export interface CreateStaffRequisitionPayload {
  companyId: number;
  departmentId: number;
  departmentName: string;
  positionTitle: string;
  vacanciesRequested: number;
  salaryRangeMin: number;
  salaryRangeMax: number;
  justification: string;
  requiredWorkerType: string;
  urgencyLevel: string;
  requestedBy: string;
}

export interface ApproveStaffRequisitionPayload {
  companyId: number;
  requisitionId: number;
  isApproved: boolean;
  approverUser: string;
  rejectionReason?: string;
}

export interface RegisterCandidatePayload {
  companyId: number;
  staffRequisitionId: number;
  candidateName: string;
  candidateRfc: string;
  candidatePhone: string;
  candidateEmail?: string;
  yearsOfExperience: number;
  evaluationNotes?: string;
}

export interface HireCandidatePayload {
  companyId: number;
  staffRequisitionId: number;
  candidateId: number;
  employeeNumber: string;
  hireDate: string;
  dailyWage: number;
  hiredByUser: string;
}

export interface TerminateEmployeePayload {
  companyId: number;
  employeeId: number;
  reason: string;
  terminationDate: string;
  authorizedBy: string;
}

export interface OperatorCompensationDashboardKpis {
  totalActiveWageScales: number;
  totalMatrixRulesCount: number;
  pendingSuaMovementsCount: number;
  operatorsWithActiveDebtCount: number;
  totalOutstandingOperatorDebtAmount: number;
  averageRatePerKmLoaded: number;
}

export interface OperatorWageCategoryDto {
  id: number;
  companyId: number;
  categoryCode: string;
  name: string;
  description?: string;
  generalLedgerAccountId?: number;
  isActive: boolean;
}

export interface OperatorWageScaleDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description?: string;
  scaleType: string;
  effectiveDate: string;
  isActive: boolean;
  rulesCount: number;
}

export interface OperatorWageMatrixRuleDto {
  id: number;
  companyId: number;
  wageScaleId: number;
  wageScaleName: string;
  wageCategoryId?: number;
  wageCategoryName?: string;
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
  effectiveTo?: string;
  isActive: boolean;
}

export interface OperatorAgreementCompensationRuleDto {
  id: number;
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
  status: string;
}

export interface OperatorBaseSalaryConfigurationDto {
  id: number;
  companyId: number;
  workerType: string;
  tripType: string;
  guaranteedWeeklySalary: number;
  minimumDailyWage: number;
  punctualityBonusWeekly: number;
  safetyFuelPerformanceBonusPerKm: number;
  isActive: boolean;
}

export interface OperatorSuaAffiliationMovementDto {
  id: number;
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
  isExportedToSua: boolean;
  suaExportDateUtc?: string;
  suaBatchIdentifier?: string;
  isAcknowledgedByImssIdse: boolean;
  imssAcknowledgmentFolio?: string;
  status: string;
  notes?: string;
}

export interface OperatorDebtBalanceDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  debtType: string;
  folioReference: string;
  originalAmount: number;
  balanceRemaining: number;
  maxDeductionPerSettlement: number;
  isRestructured: boolean;
  status: string;
  settlementHoldReason?: string;
}

export interface OperatorTaxRetentionTierDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  periodicity: string;
  lowerLimit: number;
  upperLimit: number;
  fixedQuota: number;
  excedanceRatePercentage: number;
  employmentSubsidyAmount: number;
  isActive: boolean;
}
