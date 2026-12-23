// Vortex ERP - Modular Engine Types Part 80
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface StatementRawItem {
  operationDateUtc: string;
  valueDateUtc: string;
  bankReference: string;
  speiTrackingKey?: string;
  movementType: 'CARGO' | 'ABONO';
  concept: string;
  counterpartyName: string;
  counterpartyRfc?: string;
  amount: number;
  runningBalance: number;
}

export interface ImportBankStatementRequest {
  companyId: number;
  bankAccountId: number;
  periodYear: number;
  periodMonth: number;
  cutoffDateUtc: string;
  sourceFileName: string;
  fileFormat: string;
  statementOpeningBalance: number;
  statementClosingBalance: number;
  items: StatementRawItem[];
}

export interface BankElectronicStatementBatch {
  id: number;
  companyId: number;
  batchFolio: string;
  bankAccountId: number;
  bankAccountAlias: string;
  bankName: string;
  accountNumber: string;
  periodYear: number;
  periodMonth: number;
  cutoffDateUtc: string;
  sourceFileName: string;
  fileFormat: string;
  statementOpeningBalance: number;
  totalDebitsAmount: number;
  totalCreditsAmount: number;
  statementClosingBalance: number;
  totalItemsCount: number;
  automaticallyReconciledCount: number;
  manuallyReconciledCount: number;
  unreconciledItemsCount: number;
  status: string;
  processingSummary?: string;
  createdAtUtc: string;
}

export interface AutoReconcileStatementRequest {
  companyId: number;
  bankAccountId: number;
  statementBatchId: number;
}

export interface AutoReconcileResult {
  statementBatchId: number;
  totalProcessed: number;
  successfullyMatchedCount: number;
  remainingUnmatchedCount: number;
  reconciledTotalAmount: number;
  reconciledReferences: string[];
}

export interface BankBeneficiaryAccount {
  id: number;
  companyId: number;
  beneficiaryId?: number;
  beneficiaryType: 'PROVEEDOR' | 'OPERADOR' | 'EMPLEADO' | 'ACREEDOR' | string;
  beneficiaryName: string;
  beneficiaryRfc: string;
  institutionCodeSat: string;
  institutionName: string;
  accountNumber: string;
  clabe18Digits: string;
  currency: string;
  branchOffice: string;
  accountAlias: string;
  isDefault: boolean;
  isActive: boolean;
  isValidatedWithBanxicoCep: boolean;
  contactEmail?: string;
  contactPhone?: string;
  notes?: string;
}

export interface RegisterBankBeneficiaryAccountRequest {
  companyId: number;
  beneficiaryId?: number;
  beneficiaryType: string;
  beneficiaryName: string;
  beneficiaryRfc: string;
  institutionCodeSat: string;
  institutionName: string;
  accountNumber: string;
  clabe18Digits: string;
  currency: string;
  branchOffice?: string;
  accountAlias?: string;
  contactEmail?: string;
  contactPhone?: string;
  notes?: string;
}

export interface BankDisbursementLayout {
  id: number;
  companyId: number;
  layoutFolio: string;
  sourceBankAccountId: number;
  sourceAccountNumber: string;
  bankFormatCode: string;
  targetPurpose: string;
  executionDateUtc: string;
  totalOperationsCount: number;
  totalAmount: number;
  currency: string;
  status: string;
  bankAckTrackingFolio?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface GenerateDisbursementLayoutRequest {
  companyId: number;
  sourceBankAccountId: number;
  bankFormatCode: string;
  targetPurpose: string;
  executionDateUtc: string;
  beneficiaryAccountIds: number[];
  operationAmounts: number[];
  conceptReferences: string[];
}

export interface BankConciliationAuditRecord {
  id: number;
  companyId: number;
  conciliationFolio: string;
  bankAccountId: number;
  bankAccountAlias: string;
  periodCode: string;
  statementClosingBalance: number;
  bookClosingBalance: number;
  depositsInTransit: number;
  outstandingChecksInTransit: number;
  adjustedStatementBalance: number;
  varianceAmount: number;
  isBalancedSquare: boolean;
  totalReconciledItems: number;
  digitalSealSha256: string;
  closedByUsername: string;
  closedAtUtc: string;
  auditComments?: string;
}

export interface CloseBankConciliationRequest {
  companyId: number;
  bankAccountId: number;
  periodCode: string;
  statementClosingBalance: number;
  bookClosingBalance: number;
  depositsInTransit: number;
  outstandingChecksInTransit: number;
  closedByUsername: string;
  auditComments?: string;
}

export interface FuelDieselDashboardSummary {
  totalActiveVouchersCount: number;
  totalAuthorizedLiters: number;
  totalDispensedLiters: number;
  totalFuelExpenditureMxn: number;
  averageKmPerLiter: number;
  pendingDualApprovalVouchersCount: number;
  criticalTheftAnomaliesCount: number;
  unreconciledDispensationsWithCxpCount: number;
  currentAveragePricePerLiter: number;
}

export interface FuelVoucherSummary {
  id: number;
  companyId: number;
  voucherFolio: string;
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  driverEmployeeId: number;
  driverFullName: string;
  driverLicenseNumber: string;
  assignmentOrderId?: number;
  assignmentOrderFolio?: string;
  routeName: string;
  fuelStationId: number;
  fuelStationName: string;
  stationType: string;
  fuelType: string;
  authorizedLiters: number;
  maxAllowedAmountMxn: number;
  estimatedPricePerLiter: number;
  previousOdometerKm: number;
  estimatedTargetOdometerKm: number;
  expectedKmPerLiter: number;
  status: string;
  requiresDualApproval: boolean;
  dualApprovalGranted: boolean;
  authorizedByUsername?: string;
  authorizedAtUtc?: string;
  qrCodeVerificationPayload: string;
  expiryDateUtc: string;
  createdAtUtc: string;
  hasDispensation: boolean;
}

export interface CreateFuelVoucherPayload {
  companyId: number;
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  driverEmployeeId: number;
  driverFullName: string;
  driverLicenseNumber: string;
  assignmentOrderId?: number;
  assignmentOrderFolio?: string;
  routeName: string;
  fuelStationId: number;
  fuelStationName: string;
  stationType: string;
  fuelType: string;
  authorizedLiters: number;
  estimatedPricePerLiter: number;
  previousOdometerKm: number;
  estimatedTargetOdometerKm: number;
  expectedKmPerLiter: number;
  dualApprovalGranted: boolean;
  authorizedByUsername?: string;
  validityHours?: number;
}
