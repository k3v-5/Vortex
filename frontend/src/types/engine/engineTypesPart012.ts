// Vortex ERP - Modular Engine Types Part 12
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface PayrollReceiptSummaryDto {
  id: number;
  companyId: number;
  payrollPeriodId: number;
  periodCode: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  jobTitle: string;
  department: string;
  folio: string;
  daysWorked: number;
  totalPerceptions: number;
  totalDeductions: number;
  netPay: number;
  status: string;
  uuid?: string;
  stampedAtUtc?: string;
}

export interface PayrollReceiptItemDto {
  id: number;
  payrollReceiptId: number;
  itemType: string;
  conceptCode: string;
  satCode: string;
  description: string;
  amount: number;
  taxedAmount: number;
  exemptAmount: number;
}

export interface PayrollReceiptStampDto {
  id: number;
  payrollReceiptId: number;
  uuid: string;
  stampedAtUtc: string;
  pacRfc: string;
  emisorRfc: string;
  receptorRfc: string;
  satCertificateNumber: string;
  status: string;
}

export interface PayrollReceiptDetailsDto {
  id: number;
  companyId: number;
  payrollPeriodId: number;
  periodCode: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  jobTitle: string;
  department: string;
  rfc: string;
  curp: string;
  nss: string;
  folio: string;
  receiptDate: string;
  daysWorked: number;
  dailySalary: number;
  integratedDailySalary: number;
  totalPerceptions: number;
  totalDeductions: number;
  netPay: number;
  status: string;
  items: PayrollReceiptItemDto[];
  stamp?: PayrollReceiptStampDto;
}

export interface EmployeeLoanSummaryDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  folio: string;
  loanType: string;
  requestDate: string;
  principalAmount: number;
  installmentAmount: number;
  totalRepaid: number;
  remainingBalance: number;
  status: string;
}

export interface CreatePayrollPeriodPayload {
  companyId: number;
  code: string;
  periodType: string;
  fiscalYear: number;
  periodNumber: number;
  startDate: string;
  endDate: string;
  paymentDate: string;
}

export interface CalculatePayrollReceiptPayload {
  companyId: number;
  payrollPeriodId: number;
  employeeId: number;
  daysWorked: number;
  kilometersTraveled: number;
  completedTrips: number;
  safetyInspectionPassed: boolean;
  requestedLoanDeduction: number;
}

export interface CreateEmployeeLoanPayload {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  loanType: string;
  principalAmount: number;
  totalInstallments: number;
  authorizedBy: string;
}

export interface PayrollExecutionDashboardSummaryDto {
  openPeriodsCount: number;
  totalReceiptsCount: number;
  stampedReceiptsCount: number;
  totalPayrollNetDisbursed: number;
  activeLoansCount: number;
  totalActiveLoanBalance: number;
}

export interface YardLocationDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  address: string;
  city: string;
  state: string;
  yardType: string;
  totalCapacitySlots: number;
  occupiedSlots: number;
  availableSlots: number;
  contactName: string;
  phone: string;
  isActive: boolean;
}

export interface CreateYardLocationPayload {
  companyId: number;
  code: string;
  name: string;
  address: string;
  city: string;
  state: string;
  yardType: string;
  totalCapacitySlots: number;
  contactName: string;
  phone: string;
}

export interface YardSpotDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  spotCode: string;
  zone: string;
  spotType: string;
  status: string;
  occupyingUnitCode?: string;
  occupiedAtUtc?: string;
}

export interface YardGateEventDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  yardName: string;
  eventType: string; 
  folio: string;
  eventDateUtc: string;
  tractorCode: string;
  tractorPlate: string;
  trailer1Code?: string;
  trailer2Code?: string;
  dollyCode?: string;
  driverName: string;
  driverLicense: string;
  carrierCompany: string;
  odometer: number;
  fuelLevel: string;
  cargoStatus: string;
  sealNumber1?: string;
  sealNumber2?: string;
  purpose: string;
  inspectionStatus: string;
  physicalInspectionId?: number;
  ctpatInspectionId?: number;
  remarks?: string;
  guardUserName: string;
}

export interface RegisterGateEventPayload {
  companyId: number;
  yardLocationId: number;
  eventType: string;
  tractorCode: string;
  tractorPlate: string;
  trailer1Code?: string;
  trailer2Code?: string;
  dollyCode?: string;
  driverName: string;
  driverLicense: string;
  carrierCompany: string;
  odometer: number;
  fuelLevel: string;
  cargoStatus: string;
  sealNumber1?: string;
  sealNumber2?: string;
  purpose: string;
  remarks?: string;
  guardUserName: string;
}

export interface GateOutValidationResult {
  canExit: boolean;
  decisionStatus: string; 
  blockingReasons: string[];
  requiresImmediateSecurityAlert: boolean;
}

export interface PhysicalInspectionItemDto {
  id: number;
  category: string;
  pointDescription: string;
  isCritical: boolean;
  passed: boolean;
  observedValue?: string;
  defectSeverity: string;
  correctiveAction?: string;
}
