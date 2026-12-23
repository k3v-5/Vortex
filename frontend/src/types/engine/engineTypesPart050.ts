// Vortex ERP - Modular Engine Types Part 50
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { AuditResultStatus } from './engineTypesPart049';

export interface CreateAssignmentItemRow {
  toolEquipmentItemId: number;
  quantityAssigned: number;
  unitCost: number;
  conditionAtDelivery: number;
  observations?: string | null;
}

export interface CreateToolEquipmentAssignmentRequest {
  companyId: number;
  assignmentType: number;
  employeeId?: number | null;
  employeeFullName?: string | null;
  employeePosition?: string | null;
  unitId?: number | null;
  unitPlateOrEco?: string | null;
  assignmentDate: string;
  expectedReturnDate?: string | null;
  notes?: string | null;
  responsibleSignerName?: string | null;
  items: CreateAssignmentItemRow[];
}

export interface ReturnAssignmentItemRow {
  assignmentItemId: number;
  quantityReturned: number;
  conditionAtReturn: number;
  isChargeableToEmployee: boolean;
  penaltyChargeAmount: number;
  chargePayrollNotes?: string | null;
}

export interface ReturnToolEquipmentAssignmentRequest {
  assignmentId: number;
  companyId: number;
  actualReturnDate: string;
  returnedItems: ReturnAssignmentItemRow[];
  generalNotes?: string | null;
}

export interface TransferCustodyRequest {
  assignmentId: number;
  companyId: number;
  newEmployeeId?: number | null;
  newEmployeeName?: string | null;
  newUnitId?: number | null;
  newUnitEco?: string | null;
  reason: string;
  authorizedBy?: string | null;
}

export interface CustodyTransferHistoryDto {
  id: number;
  companyId: number;
  assignmentId: number;
  previousEmployeeId?: number | null;
  previousEmployeeName?: string | null;
  newEmployeeId?: number | null;
  newEmployeeName?: string | null;
  unitId?: number | null;
  unitEco?: string | null;
  transferDate: string;
  reason: string;
  authorizedBy?: string | null;
  status: string;
}

export interface VehicleAccessoryAuditRecordDto {
  id: number;
  companyId: number;
  unitId: number;
  unitEco: string;
  operatorEmployeeId?: number | null;
  operatorFullName?: string | null;
  inspectorEmployeeId: number;
  inspectorFullName: string;
  auditDate: string;
  hasExtinguisherValid: boolean;
  extinguisherExpirationDate?: string | null;
  hasReflectiveTriangles: boolean;
  reflectiveTrianglesCount: number;
  hasJumperCables: boolean;
  hasHydraulicJack: boolean;
  hasSatellitePadlockGps: boolean;
  hasHazmatSpillKit: boolean;
  missingItemsCount: number;
  totalMissingCost: number;
  calculatedPayrollDeduction: number;
  resultStatus: number | AuditResultStatus;
  resultStatusName: string;
  correctiveActionNotes?: string | null;
}

export interface CreateVehicleAccessoryAuditRequest {
  companyId: number;
  unitId: number;
  unitEco: string;
  operatorEmployeeId?: number | null;
  operatorFullName?: string | null;
  inspectorEmployeeId: number;
  inspectorFullName: string;
  auditDate: string;
  hasExtinguisherValid: boolean;
  extinguisherExpirationDate?: string | null;
  hasReflectiveTriangles: boolean;
  reflectiveTrianglesCount: number;
  hasJumperCables: boolean;
  hasHydraulicJack: boolean;
  hasSatellitePadlockGps: boolean;
  hasHazmatSpillKit: boolean;
  missingItemsCount: number;
  totalMissingCost: number;
  isGrossNegligence: boolean;
  correctiveActionNotes?: string | null;
}

export interface ToolEquipmentSummaryKpisDto {
  totalCategories: number;
  totalRegisteredItems: number;
  totalAvailableItems: number;
  totalActiveAssignments: number;
  totalMissingItems: number;
  totalPendingAudits: number;
  totalPayrollDeductionsAmount: number;
}

export type VacationLeaveStatus = 1 | 2 | 3 | 4 | 5 | 6;

export type IncidentCategory = 1 | 2 | 3 | 4 | 5;

export type IncidentStatus = 1 | 2 | 3;

export interface VacationLeaveBalanceDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  jobPosition?: string | null;
  hireDate: string;
  seniorityYears: number;
  anniversaryDate: string;
  totalEarnedDays: number;
  daysTaken: number;
  daysPending: number;
  remainingDaysBalance: number;
  dailySalary: number;
  vacationBonusRate: number;
  vacationBonusAmount: number;
  isActive: boolean;
}

export interface CreateOrUpdateVacationLeaveBalanceRequest {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  jobPosition?: string | null;
  hireDate: string;
  seniorityYears: number;
  dailySalary: number;
}

export interface VacationLeaveRequestDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  employeePosition?: string | null;
  requestDate: string;
  startDate: string;
  endDate: string;
  returnToWorkDate: string;
  requestedDays: number;
  status: VacationLeaveStatus;
  statusName: string;
  immediateSupervisorId?: number | null;
  immediateSupervisorName?: string | null;
  approvedBySupervisorDate?: string | null;
  hrApproverId?: number | null;
  hrApproverName?: string | null;
  approvedByHrDate?: string | null;
  rejectionReason?: string | null;
  includeVacationBonusPayment: boolean;
  vacationBonusPaymentAmount: number;
  digitalSignatureHash?: string | null;
  notes?: string | null;
}

export interface CreateVacationLeaveRequestDto {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  employeePosition?: string | null;
  startDate: string;
  endDate: string;
  returnToWorkDate: string;
  requestedDays: number;
  includeVacationBonusPayment: boolean;
  notes?: string | null;
}

export interface ApproveVacationLeaveRequestDto {
  requestId: number;
  companyId: number;
  approverRole: string; 
  approverId: number;
  approverName: string;
}

export interface RejectVacationLeaveRequestDto {
  requestId: number;
  companyId: number;
  approverId: number;
  approverName: string;
  rejectionReason: string;
}

export interface VacationNonTakenSettlementDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  daysSettledCount: number;
  dailySalaryRate: number;
  totalCompensationAmount: number;
  vacationBonusCompensationAmount: number;
  grandTotalSettlement: number;
  settlementDate: string;
  reason: string;
  paymentStatus: string;
  notes?: string | null;
}

export interface CreateVacationNonTakenSettlementRequest {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  daysSettledCount: number;
  dailySalaryRate: number;
  reason: string;
  notes?: string | null;
}
