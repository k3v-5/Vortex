// Vortex ERP - Modular Engine Types Part 193
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AgreementRouteTariffItemDto {
  id: number;
  commercialFreightAgreementId: number;
  routeCode: string;
  originCity: string;
  originState: string;
  destinationCity: string;
  destinationState: string;
  distanceKm: number;
  vehicleType: string;
  agreedBaseRate: number;
  ratePerKm: number;
  emptyKmRate: number;
  loadingHoursFree: number;
  unloadingHoursFree: number;
  demurrageRatePerHour: number;
  isActive: boolean;
}

export interface CommercialFreightAgreementDto {
  id: number;
  companyId: number;
  customerId: number;
  customerName: string;
  agreementFolio: string;
  agreementName: string;
  agreementType: string;
  startDateUtc: string;
  endDateUtc: string;
  status: string;
  currency: string;
  fuelSurchargeBasePercentage: number;
  tollsIncluded: boolean;
  manueversIncluded: boolean;
  minimumMonthlyBillingAmount: number;
  paymentCreditTermsDays: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  suspensionReason?: string;
  routeItems: AgreementRouteTariffItemDto[];
}

export interface CreateCommercialFreightAgreementRequest {
  customerId: number;
  customerName: string;
  agreementName: string;
  agreementType: string;
  startDateUtc: string;
  endDateUtc: string;
  currency: string;
  fuelSurchargeBasePercentage: number;
  tollsIncluded: boolean;
  manueversIncluded: boolean;
  minimumMonthlyBillingAmount: number;
  paymentCreditTermsDays: string;
}

export interface CreateAgreementRouteTariffItemRequest {
  commercialFreightAgreementId: number;
  routeCode: string;
  originCity: string;
  originState: string;
  destinationCity: string;
  destinationState: string;
  distanceKm: number;
  vehicleType: string;
  agreedBaseRate: number;
  ratePerKm: number;
  emptyKmRate: number;
  loadingHoursFree: number;
  unloadingHoursFree: number;
  demurrageRatePerHour: number;
}

export interface FreightPricingQuoteDto {
  id: number;
  companyId: number;
  customerId?: number;
  customerName: string;
  contactName: string;
  contactEmail: string;
  contactPhone: string;
  quoteFolio: string;
  quoteDateUtc: string;
  validityDays: number;
  expirationDateUtc: string;
  originAddress: string;
  destinationAddress: string;
  estimatedDistanceKm: number;
  vehicleType: string;
  cargoDescription: string;
  cargoWeightTons: number;
  baseRateAmount: number;
  fuelSurchargeAmount: number;
  tollsAmount: number;
  manueversAmount: number;
  insuranceFeeAmount: number;
  subtotalAmount: number;
  vatAmount: number;
  totalAmount: number;
  currency: string;
  status: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  rejectionReason?: string;
}

export interface CreateFreightPricingQuoteRequest {
  customerId?: number;
  customerName: string;
  contactName: string;
  contactEmail: string;
  contactPhone: string;
  validityDays: number;
  originAddress: string;
  destinationAddress: string;
  estimatedDistanceKm: number;
  vehicleType: string;
  cargoDescription: string;
  cargoWeightTons: number;
  baseRateAmount: number;
  fuelSurchargeAmount: number;
  tollsAmount: number;
  manueversAmount: number;
  insuranceFeeAmount: number;
  currency: string;
}

export interface FreightPricingSimulationDto {
  id: number;
  freightPricingQuoteId?: number;
  simulationFolio: string;
  totalKmRoundTrip: number;
  emptyKmPercent: number;
  dieselCostPerLiter: number;
  fuelEfficiencyKmPerLiter: number;
  estimatedFuelExpense: number;
  estimatedTollsCost: number;
  tiresDepreciationPerKm: number;
  driverWagesEstimated: number;
  maintenanceReservePerKm: number;
  indirectOverheadPercentage: number;
  targetProfitMarginPercentage: number;
  minimumViableRate: number;
  recommendedCommercialRate: number;
  projectedMarginAmount: number;
}

export interface RunFreightPricingSimulationRequest {
  freightPricingQuoteId?: number;
  totalKmRoundTrip: number;
  emptyKmPercent: number;
  dieselCostPerLiter: number;
  fuelEfficiencyKmPerLiter: number;
  estimatedTollsCost: number;
  driverWagesEstimated: number;
  targetProfitMarginPercentage: number;
}

export interface DynamicKmTariffMatrixDto {
  id: number;
  vehicleType: string;
  minKmRange: number;
  maxKmRange: number;
  standardRatePerKm: number;
  specializedRatePerKm: number;
  deadheadRatePerKm: number;
  minimumBaseFreightFee: number;
  isActive: boolean;
  effectiveFromUtc: string;
  effectiveToUtc: string;
}

export interface UpsertDynamicKmTariffRequest {
  vehicleType: string;
  minKmRange: number;
  maxKmRange: number;
  standardRatePerKm: number;
  specializedRatePerKm: number;
  deadheadRatePerKm: number;
  minimumBaseFreightFee: number;
  effectiveFromUtc: string;
  effectiveToUtc: string;
}

export interface ManueverChargeTariffDto {
  id: number;
  manueverCode: string;
  manueverName: string;
  serviceType: string;
  baseFee: number;
  extraTonFee: number;
  nightShiftSurchargePercent: number;
  requiresSupervisor: boolean;
  isActive: boolean;
}

export interface UpsertManueverChargeTariffRequest {
  manueverCode: string;
  manueverName: string;
  serviceType: string;
  baseFee: number;
  extraTonFee: number;
  nightShiftSurchargePercent: number;
  requiresSupervisor: boolean;
}

export interface FreightQuoteClauseDto {
  id: number;
  clauseCode: string;
  clauseTitle: string;
  clauseContentText: string;
  isMandatory: boolean;
  displayOrder: number;
  isActive: boolean;
}

export interface PricingSystemParameterDto {
  id: number;
  parameterKey: string;
  parameterDescription: string;
  numericValue: number;
  textValue?: string;
  unitOfMeasure: string;
  isActive: boolean;
}

export interface ProcessAgreementApprovalRequest {
  commercialFreightAgreementId: number;
  approvalLevel: string;
  approverUser: string;
  decision: string;
  decisionNotes: string;
}

export interface SendQuoteEmailRequest {
  freightPricingQuoteId: number;
  recipientEmail: string;
  subject: string;
  bodyNote: string;
}
