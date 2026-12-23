// Vortex ERP - Modular Engine Types Part 25
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface DrayageTransferTripDto {
  id: number;
  companyId: number;
  folio: string;
  transferType: string;
  requestor: string;
  transferDateUtc: string;
  cargoType: string;
  trailerId?: number;
  trailerEconomicNumber: string;
  trailerLine: string;
  tractorId?: number;
  tractorEconomicNumber: string;
  driverId?: number;
  driverFullName: string;
  isCompanyOwnedUnit: boolean;
  drayageCarrierSupplierId?: number;
  drayageCarrierSupplierName?: string;
  customerId: number;
  customerName: string;
  serviceOrderId?: number;
  originFacilityId?: number;
  originFacilityName: string;
  destinationFacilityId?: number;
  destinationFacilityName: string;
  customsBrokerId?: number;
  customsBrokerName: string;
  customsBrokerPatent: string;
  customsPort: string;
  internationalBridgeName: string;
  rateAmount: number;
  currency: string;
  exchangeRate: number;
  crossBorderBridgeTollAmountUsd: number;
  tripStatus: string;
  isFalseFreight: boolean;
  falseFreightReason?: string;
  dodaBarcodeSat?: string;
  cbpAceManifestNumber?: string;
  inBondNumber?: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateDrayageTransferTripDto {
  transferType: string;
  requestor: string;
  transferDateUtc: string;
  cargoType: string;
  trailerId?: number;
  trailerEconomicNumber: string;
  trailerLine: string;
  tractorId?: number;
  tractorEconomicNumber: string;
  driverId?: number;
  driverFullName: string;
  isCompanyOwnedUnit: boolean;
  drayageCarrierSupplierId?: number;
  drayageCarrierSupplierName?: string;
  customerId: number;
  customerName: string;
  serviceOrderId?: number;
  originFacilityId?: number;
  originFacilityName: string;
  destinationFacilityId?: number;
  destinationFacilityName: string;
  customsBrokerId?: number;
  customsBrokerName: string;
  customsBrokerPatent: string;
  customsPort: string;
  internationalBridgeName: string;
  rateAmount: number;
  currency: string;
  exchangeRate: number;
  crossBorderBridgeTollAmountUsd: number;
  dodaBarcodeSat?: string;
  cbpAceManifestNumber?: string;
  inBondNumber?: string;
  notes: string;
}

export interface UpdateDrayageTransferTripStatusDto {
  newStatus: string;
  reason?: string;
  dodaBarcodeSat?: string;
  cbpAceManifestNumber?: string;
}

export interface InterchangeContractTirDto {
  id: number;
  companyId: number;
  contractFolio: string;
  drayageTransferTripId?: number;
  interchangeType: string;
  boxOwnerName: string;
  trailerId?: number;
  trailerEconomicNumber: string;
  boxType: string;
  tractorId?: number;
  tractorEconomicNumber: string;
  driverId?: number;
  driverFullName: string;
  interchangeDateTimeUtc: string;
  interchangeYardLocation: string;
  ctpatSecuritySealNumber1: string;
  ctpatSecuritySealNumber2?: string;
  physicalConditionAssessment: string;
  hasDamagesReported: boolean;
  damagesDescription: string;
  damagesEstimatedRepairCostUsd: number;
  tiresWearCondition: string;
  freeDaysAllowed: number;
  dailyDemurrageChargeUsd: number;
  demurrageDaysIncurred: number;
  demurrageTotalChargedUsd: number;
  inspectorFullName: string;
  receiverSignatureName: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateInterchangeContractTirDto {
  drayageTransferTripId?: number;
  interchangeType: string;
  boxOwnerName: string;
  trailerId?: number;
  trailerEconomicNumber: string;
  boxType: string;
  tractorId?: number;
  tractorEconomicNumber: string;
  driverId?: number;
  driverFullName: string;
  interchangeDateTimeUtc: string;
  interchangeYardLocation: string;
  ctpatSecuritySealNumber1: string;
  ctpatSecuritySealNumber2?: string;
  physicalConditionAssessment: string;
  hasDamagesReported: boolean;
  damagesDescription: string;
  damagesEstimatedRepairCostUsd: number;
  tiresWearCondition: string;
  freeDaysAllowed: number;
  dailyDemurrageChargeUsd: number;
  demurrageDaysIncurred: number;
  inspectorFullName: string;
  receiverSignatureName: string;
  notes: string;
}

export interface CustomsPedimentoRegistrationDto {
  id: number;
  companyId: number;
  drayageTransferTripId?: number;
  pedimentoNumber: string;
  customsKey: string;
  customsPortCode: string;
  customsBrokerPatent: string;
  commercialInvoiceNumber: string;
  commercialValueUsd: number;
  commercialValueMxn: number;
  exchangeRate: number;
  importerExporterRfcOrTaxId: string;
  importerExporterName: string;
  tariffFractionCode: string;
  totalGrossWeightKg: number;
  dodaGenerated: boolean;
  validationStatus: string;
  createdAtUtc: string;
}

export interface CreateCustomsPedimentoRegistrationDto {
  drayageTransferTripId?: number;
  pedimentoNumber: string;
  customsKey: string;
  customsPortCode: string;
  customsBrokerPatent: string;
  commercialInvoiceNumber: string;
  commercialValueUsd: number;
  exchangeRate: number;
  importerExporterRfcOrTaxId: string;
  importerExporterName: string;
  tariffFractionCode: string;
  totalGrossWeightKg: number;
  dodaGenerated: boolean;
  validationStatus: string;
}

export interface CrossBorderBridgeTollRecordDto {
  id: number;
  companyId: number;
  drayageTransferTripId?: number;
  tollFolio: string;
  bridgeName: string;
  crossingDirection: string;
  crossingDateTimeUtc: string;
  transponderTagNumber: string;
  axlesCount: number;
  tollCostUsd: number;
  tollCostMxn: number;
  paymentMethod: string;
  ticketReceiptNumber: string;
  createdAtUtc: string;
}

export interface CreateCrossBorderBridgeTollRecordDto {
  drayageTransferTripId?: number;
  bridgeName: string;
  crossingDirection: string;
  crossingDateTimeUtc: string;
  transponderTagNumber: string;
  axlesCount: number;
  tollCostUsd: number;
  exchangeRate: number;
  paymentMethod: string;
  ticketReceiptNumber: string;
}
