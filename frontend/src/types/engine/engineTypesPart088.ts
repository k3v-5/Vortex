// Vortex ERP - Modular Engine Types Part 88
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { InspectionTypeCategory, TowingEquipmentStatus, TowingEquipmentType } from './engineTypesPart087';

export interface MaintenanceTaskItemDto {
  id: number;
  companyId: number;
  maintenanceOrderId: number;
  taskCode: string;
  taskName: string;
  taskCategory: string;
  isPreventive: boolean;
  standardLaborMinutes: number;
  actualLaborMinutes: number;
  costLaborMxn: number;
  costPartsMxn: number;
  isCompleted: boolean;
  technicianNotes: string;
  createdAtUtc: string;
}

export interface CreateMaintenanceTaskItemRequest {
  maintenanceOrderId: number;
  taskCode: string;
  taskName: string;
  taskCategory: string;
  isPreventive: boolean;
  standardLaborMinutes: number;
  actualLaborMinutes: number;
  costLaborMxn: number;
  costPartsMxn: number;
  technicianNotes: string;
}

export interface ReeferTelemetryLogDto {
  id: number;
  companyId: number;
  equipmentId: number;
  equipmentCode: string;
  readingTimestampUtc: string;
  currentTemperatureCelsius: number;
  setPointTemperatureCelsius: number;
  supplyAirTemperatureCelsius: number;
  returnAirTemperatureCelsius: number;
  ambientTemperatureCelsius: number;
  operatingMode: string;
  engineHoursTotal: number;
  fuelLevelPercent: number;
  alarmCode?: string;
  isTemperatureDeviationExceeded: boolean;
  gpsLatitude?: number;
  gpsLongitude?: number;
  createdAtUtc: string;
}

export interface RecordReeferTelemetryRequest {
  equipmentId: number;
  currentTemperatureCelsius: number;
  setPointTemperatureCelsius: number;
  supplyAirTemperatureCelsius: number;
  returnAirTemperatureCelsius: number;
  ambientTemperatureCelsius: number;
  operatingMode: string;
  engineHoursTotal: number;
  fuelLevelPercent: number;
  alarmCode?: string;
  gpsLatitude?: number;
  gpsLongitude?: number;
}

export interface EquipmentInspectionRecordDto {
  id: number;
  companyId: number;
  equipmentId: number;
  equipmentCode: string;
  inspectionFolio: string;
  inspectionType: InspectionTypeCategory;
  inspectionDateUtc: string;
  inspectorName: string;
  yardLocation: string;
  tiresConditionOk: boolean;
  minTreadDepthMeasuredMm: number;
  brakesConditionOk: boolean;
  lightsElectricalOk: boolean;
  floorAndRoofIntegrityOk: boolean;
  doorsAndHingesOk: boolean;
  reeferOperationOk: boolean;
  fifthWheelAndKingpinOk: boolean;
  ctpat17PointSecurityPassed: boolean;
  defectsIdentifiedCount: number;
  canDispatch: boolean;
  remarks: string;
  digitalSignatureSha256: string;
  createdAtUtc: string;
}

export interface CreateEquipmentInspectionRequest {
  equipmentId: number;
  inspectionType: InspectionTypeCategory;
  inspectorName: string;
  yardLocation: string;
  tiresConditionOk: boolean;
  minTreadDepthMeasuredMm: number;
  brakesConditionOk: boolean;
  lightsElectricalOk: boolean;
  floorAndRoofIntegrityOk: boolean;
  doorsAndHingesOk: boolean;
  reeferOperationOk: boolean;
  fifthWheelAndKingpinOk: boolean;
  ctpat17PointSecurityPassed: boolean;
  defectsIdentifiedCount: number;
  remarks: string;
}

export interface TrailerMaintenanceKpisDto {
  totalTrailersAndDollys: number;
  availableForDispatchCount: number;
  inWorkshopCount: number;
  scheduledPreventiveCount: number;
  activeFullCouplingsCount: number;
  reeferUnitsCount: number;
  activeTemperatureAlarmsCount: number;
  maintenanceCompliancePercentage: number;
}

export interface TrailerMaintenancePagedFilterRequest {
  page?: number;
  pageSize?: number;
  searchTerm?: string;
  equipmentType?: TowingEquipmentType;
  status?: TowingEquipmentStatus;
  hasReeferUnit?: boolean;
  yardLocation?: string;
}

export interface BulkFuelStorageTankDto {
  id: number;
  companyId: number;
  tankCode: string;
  tankName: string;
  yardLocation: string;
  fuelType: string;
  nominalCapacityLiters: number;
  safeOperationalCapacityLiters: number;
  currentVolumeLiters: number;
  currentVolumeCompensated15CLiters: number;
  currentWaterLevelMm: number;
  currentTemperatureCelsius: number;
  criticalLowLevelThresholdLiters: number;
  highLevelAlarmThresholdLiters: number;
  hasVeederRootTelemetryProbe: boolean;
  telemetryProbeModel: string;
  telemetryProbeSerialNumber: string;
  lastAforoCalibrationDateUtc?: string;
  aforoCertificateFolio: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateBulkFuelStorageTankRequest {
  tankCode: string;
  tankName: string;
  yardLocation: string;
  fuelType: string;
  nominalCapacityLiters: number;
  safeOperationalCapacityLiters: number;
  currentVolumeLiters: number;
  currentWaterLevelMm: number;
  currentTemperatureCelsius: number;
  criticalLowLevelThresholdLiters: number;
  highLevelAlarmThresholdLiters: number;
  hasVeederRootTelemetryProbe: boolean;
  telemetryProbeModel?: string;
  telemetryProbeSerialNumber?: string;
  aforoCertificateFolio?: string;
}

export interface BulkFuelReceptionDto {
  id: number;
  companyId: number;
  receptionFolio: string;
  storageTankId: number;
  tankCode: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  remisionFolio: string;
  supplierInvoiceUuid: string;
  invoicedLiters: number;
  invoicedUnitPriceMxn: number;
  totalInvoicedAmountMxn: number;
  carrierTruckPlates: string;
  pipaEconomicNumber: string;
  pipaDriverName: string;
  grossWeightKg: number;
  tareWeightKg: number;
  netWeightKg: number;
  calculatedDensityKgPerLiter: number;
  probeVolumeBeforeDischargeLiters: number;
  probeVolumeAfterDischargeLiters: number;
  physicalLitersReceived: number;
  dischargeTemperatureCelsius: number;
  volumeCorrectionFactorVcf: number;
  compensatedLiters15C: number;
  volumeDiscrepancyLiters: number;
  discrepancyPercentage: number;
  waterContaminationTestPassed: boolean;
  measuredWaterMm: number;
  qualityInspectionPassed: boolean;
  digitalSealSha256: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateBulkFuelReceptionRequest {
  storageTankId: number;
  vendorId: number;
  vendorName: string;
  vendorRfc?: string;
  remisionFolio?: string;
  supplierInvoiceUuid?: string;
  invoicedLiters: number;
  invoicedUnitPriceMxn: number;
  carrierTruckPlates?: string;
  pipaEconomicNumber?: string;
  pipaDriverName?: string;
  grossWeightKg: number;
  tareWeightKg: number;
  probeVolumeBeforeDischargeLiters: number;
  probeVolumeAfterDischargeLiters: number;
  dischargeTemperatureCelsius: number;
  measuredWaterMm: number;
}
