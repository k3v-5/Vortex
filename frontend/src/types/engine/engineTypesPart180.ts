// Vortex ERP - Modular Engine Types Part 180
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateFiscalVoucherConceptRequest {
  conceptCode: string;
  satClaveProdServ: string;
  satClaveUnidad: string;
  name: string;
  description: string;
  defaultUnitPriceMxn: number;
  defaultVatRate: number;
  defaultRetentionVatRate: number;
  defaultRetentionIsrRate: number;
  appliesToFreight: boolean;
}

export interface XmlCfdiAuditRecordDto {
  id: number;
  companyId: number;
  uuid: string;
  folio: string;
  series: string;
  cfdiType: string;
  issuerRfc: string;
  issuerName: string;
  receiverRfc: string;
  receiverName: string;
  emissionDateUtc: string;
  stampedDateUtc: string;
  subtotalMxn: number;
  totalTaxesMxn: number;
  totalAmountMxn: number;
  pacRfc: string;
  satStatus: string;
  satCancellationDateUtc?: string | null;
  hasValidDigitalStamp: boolean;
  hasValidXmlSchema: boolean;
  validationNotes: string;
  xmlContentSnippet: string;
}

export interface IngestXmlCfdiAuditRequest {
  uuid: string;
  folio: string;
  series: string;
  cfdiType: string;
  issuerRfc: string;
  issuerName: string;
  receiverRfc: string;
  receiverName: string;
  emissionDateUtc: string;
  stampedDateUtc: string;
  subtotalMxn: number;
  totalTaxesMxn: number;
  totalAmountMxn: number;
  pacRfc: string;
  hasValidDigitalStamp: boolean;
  hasValidXmlSchema: boolean;
  validationNotes: string;
  xmlContentSnippet: string;
}

export interface ReconcileSatCancellationRequest {
  id: number;
  satCancellationDateUtc: string;
  reasonNotes: string;
}

export interface FiscalTaxMasterDto {
  id: number;
  companyId: number;
  taxCode: string;
  name: string;
  taxType: string;
  satTaxCode: string;
  ratePercentage: number;
  isFactorCuota: boolean;
  appliesToFreight: boolean;
  isActive: boolean;
  description: string;
}

export interface CreateFiscalTaxMasterRequest {
  taxCode: string;
  name: string;
  taxType: string;
  satTaxCode: string;
  ratePercentage: number;
  isFactorCuota: boolean;
  appliesToFreight: boolean;
  description: string;
}

export interface DealerNetworkKpisDto {
  totalDealersCount: number;
  activeAgreementsCount: number;
  inTransitUnitsCount: number;
  modifiedPricingOrdersCount: number;
  activeProjectsCount: number;
  placedOrdersCount: number;
  totalActiveAgreedRatesSumMxn: number;
  totalPricedOrdersVolumeMxn: number;
}

export interface AutomotiveDealerDto {
  id: number;
  companyId: number;
  dealerCode: string;
  name: string;
  commercialBrand: string;
  satLocationCode: string;
  fullAddress: string;
  stateProvince: string;
  postalCode: string;
  contactPerson: string;
  phoneNumber: string;
  emailAddress: string;
  hasUnloadingBay: boolean;
  receivingHours: string;
  isActive: boolean;
  notes: string;
}

export interface CreateAutomotiveDealerRequest {
  dealerCode: string;
  name: string;
  commercialBrand: string;
  satLocationCode: string;
  fullAddress: string;
  stateProvince: string;
  postalCode: string;
  contactPerson: string;
  phoneNumber: string;
  emailAddress: string;
  hasUnloadingBay: boolean;
  receivingHours: string;
  notes: string;
}

export interface DealerClientRelationshipDto {
  id: number;
  companyId: number;
  dealerId: number;
  clientBeneficiaryId: number;
  clientName: string;
  originSatLocation: string;
  destinationSatLocation: string;
  contractReferenceNumber: string;
  isPreferredDealer: boolean;
  isActive: boolean;
  notes: string;
}

export interface CreateDealerClientRelationshipRequest {
  dealerId: number;
  clientBeneficiaryId: number;
  clientName: string;
  originSatLocation: string;
  destinationSatLocation: string;
  contractReferenceNumber: string;
  isPreferredDealer: boolean;
  notes: string;
}

export interface DealerTransitUnitDto {
  id: number;
  companyId: number;
  dealerId: number;
  assignmentOrderId: number;
  orderFolio: string;
  vehiclePlate: string;
  vehicleEconomicNumber: string;
  trailerEconomicNumber: string;
  driverFullName: string;
  vinNumber: string;
  transitStatus: string;
  departureDateUtc: string;
  estimatedArrivalUtc?: string | null;
  actualArrivalUtc?: string | null;
  deliveryEvidenceSlip: string;
  discrepancyNotes: string;
}

export interface RegisterDealerTransitUnitRequest {
  dealerId: number;
  assignmentOrderId: number;
  orderFolio: string;
  vehiclePlate: string;
  vehicleEconomicNumber: string;
  trailerEconomicNumber: string;
  driverFullName: string;
  vinNumber: string;
  estimatedArrivalUtc?: string | null;
  deliveryEvidenceSlip: string;
}

export interface UpdateTransitStatusRequest {
  id: number;
  transitStatus: string;
  actualArrivalUtc?: string | null;
  discrepancyNotes: string;
}

export interface FreightOrderPricingDto {
  id: number;
  companyId: number;
  orderId: number;
  orderFolio: string;
  billingConceptId: number;
  billingConceptCode: string;
  billingConceptName: string;
  subtotalMxn: number;
  vatPercentage: number;
  vatAmountMxn: number;
  retentionVatPercentage: number;
  retentionVatAmountMxn: number;
  totalAmountMxn: number;
  currencyCode: string;
  exchangeRate: number;
  pricingStatus: string;
  authorizedBy: string;
  modificationJustification: string;
}

export interface CreateFreightOrderPricingRequest {
  orderId: number;
  orderFolio: string;
  billingConceptId: number;
  billingConceptCode: string;
  billingConceptName: string;
  subtotalMxn: number;
  vatPercentage: number;
  retentionVatPercentage: number;
  currencyCode: string;
  exchangeRate: number;
}

export interface ModifyFreightOrderPricingRequest {
  id: number;
  newSubtotalMxn: number;
  newVatPercentage: number;
  newRetentionVatPercentage: number;
  authorizedBy: string;
  modificationJustification: string;
}
