// Vortex ERP - Modular Engine Types Part 113
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface UpsertBenefitPackageRequest {
  packageCode: string;
  packageName: string;
  applicableCategory: string;
  groceryVoucherMonthlyAmount: number;
  savingsFundEmployerMatchPercentage: number;
  lifeInsuranceCoverageAmount: number;
  transportationStipendDailyAmount: number;
  majorMedicalInsuranceCoverage: number;
  isActive: boolean;
}

export interface FleetGroupDeductionDto {
  id: number;
  companyId: number;
  deductionCode: string;
  deductionName: string;
  targetGroup: string;
  deductionType: string;
  amountOrPercentage: number;
  frequency: string;
  satDeductionKey: string;
  accountingAccountCode: string;
  requiresSoxTokenToModify: boolean;
  isActive: boolean;
}

export interface UpsertFleetGroupDeductionRequest {
  deductionCode: string;
  deductionName: string;
  targetGroup: string;
  deductionType: string;
  amountOrPercentage: number;
  frequency: string;
  satDeductionKey: string;
  accountingAccountCode: string;
  requiresSoxTokenToModify: boolean;
  isActive: boolean;
  soxSecurityToken?: string;
}

export interface ExtraordinaryReceiptDto {
  id: number;
  companyId: number;
  receiptFolio: string;
  employeeId: number;
  employeeName: string;
  employeeNumber: string;
  receiptType: string;
  linkedTripLiquidationId?: number;
  linkedLogbookId?: number;
  issueDate: string;
  totalPerceptions: number;
  totalDeductions: number;
  netAmount: number;
  reasonDescription: string;
  status: string;
  cfdiUuid?: string;
  authorizationToken?: string;
  authorizedAtUtc?: string;
  authorizedBy?: string;
}

export interface CreateExtraordinaryReceiptRequest {
  employeeId: number;
  employeeName: string;
  employeeNumber: string;
  receiptType: string;
  linkedTripLiquidationId?: number;
  linkedLogbookId?: number;
  totalPerceptions: number;
  totalDeductions: number;
  reasonDescription: string;
  soxSecurityToken?: string;
}

export interface AuthorizeBatchRequest {
  periodId: number;
  soxSecurityToken?: string;
}

export interface SpecializedOperationsKpiSummaryDto {
  activeCadetsCount: number;
  cadetsDisbursedAmountMonth: number;
  activeLashersCount: number;
  lashingsDisbursedAmountMonth: number;
  activeBonusRulesCount: number;
  activeFleetDeductionsCount: number;
  pendingExtraordinaryReceiptsCount: number;
  totalExtraordinaryDisbursedMonth: number;
}

export interface PayrollIncidentTypeDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  category: string;
  affectsSalary: boolean;
  affectsSeventhDay: boolean;
  affectsAguinaldo: boolean;
  requiresJustificationProof: boolean;
  generatesReturnToDepot: boolean;
  status: string;
  isActive: boolean;
  description?: string;
}

export interface CreatePayrollIncidentTypeRequest {
  code: string;
  name: string;
  category: string;
  affectsSalary: boolean;
  affectsSeventhDay: boolean;
  affectsAguinaldo: boolean;
  requiresJustificationProof: boolean;
  generatesReturnToDepot: boolean;
  description?: string;
}

export interface UpdatePayrollIncidentTypeRequest {
  name: string;
  category: string;
  affectsSalary: boolean;
  affectsSeventhDay: boolean;
  affectsAguinaldo: boolean;
  requiresJustificationProof: boolean;
  generatesReturnToDepot: boolean;
  status: string;
  isActive: boolean;
  description?: string;
}

export interface ClientOperationalIncidentTypeDto {
  id: number;
  companyId: number;
  code: string;
  description: string;
  clientId?: number;
  clientName: string;
  operationType: string;
  billingImpact: boolean;
  status: string;
}

export interface CreateClientOperationalIncidentTypeRequest {
  code: string;
  description: string;
  clientId?: number;
  clientName: string;
  operationType: string;
  billingImpact: boolean;
}

export interface IncidentAuthorizationEmailRuleDto {
  id: number;
  companyId: number;
  positionOrRole: string;
  recipientEmails: string;
  autoCcInvolvedDepartment: boolean;
  additionalCcEmails?: string;
  approvalThresholdHours: number;
  requiresDirectorApproval: boolean;
  status: string;
}

export interface UpsertIncidentAuthorizationEmailRuleRequest {
  positionOrRole: string;
  recipientEmails: string;
  autoCcInvolvedDepartment: boolean;
  additionalCcEmails?: string;
  approvalThresholdHours: number;
  requiresDirectorApproval: boolean;
}

export interface AguinaldoIncidentImpactConfigDto {
  id: number;
  companyId: number;
  incidentTypeId: number;
  incidentTypeCode: string;
  incidentTypeName: string;
  deductsFromAguinaldoDays: boolean;
  deductsFromPtuDays: boolean;
  maxForgivableAbsencesPerYear: number;
  status: string;
}

export interface UpsertAguinaldoIncidentImpactConfigRequest {
  incidentTypeId: number;
  incidentTypeCode: string;
  incidentTypeName: string;
  deductsFromAguinaldoDays: boolean;
  deductsFromPtuDays: boolean;
  maxForgivableAbsencesPerYear: number;
}

export interface IndividualScheduledBonusDeductionDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  conceptId: number;
  conceptName: string;
  conceptType: string;
  totalOriginalAmount: number;
  currentBalance: number;
  installmentAmount: number;
  installmentsTotal: number;
  installmentsApplied: number;
  frequency: string;
  startDate: string;
  endDate?: string;
  status: string;
  comments?: string;
}

export interface CreateIndividualScheduledBonusDeductionRequest {
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  conceptId: number;
  conceptName: string;
  conceptType: string;
  totalOriginalAmount: number;
  installmentAmount: number;
  installmentsTotal: number;
  frequency: string;
  startDate: string;
  comments?: string;
}
