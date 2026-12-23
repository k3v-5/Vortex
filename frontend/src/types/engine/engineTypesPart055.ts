// Vortex ERP - Modular Engine Types Part 55
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CartaPorte31Status, CartaPorteLocationType } from './engineTypesPart054';

export interface CartaPorteLocationDetailDto {
  id: number;
  cartaPorteComprobanteId: number;
  locationType: CartaPorteLocationType;
  sequenceNumber: number;
  locationIdSat: string;
  locationName: string;
  rfcRemitenteDestinatario: string;
  nombreRemitenteDestinatario: string;
  scheduledDateUtc: string;
  postalCode: string;
  state: string;
  city: string;
  municipality?: string | null;
  colony?: string | null;
  streetAddress: string;
  distanceKmFromPrevious: number;
  latitude?: number | null;
  longitude?: number | null;
  notes?: string | null;
  createdAtUtc: string;
}

export interface CartaPorteHighwayStretchDto {
  id: number;
  cartaPorteComprobanteId: number;
  stretchOrder: number;
  originLocationName: string;
  destinationLocationName: string;
  distanceKm: number;
  isFederalJurisdiction: boolean;
  highwayCode?: string | null;
  estimatedTravelTimeMinutes: number;
  isHazardousMaterialRoute: boolean;
  isCriticalSecurityRoute: boolean;
  hasTollBooths: boolean;
  tollsCount: number;
  expectedTollCostMxn: number;
  createdAtUtc: string;
}

export interface CartaPorteGoodItemDto {
  id: number;
  cartaPorteComprobanteId: number;
  satProductServiceCode: string;
  description: string;
  quantity: number;
  satUnitCode: string;
  unitOfMeasure: string;
  weightKg: number;
  volumeM3?: number | null;
  packagingTypeSat: string;
  isHazardousMaterial: boolean;
  hazMatCode?: string | null;
  hazMatPackagingGroup?: string | null;
  estimatedValueMxn: number;
  customsPedimentoNumber?: string | null;
  sectorCofepris?: string | null;
  originLocationIdSat: string;
  destinationLocationIdSat: string;
  createdAtUtc: string;
}

export interface CartaPorteCancellationLogDto {
  id: number;
  companyId: number;
  cartaPorteComprobanteId: number;
  folio: string;
  uuid: string;
  cancellationReasonCode: string;
  replacementUuid?: string | null;
  requestedByUser: string;
  requestedAtUtc: string;
  satAcknowledgementHash: string;
  status: string;
  notes?: string | null;
}

export interface CartaPorte31ComprobanteDto {
  id: number;
  companyId: number;
  folio: string;
  serie: string;
  version: string;
  idCCP: string;
  tipoComprobante: string;
  assignmentOrderId?: number | null;
  assignmentOrderFolio?: string | null;
  customerId: number;
  customerRfc: string;
  customerLegalName: string;
  originLocationCode: string;
  originLocationName: string;
  destinationLocationCode: string;
  destinationLocationName: string;
  totalDistanceKm: number;
  totalWeightKg: number;
  totalGrossVehicleWeightKg: number;
  isInternationalTransport: boolean;
  customsRegimeSat?: string | null;
  hasReverseLogistics: boolean;
  tractorUnitId: number;
  tractorUnitCode: string;
  tractorLicensePlate: string;
  sctPermitNumber: string;
  sctPermitType: string;
  vehicleConfigurationSat: string;
  trailer1Id?: number | null;
  trailer1Code?: string | null;
  trailer1LicensePlate?: string | null;
  trailer1SubtypeSat?: string | null;
  trailer2Id?: number | null;
  trailer2Code?: string | null;
  trailer2LicensePlate?: string | null;
  trailer2SubtypeSat?: string | null;
  driverEmployeeId: number;
  driverFullName: string;
  driverRfc: string;
  driverFederalLicense: string;
  civilLiabilityInsurer: string;
  civilLiabilityPolicyNumber: string;
  environmentalInsurer?: string | null;
  environmentalPolicyNumber?: string | null;
  cargoInsurer?: string | null;
  cargoPolicyNumber?: string | null;
  subtotal: number;
  vatPercentage: number;
  vatAmount: number;
  vatRetentionPercentage: number;
  vatRetentionAmount: number;
  totalAmount: number;
  currency: string;
  status: CartaPorte31Status;
  pacUuid?: string | null;
  pacCertificateNumber?: string | null;
  pacStampedAtUtc?: string | null;
  satDigitalSeal?: string | null;
  qrCodeData?: string | null;
  pacErrorMessage?: string | null;
  stampingAttempts: number;
  cancellationReasonSat?: string | null;
  cancellationReplacementUuid?: string | null;
  cancelledAtUtc?: string | null;
  cancelledByUser?: string | null;
  cancellationAcknowledgementSha256?: string | null;
  notes?: string | null;
  createdAtUtc: string;
  locations: CartaPorteLocationDetailDto[];
  highwayStretches: CartaPorteHighwayStretchDto[];
  goods: CartaPorteGoodItemDto[];
}

