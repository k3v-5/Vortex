// Vortex ERP - Modular Engine Types Part 139
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateTripLogPayload {
  companyId?: number;
  assignmentOrderId: number;
  unitId: number;
  unitEconomicNumber: string;
  trailer1Plate?: string;
  trailer2Plate?: string;
  dollyPlate?: string;
  operatorEmployeeId: number;
  operatorName: string;
  routeId: number;
  routeName: string;
  originName: string;
  destinationName: string;
  plannedStartUtc: string;
  plannedEndUtc: string;
  isRefrigerated: boolean;
  reeferSetpointCelsius?: number;
  initialOdometerKm: number;
  comments?: string;
}

export interface AddTripCheckpointPayload {
  checkpointSequence: number;
  locationName: string;
  checkpointType: string;
  plannedArrivalUtc?: string;
  actualArrivalUtc?: string;
  odometerAtCheckpointKm?: number;
  temperatureAtCheckpointCelsius?: number;
  status: string;
  notes?: string;
  user: string;
}

export interface AddTripObservationPayload {
  observationType: string;
  observationText: string;
  recordedBy: string;
  urgencyLevel: string;
  latitude?: number;
  longitude?: number;
}

export interface RecordRouteDeviationPayload {
  reason: string;
  latitude: number;
  longitude: number;
  deviationKm: number;
  isAuthorized: boolean;
  authorizedBy?: string;
}

export interface TruncateRoutePayload {
  reason: string;
  user: string;
}

export interface FinishRoutePayload {
  finalOdometerKm: number;
  user: string;
}

export interface DriverTravelAdvanceDto {
  id: number;
  companyId: number;
  folio: string;
  operatorEmployeeId: number;
  operatorName: string;
  unitId: number;
  unitEconomicNumber: string;
  assignmentOrderId?: number;
  routeName: string;
  originCity: string;
  destinationCity: string;
  requestDateUtc: string;
  departureDateUtc: string;
  estimatedReturnDateUtc: string;
  actualReturnDateUtc?: string;
  requestedAmount: number;
  authorizedAmount: number;
  disbursedAmount: number;
  verifiedAmount: number;
  balanceAmount: number;
  status: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  disbursedBy?: string;
  disbursedAtUtc?: string;
  bankDepositReference?: string;
  isConsolidated: boolean;
  comments?: string;
  createdAtUtc: string;
  expenseProofsCount: number;
}

export interface TravelExpenseProofDto {
  id: number;
  companyId: number;
  driverTravelAdvanceId: number;
  category: string;
  documentType: string;
  documentFolio: string;
  documentDateUtc: string;
  supplierRfc?: string;
  supplierName?: string;
  subtotal: number;
  ivaAmount: number;
  ivaRetentionAmount: number;
  otherTaxesAmount: number;
  totalAmount: number;
  authorizedAmount: number;
  status: string;
  fiscalUuid?: string;
  isFiscalDeductible: boolean;
  isCxPExported: boolean;
  cxPAccountPayableId?: number;
  operationalAuditedBy?: string;
  accountingAuditedBy?: string;
  observations?: string;
}

export interface TravelExpenseConceptDto {
  id: number;
  companyId: number;
  conceptCode: string;
  conceptName: string;
  category: string;
  defaultDailyLimit: number;
  requiresFiscalInvoice: boolean;
  accountingAccountCode?: string;
  isActive: boolean;
}

export interface DriverTravelAllowanceRateDto {
  id: number;
  companyId: number;
  rateType: string;
  unitType: string;
  routeId?: number;
  routeName?: string;
  dailyFoodAllowance: number;
  dailyLodgingAllowance: number;
  dailyManeuverAllowance: number;
  requiresStrictProof: boolean;
  isActive: boolean;
}

export interface PartnerExpenseDeductionDto {
  id: number;
  companyId: number;
  partnerOwnerId: number;
  partnerName: string;
  driverTravelAdvanceId: number;
  travelExpenseProofId?: number;
  deductionAmount: number;
  deductionReason: string;
  deductionDateUtc: string;
  isAppliedToSettlement: boolean;
  settlementBatchId?: number;
  appliedBy?: string;
  appliedAtUtc?: string;
}

export interface DriverTravelAdvanceDetailDto {
  advance: DriverTravelAdvanceDto;
  proofs: TravelExpenseProofDto[];
  partnerDeductions: PartnerExpenseDeductionDto[];
}

export interface DriverTravelExpenseSummaryDto {
  totalAdvances: number;
  activeAdvancesInRoute: number;
  pendingVerificationAdvances: number;
  totalDisbursedAmount: number;
  totalVerifiedAmount: number;
  totalPendingBalanceAmount: number;
  pendingProofsToAudit: number;
  liquidatedAdvancesToday: number;
}

export interface CreateDriverAdvancePayload {
  companyId?: number;
  operatorEmployeeId: number;
  operatorName: string;
  unitId: number;
  unitEconomicNumber: string;
  assignmentOrderId?: number;
  routeName: string;
  originCity: string;
  destinationCity: string;
  departureDateUtc: string;
  estimatedReturnDateUtc: string;
  requestedAmount: number;
  comments?: string;
}

export interface AuthorizeDriverAdvancePayload {
  authorizedAmount: number;
  user: string;
}

export interface DisburseDriverAdvancePayload {
  disbursedAmount: number;
  bankDepositReference: string;
  disbursementBankLayoutId?: string;
  user: string;
}

export interface RegisterExpenseProofPayload {
  category: string;
  documentType: string;
  documentFolio: string;
  documentDateUtc: string;
  supplierRfc?: string;
  supplierName?: string;
  subtotal: number;
  ivaAmount: number;
  ivaRetentionAmount: number;
  otherTaxesAmount: number;
  totalAmount: number;
  fiscalUuid?: string;
  observations?: string;
  user: string;
}

export interface AuditExpenseProofPayload {
  authorizedAmount: number;
  approveAccounting: boolean;
  rejectionReason?: string;
  user: string;
}

export interface ConsolidateAdvancesPayload {
  advanceIdsToConsolidate: number[];
  user: string;
}

export interface LiquidateAdvancePayload {
  user: string;
  settlementNotes?: string;
}

export interface CancelAdvancePayload {
  reason: string;
  user: string;
}
