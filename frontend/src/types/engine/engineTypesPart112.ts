// Vortex ERP - Modular Engine Types Part 112
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface OperatorSchoolPeriodDto {
  id: number;
  companyId: number;
  periodFolio: string;
  periodName: string;
  periodNumber: number;
  fiscalYear: number;
  startDate: string;
  endDate: string;
  status: string;
  totalDisbursedPerceptions: number;
  totalDisbursedDeductions: number;
  totalNetDisbursed: number;
  totalCadetsEnrolled: number;
  authorizationToken?: string;
}

export interface CreateOperatorSchoolPeriodRequest {
  fiscalYear: number;
  periodNumber: number;
  periodName: string;
  startDate: string;
  endDate: string;
}

export interface OperatorSchoolTariffDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  tariffCode: string;
  programLevel: string;
  dailyStipendAmount: number;
  guaranteedMinimumDailyWage: number;
  dailyImssWithholding: number;
  dailyUnionFeeWithholding: number;
  dailyIsrBaseSalary: number;
  isrWithholdingPercentage: number;
  mealAllowanceDaily: number;
  requiresSimulatorApproval: boolean;
  isActive: boolean;
}

export interface UpsertOperatorSchoolTariffRequest {
  fiscalYear: number;
  tariffCode: string;
  programLevel: string;
  dailyStipendAmount: number;
  guaranteedMinimumDailyWage: number;
  dailyImssWithholding: number;
  dailyUnionFeeWithholding: number;
  dailyIsrBaseSalary: number;
  isrWithholdingPercentage: number;
  mealAllowanceDaily: number;
  requiresSimulatorApproval: boolean;
  isActive: boolean;
}

export interface OperatorSchoolReceiptDto {
  id: number;
  companyId: number;
  periodId: number;
  operatorId: number;
  operatorName: string;
  operatorEmployeeNumber: string;
  receiptDate: string;
  daysAttended: number;
  daysAbsentUnjustified: number;
  daysSuspended: number;
  daysMedicalLeave: number;
  dailyRate: number;
  grossPerceptions: number;
  totalDeductions: number;
  netPayment: number;
  simulatorEvaluationScore: number;
  meetsAttendanceIncentive: boolean;
  attendanceBonus: number;
  status: string;
  bankDepositReference?: string;
  bankClabe?: string;
  authorizationToken?: string;
  authorizedAtUtc?: string;
  authorizedBy?: string;
}

export interface CalculateCadetPayrollRequest {
  periodId: number;
  operatorId: number;
  operatorName: string;
  operatorEmployeeNumber: string;
  daysAttended: number;
  daysAbsentUnjustified: number;
  daysSuspended: number;
  daysMedicalLeave: number;
  simulatorEvaluationScore: number;
  bankClabe?: string;
}

export interface CargoLashingPeriodDto {
  id: number;
  companyId: number;
  periodFolio: string;
  periodName: string;
  periodNumber: number;
  fiscalYear: number;
  startDate: string;
  endDate: string;
  status: string;
  totalDisbursedPerceptions: number;
  totalDisbursedDeductions: number;
  totalNetDisbursed: number;
  totalWorkersCount: number;
  authorizationToken?: string;
}

export interface CreateCargoLashingPeriodRequest {
  fiscalYear: number;
  periodNumber: number;
  periodName: string;
  startDate: string;
  endDate: string;
}

export interface CargoLashingTariffDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  tariffCode: string;
  platformType: string;
  dayShiftRate: number;
  nightShiftRate: number;
  dinnerAllowanceRate: number;
  holidayShiftRate: number;
  outOfTownDayRate: number;
  outOfTownNightRate: number;
  outOfTownHolidayRate: number;
  hazmatRiskSurchargeRate: number;
  minimumDailyGuaranteedWage: number;
  minimumWeeklyGuaranteedWage: number;
  unionFeePercentage: number;
  isActive: boolean;
}

export interface UpsertCargoLashingTariffRequest {
  fiscalYear: number;
  tariffCode: string;
  platformType: string;
  dayShiftRate: number;
  nightShiftRate: number;
  dinnerAllowanceRate: number;
  holidayShiftRate: number;
  outOfTownDayRate: number;
  outOfTownNightRate: number;
  outOfTownHolidayRate: number;
  hazmatRiskSurchargeRate: number;
  minimumDailyGuaranteedWage: number;
  minimumWeeklyGuaranteedWage: number;
  unionFeePercentage: number;
  isActive: boolean;
}

export interface CargoLashingReceiptDto {
  id: number;
  companyId: number;
  periodId: number;
  workerId: number;
  workerName: string;
  employeeNumber: string;
  receiptDate: string;
  dayShiftsCompleted: number;
  nightShiftsCompleted: number;
  holidayShiftsCompleted: number;
  hazmatLashingsCompleted: number;
  grossPerceptions: number;
  guaranteedMinimumAdjustment: number;
  totalDeductions: number;
  netPayment: number;
  status: string;
  bankDepositReference?: string;
  bankClabe?: string;
  authorizationToken?: string;
  authorizedAtUtc?: string;
  authorizedBy?: string;
}

export interface CalculateCargoLashingPayrollRequest {
  periodId: number;
  workerId: number;
  workerName: string;
  employeeNumber: string;
  dayShiftsCompleted: number;
  nightShiftsCompleted: number;
  holidayShiftsCompleted: number;
  hazmatLashingsCompleted: number;
  bankClabe?: string;
}

export interface SpecializedBonusRuleDto {
  id: number;
  companyId: number;
  bonusCode: string;
  bonusName: string;
  positionCategory: string;
  calculationMetric: string;
  targetThreshold: number;
  baseBonusAmount: number;
  overachievementBonusAmount: number;
  isTaxable: boolean;
  isActive: boolean;
}

export interface UpsertProductivityBonusRequest {
  bonusCode: string;
  bonusName: string;
  positionCategory: string;
  calculationMetric: string;
  targetThreshold: number;
  baseBonusAmount: number;
  overachievementBonusAmount: number;
  isTaxable: boolean;
  isActive: boolean;
}

export interface CorporateBenefitPackageDto {
  id: number;
  companyId: number;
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
