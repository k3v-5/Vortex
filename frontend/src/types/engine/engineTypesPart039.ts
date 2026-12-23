// Vortex ERP - Modular Engine Types Part 39
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface SavingsLoanDto {
  id: number;
  companyId: number;
  loanFolio: string;
  savingsAccountId: number;
  employeeId: number;
  employeeFullName: string;
  principalAmount: number;
  interestRatePercentage: number;
  totalInterestAmount: number;
  totalAmountPayable: number;
  termInstallmentsCount: number;
  installmentAmount: number;
  deductionPeriodicity: string;
  loanType: string;
  loanDateUtc: string;
  maturityDateUtc: string;
  presidentApprovalUserId?: string;
  presidentApprovalDateUtc?: string;
  treasurerApprovalUserId?: string;
  treasurerApprovalDateUtc?: string;
  commissionerApprovalUserId?: string;
  commissionerApprovalDateUtc?: string;
  totalAmountPaid: number;
  outstandingBalance: number;
  status: string;
  rejectionReason?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface RequestSavingsLoanDto {
  savingsAccountId: number;
  employeeId: number;
  employeeFullName: string;
  principalAmount: number;
  termInstallmentsCount: number;
  deductionPeriodicity: string;
  loanType: string;
  notes?: string;
}

export interface AuthorizeSavingsLoanDto {
  committeeRole: string;
  approverUserId: string;
  decision: string;
  rejectionReason?: string;
}

export interface DisburseSavingsLoanDto {
  disbursementMethod: string;
  bankAccountOrFolio?: string;
}

export interface SavingsLoanPaymentDto {
  id: number;
  companyId: number;
  paymentFolio: string;
  savingsLoanId: number;
  principalAmount: number;
  interestAmount: number;
  totalPaymentAmount: number;
  paymentDateUtc: string;
  paymentSource: string;
  bankDepositReference?: string;
  payrollFolio?: string;
  settlementFolio?: string;
  balanceAfterPayment: number;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface RecordSavingsLoanPaymentDto {
  savingsLoanId: number;
  principalAmount: number;
  interestAmount: number;
  paymentSource: string;
  bankDepositReference?: string;
  payrollFolio?: string;
  settlementFolio?: string;
  notes?: string;
}

export interface EmployeeSavingsDashboardSummaryDto {
  totalActiveCycles: number;
  totalEnrolledEmployees: number;
  totalSavingsFundBalance: number;
  totalYieldInterestPaid: number;
  activeLoansCount: number;
  totalOutstandingLoansBalance: number;
  pendingCommitteeAuthorizationsCount: number;
  totalDisbursedLoansThisMonth: number;
}

export interface YardTireResponseDto {
  id: number;
  companyId: number;
  tireCode: string;
  dotSerialNumber: string;
  brand: string;
  model: string;
  sizeSpecification: string;
  tireCondition: string;
  yardLocationCode: string;
  currentRackPosition: string;
  treadDepthMm: number;
  pressurePsi: number;
  purchaseCost: number;
  accumulatedCost: number;
  status: string;
  currentUnitEconomicNumber?: string;
  currentAxlePositionCode?: string;
  retreadCycleCount: number;
  accumulatedKm: number;
  attachedTpmsSensorCode?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateYardTireDto {
  companyId: number;
  tireCode: string;
  dotSerialNumber: string;
  brand: string;
  model: string;
  sizeSpecification: string;
  tireCondition: string;
  yardLocationCode: string;
  currentRackPosition: string;
  treadDepthMm: number;
  pressurePsi: number;
  purchaseCost: number;
  attachedTpmsSensorCode?: string;
  notes?: string;
}

export interface UpdateYardTireDto {
  id: number;
  brand: string;
  model: string;
  sizeSpecification: string;
  tireCondition: string;
  yardLocationCode: string;
  currentRackPosition: string;
  treadDepthMm: number;
  pressurePsi: number;
  attachedTpmsSensorCode?: string;
  notes?: string;
}

export interface YardTireMountingResponseDto {
  id: number;
  companyId: number;
  mountingFolio: string;
  tireInventoryId: number;
  tireCode: string;
  unitId: number;
  unitEconomicNumber: string;
  axleNumber: number;
  positionCode: string;
  axleType: string;
  mountingDateUtc: string;
  mountingOdometerKm: number;
  mountingTreadDepthMm: number;
  technicianName: string;
  calibratedTorqueFootPounds: number;
  torqueWrenchSerial?: string;
  dismountDateUtc?: string;
  dismountOdometerKm?: number;
  dismountTreadDepthMm?: number;
  dismountReason?: string;
  dismountTechnicianName?: string;
  isActive: boolean;
  notes?: string;
}

export interface MountYardTireDto {
  companyId: number;
  tireInventoryId: number;
  unitId: number;
  unitEconomicNumber: string;
  axleNumber: number;
  positionCode: string;
  axleType: string;
  mountingOdometerKm: number;
  mountingTreadDepthMm: number;
  technicianName: string;
  calibratedTorqueFootPounds: number;
  torqueWrenchSerial?: string;
  notes?: string;
}

export interface DismountYardTireDto {
  mountingId: number;
  dismountOdometerKm: number;
  dismountTreadDepthMm: number;
  dismountReason: string;
  dismountTechnicianName: string;
  targetDestination: string;
  notes?: string;
}

export interface YardTireInspectionResponseDto {
  id: number;
  companyId: number;
  inspectionFolio: string;
  tireInventoryId: number;
  tireCode: string;
  unitEconomicNumber: string;
  positionCode: string;
  axleType: string;
  inspectionDateUtc: string;
  inspectorTechnicianName: string;
  inspectionYardCode: string;
  odometerKm: number;
  outerShoulderDepthMm: number;
  centerTreadDepthMm: number;
  innerShoulderDepthMm: number;
  averageTreadDepthMm: number;
  tpmsMeasuredPressurePsi: number;
  nominalPressurePsi: number;
  temperatureCelsius: number;
  wearStatusLamp: string;
  irregularWearType: string;
  requiresImmediateDismount: boolean;
  actionTaken?: string;
  notes?: string;
}
