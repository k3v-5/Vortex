// Vortex ERP - Modular Engine Types Part 177
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TimeOffRequestDto {
  id: number;
  folio: string;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  totalDays: number;
  isPaid: boolean;
  approvalStatus: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  reason: string;
}

export interface CreateTimeOffRequest {
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  leaveType: string;
  startDate: string;
  endDate: string;
  totalDays: number;
  isPaid: boolean;
  reason: string;
}

export interface AuthorizeTimeOffRequest {
  id: number;
  approvedBy: string;
  approved: boolean;
}

export interface BiometricAttendanceLogDto {
  id: number;
  companyId: number;
  deviceId: string;
  deviceName: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  checkTimestampUtc: string;
  checkType: string;
  locationLatitude?: number | null;
  locationLongitude?: number | null;
  verificationMethod: string;
  isManualOverride: boolean;
  overrideJustification?: string;
}

export interface RegisterBiometricPunchRequest {
  deviceId: string;
  deviceName: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  checkType: string;
  locationLatitude?: number | null;
  locationLongitude?: number | null;
  verificationMethod: string;
  isManualOverride?: boolean;
  overrideJustification?: string;
}

export interface PayrollDeductionDto {
  id: number;
  companyId: number;
  code: string;
  conceptName: string;
  isFixed: boolean;
  isGlobal: boolean;
  isPercentage: boolean;
  defaultAmountMxn: number;
  defaultPercentage: number;
  appliesToOperatorsOnly: boolean;
  satDeductionCode: string;
  status: string;
}

export interface CreateDeductionRequest {
  code: string;
  conceptName: string;
  isFixed: boolean;
  isGlobal: boolean;
  isPercentage: boolean;
  defaultAmountMxn: number;
  defaultPercentage: number;
  appliesToOperatorsOnly: boolean;
  satDeductionCode: string;
}

export interface WorkforceGroupDeductionDto {
  id: number;
  companyId: number;
  deductionId: number;
  deductionCode: string;
  deductionConcept: string;
  targetGroupType: string;
  percentage: number;
  maximumCapMxn: number;
  calculationPriority: number;
  applyOnlyToTripPay: boolean;
  status: string;
}

export interface CreateWorkforceGroupDeductionRequest {
  deductionId: number;
  deductionCode: string;
  deductionConcept: string;
  targetGroupType: string;
  percentage: number;
  maximumCapMxn: number;
  calculationPriority: number;
  applyOnlyToTripPay: boolean;
}

export interface MinimumWageTabulatorDto {
  id: number;
  companyId: number;
  effectiveDate: string;
  generalMinimumWageMxn: number;
  northernBorderMinimumWageMxn: number;
  dailyUmaMxn: number;
  dailyUmiMxn: number;
  professionalWageBenchmarkMxn: number;
  status: string;
}

export interface CreateMinimumWageTabulatorRequest {
  effectiveDate: string;
  generalMinimumWageMxn: number;
  northernBorderMinimumWageMxn: number;
  dailyUmaMxn: number;
  dailyUmiMxn: number;
  professionalWageBenchmarkMxn: number;
}

export interface EmployeeSeparationReasonDto {
  id: number;
  companyId: number;
  code: string;
  description: string;
  severanceCategory: string;
  requiresBoardApproval: boolean;
  status: string;
}

export interface CreateSeparationReasonRequest {
  code: string;
  description: string;
  severanceCategory: string;
  requiresBoardApproval: boolean;
}

export interface OperationalIncidentDto {
  id: number;
  folio: string;
  companyId: number;
  incidentType: string;
  severity: string;
  reportedBy: string;
  incidentDate: string;
  description: string;
  resolutionNotes: string;
  status: string;
}

export interface CreateOperationalIncidentRequest {
  incidentType: string;
  severity: string;
  reportedBy: string;
  incidentDate: string;
  description: string;
  resolutionNotes: string;
}

export interface EquipmentChecklistKpisDto {
  totalActiveTemplates: number;
  pendingChecklistsToday: number;
  completedChecklistsThisMonth: number;
  openActionPlansCount: number;
  criticalActionPlansCount: number;
  availableToolsCount: number;
  toolsRequiringCalibrationCount: number;
  availableYardContainersCount: number;
  pendingServiceRequestsCount: number;
}

export interface EquipmentChecklistTemplateDto {
  id: number;
  companyId: number;
  code: string;
  title: string;
  equipmentType: string;
  category: string;
  versionNumber: number;
  description: string;
  sectionsJson: string;
  isActive: boolean;
  requiresSupervisorSign: boolean;
  estimatedDurationMinutes: number;
  createdAtUtc: string;
}

export interface CreateEquipmentChecklistTemplateRequest {
  code: string;
  title: string;
  equipmentType: string;
  category: string;
  description: string;
  sectionsJson: string;
  requiresSupervisorSign: boolean;
  estimatedDurationMinutes: number;
}

export interface EquipmentChecklistExecutionDto {
  id: number;
  companyId: number;
  folio: string;
  templateId: number;
  equipmentEconomicNumber: string;
  equipmentType: string;
  inspectorName: string;
  executionDateUtc: string;
  status: string;
  scorePercentage: number;
  totalItemsChecked: number;
  totalDefectsFound: number;
  locationYardOrBase: string;
  answersJson: string;
  inspectorDigitalSignature: string;
  supervisorDigitalSignature: string;
  approvedAtUtc?: string | null;
  approvedBy: string;
  generalNotes: string;
}
