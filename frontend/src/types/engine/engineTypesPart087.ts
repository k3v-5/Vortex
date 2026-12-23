// Vortex ERP - Modular Engine Types Part 87
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { MaintenanceTaskItemDto } from './engineTypesPart088';

export interface RouteTelemetryComplianceResultDto {
  isCompliant: boolean;
  deviationMeters: number;
  isSpeedCompliant: boolean;
  isScheduleCompliant: boolean;
  isGeofenceCompliant: boolean;
  actionRequired: string;
  message: string;
  sctComplianceStatus: string;
}

export interface RouteAuditSummaryDto {
  totalRoutes: number;
  securityCorridorsCount: number;
  activeGeofencesCount: number;
  totalCheckpointsCount: number;
  certifiedRestStopsCount: number;
}

export type TowingEquipmentType =
  | 'DryVan53'
  | 'ReeferVan53'
  | 'Flatbed'
  | 'Tanker'
  | 'DollySingleAxle'
  | 'DollyTandemAxle'
  | 'Lowboy'
  | 'ChassisContainer';

export type TowingEquipmentStatus =
  | 'ActiveAvailable'
  | 'AssignedInTransit'
  | 'InMaintenanceWorkshop'
  | 'OutOfServiceDamage'
  | 'Decommissioned';

export type ReeferBrandType = 'None' | 'Carrier' | 'ThermoKing' | 'Other';

export type MaintenanceOrderType =
  | 'PreventiveScheduled'
  | 'CorrectiveRepair'
  | 'ReeferCalibration'
  | 'TireReplacement'
  | 'BrakeOverhaul'
  | 'Nom035AnnualInspection';

export type MaintenanceOrderStatus =
  | 'DraftScheduled'
  | 'InProgressWorkshop'
  | 'PendingSpareParts'
  | 'CompletedQualityCheck'
  | 'ClosedBilled'
  | 'Cancelled';

export type InspectionTypeCategory =
  | 'PreTripYardExit'
  | 'PostTripYardEntry'
  | 'AnnualNom035Sct'
  | 'CtpatSecurity17Point';

export interface TowingEquipmentDto {
  id: number;
  companyId: number;
  equipmentCode: string;
  equipmentType: TowingEquipmentType;
  brand: string;
  modelYear: string;
  serialNumber: string;
  licensePlate: string;
  sctPermitNumber: string;
  axleCount: number;
  tireCount: number;
  suspensionType: string;
  minimumTireTreadDepthMm: number;
  hasReeferUnit: boolean;
  reeferBrand: ReeferBrandType;
  reeferModel: string;
  reeferSerialNumber: string;
  reeferEngineHours: number;
  targetSetPointTemperatureCelsius: number;
  lastReeferCalibrationDateUtc?: string;
  currentKilometers: number;
  nextScheduledMaintenanceKm: number;
  nextScheduledReeferServiceHours: number;
  lastMaintenanceDateUtc?: string;
  lastInspectionDateUtc?: string;
  currentLocationYard: string;
  ownershipType: string;
  ownerPartnerId?: number;
  ownerPartnerName?: string;
  isAvailableForDispatch: boolean;
  status: TowingEquipmentStatus;
  securityDigitalSealSha256: string;
  createdAtUtc: string;
}

export interface CreateTowingEquipmentRequest {
  equipmentCode: string;
  equipmentType: TowingEquipmentType;
  brand: string;
  modelYear: string;
  serialNumber: string;
  licensePlate: string;
  sctPermitNumber: string;
  axleCount: number;
  tireCount: number;
  suspensionType: string;
  minimumTireTreadDepthMm: number;
  hasReeferUnit: boolean;
  reeferBrand: ReeferBrandType;
  reeferModel: string;
  reeferSerialNumber: string;
  reeferEngineHours: number;
  targetSetPointTemperatureCelsius: number;
  currentKilometers: number;
  currentLocationYard: string;
  ownershipType: string;
  ownerPartnerId?: number;
  ownerPartnerName?: string;
}

