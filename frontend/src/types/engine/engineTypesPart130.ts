// Vortex ERP - Modular Engine Types Part 130
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateWorkshopAppointmentDto {
  vehicleId: number;
  economicNumber: string;
  planId: number;
  workshopFacilityName: string;
  assignedBaySlot: string;
  scheduledStartUtc: string;
  scheduledEndUtc: string;
  assignedLeadMechanic: string;
  remarks?: string;
}

export interface WorkshopNoticeOfFaultDto {
  id: number;
  companyId: number;
  noticeFolio: string;
  vehicleId: number;
  economicNumber: string;
  operatorWorkerId?: number | null;
  operatorName: string;
  systemId?: number | null;
  systemName?: string | null;
  severity: string;
  reportedLocationDesc: string;
  latitude: number;
  longitude: number;
  diagnosticTroubleCodes: string;
  operatorComments: string;
  status: string;
  requiresRoadRescue: boolean;
  resultingWorkOrderId?: number | null;
  createdAtUtc: string;
}

export interface CreateWorkshopNoticeOfFaultDto {
  vehicleId: number;
  economicNumber: string;
  operatorWorkerId?: number | null;
  operatorName: string;
  systemId?: number | null;
  severity: string;
  reportedLocationDesc: string;
  latitude: number;
  longitude: number;
  diagnosticTroubleCodes: string;
  operatorComments: string;
  requiresRoadRescue: boolean;
}

export interface MaintenanceAssociatedPartDto {
  id: number;
  billableOrderId: number;
  partNumber: string;
  partDescription: string;
  brand: string;
  quantity: number;
  unitOfMeasure: string;
  unitCost: number;
  unitPriceCharged: number;
  lineSubtotal: number;
  warehouseLocationCode: string;
  isOemCertified: boolean;
}

export interface MaintenanceBillableOrderDto {
  id: number;
  companyId: number;
  workOrderFolio: string;
  vehicleId: number;
  economicNumber: string;
  isExternalClientVehicle: boolean;
  clientBeneficiaryId?: number | null;
  clientName: string;
  clientTaxId: string;
  quotedLaborHours: number;
  laborHourlyRate: number;
  laborSubtotal: number;
  partsSubtotal: number;
  subtotalAmount: number;
  taxIvaAmount: number;
  totalAmount: number;
  billingStatus: string;
  satFiscalUuid?: string | null;
  billedDateUtc?: string | null;
  authorizationTokenHmac?: string | null;
  associatedParts: MaintenanceAssociatedPartDto[];
}

export interface CreateMaintenanceBillableOrderDto {
  workOrderFolio: string;
  vehicleId: number;
  economicNumber: string;
  isExternalClientVehicle: boolean;
  clientBeneficiaryId?: number | null;
  clientName: string;
  clientTaxId: string;
  quotedLaborHours: number;
  laborHourlyRate: number;
  partsSubtotal: number;
}

export interface AddAssociatedPartDto {
  billableOrderId: number;
  partNumber: string;
  partDescription: string;
  brand: string;
  quantity: number;
  unitOfMeasure: string;
  unitCost: number;
  unitPriceCharged: number;
  warehouseLocationCode: string;
  isOemCertified: boolean;
}

export interface CfdiCartaPorteDocumentDto {
  id: number;
  companyId: number;
  folio: string;
  series: string;
  ccpVersion: string;
  documentType: string;
  relatedTripOrderId?: number | null;
  tripReferenceFolio: string;
  economicNumber: string;
  vehiclePlates: string;
  operatorName: string;
  operatorTaxId: string;
  clientName: string;
  clientTaxId: string;
  totalDistanceKm: number;
  totalGrossWeightKg: number;
  subtotalAmount: number;
  taxIvaAmount: number;
  taxRetainedAmount: number;
  totalAmount: number;
  stampingStatus: string;
  satFiscalUuid?: string | null;
  stampedAtUtc?: string | null;
  digitalStampSat?: string | null;
  digitalStampEmisor?: string | null;
  originalString?: string | null;
  qrCodeUrl?: string | null;
  pacProviderName?: string | null;
  notes?: string | null;
  createdAtUtc: string;
  locations: CartaPorteLocationDto[];
  merchandises: CartaPorteMerchandiseDto[];
  federalTransport?: CartaPorteFederalTransportDto | null;
  insurance?: CartaPorteInsuranceDto | null;
}

export interface CartaPorteLocationDto {
  id: number;
  cartaPorteDocumentId: number;
  locationType: string;
  sequenceOrder: number;
  locationCodeIdSat: string;
  taxIdRfc: string;
  nameOrBusinessName: string;
  estimatedDateTimeUtc: string;
  distanceTraveledKm: number;
  street: string;
  exteriorNumber: string;
  interiorNumber?: string | null;
  colonyName: string;
  municipalityName: string;
  stateCode: string;
  countryCode: string;
  postalCode: string;
}

export interface CartaPorteMerchandiseDto {
  id: number;
  cartaPorteDocumentId: number;
  satProductCode: string;
  description: string;
  quantity: number;
  satUnitCode: string;
  weightInKg: number;
  declaredValueAmount: number;
  currencyCode: string;
  isHazardousMaterial: boolean;
  hazardousMaterialCode?: string | null;
  packagingCode?: string | null;
  tariffFractionCode?: string | null;
  foreignTradeUuid?: string | null;
}

export interface CartaPorteFederalTransportDto {
  id: number;
  cartaPorteDocumentId: number;
  sctPermitType: string;
  sctPermitNumber: string;
  vehicleConfigurationSat: string;
  licensePlates: string;
  modelYear: number;
  grossVehicleWeightTons: number;
  trailer1SubtypeSat?: string | null;
  trailer1Plates?: string | null;
  trailer2SubtypeSat?: string | null;
  trailer2Plates?: string | null;
}

export interface CartaPorteTransportFigureDto {
  id: number;
  companyId: number;
  cartaPorteDocumentId: number;
  figureTypeSat: string;
  taxIdRfc: string;
  fullName: string;
  driverLicenseNumber?: string | null;
  countryCode?: string | null;
  stateCode?: string | null;
  postalCode?: string | null;
}

export interface CartaPorteInsuranceDto {
  id: number;
  cartaPorteDocumentId: number;
  civilLiabilityInsurer: string;
  civilLiabilityPolicyNumber: string;
  environmentalInsurer?: string | null;
  environmentalPolicyNumber?: string | null;
  cargoInsurer?: string | null;
  cargoPolicyNumber?: string | null;
  insuranceCoverageAmount: number;
}

export interface CfdiCartaPorteCancellationLogDto {
  id: number;
  companyId: number;
  cartaPorteDocumentId: number;
  folio: string;
  satFiscalUuid: string;
  cancellationReasonCode: string;
  substitutionSatUuid?: string | null;
  requestedByUserName: string;
  justificationComments: string;
  satCancellationStatus: string;
  satAcknowledgmentXml?: string | null;
  cancelledAtUtc: string;
}
