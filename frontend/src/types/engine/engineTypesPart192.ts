// Vortex ERP - Modular Engine Types Part 192
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface FreightShipmentTrackingDto {
  id: number;
  companyId: number;
  shipmentFolio: string;
  orderId: number;
  customerId: number;
  customerName: string;
  originCity: string;
  destinationCity: string;
  currentStatus: string;
  vehicleUnitEconomic: string;
  trailerEconomic: string;
  operatorName: string;
  scheduledPickupUtc: string;
  actualPickupUtc?: string | null;
  estimatedDeliveryUtc: string;
  actualDeliveryUtc?: string | null;
  totalDistanceKm: number;
  progressPercent: number;
  lastKnownLatitude?: number | null;
  lastKnownLongitude?: number | null;
  currentTemperatureCelsius?: number | null;
  isHazmat: boolean;
  isTemperatureControlled: boolean;
  destinationAddress: string;
}

export interface CreateFreightShipmentRequest {
  shipmentFolio: string;
  orderId: number;
  customerId: number;
  customerName: string;
  originCity: string;
  destinationCity: string;
  vehicleUnitEconomic: string;
  trailerEconomic: string;
  operatorName: string;
  scheduledPickupUtc: string;
  estimatedDeliveryUtc: string;
  totalDistanceKm: number;
  isHazmat: boolean;
  isTemperatureControlled: boolean;
  destinationAddress: string;
}

export interface GpsAssetPositionDto {
  id: number;
  companyId: number;
  vehicleUnitEconomic: string;
  trailerEconomic: string;
  shipmentId?: number | null;
  latitude: number;
  longitude: number;
  speedKmh: number;
  headingDegrees: number;
  timestampUtc: string;
  batteryPercent: number;
  ignitionOn: boolean;
  nearestLocationName: string;
  geocodedAddress: string;
  telematicsProvider: string;
  temperatureSensorsAvg?: number | null;
}

export interface RecordGpsPositionRequest {
  vehicleUnitEconomic: string;
  trailerEconomic: string;
  shipmentId?: number | null;
  latitude: number;
  longitude: number;
  speedKmh: number;
  headingDegrees: number;
  batteryPercent: number;
  ignitionOn: boolean;
  nearestLocationName: string;
  geocodedAddress: string;
  telematicsProvider: string;
  temperatureSensorsAvg?: number | null;
}

export interface FreightCheckpointEventDto {
  id: number;
  companyId: number;
  shipmentId: number;
  shipmentFolio: string;
  eventCode: string;
  eventDescription: string;
  eventTimeUtc: string;
  locationName: string;
  latitude?: number | null;
  longitude?: number | null;
  recordedBy: string;
  isDeviation: boolean;
  comments: string;
}

export interface RecordCheckpointEventRequest {
  shipmentId: number;
  eventCode: string;
  eventDescription: string;
  locationName: string;
  latitude?: number | null;
  longitude?: number | null;
  recordedBy: string;
  isDeviation: boolean;
  comments: string;
}

export interface DeliveryProofEvidenceDto {
  id: number;
  companyId: number;
  shipmentId: number;
  shipmentFolio: string;
  customerId: number;
  documentType: string;
  originalFileName: string;
  storageRelativePath: string;
  fileSizeBytes: number;
  fileSha256Hash: string;
  receivedByPersonName: string;
  receiverComments: string;
  evidenceCapturedUtc: string;
  isValidatedByAudit: boolean;
}

export interface RegisterDeliveryProofRequest {
  shipmentId: number;
  customerId: number;
  documentType: string;
  originalFileName: string;
  storageRelativePath: string;
  fileSizeBytes: number;
  fileSha256Hash: string;
  receivedByPersonName: string;
  receiverComments: string;
}

export interface SuatSecurityAlertDto {
  id: number;
  companyId: number;
  shipmentId: number;
  shipmentFolio: string;
  vehicleUnitEconomic: string;
  alertType: string;
  severity: string;
  triggeredAtUtc: string;
  latitude: number;
  longitude: number;
  locationDescription: string;
  isResolved: boolean;
  resolvedAtUtc?: string | null;
  resolutionNotes: string;
  resolvedBy: string;
}

export interface ResolveSuatAlertRequest {
  alertId: number;
  resolutionNotes: string;
  resolvedBy: string;
}

export interface CustomerAccountStatementItemDto {
  id: number;
  companyId: number;
  customerId: number;
  customerName: string;
  invoiceFolio: string;
  fiscalUuid: string;
  issueDate: string;
  dueDate: string;
  totalAmount: number;
  balancePending: number;
  currency: string;
  status: string;
  overdueDays: number;
}

export interface CustomerPaymentReceiptDto {
  id: number;
  companyId: number;
  customerId: number;
  paymentFolio: string;
  paymentDate: string;
  totalPaidAmount: number;
  currency: string;
  paymentMethodSat: string;
  bankName: string;
  transactionReference: string;
  associatedInvoices: string;
}

export interface CustomerGeofenceLocationDto {
  id: number;
  companyId: number;
  customerId: number;
  locationName: string;
  locationType: string;
  latitude: number;
  longitude: number;
  radiusMeters: number;
  fullAddress: string;
  notifyOnEntry: boolean;
  notifyOnExit: boolean;
  isActive: boolean;
}

export interface CreateCustomerGeofenceRequest {
  customerId: number;
  locationName: string;
  locationType: string;
  latitude: number;
  longitude: number;
  radiusMeters: number;
  fullAddress: string;
  notifyOnEntry: boolean;
  notifyOnExit: boolean;
}

export interface CustomerPortalKpisDto {
  totalActivePortalUsers: number;
  activeShipmentsInTransit: number;
  deliveredOnTimeCount: number;
  verifiedPodEvidencesCount: number;
  activeSuatSecurityAlerts: number;
  onTimeDeliveryPercentage: number;
}

export interface PricingAgreementKpisDto {
  activeCommercialAgreementsCount: number;
  pendingQuotesCount: number;
  acceptedQuotesThisMonthCount: number;
  averageProfitMarginPercent: number;
  totalAgreedPipelineAmount: number;
}