export interface UpdateTowingEquipmentRequest {
  id: number;
  brand: string;
  modelYear: string;
  licensePlate: string;
  sctPermitNumber: string;
  currentKilometers: number;
  reeferEngineHours: number;
  targetSetPointTemperatureCelsius: number;
  currentLocationYard: string;
  isAvailableForDispatch: boolean;
  status: TowingEquipmentStatus;
}

export interface DollyCouplingAssignmentDto {
  id: number;
  companyId: number;
  dollyId: number;
  dollyCode: string;
  leadTrailerId: number;
  leadTrailerCode: string;
  trailingTrailerId: number;
  trailingTrailerCode: string;
  assignedTractorId?: number;
  assignedTractorCode?: string;
  assignedOperatorId?: number;
  assignedOperatorName?: string;
  couplingDateUtc: string;
  decouplingDateUtc?: string;
  yardLocation: string;
  fifthWheelPinLockVerified: boolean;
  safetyChainsInspectionPassed: boolean;
  airBrakeHoseInspectionPassed: boolean;
  electricalConnector7PinOk: boolean;
  isActiveCoupling: boolean;
  notes: string;
  createdAtUtc: string;
}

export interface CreateDollyCouplingRequest {
  dollyId: number;
  leadTrailerId: number;
  trailingTrailerId: number;
  assignedTractorId?: number;
  assignedTractorCode?: string;
  assignedOperatorId?: number;
  assignedOperatorName?: string;
  yardLocation: string;
  fifthWheelPinLockVerified: boolean;
  safetyChainsInspectionPassed: boolean;
  airBrakeHoseInspectionPassed: boolean;
  electricalConnector7PinOk: boolean;
  notes: string;
}

export interface DecoupleDollyRequest {
  couplingId: number;
  yardLocation: string;
  notes: string;
}

export interface EquipmentMaintenanceOrderDto {
  id: number;
  companyId: number;
  folio: string;
  equipmentId: number;
  equipmentCode: string;
  equipmentType: TowingEquipmentType;
  orderType: MaintenanceOrderType;
  priority: string;
  workshopType: string;
  workshopLocation: string;
  externalVendorId?: number;
  externalVendorName?: string;
  externalInvoiceNumber?: string;
  odometerKmAtService: number;
  reeferEngineHoursAtService: number;
  scheduledDateUtc: string;
  serviceStartDateUtc?: string;
  serviceCompletionDateUtc?: string;
  promisedDeliveryDateUtc?: string;
  estimatedCostMxn: number;
  actualLaborCostMxn: number;
  actualSparePartsCostMxn: number;
  actualTiresCostMxn: number;
  totalActualCostMxn: number;
  reportedDefectDescription: string;
  workPerformedSummary: string;
  assignedTechnicianName: string;
  supervisorApprovedBy: string;
  status: MaintenanceOrderStatus;
  certificationDigitalSealSha256: string;
  createdAtUtc: string;
  tasks?: MaintenanceTaskItemDto[];
}

export interface CreateEquipmentMaintenanceOrderRequest {
  equipmentId: number;
  orderType: MaintenanceOrderType;
  priority: string;
  workshopType: string;
  workshopLocation: string;
  externalVendorId?: number;
  externalVendorName?: string;
  odometerKmAtService: number;
  reeferEngineHoursAtService: number;
  scheduledDateUtc: string;
  promisedDeliveryDateUtc?: string;
  estimatedCostMxn: number;
  reportedDefectDescription: string;
  assignedTechnicianName: string;
  supervisorApprovedBy: string;
}

export interface UpdateEquipmentMaintenanceOrderStatusRequest {
  orderId: number;
  newStatus: MaintenanceOrderStatus;
  workPerformedSummary: string;
  actualLaborCostMxn: number;
  actualSparePartsCostMxn: number;
  actualTiresCostMxn: number;
  externalInvoiceNumber?: string;
}
