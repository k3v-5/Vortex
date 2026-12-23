// Vortex ERP - Modular Engine Types Part 157
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export type TerminalSpotType = 
  | 'GeneralParking' 
  | 'TractorOnly' 
  | 'TrailerOnly' 
  | 'ContainerChassis' 
  | 'Bobtail' 
  | 'StagingDock' 
  | 'MaintenanceBay' 
  | 'WashBay';

export type TerminalSpotOccupancyStatus = 
  | 'Available' 
  | 'Occupied' 
  | 'Reserved' 
  | 'BlockedMaintenance';

export type TerminalGateEventType = 'GateIn' | 'GateOut';

export type TerminalGateInspectionStatus = 
  | 'Pending' 
  | 'Passed' 
  | 'PassedWithMinorDefects' 
  | 'RejectedSafetyHazard';

export type TerminalMovementType = 
  | 'Repositioning' 
  | 'CrossDockStaging' 
  | 'WashBayTransfer' 
  | 'ShopMaintenanceTransfer' 
  | 'OutboundStaging';

export type TerminalMovementStatus = 
  | 'Requested' 
  | 'Assigned' 
  | 'InProgress' 
  | 'Completed' 
  | 'Cancelled';

export interface TerminalYardFacilityDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  locationAddress: string;
  latitude?: number | null;
  longitude?: number | null;
  totalSpotsCapacity: number;
  occupiedSpotsCount: number;
  occupancyRatePercentage: number;
  isGroupingYard: boolean;
  showInDriverApp: boolean;
  isActive: boolean;
  operatingHours: string;
  managerContact: string;
  createdAtUtc: string;
}

export interface TerminalYardParkingSpotDto {
  id: number;
  companyId: number;
  yardFacilityId: number;
  yardFacilityName: string;
  spotNumber: number;
  spotName: string;
  blockZone: string;
  spotType: TerminalSpotType;
  occupancyStatus: TerminalSpotOccupancyStatus;
  occupyingUnitNumber?: string | null;
  occupyingVinOrSerial?: string | null;
  occupyingTrailerNumber?: string | null;
  occupiedSinceUtc?: string | null;
  lastMovementFolio?: string | null;
  createdAtUtc: string;
}

export interface TerminalYardInspectionChecklistDto {
  id: number;
  yardGateAccessEventId: number;
  sectionName: string;
  itemName: string;
  isCompliant: boolean;
  severityLevel: string;
  inspectorNotes?: string | null;
  evidencePhotoUrl?: string | null;
}

export interface TerminalYardGateEventDto {
  id: number;
  companyId: number;
  yardFacilityId: number;
  yardFacilityName: string;
  folio: string;
  eventType: TerminalGateEventType;
  accessTimestampUtc: string;
  tractorUnitNumber: string;
  tractorPlates: string;
  trailerNumber?: string | null;
  containerNumber?: string | null;
  sealNumber?: string | null;
  secondarySealNumber?: string | null;
  driverName: string;
  driverLicense: string;
  carrierName: string;
  dispatchOrderFolio?: string | null;
  customerName?: string | null;
  originOrDestination?: string | null;
  inspectionStatus: TerminalGateInspectionStatus;
  rejectionReason?: string | null;
  securityGuardUsername: string;
  assignedParkingSpotId?: number | null;
  assignedSpotName?: string | null;
  digitalSignatureHash?: string | null;
  observations?: string | null;
  checklistItems: TerminalYardInspectionChecklistDto[];
}

export interface TerminalYardOperationExpenseDto {
  id: number;
  yardSpottingMovementId: number;
  expenseType: string;
  amount: number;
  currency: string;
  authorizedBy?: string | null;
  receiptOrTicketNumber?: string | null;
  expenseDescription?: string | null;
  isReimbursed: boolean;
  createdAtUtc: string;
}

export interface TerminalYardSpottingMovementDto {
  id: number;
  companyId: number;
  yardFacilityId: number;
  yardFacilityName: string;
  folio: string;
  movementType: TerminalMovementType;
  status: TerminalMovementStatus;
  unitOrTrailerIdentifier: string;
  sourceSpotId?: number | null;
  sourceSpotName?: string | null;
  targetSpotId?: number | null;
  targetSpotName?: string | null;
  hostlerOperatorId?: number | null;
  hostlerOperatorName: string;
  spotterTruckUnitNumber?: string | null;
  requestedAtUtc: string;
  startedAtUtc?: string | null;
  completedAtUtc?: string | null;
  initialOdometer?: number | null;
  finalOdometer?: number | null;
  spottingFeeAmount: number;
  isBilled: boolean;
  billingInvoiceFolio?: string | null;
  dispatchOrderFolio?: string | null;
  observations?: string | null;
  operationExpenses: TerminalYardOperationExpenseDto[];
}

export interface TerminalYardSummaryKpisDto {
  totalFacilitiesCount: number;
  totalCapacitySpots: number;
  occupiedSpotsCount: number;
  occupancyRatePercentage: number;
  gateAccessTodayCount: number;
  pendingSpottingMovementsCount: number;
  completedSpottingMovementsCount: number;
  totalSpottingFeesAmount: number;
  totalExpensesAmount: number;
}

export interface CreateTerminalYardFacilityRequest {
  code: string;
  name: string;
  locationAddress: string;
  latitude?: number | null;
  longitude?: number | null;
  totalSpotsCapacity: number;
  isGroupingYard: boolean;
  showInDriverApp: boolean;
  operatingHours: string;
  managerContact: string;
}

export interface CreateTerminalYardParkingSpotRequest {
  yardFacilityId: number;
  spotNumber: number;
  spotName: string;
  blockZone: string;
  spotType: TerminalSpotType;
}

export interface UpdateTerminalParkingSpotStatusRequest {
  spotId: number;
  status: TerminalSpotOccupancyStatus;
  occupyingUnitNumber?: string | null;
  occupyingVinOrSerial?: string | null;
  occupyingTrailerNumber?: string | null;
  movementFolio?: string | null;
}

export interface TerminalChecklistItemInput {
  sectionName: string;
  itemName: string;
  isCompliant: boolean;
  severityLevel: string;
  inspectorNotes?: string | null;
  evidencePhotoUrl?: string | null;
}

export interface RegisterTerminalGateAccessRequest {
  yardFacilityId: number;
  eventType: TerminalGateEventType;
  tractorUnitNumber: string;
  tractorPlates: string;
  trailerNumber?: string | null;
  containerNumber?: string | null;
  sealNumber?: string | null;
  secondarySealNumber?: string | null;
  driverName: string;
  driverLicense: string;
  carrierName: string;
  dispatchOrderFolio?: string | null;
  customerName?: string | null;
  originOrDestination?: string | null;
  assignedParkingSpotId?: number | null;
  observations?: string | null;
  checklistItems?: TerminalChecklistItemInput[];
}

export interface CreateTerminalSpottingMovementRequest {
  yardFacilityId: number;
  movementType: TerminalMovementType;
  unitOrTrailerIdentifier: string;
  sourceSpotId?: number | null;
  targetSpotId?: number | null;
  hostlerOperatorId?: number | null;
  hostlerOperatorName: string;
  spotterTruckUnitNumber?: string | null;
  spottingFeeAmount?: number | null;
  dispatchOrderFolio?: string | null;
  observations?: string | null;
}

export interface CompleteTerminalSpottingMovementRequest {
  movementId: number;
  finalOdometer?: number | null;
  observations?: string | null;
}
