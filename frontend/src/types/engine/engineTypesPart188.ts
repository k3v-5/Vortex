// Vortex ERP - Modular Engine Types Part 188
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CreateSpecialRouteFuelBenchmarkItem, CreateSpecialRouteSegmentItem } from './engineTypesPart189';

export interface LabelThermalFieldDto {
  id: number;
  templateId: number;
  fieldName: string;
  databaseFieldMapping: string;
  positionLeft: number;
  positionTop: number;
  width: number;
  height: number;
  textAlignment: string;
  fontSize: number;
  lineSpacing: number;
  measurementUnit: string;
  isVisible: boolean;
  status: string;
}

export interface CreateLabelThermalTemplateRequest {
  templateName: string;
  labelType: string;
  widthMm: number;
  heightMm: number;
  isDefault: boolean;
  fields: {
    fieldName: string;
    databaseFieldMapping: string;
    positionLeft: number;
    positionTop: number;
    width: number;
    height: number;
    textAlignment: string;
    fontSize: number;
    lineSpacing: number;
    measurementUnit: string;
    isVisible: boolean;
  }[];
}

export interface WarehouseReorderReplenishmentDto {
  id: number;
  warehouseId: number;
  warehouseName: string;
  productId: number;
  productCode: string;
  productName: string;
  currentStock: number;
  inTransitStock: number;
  minimumStock: number;
  maximumStock: number;
  reorderPoint: number;
  recommendedReplenishmentQty: number;
  aisleLocation: string;
  rackLocation: string;
  shelfLocation: string;
  binLocation: string;
  status: string;
  autoRequisitionGenerated: boolean;
  requisitionFolio?: string;
  companyId: number;
  createdAtUtc: string;
}

export interface UpdateReorderParametersRequest {
  minimumStock: number;
  maximumStock: number;
  reorderPoint: number;
  aisleLocation: string;
  rackLocation: string;
  shelfLocation: string;
  binLocation: string;
}

export interface GenerateReorderRequisitionsRequest {
  warehouseId: number;
  productIds?: number[];
}

export interface GenerateReorderRequisitionsResultDto {
  requisitionsCreated: number;
  generatedRequisitionFolio: string;
  totalProductsReplenished: number;
  totalQuantityRequested: number;
}

export interface IndustrialFormulasWarehouseKpisDto {
  activeFormulasCount: number;
  pendingProductionMixBatches: number;
  activeAssemblyKitsCount: number;
  criticalReorderItemsCount: number;
  activeCgiWarrantyCardsCount: number;
}

export interface SpecializedDispatchSummaryDto {
  totalActiveDispatches: number;
  pendingReverseLogistics: number;
  unitsHeldAtClients: number;
  myScaniaSyncedUnits: number;
  specialRoutesCount: number;
  totalDemurrageEstimated: number;
}

export interface SpecializedDispatchOrderDto {
  id: number;
  folio: string;
  serviceOrderId: number;
  tripReference: string;
  customerId: number;
  customerName: string;
  originLocation: string;
  destinationLocation: string;
  dispatchType: string;
  status: string;
  vehicleCount: number;
  cotizacionId?: number | null;
  unitId?: number | null;
  unitEconomicNumber?: string;
  operatorId?: number | null;
  operatorName?: string;
  departureDateUtc: string;
  arrivalDateUtc?: string | null;
  isReverseLogistics: boolean;
  agreementCode?: string;
  notes?: string;
  companyId: number;
  createdAtUtc: string;
}

export interface CreateSpecializedDispatchRequest {
  serviceOrderId: number;
  tripReference: string;
  customerId: number;
  customerName: string;
  originLocation: string;
  destinationLocation: string;
  dispatchType: string;
  vehicleCount: number;
  cotizacionId?: number | null;
  unitId?: number | null;
  unitEconomicNumber?: string;
  operatorId?: number | null;
  operatorName?: string;
  departureDateUtc: string;
  agreementCode?: string;
  notes?: string;
}

export interface ReturnTripOrderDto {
  id: number;
  folio: string;
  originalServiceOrderId: number;
  originalTripReference: string;
  customerId: number;
  customerName: string;
  returnType: string;
  originLocation: string;
  destinationLocation: string;
  invertedSegmentsCount: number;
  totalDistanceKm: number;
  agreementId?: number | null;
  agreementNumber?: string;
  returnStatus: string;
  authorizedBy?: string;
  authorizationCode?: string;
  authorizedAtUtc?: string | null;
  notes?: string;
  companyId: number;
  createdAtUtc: string;
}

export interface CreateReturnTripRequest {
  originalServiceOrderId: number;
  originalTripReference: string;
  customerId: number;
  customerName: string;
  returnType: string;
  originLocation: string;
  destinationLocation: string;
  invertedSegmentsCount: number;
  totalDistanceKm: number;
  agreementId?: number | null;
  agreementNumber?: string;
  notes?: string;
}

export interface AuthorizeReturnTripRequest {
  authorizationCode: string;
  notes?: string;
}

export interface SpecialRouteDto {
  id: number;
  routeCode: string;
  routeName: string;
  baseOriginId: number;
  baseOriginName: string;
  destinationCity: string;
  totalKilometers: number;
  estimatedTollCost: number;
  defaultFuelEfficiencyBenchmark: number;
  extraDieselApprovedLiters: number;
  isActive: boolean;
  notes?: string;
  companyId: number;
  segments: SpecialRouteSegmentDto[];
  fuelBenchmarks: SpecialRouteFuelBenchmarkDto[];
}

export interface SpecialRouteSegmentDto {
  id: number;
  specialRouteId: number;
  segmentOrder: number;
  originName: string;
  destinationName: string;
  distanceKm: number;
  tollBoothCount: number;
  tollCost: number;
  estimatedHours: number;
}

export interface SpecialRouteFuelBenchmarkDto {
  id: number;
  specialRouteId: number;
  vehicleFamily: string;
  standardKmPerLiter: number;
  extraDieselApprovedLiters: number;
  notes?: string;
}

export interface CreateSpecialRouteRequest {
  routeCode: string;
  routeName: string;
  baseOriginId: number;
  baseOriginName: string;
  destinationCity: string;
  totalKilometers: number;
  estimatedTollCost: number;
  defaultFuelEfficiencyBenchmark: number;
  roadDifficultyFactor: number;
  notes?: string;
  segments?: CreateSpecialRouteSegmentItem[];
  fuelBenchmarks?: CreateSpecialRouteFuelBenchmarkItem[];
}
