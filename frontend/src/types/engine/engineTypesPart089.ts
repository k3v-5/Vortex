// Vortex ERP - Modular Engine Types Part 89
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface FuelDispensaryPumpDto {
  id: number;
  companyId: number;
  storageTankId: number;
  tankCode: string;
  dispensaryCode: string;
  dispensaryName: string;
  brandModel: string;
  pumpSerialNumber: string;
  currentMechanicalTotalizerLiters: number;
  currentElectronicTotalizerLiters: number;
  flowRateLitersPerMinute: number;
  lastProverCalibrationDateUtc?: string;
  calibrationCertificateFolio: string;
  volumetricErrorPercentage: number;
  calibrationLeadSealFolio: string;
  isNom005Certified: boolean;
  isActive: boolean;
}

export interface CreateFuelDispensaryPumpRequest {
  storageTankId: number;
  dispensaryCode: string;
  dispensaryName: string;
  brandModel?: string;
  pumpSerialNumber?: string;
  initialMechanicalTotalizerLiters: number;
  initialElectronicTotalizerLiters: number;
  flowRateLitersPerMinute: number;
  calibrationCertificateFolio?: string;
  volumetricErrorPercentage: number;
  calibrationLeadSealFolio?: string;
}

export interface CalibrateDispensaryPumpRequest {
  dispensaryPumpId: number;
  mechanicalTotalizerReading: number;
  electronicTotalizerReading: number;
  proverMeasuredErrorPercentage: number;
  calibrationCertificateFolio: string;
  newLeadSealFolio: string;
  verifierTechnicianName: string;
}

export interface YardFuelDispensationDto {
  id: number;
  companyId: number;
  dispensationFolio: string;
  storageTankId: number;
  tankCode: string;
  dispensaryPumpId: number;
  dispensaryCode: string;
  tractorId: number;
  tractorCode: string;
  tractorLicensePlate: string;
  operatorId: number;
  operatorName: string;
  rfidTagOrVoucherCode: string;
  workOrderOrTripFolio: string;
  dispensationDateUtc: string;
  startTotalizerLiters: number;
  endTotalizerLiters: number;
  litersDispensed: number;
  odometerKm: number;
  engineHours: number;
  unitCostMxn: number;
  totalCostMxn: number;
  fuelTemperatureCelsius: number;
  digitalSignatureSha256: string;
  status: string;
}

export interface CreateYardFuelDispensationRequest {
  storageTankId: number;
  dispensaryPumpId: number;
  tractorId: number;
  tractorCode: string;
  tractorLicensePlate?: string;
  operatorId: number;
  operatorName: string;
  rfidTagOrVoucherCode?: string;
  workOrderOrTripFolio?: string;
  litersToDispense: number;
  odometerKm: number;
  engineHours: number;
}

export interface BulkFuelTransferDto {
  id: number;
  companyId: number;
  transferFolio: string;
  sourceTankId: number;
  sourceTankCode: string;
  sourceYardLocation: string;
  targetTankId: number;
  targetTankCode: string;
  targetYardLocation: string;
  transferDateUtc: string;
  transferredLitersSent: number;
  transferredLitersReceived: number;
  sourceTemperatureCelsius: number;
  targetTemperatureCelsius: number;
  inTransitLossLiters: number;
  lossPercentage: number;
  unitCostMxn: number;
  totalTransferAmountMxn: number;
  transportVehiclePlate: string;
  driverName: string;
  authorizedBy: string;
  confirmedBy: string;
  rejectionReason: string;
  digitalSealSha256: string;
  status: string;
}

export interface CreateBulkFuelTransferRequest {
  sourceTankId: number;
  targetTankId: number;
  transferredLitersSent: number;
  sourceTemperatureCelsius: number;
  transportVehiclePlate?: string;
  driverName: string;
  authorizedBy: string;
}

export interface ConfirmBulkFuelTransferRequest {
  transferId: number;
  transferredLitersReceived: number;
  targetTemperatureCelsius: number;
  confirmedBy: string;
  notes?: string;
}

export interface RejectBulkFuelTransferRequest {
  transferId: number;
  rejectionReason: string;
  rejectedBy: string;
}

export interface VeederRootAnnex30ReconciliationDto {
  id: number;
  companyId: number;
  reconciliationFolio: string;
  storageTankId: number;
  tankCode: string;
  reconciliationDate: string;
  openingInventoryLiters: number;
  totalReceptionsPurchasedLiters: number;
  totalDispensedLiters: number;
  totalTransfersInLiters: number;
  totalTransfersOutLiters: number;
  theoreticalClosingInventoryLiters: number;
  physicalVeederRootClosingLiters: number;
  volumeVarianceLiters: number;
  variancePercentage: number;
  averageTemperatureCelsius: number;
  compensatedClosingInventory15CLiters: number;
  isWithinSatTolerance: boolean;
  satAnnex30JsonHash: string;
  digitalSignatureSha256: string;
  auditorComments: string;
  status: string;
}

export interface ExecuteAnnex30ReconciliationRequest {
  storageTankId: number;
  reconciliationDate: string;
  physicalVeederRootClosingLiters: number;
  averageTemperatureCelsius: number;
  auditorComments?: string;
}

export interface BulkFuelStorageKpisDto {
  totalTanksCount: number;
  totalStorageCapacityLiters: number;
  totalCurrentVolumeLiters: number;
  storageOccupancyPercentage: number;
  activePumpsCount: number;
  totalDispensedMonthLiters: number;
  totalReceivedMonthLiters: number;
  criticalLowLevelTanksCount: number;
  annex30DiscrepancyAlarmsCount: number;
  averageInventoryVariancePercentage: number;
}

export interface BulkFuelFilterDto {
  yardLocation?: string;
  fuelType?: string;
  status?: string;
  dateFrom?: string;
  dateTo?: string;
  pageIndex?: number;
  pageSize?: number;
}

export interface CarHaulerCarrierDto {
  id: number;
  companyId: number;
  economicNumber: string;
  plateNumber: string;
  serialNumber: string;
  carrierModel: string;
  make: string;
  modelYear: number;
  maxCapacityUnits: number;
  lowerDeckCapacity: number;
  upperDeckCapacity: number;
  maxOverallHeightMeters: number;
  maxTotalPayloadWeightTons: number;
  numberOfHydraulicRamps: number;
  hasOverCabDeck: boolean;
  hasNegativeDropBelly: boolean;
  status: string;
  currentYardLocation: string;
  lastInspectionDateUtc?: string;
  currentOdometerKm: number;
  assignedTractorPlate: string;
  assignedTrailerPlate: string;
  createdAtUtc: string;
}
