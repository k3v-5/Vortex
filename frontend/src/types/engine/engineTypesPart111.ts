// Vortex ERP - Modular Engine Types Part 111
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface StatePayrollTaxRateConfigurationDto {
  id: number;
  companyId: number;
  stateCode: string;
  stateName: string;
  taxRatePercentage: number;
  appliesToBonuses: boolean;
  appliesToOvertime: boolean;
  appliesToFoodVouchersExempt: boolean;
  monthlyEstimatedBase: number;
  monthlyTaxPayable: number;
  status: string;
  createdAtUtc: string;
}

export interface UpsertStatePayrollTaxRateRequest {
  stateCode: string;
  stateName: string;
  taxRatePercentage: number;
  appliesToBonuses: boolean;
  appliesToOvertime: boolean;
  appliesToFoodVouchersExempt: boolean;
  monthlyEstimatedBase: number;
}

export interface SpecializedPayrollKpiSummaryDto {
  totalEmployeesEligibleForBonus: number;
  totalGrossBonusFiscalAmount: number;
  totalNonFiscalBonusAmount: number;
  totalWithheldIsrBonus: number;
  totalEmployeesEligibleForPtu: number;
  totalDistributedPtuAmount: number;
  activeAlimonyOrdersCount: number;
  monthlyAlimonyWithholdingTotal: number;
  activeFonacotCreditsCount: number;
  monthlyFonacotWithholdingTotal: number;
  monthlyStateTaxTotalPayable: number;
  monthlyLaborProvisionReserveTotal: number;
}

export interface TaxWithholdingBracketDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  bracketType: string;
  periodicity: string;
  lowerLimit: number;
  upperLimit: number;
  fixedFee: number;
  overLimitPercentage: number;
  employmentSubsidyAmount: number;
  isActive: boolean;
  notes: string;
}

export interface UpsertTaxBracketRequest {
  fiscalYear: number;
  bracketType: string;
  periodicity: string;
  lowerLimit: number;
  upperLimit: number;
  fixedFee: number;
  overLimitPercentage: number;
  employmentSubsidyAmount: number;
  notes?: string | null;
}

export interface SocialSecurityRateDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  insuranceBranchCode: string;
  insuranceBranchName: string;
  employerRatePercentage: number;
  employeeRatePercentage: number;
  totalRatePercentage: number;
  exemptUmasThreshold: number;
  appliesRiskClass: boolean;
  riskClassLevel: string;
  riskPremiumRate: number;
  effectiveDateUtc: string;
  isActive: boolean;
}

export interface UpdateSocialSecurityRateRequest {
  employerRatePercentage: number;
  employeeRatePercentage: number;
  riskPremiumRate: number;
}

export interface CanacarTariffDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  operatorCategoryCode: string;
  operatorCategoryName: string;
  baseAgreedSbcDaily: number;
  perKmCompensationRate: number;
  localTripFactorBonus: number;
  umasCapMultiplier: number;
  agreementOfficialFolio: string;
}

export interface StatutoryReferenceDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  referenceTypeCode: string;
  referenceName: string;
  dailyAmount: number;
  monthlyAmount: number;
  annualAmount: number;
  effectiveDateUtc: string;
  publishedGazetteOfficialSource: string;
}

export interface UpsertStatutoryReferenceRequest {
  fiscalYear: number;
  referenceTypeCode: string;
  referenceName: string;
  dailyAmount: number;
  monthlyAmount: number;
  annualAmount: number;
  effectiveDateUtc: string;
}

export interface SeniorityFactorDto {
  id: number;
  seniorityYears: number;
  vacationDays: number;
  vacationPremiumPercentage: number;
  yearEndBonusDays: number;
  integrationFactor: number;
  fiscalYear: number;
}

export interface BimonthlyVariableSbcDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  bimesterNumber: number;
  bimesterName: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  jobTitle: string;
  socialSecurityNumberNss: string;
  fixedDailyWage: number;
  totalVariablePerceptionsInBimester: number;
  daysWorkedInBimester: number;
  dailyVariableSbc: number;
  integrationFactorApplied: number;
  previousIntegratedSbc: number;
  newIntegratedSbc: number;
  effectiveDateFromUtc: string;
  status: string;
  notes: string;
}

export interface CalculateBimonthlyVariabilityRequest {
  fiscalYear: number;
  bimesterNumber: number;
  employeeIds?: number[] | null;
}

export interface ApplyBimonthlySbcRequest {
  bimesterRecordIds: number[];
  cryptoToken?: string | null;
}

export interface SuaMovementDto {
  id: number;
  companyId: number;
  movementBatchFolio: string;
  employeeId: number;
  socialSecurityNumberNss: string;
  curp: string;
  rfc: string;
  employeeFullName: string;
  movementTypeCode: string;
  movementTypeDescription: string;
  movementDateUtc: string;
  integratedDailySalarySbc: number;
  separationReasonCode: string;
  exportStatus: string;
  exportedAtUtc?: string | null;
  exportedByUser?: string | null;
  formattedSuaLayoutLine: string;
}

export interface GenerateSuaMovementBatchRequest {
  movementTypeCode: string;
  employeeIds: number[];
  movementDateUtc: string;
  separationReasonCode?: string | null;
  cryptoToken?: string | null;
}

export interface SuaBatchExportResultDto {
  movementBatchFolio: string;
  totalMovements: number;
  exportDateUtc: string;
  layoutPlainTextContent: string;
}

export interface SalaryCalculatorRequest {
  grossSalary: number;
  periodicity: string;
  seniorityYears: number;
  calculateGrossUp: boolean;
  targetNetSalary: number;
  companyId: number;
}

export interface ImssBranchBreakdownDto {
  branchCode: string;
  branchName: string;
  employerAmount: number;
  employeeAmount: number;
}

export interface SalaryCalculationBreakdownDto {
  grossSalary: number;
  netSalary: number;
  isrCalculated: number;
  employmentSubsidy: number;
  netIsrWithholding: number;
  imssEmployeeDeduction: number;
  imssEmployerObligation: number;
  integratedDailySalarySbc: number;
  integrationFactor: number;
  imssBranches: ImssBranchBreakdownDto[];
}

export interface PayrollFiscalKpiSummaryDto {
  currentUmaDaily: number;
  currentUmiDaily: number;
  minimumWageGeneral: number;
  minimumWageBorder: number;
  totalTaxBracketsConfigured: number;
  imssAverageEmployerRate: number;
  workersWithBimonthlyVariability: number;
  pendingSuaMovementsCount: number;
}
