// Vortex ERP - Modular Engine Types Part 117
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface EcmDownloadAuditRecordDto {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  driverId: number;
  driverFullName: string;
  downloadFolio: string;
  downloadDateUtc: string;
  engineBrand: string;
  ecmOdometrosKm: number;
  gpsOdometrosKm: number;
  engineTotalHours: number;
  idleHours: number;
  totalFuelConsumedLiters: number;
  idleFuelConsumedLiters: number;
  fuelPumpDispensedLiters: number;
  odometerDeviationPercentage: number;
  fuelEfficiencyKmPerLiter: number;
  allowedTolerancePercentage: number;
  excessFuelConsumedLiters: number;
  unitCostPerLiter: number;
  deductionAmountToDriver: number;
  auditStatus: string;
  reviewedBy?: string;
  reviewedAtUtc?: string;
  extractionCost: number;
  extractionCostStatus: string;
  notes?: string;
  eventsCount: number;
  attachmentsCount: number;
  createdAtUtc: string;
}

export interface RegisterEcmDownloadRequest {
  unitId: number;
  driverId: number;
  engineBrand: string;
  ecmOdometrosKm: number;
  gpsOdometrosKm: number;
  engineTotalHours: number;
  idleHours: number;
  totalFuelConsumedLiters: number;
  idleFuelConsumedLiters: number;
  fuelPumpDispensedLiters: number;
  unitCostPerLiter: number;
  extractionCost: number;
  driverResponsible: boolean;
  notes?: string;
}

export interface ReviewEcmAuditRequest {
  recordId: number;
  decisionStatus: string;
  finalDeductionAmount: number;
  reviewNotes: string;
}

export interface AuthorizeExtractionCostRequest {
  recordId: number;
  isAuthorized: boolean;
  authorizationNotes: string;
}

export interface EcmCriticalEngineEventDto {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  driverId: number;
  driverFullName: string;
  downloadRecordId?: number;
  eventTimestampUtc: string;
  eventType: string;
  metricValue: number;
  metricUnit: string;
  thresholdLimit: number;
  durationSeconds: number;
  latitude: number;
  longitude: number;
  geographicReference: string;
  severity: string;
  isResolved: boolean;
  resolutionComments?: string;
  createdAtUtc: string;
}

export interface LogCriticalEngineEventRequest {
  unitId: number;
  driverId: number;
  downloadRecordId?: number;
  eventType: string;
  metricValue: number;
  metricUnit: string;
  thresholdLimit: number;
  durationSeconds: number;
  latitude: number;
  longitude: number;
  geographicReference: string;
  resolutionComments?: string;
}

export interface ResolveCriticalEventRequest {
  eventId: number;
  resolutionComments: string;
}

export interface GpsExternalDeviceHardwareDto {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  providerName: string;
  deviceType: string;
  serialNumber: string;
  imei: string;
  simCardIccid: string;
  carrier: string;
  phoneNumber?: string;
  installationDateUtc: string;
  monthlyServiceCost: number;
  hardwareStatus: string;
  notes?: string;
  createdAtUtc: string;
}

export interface RegisterExternalGpsHardwareRequest {
  unitId: number;
  providerName: string;
  deviceType: string;
  serialNumber: string;
  imei: string;
  simCardIccid: string;
  carrier: string;
  phoneNumber?: string;
  monthlyServiceCost: number;
  notes?: string;
}

export interface UpdateHardwareStatusRequest {
  hardwareId: number;
  newStatus: string;
  notes?: string;
}

export interface GpsDeviceReplacementRequestDto {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  originalHardwareId: number;
  replacementFolio: string;
  failureReason: string;
  incidentDateUtc: string;
  estimatedReplacementCost: number;
  chargeToDriver: boolean;
  responsibleDriverId?: number;
  responsibleDriverFullName?: string;
  workshopDiagnosisNotes: string;
  approvalStatus: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  securityHmacToken?: string;
  newSerialNumber?: string;
  newImei?: string;
  createdAtUtc: string;
}

export interface RequestHardwareReplacementRequest {
  unitId: number;
  originalHardwareId: number;
  failureReason: string;
  estimatedReplacementCost: number;
  chargeToDriver: boolean;
  responsibleDriverId?: number;
  workshopDiagnosisNotes: string;
}

export interface AuthorizeHardwareReplacementRequest {
  requestId: number;
  isApproved: boolean;
  rejectionOrApprovalNotes: string;
}

export interface ConfirmHardwareInstallationRequest {
  requestId: number;
  newSerialNumber: string;
  newImei: string;
  installationNotes: string;
}

export interface EcmDownloadAttachmentDto {
  id: number;
  companyId: number;
  downloadRecordId: number;
  documentType: string;
  fileName: string;
  fileExtension: string;
  sizeBytes: number;
  storagePath: string;
  uploadedBy: string;
  uploadedAtUtc: string;
}

export interface UploadEcmAttachmentRequest {
  downloadRecordId: number;
  documentType: string;
  fileName: string;
  fileExtension: string;
  sizeBytes: number;
  storagePath: string;
}

export interface HistoricalPositionPointDto {
  timestampUtc: string;
  latitude: number;
  longitude: number;
  speedKmH: number;
  headingDegrees: number;
  ignitionOn: boolean;
  geographicReference: string;
  inSecureGeofence: boolean;
}

export interface LatestAssetPositionDto {
  unitId: number;
  unitEconomicNumber: string;
  assetType: string;
  providerName: string;
  latitude: number;
  longitude: number;
  speedKmH: number;
  ignitionOn: boolean;
  locationName: string;
  lastReportUtc: string;
  hasActivePanicAlert: boolean;
}

export interface EcmTelematicsDashboardDto {
  totalDownloadsThisMonth: number;
  disputedAuditsCount: number;
  totalDeductionsApplied: number;
  hardBrakingEventsCount: number;
  speedingAlertsCount: number;
  pendingReplacementsCount: number;
  activeGpsUnitsCount: number;
  latestPositions: LatestAssetPositionDto[];
}
