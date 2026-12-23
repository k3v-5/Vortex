// Vortex ERP - Modular Engine Types Part 153
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TripCustomerOrderLinkDto {
  id: number;
  companyId: number;
  tripMasterLogId: number;
  assignmentOrderId: number;
  customerOrderId: number;
  customerName: string;
  distributorCode: string;
  deliverySequence: number;
  piecesCount: number;
  grossWeightKg: number;
  deliveryStatus: string;
  notes: string;
}

export interface CreateTripCustomerOrderLinkRequest {
  tripMasterLogId: number;
  assignmentOrderId: number;
  customerOrderId: number;
  customerName: string;
  distributorCode: string;
  deliverySequence: number;
  piecesCount: number;
  grossWeightKg: number;
  deliveryStatus: string;
  notes: string;
}

export interface TripEventObservationRecordDto {
  id: number;
  companyId: number;
  tripMasterLogId: number;
  assignmentOrderId: number;
  eventType: string;
  eventTimestampUtc: string;
  delayMinutes: number;
  delayChargedTo: string;
  notes: string;
  attachmentUrl: string;
  createdByUser: string;
}

export interface CreateTripEventObservationRequest {
  tripMasterLogId: number;
  assignmentOrderId: number;
  eventType: string;
  eventTimestampUtc: string;
  delayMinutes: number;
  delayChargedTo: string;
  notes: string;
  attachmentUrl: string;
  createdByUser: string;
}

export interface TripLogisticsSummaryDto {
  totalMasterLogs: number;
  activeInTransitLogs: number;
  completedLogs: number;
  totalCargoLashings: number;
  totalEmptyLegs: number;
  totalConciliatedFuelRecords: number;
  totalConciliatedLiters: number;
  totalConciliatedAmount: number;
}

export interface ImssAffiliationMovementDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  nss: string;
  curp: string;
  rfc: string;
  movementType: string;
  movementDate: string;
  dailyIntegratedSalary: number;
  baseSalary: number;
  employerRegistration: string;
  idseBatchFolio?: string;
  separationReason?: string;
  status: string;
  acknowledgmentNumber?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateImssAffiliationMovementRequest {
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  nss: string;
  curp: string;
  rfc: string;
  movementType: string;
  movementDate?: string;
  dailyIntegratedSalary: number;
  baseSalary: number;
  employerRegistration: string;
  idseBatchFolio?: string;
  separationReason?: string;
  notes?: string;
}

export interface UpdateImssMovementStatusRequest {
  newStatus: string;
  acknowledgmentNumber?: string;
  notes?: string;
}

export interface EmployeeMedicalDisabilityDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  certificateFolio: string;
  disabilityBranch: string;
  disabilityType: string;
  disabilityPercentage: number;
  startDate: string;
  endDate: string;
  daysSubsidized: number;
  isSt7Approved: boolean;
  medicalUnit: string;
  doctorLicense?: string;
  status: string;
  observations?: string;
  createdAtUtc: string;
}

export interface CreateMedicalDisabilityRequest {
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  certificateFolio: string;
  disabilityBranch: string;
  disabilityType: string;
  disabilityPercentage: number;
  startDate: string;
  endDate: string;
  daysSubsidized: number;
  isSt7Approved: boolean;
  medicalUnit: string;
  doctorLicense?: string;
  observations?: string;
}

export interface AuditMedicalDisabilityRequest {
  isApproved: boolean;
  hasSt7: boolean;
  observations?: string;
}

export interface OperatorSalaryCategoryDto {
  id: number;
  companyId: number;
  categoryCode: string;
  categoryName: string;
  tripType: string;
  baseDailySalary: number;
  performanceBonusPercentage: number;
  minimumExperienceYears: number;
  isActive: boolean;
  observations?: string;
  createdAtUtc: string;
}

export interface CreateOperatorSalaryCategoryRequest {
  categoryCode: string;
  categoryName: string;
  tripType: string;
  baseDailySalary: number;
  performanceBonusPercentage: number;
  minimumExperienceYears: number;
  observations?: string;
}

export interface PayrollDeductionConceptDto {
  id: number;
  companyId: number;
  deductionCode: string;
  conceptName: string;
  deductionCategory: string;
  satDeductionCode?: string;
  isRecurring: boolean;
  defaultPercentage?: number;
  defaultAmount?: number;
  applyToOperatorsOnly: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreatePayrollDeductionConceptRequest {
  deductionCode: string;
  conceptName: string;
  deductionCategory: string;
  satDeductionCode?: string;
  isRecurring: boolean;
  defaultPercentage?: number;
  defaultAmount?: number;
  applyToOperatorsOnly: boolean;
}

export interface GroupDeductionRuleDto {
  id: number;
  companyId: number;
  deductionConceptId: number;
  deductionCode: string;
  targetGroup: string;
  ruleType: string;
  rateValue: number;
  maxCapAmount?: number;
  periodicity: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateGroupDeductionRuleRequest {
  deductionConceptId: number;
  deductionCode: string;
  targetGroup: string;
  ruleType: string;
  rateValue: number;
  maxCapAmount?: number;
  periodicity: string;
}

export interface MinimumWageRateDto {
  id: number;
  companyId: number;
  effectiveYear: number;
  zoneType: string;
  dailyWage: number;
  umaDailyValue: number;
  umiDailyValue: number;
  imssUpperCapSalary: number;
  isActive: boolean;
  legalDecreeReference?: string;
  createdAtUtc: string;
}
