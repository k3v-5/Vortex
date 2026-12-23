// Vortex ERP - Modular Engine Types Part 69
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { YardAccessType, YardMovementStatus, YardParkingSlotStatus, YardVehicleType } from './engineCoreTypes';

export interface CreateYardFacilityCommand {
  yardCode: string;
  yardName: string;
  baseLocationId: number;
  baseLocationName: string;
  latitude: number;
  longitude: number;
  totalSlotCapacity: number;
  totalDockBays: number;
  isCrossDockFacility: boolean;
  address?: string;
  securityContactPhone?: string;
  comments?: string;
}

export interface UpdateYardFacilityCommand {
  id: number;
  yardName: string;
  latitude: number;
  longitude: number;
  totalSlotCapacity: number;
  totalDockBays: number;
  isCrossDockFacility: boolean;
  isActive: boolean;
  address?: string;
  securityContactPhone?: string;
  comments?: string;
}

export interface YardVehicleCheckInDto {
  id: number;
  companyId: number;
  yardFacilityId: number;
  yardName: string;
  gatePassFolio: string;
  accessType: YardAccessType;
  vehicleType: YardVehicleType;
  economicNumber: string;
  licensePlate: string;
  trailer1Number: string;
  trailer2Number: string;
  dollyNumber: string;
  driverId: number;
  driverName: string;
  carrierCompany: string;
  eventDateTimeUtc: string;
  odometerKm: number;
  securitySealNumber: string;
  inspection17PointsPassed: boolean;
  hasCargoDiscrepancy: boolean;
  gateGuardUser: string;
  observations: string;
  checkInSignatureSha256: string;
}

export interface RegisterGatePassCommand {
  yardFacilityId: number;
  gatePassFolio: string;
  accessType: YardAccessType;
  vehicleType: YardVehicleType;
  economicNumber: string;
  licensePlate: string;
  trailer1Number?: string;
  trailer2Number?: string;
  dollyNumber?: string;
  driverId?: number;
  driverName: string;
  carrierCompany?: string;
  eventDateTimeUtc?: string;
  odometerKm?: number;
  securitySealNumber?: string;
  inspection17PointsPassed?: boolean;
  hasCargoDiscrepancy?: boolean;
  gateGuardUser: string;
  observations?: string;
}

export interface YardShuntMovementDto {
  id: number;
  companyId: number;
  yardFacilityId: number;
  yardName: string;
  movementFolio: string;
  movementType: string;
  status: YardMovementStatus;
  targetEquipmentNumber: string;
  originNode: string;
  destinationNode: string;
  hostlerDriverId: number;
  hostlerDriverName: string;
  hostlerEconomicNumber: string;
  requestedTimeUtc: string;
  startTimeUtc?: string;
  completedTimeUtc?: string;
  associatedTripId: number;
  associatedCustomerId: number;
  customerName: string;
  isFalseMove: boolean;
  falseMoveReason: string;
  remarks: string;
  movementSignatureSha256: string;
}

export interface CreateShuntMovementCommand {
  yardFacilityId: number;
  movementFolio: string;
  movementType: string;
  targetEquipmentNumber: string;
  originNode: string;
  destinationNode: string;
  hostlerDriverId?: number;
  hostlerDriverName?: string;
  hostlerEconomicNumber?: string;
  associatedTripId?: number;
  associatedCustomerId?: number;
  customerName?: string;
  remarks?: string;
}

export interface CompleteShuntMovementCommand {
  id: number;
  completedTimeUtc?: string;
  isFalseMove?: boolean;
  falseMoveReason?: string;
  remarks?: string;
}

export interface YardMovementTrackingDto {
  id: number;
  companyId: number;
  yardShuntMovementId: number;
  movementFolio: string;
  settlementBatchId: number;
  trackingDateUtc: string;
  handoverType: string;
  unitNumber: string;
  operatorName: string;
  startKm: number;
  endKm: number;
  distanceCoveredKm: number;
  durationMinutes: number;
  isPayableToOperator: boolean;
  isSettled: boolean;
  settlementRateAmount: number;
  internalComments: string;
}

export interface RecordMovementTrackingCommand {
  yardShuntMovementId: number;
  trackingDateUtc?: string;
  handoverType: string;
  unitNumber: string;
  operatorName: string;
  startKm: number;
  endKm: number;
  durationMinutes: number;
  isPayableToOperator?: boolean;
  settlementRateAmount?: number;
  internalComments?: string;
}

export interface YardParkingSlotDto {
  id: number;
  companyId: number;
  yardFacilityId: number;
  yardName: string;
  blockZone: string;
  slotNumber: number;
  slotName: string;
  isDockBay: boolean;
  status: YardParkingSlotStatus;
  occupyingEquipmentNumber: string;
  occupyingVin: string;
  occupiedSinceUtc?: string;
  dwellHours: number;
  assignedCustomerName: string;
  notes: string;
}

export interface AssignParkingSlotCommand {
  slotId: number;
  occupyingEquipmentNumber: string;
  occupyingVin?: string;
  assignedCustomerName?: string;
  notes?: string;
}

export interface ReleaseParkingSlotCommand {
  slotId: number;
  notes?: string;
}

export interface YardDemurrageTariffDto {
  id: number;
  companyId: number;
  yardFacilityId: number;
  yardName: string;
  tariffCode: string;
  conceptDescription: string;
  customerId: number;
  customerName: string;
  freeHoursAllowed: number;
  ratePerHourAfterFreeTime: number;
  currency: string;
  automaticBilling: boolean;
  isActive: boolean;
  notes: string;
}

export interface SaveYardDemurrageTariffCommand {
  yardFacilityId: number;
  tariffCode: string;
  conceptDescription: string;
  customerId?: number;
  customerName?: string;
  freeHoursAllowed: number;
  ratePerHourAfterFreeTime: number;
  currency?: string;
  automaticBilling?: boolean;
  notes?: string;
}

export interface CalculateDemurrageResultDto {
  yardFacilityId: number;
  equipmentNumber: string;
  arrivalDateTimeUtc: string;
  departureDateTimeUtc: string;
  totalHoursElapsed: number;
  freeHoursAllowed: number;
  billableHours: number;
  ratePerHour: number;
  totalDemurrageAmount: number;
  currency: string;
  requiresSpecialAuthorization: boolean;
}
