// Vortex ERP - Modular Engine Types Part 26
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface InternationalFreightInvoiceDto {
  id: number;
  companyId: number;
  invoiceFolio: string;
  drayageTransferTripId?: number;
  customerId: number;
  customerName: string;
  customerRfcOrTaxId: string;
  currency: string;
  exchangeRate: number;
  subtotalUsd: number;
  subtotalMxn: number;
  vatRatePercent: number;
  vatAmount: number;
  vatWithholdingRatePercent: number;
  vatWithholdingAmount: number;
  totalUsd: number;
  totalMxn: number;
  cfdiVersion: string;
  cartaPorteVersion: string;
  comercioExteriorVersion: string;
  fiscalStampUuid: string;
  fiscalStampDateTimeUtc?: string;
  paymentStatus: string;
  createdAtUtc: string;
}

export interface GenerateInternationalInvoiceDto {
  drayageTransferTripId: number;
  customerId: number;
  customerName: string;
  customerRfcOrTaxId: string;
  currency: string;
  exchangeRate: number;
  baseRateUsd: number;
  isInternationalExportShuttle: boolean;
  applicableVatRate: number;
}

export interface InternationalDrayageDashboardDto {
  activeTripsCount: number;
  tripsInBridgeOrCustomsCount: number;
  completedTripsTodayCount: number;
  pendingTirInterchangesCount: number;
  validatedPedimentosCount: number;
  totalTollsPaidUsd: number;
  invoicedInternationalTotalUsd: number;
  demurrageRecoveredUsd: number;
}

export interface ThirdPartyCarrierDto {
  id: number;
  companyId: number;
  code: string;
  businessName: string;
  commercialName: string;
  taxIdRfc: string;
  fiscalRegime: string;
  postalCode: string;
  streetAddress: string;
  neighborhood: string;
  city: string;
  state: string;
  contactPhone: string;
  contactEmail: string;
  carrierType: string;
  sctPermitType: string;
  sctPermitNumber: string;
  commissionPercentage: number;
  requiresCtpatCertification: boolean;
  isForeignCarrier: boolean;
  status: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateThirdPartyCarrierDto {
  code: string;
  businessName: string;
  commercialName: string;
  taxIdRfc: string;
  fiscalRegime: string;
  postalCode: string;
  streetAddress: string;
  neighborhood: string;
  city: string;
  state: string;
  contactPhone: string;
  contactEmail: string;
  carrierType: string;
  sctPermitType: string;
  sctPermitNumber: string;
  commissionPercentage: number;
  requiresCtpatCertification: boolean;
  isForeignCarrier: boolean;
  notes: string;
}

export interface CarrierBankAccountDto {
  id: number;
  companyId: number;
  thirdPartyCarrierId: number;
  bankName: string;
  accountNumber: string;
  clabeInterbancaria: string;
  currency: string;
  accountHolder: string;
  branchName: string;
  isPrimary: boolean;
  status: string;
}

export interface CreateCarrierBankAccountDto {
  thirdPartyCarrierId: number;
  bankName: string;
  accountNumber: string;
  clabeInterbancaria: string;
  currency: string;
  accountHolder: string;
  branchName: string;
  isPrimary: boolean;
}

export interface CarrierAssignedEquipmentDto {
  id: number;
  companyId: number;
  thirdPartyCarrierId: number;
  economicNumber: string;
  licensePlate: string;
  vehicleYear: string;
  vehicleConfiguration: string;
  insuranceCarrier: string;
  insurancePolicyNumber: string;
  insuranceExpirationDate: string;
  environmentalPolicyNumber: string;
  driverFullName: string;
  driverTaxIdRfc: string;
  driverLicenseNumber: string;
  trailer1Plate: string;
  trailer1Type: string;
  trailer2Plate?: string;
  trailer2Type?: string;
  status: string;
}

export interface CreateCarrierAssignedEquipmentDto {
  thirdPartyCarrierId: number;
  economicNumber: string;
  licensePlate: string;
  vehicleYear: string;
  vehicleConfiguration: string;
  insuranceCarrier: string;
  insurancePolicyNumber: string;
  insuranceExpirationDate: string;
  environmentalPolicyNumber: string;
  driverFullName: string;
  driverTaxIdRfc: string;
  driverLicenseNumber: string;
  trailer1Plate: string;
  trailer1Type: string;
  trailer2Plate?: string;
  trailer2Type?: string;
}

export interface SubcontractedTripAssignmentDto {
  id: number;
  companyId: number;
  assignmentFolio: string;
  thirdPartyCarrierId: number;
  carrierName: string;
  carrierAssignedEquipmentId: number;
  equipmentEconomicNumber: string;
  tripAssignmentOrderId: number;
  clientName: string;
  originCity: string;
  destinationCity: string;
  agreedFreightRate: number;
  advanceFuelAmount: number;
  advanceTollAmount: number;
  advanceCashAmount: number;
  currency: string;
  scheduledDeparture: string;
  actualDeliveryDate?: string;
  status: string;
  instructionSheetNumber: string;
  cartaPorteFolio: string;
  notes: string;
}

export interface CreateSubcontractedTripAssignmentDto {
  thirdPartyCarrierId: number;
  carrierAssignedEquipmentId: number;
  tripAssignmentOrderId: number;
  clientName: string;
  originCity: string;
  destinationCity: string;
  agreedFreightRate: number;
  advanceFuelAmount: number;
  advanceTollAmount: number;
  advanceCashAmount: number;
  currency: string;
  scheduledDeparture: string;
  instructionSheetNumber: string;
  cartaPorteFolio: string;
  notes: string;
}

export interface CarrierFreightSettlementDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  subcontractedTripAssignmentId: number;
  assignmentFolio: string;
  thirdPartyCarrierId: number;
  carrierName: string;
  grossFreightAmount: number;
  maneuversAndAccessorials: number;
  taxableAmount: number;
  ivaRate: number;
  ivaAmount: number;
  ivaWithholdingRate: number;
  ivaWithholdingAmount: number;
  resicoWithholdingRate: number;
  resicoWithholdingAmount: number;
  totalAdvancesDeduction: number;
  cargoDamageDeduction: number;
  netPayableAmount: number;
  currency: string;
  settlementDateUtc: string;
  status: string;
  authorizedBy: string;
  authorizationDateUtc?: string;
  paymentReferenceSpei: string;
  paymentDateUtc?: string;
}