export interface CartaPorteSummaryDto {
  totalComprobantes: number;
  borradorCount: number;
  validadoListoTimbrarCount: number;
  timbradoSatCount: number;
  errorTimbradoCount: number;
  canceladoCount: number;
  totalDistanciaRecorridaKm: number;
  totalMontoFacturadoMxn: number;
}

export interface CreateCartaPorteComprobanteDto {
  companyId: number;
  tipoComprobante: string;
  assignmentOrderId?: number | null;
  assignmentOrderFolio?: string | null;
  customerId: number;
  customerRfc: string;
  customerLegalName: string;
  originLocationCode: string;
  originLocationName: string;
  destinationLocationCode: string;
  destinationLocationName: string;
  totalDistanceKm: number;
  totalWeightKg: number;
  totalGrossVehicleWeightKg: number;
  isInternationalTransport: boolean;
  customsRegimeSat?: string | null;
  hasReverseLogistics: boolean;
  tractorUnitId: number;
  tractorUnitCode: string;
  tractorLicensePlate: string;
  sctPermitNumber: string;
  sctPermitType: string;
  vehicleConfigurationSat: string;
  trailer1Id?: number | null;
  trailer1Code?: string | null;
  trailer1LicensePlate?: string | null;
  trailer1SubtypeSat?: string | null;
  trailer2Id?: number | null;
  trailer2Code?: string | null;
  trailer2LicensePlate?: string | null;
  trailer2SubtypeSat?: string | null;
  driverEmployeeId: number;
  driverFullName: string;
  driverRfc: string;
  driverFederalLicense: string;
  civilLiabilityInsurer: string;
  civilLiabilityPolicyNumber: string;
  environmentalInsurer?: string | null;
  environmentalPolicyNumber?: string | null;
  cargoInsurer?: string | null;
  cargoPolicyNumber?: string | null;
  subtotal: number;
  currency?: string | null;
  notes?: string | null;
  createdByUser: string;
}

export interface UpdateCartaPorteStatusDto {
  id: number;
  newStatus: CartaPorte31Status;
  notes?: string | null;
  updatedByUser: string;
}

export interface AddCartaPorteLocationDto {
  cartaPorteComprobanteId: number;
  locationType: CartaPorteLocationType;
  sequenceNumber: number;
  locationIdSat: string;
  locationName: string;
  rfcRemitenteDestinatario: string;
  nombreRemitenteDestinatario: string;
  scheduledDateUtc: string;
  postalCode: string;
  state: string;
  city: string;
  municipality?: string | null;
  colony?: string | null;
  streetAddress: string;
  distanceKmFromPrevious: number;
  latitude?: number | null;
  longitude?: number | null;
}
