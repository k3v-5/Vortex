// Vortex ERP - Modular Engine Types Part 17
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateInspectionItemRequest {
  systemCategory: string;
  itemConcept: string;
  conditionStatus: string;
  defectDescription?: string;
  correctiveAction?: string;
}

export interface CreateInspectionRequest {
  unitId: number;
  economicNumber: string;
  operatorId?: number;
  operatorName?: string;
  inspectorName: string;
  inspectionDateUtc: string;
  odometerKm: number;
  inspectionType: string;
  comments?: string;
  uvaDictamenFolio?: string;
  uvaVerificationCenter?: string;
  uvaHologramNumber?: string;
  uvaValidityExpirationDateUtc?: string;
  items: CreateInspectionItemRequest[];
}

export interface DriverElectronicLogRecordDto {
  id: number;
  logFolio: string;
  operatorId: number;
  operatorName: string;
  unitId: number;
  economicNumber: string;
  tripAssignmentFolio?: string;
  dutyStatus: string; 
  startTimeUtc: string;
  endTimeUtc?: string;
  durationMinutes: number;
  continuousDrivingMinutes: number;
  accumulated24hDrivingMinutes: number;
  restPeriodMinutes: number;
  weeklyAccumulatedHours: number;
  locationName: string;
  latitude: number;
  longitude: number;
  violationType: string; 
  isAlertActive: boolean;
  supervisorAcknowledgmentNotes?: string;
  acknowledgedBy?: string;
  createdAtUtc: string;
}

export interface RegisterDriverDutyStatusRequest {
  operatorId: number;
  operatorName: string;
  unitId: number;
  economicNumber: string;
  tripAssignmentFolio?: string;
  dutyStatus: string;
  startTimeUtc: string;
  durationMinutes: number;
  continuousDrivingMinutes: number;
  accumulated24hDrivingMinutes: number;
  restPeriodMinutes: number;
  weeklyAccumulatedHours: number;
  locationName?: string;
  latitude: number;
  longitude: number;
  supervisorAcknowledgmentNotes?: string;
}

export interface AcknowledgeDriverLogAlertRequest {
  notes: string;
  acknowledgedBy: string;
}

export interface SctRegulatoryPermitDto {
  id: number;
  permitFolio: string;
  permitType: string;
  unitId?: number;
  economicNumber?: string;
  trailerId?: number;
  issuedByAuthority: string;
  issuedDateUtc: string;
  expirationDateUtc: string;
  status: string; 
  documentUrl?: string;
  notes?: string;
}

export interface RegisterSctPermitRequest {
  permitFolio: string;
  permitType: string;
  unitId?: number;
  economicNumber?: string;
  trailerId?: number;
  issuedByAuthority: string;
  issuedDateUtc: string;
  expirationDateUtc: string;
  documentUrl?: string;
  notes?: string;
}

export interface NormativeComplianceSummaryDto {
  totalInspectionsCount: number;
  outOfServiceUnitsCount: number;
  approvedInspectionsCount: number;
  overweightAuditsCount: number;
  activeEldAlertsCount: number;
  expiredPermitsCount: number;
  pendingMaintenanceOrdersCount: number;
}

export interface FuelStorageTankDto {
  id: number;
  companyId: number;
  tankCode: string;
  tankName: string;
  yardLocationId: number;
  yardLocationName: string;
  fuelType: string;
  totalCapacityLiters: number;
  currentVolumeLiters: number;
  safetyMinimumLiters: number;
  ullageCapacityLiters: number;
  probeTelemetryModel: string;
  currentTemperatureCelsius: number;
  waterHeightMm: number;
  lastTelemetrySyncUtc: string;
  profecoCalibrationCertificateFolio?: string;
  profecoCalibrationExpiryDateUtc?: string;
  status: string; 
}

export interface CreateFuelStorageTankRequest {
  tankCode: string;
  tankName: string;
  yardLocationId: number;
  yardLocationName: string;
  fuelType: string;
  totalCapacityLiters: number;
  safetyMinimumLiters: number;
  probeTelemetryModel: string;
  profecoCalibrationCertificateFolio?: string;
  profecoCalibrationExpiryDateUtc?: string;
}

export interface UpdateTankTelemetryRequest {
  currentVolumeLiters: number;
  currentTemperatureCelsius: number;
  waterHeightMm: number;
}

export interface YardTankRefillDto {
  id: number;
  companyId: number;
  refillFolio: string;
  tankId: number;
  tankCode: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  invoiceFolio: string;
  invoiceUuid?: string;
  deliveryPipaPlate: string;
  deliveryPipaEconomicNumber?: string;
  pipaDriverName?: string;
  grossWeightKg: number;
  tareWeightKg: number;
  netWeightKg: number;
  fuelDensityCalculated: number;
  litersInvoiced: number;
  litersBeforeRefill: number;
  litersAfterRefill: number;
  litersReceivedPhysical: number;
  volumeDiscrepancyLiters: number;
  discrepancyPercentage: number;
  unitPriceNet: number;
  subtotal: number;
  iepsAmount: number;
  ivaAmount: number;
  totalAmount: number;
  status: string; 
  observationNotes?: string;
  createdAtUtc: string;
}

export interface CreateYardTankRefillRequest {
  tankId: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  invoiceFolio: string;
  invoiceUuid?: string;
  deliveryPipaPlate: string;
  deliveryPipaEconomicNumber?: string;
  pipaDriverName?: string;
  grossWeightKg: number;
  tareWeightKg: number;
  litersInvoiced: number;
  litersBeforeRefill: number;
  litersAfterRefill: number;
  unitPriceNet: number;
  subtotal: number;
  iepsAmount: number;
  ivaAmount: number;
  totalAmount: number;
  observationNotes?: string;
}

export interface FuelDispenserTransactionDto {
  id: number;
  companyId: number;
  transactionFolio: string;
  tankId: number;
  tankCode: string;
  dispenserHoseCode: string;
  unitId: number;
  economicNumber: string;
  operatorId: number;
  operatorName: string;
  rfidCardNumber?: string;
  transactionDateUtc: string;
  odometerKm: number;
  ecmOdometerKm: number;
  odometerDiscrepancyKm: number;
  litersDispensed: number;
  unitCostPrice: number;
  totalCostAmount: number;
  previousOdometerKm: number;
  distanceTraveledKm: number;
  calculatedEfficiencyKmpl: number;
  efficiencyStatus: string; 
  photoEvidenceUrl?: string;
}
