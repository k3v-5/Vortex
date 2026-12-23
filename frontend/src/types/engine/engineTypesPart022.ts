// Vortex ERP - Modular Engine Types Part 22
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TripAdvanceDashboardSummaryDto {
  activeAdvancesCount: number;
  totalDisbursedMonthAmount: number;
  totalVouchedMonthAmount: number;
  pendingVouchersAmount: number;
  overdueVouchersCount: number;
  dualAuthorizationsPendingCount: number;
}

export interface ReeferUnitAssetDto {
  id: number;
  companyId: number;
  equipmentCode: string;
  serialNumber: string;
  brand: string;
  model: string;
  modelYear: number;
  refrigerantType: string;
  supportedZonesCount: number;
  engineHoursAccumulated: number;
  electricStandbyHoursAccumulated: number;
  assignedTrailerEconomicNumber: string;
  auxiliaryTankCapacityLiters: number;
  telematicsModemImei: string;
  operationalStatus: string;
  lastServiceDateUtc?: string;
  nextServiceDueHours?: number;
  notes: string;
}

export interface CreateReeferUnitAssetDto {
  equipmentCode: string;
  serialNumber: string;
  brand: string;
  model: string;
  modelYear: number;
  refrigerantType: string;
  supportedZonesCount: number;
  engineHoursAccumulated: number;
  assignedTrailerEconomicNumber: string;
  auxiliaryTankCapacityLiters: number;
  telematicsModemImei: string;
  notes: string;
}

export interface ColdChainTripOrderDto {
  id: number;
  companyId: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  reeferUnitAssetId: number;
  reeferEquipmentCode: string;
  unitEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  cargoType: string;
  temperatureZone: string;
  targetSetPointCelsius: number;
  minAllowedTemperatureCelsius: number;
  maxAllowedTemperatureCelsius: number;
  temperatureToleranceMarginCelsius: number;
  requiredReeferMode: string;
  cargoLoadingTemperatureCelsius?: number;
  isPreCoolingCertified: boolean;
  preCoolingCertifiedAtUtc?: string;
  preCoolingCertifiedBy?: string;
  currentReturnAirTempCelsius: number;
  currentSupplyAirTempCelsius: number;
  currentZone2TempCelsius?: number;
  currentAmbientTempCelsius: number;
  currentFuelLevelPercent: number;
  currentReeferOperatingMode: string;
  hasActiveThermalExcursion: boolean;
  thermalExcursionTotalMinutes: number;
  coldChainStatus: string;
  qualityObservationNotes?: string;
  createdAtUtc: string;
}

export interface CreateColdChainTripOrderDto {
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  reeferUnitAssetId: number;
  unitEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  cargoType: string;
  temperatureZone: string;
  targetSetPointCelsius: number;
  minAllowedTemperatureCelsius: number;
  maxAllowedTemperatureCelsius: number;
  requiredReeferMode: string;
  cargoLoadingTemperatureCelsius?: number;
  qualityObservationNotes?: string;
}

export interface ReeferTemperatureTelemetryDto {
  id: number;
  companyId: number;
  coldChainTripOrderId: number;
  reeferUnitAssetId: number;
  reeferEquipmentCode: string;
  telemetryTimestampUtc: string;
  latitude: number;
  longitude: number;
  setPointCelsius: number;
  returnAirTempCelsius: number;
  dischargeAirTempCelsius: number;
  zone2TempCelsius?: number;
  zone3TempCelsius?: number;
  ambientTempCelsius: number;
  operatingMode: string;
  engineSpeedMode: string;
  fuelLevelPercent: number;
  batteryVoltage: number;
  totalEngineHours: number;
  isDoorOpen: boolean;
  isAlarmActive: boolean;
  activeAlarmCodes?: string;
  isDeviationDetected: boolean;
}

export interface IngestReeferTelemetryDto {
  coldChainTripOrderId: number;
  reeferUnitAssetId: number;
  telemetryTimestampUtc: string;
  latitude: number;
  longitude: number;
  setPointCelsius: number;
  returnAirTempCelsius: number;
  dischargeAirTempCelsius: number;
  zone2TempCelsius?: number;
  ambientTempCelsius: number;
  operatingMode: string;
  engineSpeedMode: string;
  fuelLevelPercent: number;
  batteryVoltage: number;
  totalEngineHours: number;
  isDoorOpen: boolean;
  isAlarmActive: boolean;
  activeAlarmCodes?: string;
}

export interface ReeferFuelVoucherAndEfficiencyDto {
  id: number;
  companyId: number;
  coldChainTripOrderId: number;
  voucherFolio: string;
  reeferEquipmentCode: string;
  trailerEconomicNumber: string;
  operatorName: string;
  initialEngineHours: number;
  finalEngineHours: number;
  totalOperatingHours: number;
  loadedLiters: number;
  standardExpectedRateLitersPerHour: number;
  expectedConsumptionLiters: number;
  actualRateLitersPerHour: number;
  differenceLiters: number;
  fuelUnitPrice: number;
  totalCostAmount: number;
  excessiveConsumptionPenaltyAmount: number;
  efficiencyStatus: string;
  settlementResolutionNotes: string;
  validatedBy: string;
  validatedAtUtc?: string;
}

export interface RegisterReeferFuelVoucherDto {
  coldChainTripOrderId: number;
  reeferEquipmentCode: string;
  trailerEconomicNumber: string;
  operatorName: string;
  initialEngineHours: number;
  finalEngineHours: number;
  loadedLiters: number;
  fuelUnitPrice: number;
  validatedBy: string;
  settlementResolutionNotes: string;
}

export interface PreCoolingInspectionCertificateDto {
  id: number;
  companyId: number;
  certificateFolio: string;
  trailerEconomicNumber: string;
  reeferEquipmentCode: string;
  inspectionYardLocation: string;
  inspectionDateUtc: string;
  ambientTemperatureCelsius: number;
  initialBoxTemperatureCelsius: number;
  targetPreCoolTemperatureCelsius: number;
  finalPreCoolTemperatureCelsius: number;
  preCoolingDurationMinutes: number;
  areDoorSealsIntact: boolean;
  areAirChutesInstalledAndFunctional: boolean;
  isDrainCleanAndUnobstructed: boolean;
  isFloorGroovedForAirflow: boolean;
  isInspectionApproved: boolean;
  inspectorFullName: string;
  observations: string;
}

export interface CreatePreCoolingInspectionCertificateDto {
  trailerEconomicNumber: string;
  reeferEquipmentCode: string;
  inspectionYardLocation: string;
  ambientTemperatureCelsius: number;
  initialBoxTemperatureCelsius: number;
  targetPreCoolTemperatureCelsius: number;
  finalPreCoolTemperatureCelsius: number;
  preCoolingDurationMinutes: number;
  areDoorSealsIntact: boolean;
  areAirChutesInstalledAndFunctional: boolean;
  isDrainCleanAndUnobstructed: boolean;
  isFloorGroovedForAirflow: boolean;
  isInspectionApproved: boolean;
  inspectorFullName: string;
  observations: string;
}

export interface ReeferColdChainDashboardSummaryDto {
  activeReeferTripsCount: number;
  monitoredReefersCount: number;
  activeThermalExcursionsCount: number;
  averageFleetTemperatureCelsius: number;
  totalReeferFuelLoadedMonthLiters: number;
  totalFuelEfficiencyLossPenaltyAmount: number;
  certifiedPreCoolingsTodayCount: number;
}
