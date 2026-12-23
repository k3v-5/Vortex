// Vortex ERP - Modular Engine Types Part 84
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface PartnerCarrierAgreementDto {
  id: number;
  companyId: number;
  partnerCarrierFolio: string;
  partnerId: number;
  partnerName: string;
  partnerRfc: string;
  agreementType: string;
  commissionPercentage: number;
  retentionPercentage: number;
  allowsAdvancePayment: boolean;
  maxAdvancePercentage: number;
  requiresGpsTracking: boolean;
  requiresCtpatCertification: boolean;
  paymentTermDays: number;
  status: string;
  createdAtUtc: string;
}

export interface CreatePartnerCarrierAgreementDto {
  partnerId: number;
  partnerName: string;
  partnerRfc: string;
  agreementType: string;
  commissionPercentage: number;
  retentionPercentage: number;
  allowsAdvancePayment: boolean;
  maxAdvancePercentage: number;
  requiresGpsTracking: boolean;
  requiresCtpatCertification: boolean;
  paymentTermDays: number;
}

export interface DifferentialRateTariffDto {
  id: number;
  companyId: number;
  agreementId: number;
  routeTariffId: number;
  minWeightTons: number;
  maxWeightTons: number;
  differentialRatePerKm: number;
  baseFeeMxn: number;
  currency: string;
  activeFromDate: string;
  activeToDate: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateDifferentialRateTariffDto {
  agreementId: number;
  routeTariffId: number;
  minWeightTons: number;
  maxWeightTons: number;
  differentialRatePerKm: number;
  baseFeeMxn: number;
  currency: string;
  activeFromDate: string;
  activeToDate: string;
}

export interface B1FreightSettlementDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  partnerAgreementId: number;
  partnerId: number;
  partnerName: string;
  waybillFolio: string;
  subtotalMxn: number;
  ivaPercentage: number;
  ivaAmountMxn: number;
  retentionPercentage: number;
  retentionAmountMxn: number;
  dieselAdvanceMxn: number;
  tollAdvanceMxn: number;
  netPayableMxn: number;
  currency: string;
  paymentStatus: string;
  cxPInvoiceUuid?: string;
  createdAtUtc: string;
}

export interface CreateB1FreightSettlementDto {
  partnerAgreementId: number;
  partnerId: number;
  partnerName: string;
  waybillFolio: string;
  subtotalMxn: number;
  ivaPercentage: number;
  retentionPercentage: number;
  dieselAdvanceMxn: number;
  tollAdvanceMxn: number;
  currency: string;
  hasActiveGps: boolean;
  isCtpatCertified: boolean;
}

export interface AuthorizeB1SettlementDto {
  settlementId: number;
  authorizerUsername: string;
  cxPInvoiceUuid: string;
}

export interface AgreementAuditEntryDto {
  id: number;
  companyId: number;
  agreementId: number;
  actionType: string;
  previousStatus: string;
  newStatus: string;
  performedBy: string;
  timestampUtc: string;
  digitalSealSha256?: string;
  comments: string;
}

export interface CargoItemDto {
  id: number;
  shippingOrderId: number;
  productName: string;
  quantity: number;
  unitOfMeasure: string;
  weightKg: number;
  declaredValue: number;
  satProductServiceCode: string;
  satPackagingCode: string;
  satUnitCode: string;
  packagingDescription: string;
  isHazardousMaterial: boolean;
  hazardousMaterialCode?: string;
  packagingMaterialDescription?: string;
  tariffFraction?: string;
  customsPedimento?: string;
  foreignTradeUuid?: string;
  trackingGuideNumber?: string;
  isCofeprisRegulated: boolean;
  cofeprisSector?: string;
  activeIngredientName?: string;
  chemicalName?: string;
  genericProductName?: string;
  distinctiveBrandName?: string;
  manufacturerName?: string;
  expirationDate?: string;
  drugBatchNumber?: string;
  pharmaceuticalForm?: string;
  sanitaryRegistrationNumber?: string;
  importPermitNumber?: string;
}

export interface CreateCargoItemRequest {
  productName: string;
  quantity: number;
  unitOfMeasure: string;
  weightKg: number;
  declaredValue: number;
  satProductServiceCode: string;
  satPackagingCode: string;
  satUnitCode: string;
  packagingDescription: string;
  isHazardousMaterial: boolean;
  hazardousMaterialCode?: string;
  tariffFraction?: string;
  customsPedimento?: string;
  isCofeprisRegulated: boolean;
  cofeprisSector?: string;
  activeIngredientName?: string;
  sanitaryRegistrationNumber?: string;
}

export interface VehicleAssignmentDto {
  id: number;
  shippingOrderId: number;
  assignmentOrderId?: number;
  assignmentFolio: string;
  tractorUnitId?: number;
  tractorEconomicNumber: string;
  tractorPlateNumber: string;
  tractorHasActiveGps: boolean;
  tractorIsCtpatCertified: boolean;
  trailerUnitId?: number;
  trailerEconomicNumber: string;
  trailerPlateNumber: string;
  trailerType: string;
  trailerIsCtpatCertified: boolean;
  secondaryTrailerUnitId?: number;
  secondaryTrailerEconomicNumber: string;
  dollyUnitId?: number;
  dollyEconomicNumber: string;
  driverEmployeeId?: number;
  driverFullName: string;
  driverLicenseNumber: string;
  driverIsCtpatCertified: boolean;
  assignmentDateUtc: string;
  assignedBy: string;
  status: string;
  releaseNotes?: string;
}

export interface AssignVehicleRequest {
  tractorUnitId?: number;
  tractorEconomicNumber: string;
  tractorPlateNumber: string;
  tractorHasActiveGps: boolean;
  tractorIsCtpatCertified: boolean;
  trailerUnitId?: number;
  trailerEconomicNumber: string;
  trailerPlateNumber: string;
  trailerType: string;
  trailerIsCtpatCertified: boolean;
  secondaryTrailerUnitId?: number;
  secondaryTrailerEconomicNumber?: string;
  dollyUnitId?: number;
  dollyEconomicNumber?: string;
  driverEmployeeId?: number;
  driverFullName: string;
  driverLicenseNumber: string;
  driverIsCtpatCertified: boolean;
  releaseNotes?: string;
}

export interface EdiTransactionDto {
  id: number;
  shippingOrderId: number;
  transactionSetId: string;
  direction: string;
  partnerCode: string;
  controlNumber: string;
  transmissionTimestampUtc: string;
  rawEdiPayload: string;
  status: string;
  acknowledgementCode?: string;
  errorMessage?: string;
}
