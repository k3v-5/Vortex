// Vortex ERP - Modular Engine Types Part 5
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface SettlementFuelAuditResult {
  status: string;
  message: string;
  actualEfficiencyKmPerLiter: number;
  targetEfficiencyKmPerLiter: number;
  expectedLiters: number;
  actualLiters: number;
  fuelDeductionAmount: number;
  fuelBonusAmount: number;
}

export interface CreateTripSettlementPayload {
  companyId: number;
  assignmentOrderId: number;
  operatorId: number;
  unitId: number;
  initialOdometerKm: number;
  finalOdometerKm: number;
  baseFreightAmount: number;
  routeDescription?: string;
  totalBonusesAmount?: number;
}

export interface AddSettlementExpensePayload {
  expenseType: string;
  amount: number;
  voucherOrTicketNumber?: string;
  electronicTagOrUuid?: string;
  notes?: string;
}

export interface AddSettlementAdvancePayload {
  amount: number;
  paymentMethod: string;
  referenceNumber: string;
  comments?: string;
}

export interface AuthorizeSettlementPayload {
  bankDepositReference?: string;
  comments?: string;
}

export interface FuelVoucherItem {
  voucherNumber: string;
  authorizedLiters: number;
  maxAmountAuthorized: number;
  expirationDateUtc: string;
  isRedeemed: boolean;
  redeemedAtUtc?: string;
  authorizedBy: string;
}

export interface FuelLoadSummary {
  id: number;
  companyId: number;
  folio: string;
  unitEconomicNumber: string;
  operatorName: string;
  loadDateUtc: string;
  fuelType: string;
  sourceType: string;
  stationName: string;
  stationCity: string;
  odometerKm: number;
  liters: number;
  pricePerLiter: number;
  totalAmount: number;
  status: string;
  calculatedEfficiencyKmPerLiter?: number;
  createdAtUtc: string;
}

export interface FuelLoadDetails {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderId?: number;
  unitId: number;
  unitEconomicNumber: string;
  operatorId: number;
  operatorName: string;
  loadDateUtc: string;
  fuelType: string;
  sourceType: string;
  stationName: string;
  stationCity: string;
  odometerKm: number;
  liters: number;
  pricePerLiter: number;
  subtotalAmount: number;
  taxAmount: number;
  totalAmount: number;
  ticketOrInvoiceUuid?: string;
  calculatedEfficiencyKmPerLiter?: number;
  status: string;
  voucher?: FuelVoucherItem;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateFuelLoadPayload {
  companyId: number;
  assignmentOrderId?: number;
  unitId: number;
  operatorId: number;
  odometerKm: number;
  liters: number;
  pricePerLiter?: number;
  fuelType?: string;
  sourceType?: string;
  stationName?: string;
  stationCity?: string;
  ticketOrInvoiceUuid?: string;
  voucherNumber?: string;
}

export interface FuelAuditResultDto {
  isConforming: boolean;
  expectedLiters: number;
  actualLiters: number;
  litersVariance: number;
  actualEfficiencyKmPerLiter: number;
  targetEfficiencyKmPerLiter: number;
  efficiencyVariancePercent: number;
  fuelDeductionAmount: number;
  fuelBonusAmount: number;
  status: string;
  message: string;
}

export interface BankAccountSummary {
  id: number;
  companyId: number;
  bankName: string;
  accountNumber: string;
  clabe: string;
  currency: string;
  alias: string;
  accountType: string;
  currentBalance: number;
  isActive: boolean;
  accountingAccountCode?: string;
  createdAtUtc: string;
}

export interface BankAccountDetails extends BankAccountSummary {
  complementaryAccountCode?: string;
  formatCheckNumber: string;
  allowDirectPayments: boolean;
  createdBy: string;
}

export interface CreateBankAccountPayload {
  companyId: number;
  bankName: string;
  accountNumber: string;
  clabe: string;
  alias: string;
  accountType?: string;
  currency?: string;
  initialBalance?: number;
  accountingAccountCode?: string;
}

export interface BankMovementSummary {
  id: number;
  companyId: number;
  bankAccountId: number;
  bankAccountAlias?: string;
  movementFolio: string;
  movementType: 'INGRESO' | 'EGRESO';
  category: string;
  amount: number;
  currency: string;
  exchangeRate?: number;
  movementDateUtc: string;
  status: string;
  concept: string;
  referenceNumber: string;
  beneficiaryOrClientName?: string;
  beneficiaryRfc?: string;
  isReconciled: boolean;
  createdAtUtc?: string;
}

export interface BankMovementDetails extends BankMovementSummary {
  exchangeRate: number;
  relatedInvoiceId?: number;
  relatedTripSettlementId?: number;
  reconciledAtUtc?: string;
  reconciledBy?: string;
  bankStatementFolio?: string;
  reconciliationNotes?: string;
  createdBy: string;
}

export interface CreateBankMovementPayload {
  companyId: number;
  bankAccountId: number;
  movementType: 'INGRESO' | 'EGRESO';
  category: string;
  amount: number;
  concept: string;
  referenceNumber: string;
  beneficiaryOrClientName?: string;
  beneficiaryRfc?: string;
  relatedInvoiceId?: number;
  relatedTripSettlementId?: number;
  movementDateUtc?: string;
}

export interface ReconcileBankMovementPayload {
  bankStatementFolio: string;
  bankStatementDateUtc: string;
  notes?: string;
}

export interface PaymentComplementStampInfo {
  satUuid: string;
  stampedAtUtc: string;
  satCertificateNumber: string;
  cfdiStamp: string;
  satStamp: string;
  originalString: string;
  qrCode: string;
  pacProvider: string;
}

export interface PaymentComplementItem {
  id: number;
  relatedInvoiceId: number;
  relatedInvoiceUuid: string;
  relatedInvoiceFolio: string;
  installmentNumber: number;
  previousBalanceAmount: number;
  paidAmount: number;
  outstandingBalanceAmount: number;
}
