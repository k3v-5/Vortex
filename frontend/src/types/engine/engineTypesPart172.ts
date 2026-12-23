// Vortex ERP - Modular Engine Types Part 172
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ForeignTradeCommercialInvoiceDto {
  id: number;
  companyId: number;
  invoiceFolio: string;
  fiscalUuid: string;
  invoiceDateUtc: string;
  customerTaxId: string;
  customerName: string;
  operationType: string;
  incotermCode: string;
  subdivision: number;
  certificateOfOrigin: boolean;
  certificateOfOriginNumber: string;
  reliableExporterNumber: string;
  exchangeRate: number;
  totalAmountUsd: number;
  totalAmountMxn: number;
  satStampStatus: string;
  xmlSatPath: string;
  pdfInvoicePath: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateForeignTradeInvoiceRequest {
  companyId: number;
  invoiceFolio: string;
  customerTaxId: string;
  customerName: string;
  operationType: string;
  incotermCode: string;
  subdivision: number;
  certificateOfOrigin: boolean;
  certificateOfOriginNumber?: string;
  reliableExporterNumber?: string;
  exchangeRate: number;
  totalAmountUsd: number;
  notes?: string;
}

export interface StampForeignTradeInvoiceRequest {
  id: number;
  companyId: number;
  fiscalUuid: string;
  xmlSatPath?: string;
  pdfInvoicePath?: string;
}

export interface CrossBorderCarrierInterchangeDto {
  id: number;
  companyId: number;
  interchangeFolio: string;
  equipmentNumber: string;
  equipmentType: string;
  equipmentOwnerCarrier: string;
  usCarrierDot: string;
  usCarrierMc: string;
  usCarrierScac: string;
  interchangeType: string;
  bridgePortOfEntry: string;
  inspectionDateTimeUtc: string;
  ctpatInspectionPassed: boolean;
  damageCount: number;
  damageDescription: string;
  securitySeal1: string;
  securitySeal2: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateCarrierInterchangeRequest {
  companyId: number;
  interchangeFolio: string;
  equipmentNumber: string;
  equipmentType: string;
  equipmentOwnerCarrier: string;
  usCarrierDot?: string;
  usCarrierMc?: string;
  usCarrierScac?: string;
  interchangeType: string;
  bridgePortOfEntry: string;
  ctpatInspectionPassed: boolean;
  securitySeal1?: string;
  securitySeal2?: string;
}

export interface RecordInterchangeDamageRequest {
  id: number;
  companyId: number;
  damageCount: number;
  damageDescription?: string;
  status: string;
}

export interface CustomsBrokerAgencyRecordDto {
  id: number;
  companyId: number;
  agencyCode: string;
  agencyTradeName: string;
  legalName: string;
  taxId: string;
  patentNumber: string;
  principalBrokerName: string;
  borderCrossingPort: string;
  contactEmail: string;
  contactPhone: string;
  creditDays: number;
  creditLimitUsd: number;
  status: string;
  createdAtUtc: string;
}

export interface CreateCustomsBrokerAgencyRequest {
  companyId: number;
  agencyCode: string;
  agencyTradeName: string;
  legalName: string;
  taxId: string;
  patentNumber: string;
  principalBrokerName: string;
  borderCrossingPort: string;
  contactEmail?: string;
  contactPhone?: string;
  creditDays: number;
  creditLimitUsd: number;
}

export interface CrossBorderReceivableAccountDto {
  id: number;
  companyId: number;
  invoiceId: number;
  invoiceFolio: string;
  customerTaxId: string;
  customerName: string;
  originalAmountUsd: number;
  balanceDueUsd: number;
  dueDateUtc: string;
  creditDays: number;
  status: string;
  lastPaymentDateUtc?: string;
  totalPaidUsd: number;
  currency: string;
  contrareciboFolio: string;
  createdAtUtc: string;
}

export interface ApplyReceivablePaymentRequest {
  id: number;
  companyId: number;
  paymentAmountUsd: number;
  contrareciboFolio?: string;
  paymentDateUtc: string;
}

export interface ExchangeRateCalculationDto {
  baseCurrency: string;
  targetCurrency: string;
  exchangeRate: number;
  amountInBase: number;
  convertedAmount: number;
  rateDateUtc: string;
  source: string;
}

export interface CalculateExchangeRateRequest {
  amountInUsd: number;
  customRate?: number;
  companyId: number;
}

export interface FleetWarrantiesAndDealersKpiDto {
  totalActivePolicies: number;
  pendingClaimsCount: number;
  totalClaimedAmountMxn: number;
  totalApprovedAmountMxn: number;
  authorizedDealersCount: number;
  recoveredPartsReadyCount: number;
  totalRecoveredPartsValueMxn: number;
}

export interface FleetOemWarrantyPolicyDto {
  id: number;
  companyId: number;
  policyFolio: string;
  oemManufacturer: string;
  equipmentType: string;
  coverageName: string;
  startDateUtc: string;
  expirationDateUtc: string;
  maxKilometers: number;
  maxEngineHours: number;
  laborCoveragePercent: number;
  partsCoveragePercent: number;
  deductibleUsd: number;
  deductibleMxn: number;
  status: string;
  remarks?: string;
}

export interface CreateWarrantyPolicyRequest {
  companyId: number;
  policyFolio: string;
  oemManufacturer: string;
  equipmentType: string;
  coverageName: string;
  startDateUtc: string;
  expirationDateUtc: string;
  maxKilometers: number;
  maxEngineHours: number;
  laborCoveragePercent: number;
  partsCoveragePercent: number;
  deductibleUsd: number;
  deductibleMxn: number;
  remarks?: string;
}

export interface FleetWarrantyClaimDto {
  id: number;
  companyId: number;
  claimFolio: string;
  policyId: number;
  vehicleVin: string;
  unitNumber: string;
  odometerKm: number;
  engineHours: number;
  dealerAgencyId?: number;
  serviceOrderId?: number;
  failureDateUtc: string;
  claimSubmissionDateUtc?: string;
  technicalDiagnosis: string;
  claimedPartsAmountMxn: number;
  claimedLaborAmountMxn: number;
  totalClaimedMxn: number;
  approvedAmountMxn: number;
  status: string;
  approvalRejectionNotes?: string;
  coreReturnTrackingNumber?: string;
}
