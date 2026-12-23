// Vortex ERP - Modular Engine Types Part 81
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface FuelDispensationSummary {
  id: number;
  companyId: number;
  fuelVoucherId: number;
  voucherFolio: string;
  dispensationTicketFolio: string;
  dispensedLiters: number;
  pricePerLiter: number;
  totalAmountMxn: number;
  dispensedAtUtc: string;
  pumpDispenserNumber: number;
  currentOdometerKm: number;
  odometerDistanceTraveledKm: number;
  calculatedKmPerLiter: number;
  dispensationLatitude: number;
  dispensationLongitude: number;
  isInsideAuthorizedGeofence: boolean;
  odometerPhotoUrl?: string;
  pumpTicketPhotoUrl?: string;
  digitalSealSha256: string;
  status: string;
  isReconciledWithVendorInvoice: boolean;
  reconciledInvoiceFolio?: string;
}

export interface RegisterFuelDispensationPayload {
  companyId: number;
  fuelVoucherId: number;
  dispensationTicketFolio: string;
  dispensedLiters: number;
  pricePerLiter: number;
  dispensedAtUtc: string;
  pumpDispenserNumber: number;
  currentOdometerKm: number;
  dispensationLatitude: number;
  dispensationLongitude: number;
  odometerPhotoUrl?: string;
  pumpTicketPhotoUrl?: string;
  registeredByUsername: string;
}

export interface FuelEcmPerformanceAudit {
  id: number;
  companyId: number;
  unitTractorId: number;
  tractorEconomicNumber: string;
  driverEmployeeId?: number;
  driverFullName: string;
  assignmentOrderId?: number;
  assignmentOrderFolio?: string;
  routeTargetKmPerLiter: number;
  ecmMeasuredKmPerLiter: number;
  pumpDispensedKmPerLiter: number;
  variancePercentage: number;
  fuelTheftSuspectedLiters: number;
  anomalyDetected: boolean;
  anomalyClassification: string;
  investigationNotes: string;
  isInvestigated: boolean;
  investigatedByUsername?: string;
  investigatedAtUtc?: string;
  createdAtUtc: string;
}

export interface AuditEcmPerformancePayload {
  companyId: number;
  unitTractorId: number;
  driverEmployeeId?: number;
  assignmentOrderId?: number;
  targetKmPerLiter: number;
  ecmMeasuredKmPerLiter: number;
  totalDistanceKm: number;
  dispensedLiters: number;
  performedByUsername: string;
}

export interface InvestigateFuelAnomalyPayload {
  auditRecordId: number;
  investigationNotes: string;
  newClassification: string;
  investigatedByUsername: string;
}

export interface ReconcileFuelWithVendorInvoicePayload {
  companyId: number;
  vendorInvoiceId: number;
  vendorInvoiceFolio: string;
  fuelDispensationIds: number[];
  invoiceTotalAmount: number;
  reconciledByUsername: string;
}

export interface FuelReconciliationResult {
  vendorInvoiceId: number;
  vendorInvoiceFolio: string;
  reconciledDispensationsCount: number;
  totalDispensedAmount: number;
  invoicedAmount: number;
  varianceAmount: number;
  isReconciledSuccessfully: boolean;
  statusSummary: string;
}

export interface ExternalFuelCardTransaction {
  id: number;
  companyId: number;
  providerCardType: string;
  cardNumberMasked: string;
  authorizationNumber: string;
  transactionExternalId: string;
  transactionDateUtc: string;
  merchantEstablishmentName: string;
  merchantRfc: string;
  merchantLocationCity: string;
  litersPurchased: number;
  unitPrice: number;
  totalAmountChargedMxn: number;
  currency: string;
  associatedUnitTractorId?: number;
  tractorEconomicNumber?: string;
  isMatchedWithLocalVoucher: boolean;
}

export interface ImportExternalCardBatchPayload {
  companyId: number;
  providerCardType: string;
  transactions: {
    cardNumberMasked: string;
    authorizationNumber: string;
    transactionExternalId: string;
    transactionDateUtc: string;
    merchantEstablishmentName: string;
    merchantRfc: string;
    merchantLocationCity: string;
    litersPurchased: number;
    unitPrice: number;
    totalAmountChargedMxn: number;
    associatedUnitTractorId?: number;
    tractorEconomicNumber?: string;
  }[];
}

export interface FuelTerminalPricing {
  id: number;
  companyId: number;
  terminalZoneCode: string;
  terminalZoneName: string;
  fuelBrand: string;
  basePricePerLiterExTax: number;
  iepsFiscalRate: number;
  ivaTaxRate: number;
  finalPumpPriceWithTax: number;
  effectiveDateUtc: string;
  isCurrentActivePrice: boolean;
}

export interface UpsertFuelPricingPayload {
  companyId: number;
  terminalZoneCode: string;
  terminalZoneName: string;
  fuelBrand: string;
  basePricePerLiterExTax: number;
  iepsFiscalRate: number;
  ivaTaxRate: number;
  effectiveDateUtc: string;
}

export interface TireAxleSchemePositionDto {
  id: number;
  vehicleConfiguration: string;
  axleNumber: number;
  positionCode: string;
  positionName: string;
  axleFunction: string;
  side: string;
  dualPlacement: string;
  sequenceOrder: number;
  isActive: boolean;
}

export interface CreateTireAxleSchemePositionDto {
  vehicleConfiguration: string;
  axleNumber: number;
  positionCode: string;
  positionName: string;
  axleFunction: string;
  side: string;
  dualPlacement: string;
  sequenceOrder: number;
}

export interface TireModelDesignDto {
  id: number;
  brandName: string;
  modelCode: string;
  modelName: string;
  sizeSpecification: string;
  tireTypeCategory: string;
  operatingApplication: string;
  originalTreadDepthMm: number;
  recommendedInflationPsi: number;
  loadIndex: number;
  speedRating: string;
  projectedUsefulLifeKm: number;
  isActive: boolean;
}

export interface CreateTireModelDesignDto {
  brandName: string;
  modelCode: string;
  modelName: string;
  sizeSpecification: string;
  tireTypeCategory: string;
  operatingApplication: string;
  originalTreadDepthMm: number;
  recommendedInflationPsi: number;
  loadIndex: number;
  speedRating: string;
  projectedUsefulLifeKm: number;
}
