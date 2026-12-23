// Vortex ERP - Modular Engine Types Part 37
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateYardGateAccessDto {
  yardLocationId: number;
  accessType: string;
  unitEconomicNumber: string;
  trailer1EconomicNumber?: string;
  trailer2EconomicNumber?: string;
  dollyEconomicNumber?: string;
  driverFullName: string;
  driverLicenseNumber?: string;
  odometerKm: number;
  fuelLevelPercentage: number;
  securitySealNumber?: string;
  inspection17PointsPassed: boolean;
  inspectionObservations?: string;
  visitReason: string;
  notes?: string;
}

export interface YardMovementOrderDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  movementFolio: string;
  unitOrTrailerIdentifier: string;
  containerOrBooking?: string;
  originSlotId?: number;
  originSlotCode: string;
  destinationSlotId?: number;
  destinationSlotCode: string;
  movementReason: string;
  yardMuleEconomicNumber?: string;
  yardOperatorFullName: string;
  status: string;
  scheduledAtUtc: string;
  startedAtUtc?: string;
  completedAtUtc?: string;
  cycleDurationMinutes: number;
  costAmount: number;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateYardMovementOrderDto {
  yardLocationId: number;
  unitOrTrailerIdentifier: string;
  containerOrBooking?: string;
  originSlotId?: number;
  originSlotCode: string;
  destinationSlotId?: number;
  destinationSlotCode: string;
  movementReason: string;
  yardMuleEconomicNumber?: string;
  yardOperatorFullName: string;
  notes?: string;
}

export interface StartYardMovementOrderDto {
  yardMuleEconomicNumber?: string;
  yardOperatorFullName?: string;
  notes?: string;
}

export interface CompleteYardMovementOrderDto {
  cycleDurationMinutes: number;
  notes?: string;
}

export interface YardManeuverRateDto {
  id: number;
  companyId: number;
  rateCode: string;
  serviceDescription: string;
  baseAmount: number;
  taxVatPercentage: number;
  taxVatAmount: number;
  totalAmount: number;
  currency: string;
  isCustomerBillable: boolean;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateYardManeuverRateDto {
  rateCode: string;
  serviceDescription: string;
  baseAmount: number;
  taxVatPercentage: number;
  currency: string;
  isCustomerBillable: boolean;
  notes?: string;
}

export interface YardOperationsDashboardSummaryDto {
  totalYards: number;
  totalBaysAndSlots: number;
  occupiedSlots: number;
  availableSlots: number;
  slotsWithExceededDwellTime: number;
  activeMovementsCount: number;
  completedMovementsToday: number;
  gateAccessesToday: number;
  overallOccupancyRatePercentage: number;
}

export interface HighwayTollBoothDto {
  id: number;
  companyId: number;
  boothCode: string;
  boothName: string;
  highwaySection: string;
  concessionaireName: string;
  state: string;
  municipality: string;
  latitude: number;
  longitude: number;
  rateC2: number;
  rateC3: number;
  rateC4: number;
  rateC5: number;
  rateC6: number;
  rateC7: number;
  rateC8: number;
  rateC9: number;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateHighwayTollBoothDto {
  boothCode: string;
  boothName: string;
  highwaySection: string;
  concessionaireName: string;
  state: string;
  municipality: string;
  latitude: number;
  longitude: number;
  rateC2: number;
  rateC3: number;
  rateC4: number;
  rateC5: number;
  rateC6: number;
  rateC7: number;
  rateC8: number;
  rateC9: number;
  notes?: string;
}

export interface UpdateHighwayTollBoothDto {
  boothName: string;
  highwaySection: string;
  concessionaireName: string;
  state: string;
  municipality: string;
  latitude: number;
  longitude: number;
  rateC2: number;
  rateC3: number;
  rateC4: number;
  rateC5: number;
  rateC6: number;
  rateC7: number;
  rateC8: number;
  rateC9: number;
  status: string;
  notes?: string;
}

export interface ElectronicTollTagDto {
  id: number;
  companyId: number;
  tagNumber: string;
  tagProvider: string;
  assignedVehicleEconomicNumber?: string;
  assignedDriverFullName?: string;
  balanceAmount: number;
  status: string;
  activationDateUtc: string;
  lastRechargeDateUtc?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateElectronicTollTagDto {
  tagNumber: string;
  tagProvider: string;
  assignedVehicleEconomicNumber?: string;
  assignedDriverFullName?: string;
  initialBalanceAmount: number;
  notes?: string;
}

export interface UpdateElectronicTollTagDto {
  tagProvider: string;
  assignedVehicleEconomicNumber?: string;
  assignedDriverFullName?: string;
  balanceAmount: number;
  status: string;
  lastRechargeDateUtc?: string;
  notes?: string;
}

export interface TollRouteConfigDto {
  id: number;
  companyId: number;
  routeCode: string;
  routeName: string;
  originCity: string;
  destinationCity: string;
  totalDistanceKm: number;
  expectedTollCostC5: number;
  expectedTollCostC9: number;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateTollRouteConfigDto {
  routeCode: string;
  routeName: string;
  originCity: string;
  destinationCity: string;
  totalDistanceKm: number;
  expectedTollCostC5: number;
  expectedTollCostC9: number;
  notes?: string;
}

export interface UpdateTollRouteConfigDto {
  routeName: string;
  originCity: string;
  destinationCity: string;
  totalDistanceKm: number;
  expectedTollCostC5: number;
  expectedTollCostC9: number;
  status: string;
  notes?: string;
}
