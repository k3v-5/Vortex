// Vortex ERP - Modular Engine Types Part 27
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateCarrierFreightSettlementDto {
  subcontractedTripAssignmentId: number;
  maneuversAndAccessorials: number;
  cargoDamageDeduction: number;
  isResico: boolean;
  notes: string;
}

export interface AuthorizeCarrierSettlementDto {
  authorizedBy: string;
  notes?: string;
}

export interface DisburseSettlementDto {
  paymentReferenceSpei: string;
  notes?: string;
}

export interface CarrierInvoiceReconciliationDto {
  id: number;
  companyId: number;
  carrierFreightSettlementId: number;
  settlementFolio: string;
  thirdPartyCarrierId: number;
  carrierName: string;
  cfdiUuid: string;
  invoiceSeries: string;
  invoiceFolio: string;
  invoiceDateUtc: string;
  invoiceTotalAmount: number;
  invoiceIvaWithheld: number;
  isSatBlacklistChecked: boolean;
  satBlacklistCompliant: boolean;
  reconciliationStatus: string;
  reconciliationRemarks: string;
}

export interface CreateInvoiceReconciliationDto {
  carrierFreightSettlementId: number;
  cfdiUuid: string;
  invoiceSeries: string;
  invoiceFolio: string;
  invoiceDateUtc: string;
  invoiceTotalAmount: number;
  invoiceIvaWithheld: number;
  reconciliationRemarks: string;
}

export interface ThirdPartyCarrierDashboardSummaryDto {
  totalActiveCarriers: number;
  availableEquipmentCount: number;
  activeSubcontractedTrips: number;
  pendingSettlementsCount: number;
  totalSettledAmountYtd: number;
  totalIvaWithheldYtd: number;
  reconciledInvoicesCount: number;
  blacklistCompliantPercentage: number;
}

export type CartaPorteCfdiType = 'Ingreso' | 'Traslado';

export type CartaPorteStatus = 'Borrador' | 'Timbrada' | 'Cancelada' | 'Sustituida' | 'EnProcesoTimbrado';

export type CorporateAddendaType =
  | 'WalmartAmece'
  | 'SorianaCedis'
  | 'TerniumSteel'
  | 'FordAutomotive'
  | 'GeneralMotorsMgo'
  | 'MabeCommercial'
  | 'PemexLogistics'
  | 'AmazonASN'
  | 'GenericaPersonalizada';

export interface CartaPorteCargoItemDto {
  id: number;
  cartaPorteDocumentId: number;
  satProductServiceCode: string;
  stccCode?: string;
  description: string;
  quantity: number;
  satUnitCode: string;
  unitMeasurementDescription: string;
  weightInKg: number;
  isHazardousMaterial: boolean;
  hazardousMaterialKey?: string;
  packagingTypeKey?: string;
  customsTariffFraction?: string;
  foreignTradeUuid?: string;
  currency: string;
  estimatedCommercialValue: number;
  dimensionsDimensionsCm?: string;
  logisticsBatchNumber?: string;
}

export interface CartaPorteLocationStopDto {
  id: number;
  cartaPorteDocumentId: number;
  locationType: string;
  sequenceOrder: number;
  locationIdSat: string;
  senderReceiverRfc: string;
  senderReceiverName: string;
  estimatedDepartureArrivalUtc: string;
  distanceCoveredKm: number;
  streetAddress: string;
  exteriorNumber: string;
  neighborhoodColonia: string;
  postalCode: string;
  municipalityCity: string;
  stateCodeSat: string;
  countryCodeSat: string;
}

export interface CustomerCorporateAddendaDto {
  id: number;
  cartaPorteDocumentId: number;
  companyId: number;
  addendaType: CorporateAddendaType;
  customerIdentifier: string;
  vendorNumber: string;
  purchaseOrderNumber: string;
  deliveryRemisionNumber: string;
  distributionCenterCedis: string;
  destinationStoreCode: string;
  rawAddendaXml: string;
  isValidatedAgainstSchema: boolean;
  validationMessage: string;
  createdAtUtc: string;
}

export interface CorporateAddendaLayoutConfigDto {
  id: number;
  companyId: number;
  customerRfc: string;
  customerName: string;
  addendaType: CorporateAddendaType;
  xmlSchemaNamespace: string;
  defaultVendorCode: string;
  requiresPurchaseOrderValidation: boolean;
  requiresCedisValidation: boolean;
  customFieldsJsonMapping: string;
  isActive: boolean;
}

export interface CartaPorteDocumentDto {
  id: number;
  companyId: number;
  assignmentOrderId?: number;
  series: string;
  folio: string;
  cfdiType: CartaPorteCfdiType;
  versionCpp: string;
  idCCP: string;
  issuedAtUtc: string;
  stampedAtUtc?: string;
  satUuid: string;
  pacProvider: string;
  satCertificateNumber: string;
  digitalSeal: string;
  originalChain: string;
  isInternationalTransport: boolean;
  customsPortCode?: string;
  totalDistanceCoveredKm: number;
  grossWeightTotalKg: number;
  totalCargoItemsCount: number;
  vehicleConfigurationCode: string;
  vehicleLicensePlate: string;
  trailerLicensePlate: string;
  driverFullName: string;
  driverRfc: string;
  driverLicenseNumber: string;
  status: CartaPorteStatus;
  cancellationReasonCode?: string;
  replacementUuid?: string;
  cancelledAtUtc?: string;
  cancellationUser?: string;
  customerBusinessName: string;
  customerRfc: string;
  totalFreightAmount: number;
  totalVatAmount: number;
  totalRetentionAmount: number;
  notes: string;
  cargoItems: CartaPorteCargoItemDto[];
  locationStops: CartaPorteLocationStopDto[];
  corporateAddenda?: CustomerCorporateAddendaDto;
}

export interface ThirdPartyCartaPorteValidationDto {
  id: number;
  companyId: number;
  thirdPartyCarrierId?: number;
  providerRfc: string;
  providerBusinessName: string;
  satUuid: string;
  idCCP: string;
  stampedDate: string;
  subtotalFreight: number;
  vatTransferred16: number;
  vatRetained4: number;
  totalAmount: number;
  hasValidCartaPorteComplement: boolean;
  isRetention4PercentCompliant: boolean;
  satStatus: string;
  validationSummary: string;
  isApprovedForPayment: boolean;
  approvedAtUtc?: string;
  approvedBy?: string;
}

export interface CreateCartaPorteDocumentDto {
  companyId: number;
  assignmentOrderId?: number;
  series: string;
  folio: string;
  cfdiType: CartaPorteCfdiType;
  isInternationalTransport: boolean;
  customsPortCode?: string;
  totalDistanceCoveredKm: number;
  vehicleConfigurationCode: string;
  vehicleLicensePlate: string;
  trailerLicensePlate?: string;
  driverFullName: string;
  driverRfc: string;
  driverLicenseNumber?: string;
  customerBusinessName: string;
  customerRfc: string;
  totalFreightAmount: number;
  notes?: string;
}
