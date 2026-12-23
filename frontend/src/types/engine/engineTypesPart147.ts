// Vortex ERP - Modular Engine Types Part 147
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CommercialPricingRateMatrixDto {
  id: number;
  companyId: number;
  travelType: string;
  cargoType: string;
  tripModality: string;
  pricePerKm: number;
  driverSalaryPerKm: number;
  fixedBaseRate: number;
  targetProfitMarginPercentage: number;
  minimumKmCharge: number;
  currency: string;
  isActive: boolean;
}

export interface CreateOrUpdateCommercialPricingRateMatrixPayload {
  id?: number | null;
  travelType: string;
  cargoType: string;
  tripModality: string;
  pricePerKm: number;
  driverSalaryPerKm: number;
  fixedBaseRate: number;
  targetProfitMarginPercentage: number;
  minimumKmCharge: number;
  currency: string;
}

export interface CommercialAgreementVehicleCategoryRateDto {
  id: number;
  customerAgreementId: number;
  vehicleCategory: string;
  modelYearMin: number;
  modelYearMax: number;
  surchargePerKm: number;
  guaranteedPerformanceKmL: number;
  emptyReturnDiscountPercentage: number;
  requiresGpsTracking: boolean;
}

export interface AddVehicleCategoryRatePayload {
  customerAgreementId: number;
  vehicleCategory: string;
  modelYearMin: number;
  modelYearMax: number;
  surchargePerKm: number;
  guaranteedPerformanceKmL: number;
  emptyReturnDiscountPercentage: number;
  requiresGpsTracking: boolean;
}

export interface CommercialCustomerAgreementDto {
  id: number;
  companyId: number;
  folio: string;
  customerId: number;
  customerName: string;
  agreementCategory: string;
  effectiveFrom: string;
  effectiveTo: string;
  paymentCreditDays: number;
  baseTariffAmount: number;
  fuelSurchargePercentage: number;
  volumeDiscountPercentage: number;
  status: string;
  approvedBy: string;
  notes: string;
  vehicleCategoryRates: CommercialAgreementVehicleCategoryRateDto[];
}

export interface CreateOrUpdateCommercialCustomerAgreementPayload {
  id?: number | null;
  folio: string;
  customerId: number;
  customerName: string;
  agreementCategory: string;
  effectiveFrom: string;
  effectiveTo: string;
  paymentCreditDays: number;
  baseTariffAmount: number;
  fuelSurchargePercentage: number;
  volumeDiscountPercentage: number;
  status: string;
  approvedBy: string;
  notes: string;
}

export interface CommercialCustomerIncidentDto {
  id: number;
  companyId: number;
  incidentFolio: string;
  customerId: number;
  customerName: string;
  travelFolio: string;
  incidentType: string;
  severity: string;
  claimAmount: number;
  indemnificationAgreedAmount: number;
  description: string;
  resolutionNotes: string;
  status: string;
  createdAtUtc: string;
}

export interface RegisterCommercialCustomerIncidentPayload {
  incidentFolio: string;
  customerId: number;
  customerName: string;
  travelFolio: string;
  incidentType: string;
  severity: string;
  claimAmount: number;
  description: string;
}

export interface ResolveCommercialCustomerIncidentPayload {
  incidentId: number;
  indemnificationAgreedAmount: number;
  resolutionNotes: string;
  status: string;
}

export interface CommercialPricingAuthorizationDto {
  id: number;
  companyId: number;
  userId: number;
  userName: string;
  userRole: string;
  maxDiscountPercentageAllowed: number;
  minProfitMarginPercentageRequired: number;
  maxCreditDaysAllowed: number;
  requiresDualApproval: boolean;
  observations: string;
  isActive: boolean;
}

export interface ConfigureCommercialPricingAuthorizationPayload {
  id?: number | null;
  userId: number;
  userName: string;
  userRole: string;
  maxDiscountPercentageAllowed: number;
  minProfitMarginPercentageRequired: number;
  maxCreditDaysAllowed: number;
  requiresDualApproval: boolean;
  observations: string;
}

export interface QuoteCalculationRequestPayload {
  distanceKm: number;
  travelType: string;
  cargoType: string;
  tripModality: string;
  customPricePerKm: number;
  loadingCost: number;
  unloadingCost: number;
  fuelSurchargePercentage: number;
  requestedDiscountPercentage: number;
  requestingUserId: number;
}

export interface QuoteCalculationResultDto {
  distanceKm: number;
  effectiveKmCharged: number;
  pricePerKm: number;
  baseFreightSubtotal: number;
  extraCostsSubtotal: number;
  fuelSurchargeAmount: number;
  discountAmount: number;
  subtotalBeforeVat: number;
  vatAmount: number;
  totalQuoteAmount: number;
  estimatedProfitMarginPercentage: number;
  requiresDualApproval: boolean;
  approvalJustification?: string | null;
}

export interface CommercialPricingSummaryDto {
  totalActiveParameters: number;
  totalRateMatrixEntries: number;
  totalActiveCustomerAgreements: number;
  totalOpenIncidents: number;
  totalClaimAmountPending: number;
  averagePricePerKmFleet: number;
}

export interface TelecomAccountDto {
  id: number;
  companyId: number;
  accountNumber: string;
  description: string;
  carrierName: string;
  isParentAccount: boolean;
  parentAccountId?: number | null;
  isActive: boolean;
}

export interface CreateOrUpdateTelecomAccountPayload {
  id?: number | null;
  accountNumber: string;
  description: string;
  carrierName: string;
  isParentAccount: boolean;
  parentAccountId?: number | null;
}

export interface TelecomDataPlanDto {
  id: number;
  companyId: number;
  telecomAccountId: number;
  planName: string;
  monthlyRentPrice: number;
  includedDataGigabytes: number;
  smsIncluded: string;
  nationalMinutes: string;
  vpnOrCommunityMinutes: string;
  roamingNorthAmericaIncluded: boolean;
  isActive: boolean;
}

export interface CreateOrUpdateTelecomDataPlanPayload {
  id?: number | null;
  telecomAccountId: number;
  planName: string;
  monthlyRentPrice: number;
  includedDataGigabytes: number;
  smsIncluded: string;
  nationalMinutes: string;
  vpnOrCommunityMinutes: string;
  roamingNorthAmericaIncluded: boolean;
}
