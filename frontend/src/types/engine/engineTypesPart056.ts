// Vortex ERP - Modular Engine Types Part 56
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AddCartaPorteStretchDto {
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
}

export interface AddCartaPorteGoodItemDto {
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
}

export interface StampCartaPorte31Dto {
  id: number;
  pacUsernameOrApiKey: string;
  stampedByUser: string;
}

export interface CancelCartaPorte31Dto {
  id: number;
  cancellationReasonCode: string;
  replacementUuid?: string | null;
  cancelledByUser: string;
  notes?: string | null;
}

export interface ReorderCartaPorteStretchesDto {
  cartaPorteComprobanteId: number;
  stretchIdsInOrder: number[];
}

export type TripOperationalClosureStatus =
  | 'AbiertoEnRuta'
  | 'CompletadoPendienteTarifa'
  | 'CerradoOperativamente'
  | 'AuditadoFinanciero'
  | 'CanceladoRuta';

export type TripProfitabilityRating =
  | 'ExcelenteMargen'
  | 'Aceptable'
  | 'BajoMargen'
  | 'EnPerdida';

export interface TripCostParametersDto {
  id: number;
  companyId: number;
  costDieselBase: number;
  costMaintenancePerKm: number;
  costInsurancePerKm: number;
  administrativeExpensesPercentage: number;
  status: string;
  systemComments?: string | null;
  createdAtUtc: string;
}

export interface SaveTripCostParametersDto {
  costDieselBase: number;
  costMaintenancePerKm: number;
  costInsurancePerKm: number;
  administrativeExpensesPercentage: number;
  systemComments?: string | null;
}

export interface TripCostMatrixDto {
  id: number;
  companyId: number;
  vehicleConfiguration: string;
  operatorCategory: string;
  loadedRatePerKm: number;
  emptyRatePerKm: number;
  loadedRateFullPerKm: number;
  emptyRateFullPerKm: number;
  minKm: number;
  maxKm: number;
  localTripFlatRate: number;
  currency: string;
  status: string;
  systemComments?: string | null;
  createdAtUtc: string;
}

export interface SaveTripCostMatrixDto {
  vehicleConfiguration: string;
  operatorCategory: string;
  loadedRatePerKm: number;
  emptyRatePerKm: number;
  loadedRateFullPerKm: number;
  emptyRateFullPerKm: number;
  minKm: number;
  maxKm: number;
  localTripFlatRate: number;
  currency: string;
  systemComments?: string | null;
}

export interface TripClosureTypeDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description: string;
  requiresSupervisorApproval: boolean;
  deductsOperatingBonus: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface SaveTripClosureTypeDto {
  code: string;
  name: string;
  description: string;
  requiresSupervisorApproval: boolean;
  deductsOperatingBonus: boolean;
  isActive: boolean;
}

export interface TripProfitabilityAnalysisDto {
  id: number;
  companyId: number;
  tripFolio: string;
  assignmentOrderId?: number | null;
  freightOrderId?: number | null;
  customerName: string;
  origin: string;
  destination: string;
  tractorUnitCode: string;
  driverFullName: string;
  totalDistanceKm: number;
  freightRevenue: number;
  dieselFuelCost: number;
  tollCost: number;
  driverPayrollCost: number;
  maintenanceProjectedCost: number;
  administrativeExpensesCost: number;
  totalOperatingCost: number;
  contributionMargin: number;
  netProfitMarginPercentage: number;
  costPerKm: number;
  closureTypeId?: number | null;
  closureTypeName?: string | null;
  closureStatus: TripOperationalClosureStatus;
  profitabilityStatus: TripProfitabilityRating;
  closingDigitalSignatureSha256?: string | null;
  closureNotes?: string | null;
  createdAtUtc: string;
}

export interface CalculateTripProfitabilityRequestDto {
  tripFolio: string;
  assignmentOrderId?: number | null;
  freightOrderId?: number | null;
  customerName: string;
  origin: string;
  destination: string;
  tractorUnitCode: string;
  driverFullName: string;
  totalDistanceKm: number;
  freightRevenue: number;
  dieselFuelCost: number;
  tollCost: number;
  driverPayrollCost: number;
}

export interface RegisterTripClosureRequestDto {
  tripProfitabilityId: number;
  closureTypeId: number;
  closureNotes: string;
  supervisorAuthorized: boolean;
}

export interface AuditTripFinancialsRequestDto {
  tripProfitabilityId: number;
  auditorNotes: string;
  approved: boolean;
}

export interface TripHistoricalAuditLogDto {
  id: number;
  companyId: number;
  tripFolio: string;
  eventType: string;
  previousStatus: string;
  newStatus: string;
  description: string;
  triggeredByUser: string;
  eventTimestampUtc: string;
  actionHashSha256: string;
  comments?: string | null;
}

export interface TripCostsSummaryDto {
  totalTripsAnalyzed: number;
  tripsPendingTariff: number;
  closedTrips: number;
  averageContributionMargin: number;
  averageNetMarginPercentage: number;
  totalRevenue: number;
  totalOperatingCost: number;
  totalNetProfit: number;
}
