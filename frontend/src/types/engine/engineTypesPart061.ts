// Vortex ERP - Modular Engine Types Part 61
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CommercialServiceType, PricingQuotationStatus, PricingVehicleConfig, QuotationRouteStretchItemDto } from './engineTypesPart060';

export interface CommercialPricingQuotationDto {
  id: number;
  companyId: number;
  quotationFolio: string;
  customerCode: string;
  customerName: string;
  customerContactEmail?: string | null;
  customerContactPhone?: string | null;
  originLocationName: string;
  originState: string;
  destinationLocationName: string;
  destinationState: string;
  distanceKm: number;
  vehicleConfigurationType: PricingVehicleConfig;
  cargoType: string;
  weightTons: number;
  baseFreightPrice: number;
  fuelSurchargeAmount: number;
  tollEstimateAmount: number;
  maneuversAmount: number;
  additionalServicesAmount: number;
  totalFreightOffered: number;
  estimatedTotalCost: number;
  quotedMarginPercent: number;
  targetMarginPercent: number;
  currency: string;
  exchangeRate: number;
  quotationDateUtc: string;
  expirationDateUtc: string;
  status: PricingQuotationStatus;
  authorizedByUser?: string | null;
  authorizedAtUtc?: string | null;
  secondAuthorizedByUser?: string | null;
  secondAuthorizedAtUtc?: string | null;
  rejectionReason?: string | null;
  digitalSecurityHashSha256: string;
  convertedToAgreementCode?: string | null;
  convertedAtUtc?: string | null;
  termsAndConditionsNotes: string;
  salesRepresentativeUser: string;
  createdAtUtc: string;
  routeStretches: QuotationRouteStretchItemDto[];
}

export interface PricingRatePerKilometerConfigDto {
  id: number;
  companyId: number;
  rateName: string;
  vehicleConfigType: PricingVehicleConfig;
  minDistanceKm: number;
  maxDistanceKm: number;
  ratePerKmLoaded: number;
  ratePerKmEmpty: number;
  baseFuelPricePerLiterReference: number;
  fuelEfficiencyKmPerLiter: number;
  currency: string;
  isActive: boolean;
  effectiveFromUtc: string;
  effectiveToUtc: string;
  notes: string;
}

export interface CommercialManeuverRateDto {
  id: number;
  companyId: number;
  maneuverCode: string;
  maneuverDescription: string;
  serviceType: CommercialServiceType;
  baseCost: number;
  suggestedSellingPrice: number;
  hazmatSurchargePercent: number;
  reeferSurchargePercent: number;
  currency: string;
  isActive: boolean;
  notes: string;
}

export interface CommercialQuotationTemplateClauseDto {
  id: number;
  companyId: number;
  clauseCode: string;
  clauseTitle: string;
  clauseBodyText: string;
  displayOrder: number;
  isMandatoryForHazmat: boolean;
  isMandatoryForInternational: boolean;
  isActive: boolean;
}

export interface CommercialPricingSummaryKpiDto {
  totalQuotationsCount: number;
  approvedQuotationsCount: number;
  pendingMarginApprovalCount: number;
  convertedToAgreementsCount: number;
  averageQuotedMarginPercent: number;
  totalOfferedFreightValue: number;
  activeRateConfigsCount: number;
  activeManeuversCount: number;
}

export interface CreateCommercialPricingQuotationDto {
  companyId: number;
  customerCode: string;
  customerName: string;
  customerContactEmail?: string;
  customerContactPhone?: string;
  originLocationName: string;
  originState: string;
  destinationLocationName: string;
  destinationState: string;
  distanceKm: number;
  vehicleConfigurationType: PricingVehicleConfig;
  cargoType: string;
  weightTons: number;
  baseFreightPrice: number;
  fuelSurchargeAmount: number;
  tollEstimateAmount: number;
  maneuversAmount: number;
  additionalServicesAmount: number;
  estimatedTotalCost: number;
  targetMarginPercent: number;
  currency: string;
  exchangeRate: number;
  validityDays: number;
  termsAndConditionsNotes: string;
  salesRepresentativeUser: string;
}

export interface CalculateRoutePricingQuoteDto {
  companyId: number;
  distanceKm: number;
  vehicleConfig: PricingVehicleConfig;
  cargoType: string;
  originState: string;
  destinationState: string;
  currentFuelPricePerLiter: number;
  includeReturnEmptyKm: boolean;
  additionalManeuversCount: number;
}

export interface RoutePricingCalculationResultDto {
  distanceKm: number;
  baseRatePerKm: number;
  calculatedBaseFreight: number;
  estimatedDieselCost: number;
  fuelSurcharge: number;
  estimatedTolls: number;
  additionalManeuversCost: number;
  totalEstimatedCost: number;
  suggestedPrice: number;
  projectedMargin: number;
  requiresSpecialMarginApproval: boolean;
}

export interface AuthorizeCommercialQuotationDto {
  quotationId: number;
  authorizedByUser: string;
  isSecondLevelApproval: boolean;
  authorizationNotes: string;
}

export interface RejectCommercialQuotationDto {
  quotationId: number;
  rejectedByUser: string;
  rejectionReason: string;
}

export interface ConvertToCommercialAgreementDto {
  quotationId: number;
  authorizedByUser: string;
}

export interface CreatePricingRateConfigDto {
  companyId: number;
  rateName: string;
  vehicleConfigType: PricingVehicleConfig;
  minDistanceKm: number;
  maxDistanceKm: number;
  ratePerKmLoaded: number;
  ratePerKmEmpty: number;
  baseFuelPricePerLiterReference: number;
  fuelEfficiencyKmPerLiter: number;
  currency: string;
  effectiveFromUtc: string;
  effectiveToUtc: string;
  notes: string;
}

export interface CreateCommercialManeuverRateDto {
  companyId: number;
  maneuverCode: string;
  maneuverDescription: string;
  serviceType: CommercialServiceType;
  baseCost: number;
  suggestedSellingPrice: number;
  hazmatSurchargePercent: number;
  reeferSurchargePercent: number;
  currency: string;
  notes: string;
}

export interface CreateQuotationClauseDto {
  companyId: number;
  clauseCode: string;
  clauseTitle: string;
  clauseBodyText: string;
  displayOrder: number;
  isMandatoryForHazmat: boolean;
  isMandatoryForInternational: boolean;
}

export type FreightInvoiceStatus = 'Draft' | 'PendingPac' | 'Stamped' | 'CancellationRequested' | 'Cancelled' | 'Rejected';

export type FreightInvoiceCancellationReason =
  | 'Motivo01_ErroresConRelacion'
  | 'Motivo02_ErroresSinRelacion'
  | 'Motivo03_NoSeLlevoACabo'
  | 'Motivo04_OperacionNominativaGlobal';

export type CustomerAddendaType =
  | 'None'
  | 'Walmart'
  | 'Soriana'
  | 'NissanAutomotive'
  | 'GeneralMotors'
  | 'Liverpool'
  | 'StandardRetail';

export type BillingPacProvider =
  | 'Edicom'
  | 'Diverza'
  | 'Finkok'
  | 'SolucionFactible'
  | 'Carvajal';
