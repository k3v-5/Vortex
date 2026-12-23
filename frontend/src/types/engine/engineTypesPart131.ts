// Vortex ERP - Modular Engine Types Part 131
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CartaPorteInstructionLetterDto {
  id: number;
  companyId: number;
  instructionFolio: string;
  relatedCartaPorteId?: number | null;
  clientName: string;
  commodityType: string;
  handlingInstructions: string;
  temperatureRangeRequirements: string;
  authorizedRouteCorridor: string;
  requiresArmedEscort: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface TransitDamageRecordDto {
  id: number;
  companyId: number;
  damageFolio: string;
  relatedCartaPorteId?: number | null;
  economicNumber: string;
  vehicleVin: string;
  clientName: string;
  routeCorridor: string;
  damageOriginCategory: string;
  damageCodeVw: string;
  damageDescription: string;
  severityLevel: string;
  estimatedRepairCost: number;
  claimStatus: string;
  insuranceClaimNumber?: string | null;
  reportedByOperator: string;
  comments: string;
  incidentDateUtc: string;
}

export interface TransitDamageCatalogCodeDto {
  id: number;
  damageCode: string;
  damageAreaName: string;
  damageTypeName: string;
  standardSeverity: string;
  standardRepairHours: number;
  isActive: boolean;
}

export interface CreateCfdiCartaPorteRequest {
  companyId: number;
  series: string;
  folio: string;
  ccpVersion: string;
  documentType: string;
  relatedTripOrderId?: number | null;
  tripReferenceFolio: string;
  economicNumber: string;
  vehiclePlates: string;
  operatorName: string;
  operatorTaxId: string;
  clientName: string;
  clientTaxId: string;
  totalDistanceKm: number;
  totalGrossWeightKg: number;
  subtotalAmount: number;
  taxIvaAmount: number;
  taxRetainedAmount: number;
  totalAmount: number;
  notes?: string | null;
  locations?: any[];
  merchandises?: any[];
  federalTransport?: any;
  insurance?: any;
}

export interface CancelCartaPorteFiscalRequest {
  companyId: number;
  cartaPorteId: number;
  cancellationReasonCode: string;
  substitutionSatUuid?: string | null;
  requestedByUserName: string;
  justificationComments: string;
}

export interface CreateInstructionLetterRequest {
  companyId: number;
  instructionFolio: string;
  relatedCartaPorteId?: number | null;
  clientName: string;
  commodityType: string;
  handlingInstructions: string;
  temperatureRangeRequirements: string;
  authorizedRouteCorridor: string;
  requiresArmedEscort: boolean;
}

export interface CreateTransitDamageRecordRequest {
  companyId: number;
  damageFolio: string;
  relatedCartaPorteId?: number | null;
  economicNumber: string;
  vehicleVin: string;
  clientName: string;
  routeCorridor: string;
  damageOriginCategory: string;
  damageCodeVw: string;
  damageDescription: string;
  severityLevel: string;
  estimatedRepairCost: number;
  claimStatus: string;
  insuranceClaimNumber?: string | null;
  reportedByOperator: string;
  comments: string;
}

export interface CartaPortePrintPayload {
  documentId: number;
  folio: string;
  satUuid: string;
  qrCodeBase64: string;
  originalString: string;
  sealSat: string;
  sealEmisor: string;
  printableHtml: string;
}

export interface PartnerTripSettlementDetailDto {
  id: number;
  settlementId: number;
  tripId: number;
  assignmentOrderFolio: string;
  waybillFolio: string;
  tripDate: string;
  economicNumber: string;
  operatorName: string;
  routeOrigin: string;
  routeDestination: string;
  freightAmount: number;
  maneuverCharges: number;
  operatorSalaryDeduction: number;
  partnerCommissionRate: number;
  partnerGrossEarnings: number;
}

export interface PartnerSettlementDeductionExpenseDto {
  id: number;
  settlementId: number;
  expenseConceptId: number;
  expenseConceptName: string;
  expenseCategory: string;
  voucherFolio: string;
  expenseDate: string;
  amount: number;
  isDeductible: boolean;
  taxVoucherUuid?: string | null;
  supplierTaxId?: string | null;
  supplierName?: string | null;
}

export interface PartnerSettlementAuthorizationLogDto {
  id: number;
  settlementId: number;
  authorizedByUserId: number;
  authorizedByUserName: string;
  authorizationLevel: string;
  authorizationDateUtc: string;
  decision: string;
  reason?: string | null;
  authorizedAmount: number;
  previousStatus: string;
  newStatus: string;
}

export interface PartnerTripSettlementDto {
  id: number;
  folio: string;
  settlementDate: string;
  partnerId: number;
  partnerName: string;
  partnerTaxId: string;
  settlementType: string;
  status: string;
  totalFreightRevenue: number;
  totalPerceptions: number;
  totalDeductions: number;
  netPayableAmount: number;
  currency: string;
  exchangeRate: number;
  paymentMethod: string;
  bankAccountClabe: string;
  remarks?: string | null;
  companyId: number;
  details: PartnerTripSettlementDetailDto[];
  deductions: PartnerSettlementDeductionExpenseDto[];
  authorizationLogs: PartnerSettlementAuthorizationLogDto[];
}

export interface CargoLasherReceiptDto {
  id: number;
  receiptFolio: string;
  lasherWorkerId: number;
  lasherWorkerName: string;
  lasherWorkerTaxId: string;
  yardLocationId: number;
  yardLocationName: string;
  operationType: string;
  maneuverDate: string;
  vehiclePlates: string;
  economicNumber: string;
  waybillFolio: string;
  grossPayAmount: number;
  taxWithheld: number;
  netPayAmount: number;
  receiptGroupId?: number | null;
  status: string;
  companyId: number;
}

export interface CargoLasherReceiptGroupDto {
  id: number;
  groupFolio: string;
  periodStartDate: string;
  periodEndDate: string;
  totalReceiptsCount: number;
  totalGrossAmount: number;
  totalWithholdingAmount: number;
  totalGroupAmount: number;
  groupStatus: string;
  dispersalMethod: string;
  companyId: number;
}

export interface CargoLasherConceptCatalogDto {
  id: number;
  conceptCode: string;
  conceptName: string;
  description: string;
  standardRate: number;
  requiresVehiclePlate: boolean;
  isActive: boolean;
  companyId: number;
}
