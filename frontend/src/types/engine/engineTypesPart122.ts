// Vortex ERP - Modular Engine Types Part 122
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ProfitSharingReceiptItemDto {
  id: number;
  receiptId: number;
  conceptCode: string;
  conceptDescription: string;
  itemType: string;
  amount: number;
  taxableAmount: number;
  exemptAmount: number;
  satConceptCode: string;
  isManualAdjustment: boolean;
  adjustmentReason?: string;
}

export interface CalculatePtuPreviewRequest {
  companyId: number;
  fiscalYear: number;
  totalPtuPoolToDistribute: number;
  totalDaysWorkedAllEmployees: number;
  totalSalariesEarnedAllEmployees: number;
  employeeId: number;
  dailyWage: number;
  daysWorked: number;
  salariesEarned: number;
  threeYearsAveragePtu: number;
  umaValue: number;
}

export interface CalculatePtuPreviewResult {
  ptuByDays: number;
  ptuBySalaries: number;
  rawPtuAmount: number;
  threeMonthsCap: number;
  appliedCap: number;
  capApplied: boolean;
  grossPayable: number;
  exemptAmount: number;
  taxableAmount: number;
  estimatedIncomeTax: number;
  netToPay: number;
}

export interface CreateProfitSharingReceiptRequest {
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  departmentName: string;
  jobPosition: string;
  hireDate: string;
  dailyWage: number;
  daysWorkedInYear: number;
  salariesEarnedInYear: number;
  threeYearsAveragePtu: number;
  ptuByDaysFactor: number;
  ptuBySalariesFactor: number;
  umaValue: number;
}

export interface AuthorizePtuReceiptRequest {
  receiptId: number;
  authorizedBy: string;
  notes: string;
  mixedCommissionActFolio?: string;
}

export interface EditPtuConceptRequest {
  receiptId: number;
  conceptCode: string;
  conceptDescription: string;
  itemType: string;
  amount: number;
  adjustmentReason: string;
}

export interface ProfitSharingMarbeteDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  marbeteFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  amountPaid: number;
  paymentMethod: string;
  physicalReceiptBatchCode: string;
  boxArchiveLocation: string;
  isSigned: boolean;
  signedAtUtc?: string;
  signedByWitness?: string;
  digitalFingerprintSha256?: string;
  notes: string;
}

export interface RegisterMarbeteCaptureRequest {
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  amountPaid: number;
  paymentMethod: string;
  physicalReceiptBatchCode: string;
  boxArchiveLocation: string;
  signedByWitness?: string;
  notes: string;
}

export interface PayrollProvisionDto {
  id: number;
  companyId: number;
  provisionCode: string;
  provisionName: string;
  category: string;
  calculationFormula: string;
  percentageRate: number;
  fixedMonthlyAmount: number;
  paymentPeriodicity: string;
  isActive: boolean;
  debitAccountingAccount: string;
  creditAccountingAccount: string;
  displayOrder: number;
}

export interface CreatePayrollProvisionRequest {
  companyId: number;
  provisionCode: string;
  provisionName: string;
  category: string;
  calculationFormula: string;
  percentageRate: number;
  fixedMonthlyAmount: number;
  paymentPeriodicity: string;
  debitAccountingAccount: string;
  creditAccountingAccount: string;
}

export interface PayrollProvisionEntryDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  month: number;
  entryFolio: string;
  provisionId: number;
  provisionCode: string;
  costCenterCode: string;
  departmentName: string;
  basePayrollAmount: number;
  provisionRateApplied: number;
  provisionAmountCalculated: number;
  accumulatedYearToDateAmount: number;
  status: string;
  postedBy?: string;
  postedAtUtc?: string;
}

export interface PostProvisionMonthlyBatchRequest {
  companyId: number;
  fiscalYear: number;
  month: number;
  postedBy: string;
}

export interface PayrollEmployerLiabilityDto {
  id: number;
  companyId: number;
  liabilityCode: string;
  conceptName: string;
  liabilityType: string;
  ratePercentage: number;
  isFiscal: boolean;
  debitAccount: string;
  creditAccount: string;
  satCode: string;
  isActive: boolean;
  displayOrder: number;
}

export interface UpsertEmployerLiabilityRequest {
  companyId: number;
  liabilityCode: string;
  conceptName: string;
  liabilityType: string;
  ratePercentage: number;
  isFiscal: boolean;
  debitAccount: string;
  creditAccount: string;
  satCode: string;
}

export interface DispersePtuTreasuryLayoutRequest {
  companyId: number;
  fiscalYear: number;
  bankCode: string;
  dispersedBy: string;
}

export interface DispersePtuTreasuryLayoutResult {
  layoutFolio: string;
  totalReceiptsDispersed: number;
  totalAmountDispersed: number;
  bankCode: string;
  fileContentBase64: string;
  fileName: string;
  hmacToken: string;
}

export interface WorkforceDashboardKpis {
  totalActiveEmployees: number;
  totalLongHaulOperators: number;
  totalLocalOperators: number;
  totalAdministrativeAndMechanics: number;
  totalStaffRequisitionsOpen: number;
  expiringMedicalCertificatesCount: number;
  expiringDriverLicensesCount: number;
  totalMonthlyPayrollEstimate: number;
}

export interface EmployeeAddressDto {
  id: number;
  companyId: number;
  employeeId: number;
  street: string;
  externalNumber: string;
  internalNumber?: string;
  neighborhood: string;
  locality?: string;
  municipality: string;
  state: string;
  country: string;
  postalCode: string;
  latitude?: number;
  longitude?: number;
  homePhone?: string;
  mobilePhone?: string;
  personalEmail?: string;
  workEmail?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  emergencyContactRelationship?: string;
}
