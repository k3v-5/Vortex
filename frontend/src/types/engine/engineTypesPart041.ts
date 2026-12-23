// Vortex ERP - Modular Engine Types Part 41
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface Security17PointInspectionResponseDto {
  id: number;
  companyId: number;
  securityInspectionFolio: string;
  trailerEconomicNumber: string;
  inspectionDateUtc: string;
  inspectorName: string;
  securitySealNumber: string;
  securitySealIntact: boolean;
  frontBumperOk: boolean;
  engineCompartmentOk: boolean;
  tiresRimsOk: boolean;
  floorUnderbodyOk: boolean;
  fuelTanksOk: boolean;
  cabInteriorOk: boolean;
  doorsLocksMechanismsOk: boolean;
  fifthWheelOk: boolean;
  frontWallOk: boolean;
  leftSideOk: boolean;
  rightSideOk: boolean;
  roofOk: boolean;
  insideFloorOk: boolean;
  insideCeilingOk: boolean;
  insideWallsOk: boolean;
  kingPinOk: boolean;
  hiddenCompartmentsDetected: boolean;
  all17PointsPassed: boolean;
  sealPhotoEvidenceUrl?: string;
  inspectionVerdict: 'LIBERADA_EXPORTACION' | 'RECHAZADA_RIESGO_SEGURIDAD' | 'RETENIDA_REVISION_ADUANAL' | string;
  notes?: string;
  createdAtUtc: string;
}

export interface RegisterSecurity17PointInspectionDto {
  companyId: number;
  trailerEconomicNumber: string;
  inspectorName: string;
  securitySealNumber: string;
  securitySealIntact: boolean;
  frontBumperOk: boolean;
  engineCompartmentOk: boolean;
  tiresRimsOk: boolean;
  floorUnderbodyOk: boolean;
  fuelTanksOk: boolean;
  cabInteriorOk: boolean;
  doorsLocksMechanismsOk: boolean;
  fifthWheelOk: boolean;
  frontWallOk: boolean;
  leftSideOk: boolean;
  rightSideOk: boolean;
  roofOk: boolean;
  insideFloorOk: boolean;
  insideCeilingOk: boolean;
  insideWallsOk: boolean;
  kingPinOk: boolean;
  hiddenCompartmentsDetected: boolean;
  sealPhotoEvidenceUrl?: string;
  notes?: string;
}

export interface SafetyChecklistTemplateResponseDto {
  id: number;
  companyId: number;
  templateCode: string;
  templateName: string;
  vehicleType: string;
  version: string;
  isActive: boolean;
  totalCheckpoints: number;
  mandatoryCheckpoints: number;
  templateSchemaJson: string;
  createdAtUtc: string;
}

export interface CreateSafetyChecklistTemplateDto {
  companyId: number;
  templateCode: string;
  templateName: string;
  vehicleType: string;
  version: string;
  totalCheckpoints: number;
  mandatoryCheckpoints: number;
  templateSchemaJson: string;
}

export interface OperationalSafetyChecklistResponseDto {
  id: number;
  companyId: number;
  checklistFolio: string;
  templateId: number;
  templateName: string;
  unitEconomicNumber: string;
  driverName: string;
  inspectorName: string;
  executionDateUtc: string;
  passedCheckpoints: number;
  failedCheckpoints: number;
  complianceScore: number;
  resultStatus: 'APROBADO' | 'RECHAZADO' | 'CON_OBSERVACIONES' | string;
  inspectorSignature?: string;
  driverSignature?: string;
  responsesJson: string;
  notes?: string;
  createdAtUtc: string;
}

export interface ExecuteOperationalSafetyChecklistDto {
  companyId: number;
  templateId: number;
  unitEconomicNumber: string;
  driverName: string;
  inspectorName: string;
  passedCheckpoints: number;
  failedCheckpoints: number;
  complianceScore: number;
  inspectorSignature?: string;
  driverSignature?: string;
  responsesJson: string;
  notes?: string;
}

export interface VehicleSafetyEquipmentResponseDto {
  id: number;
  companyId: number;
  equipmentCode: string;
  equipmentName: string;
  category: string;
  isMandatoryForDispatch: boolean;
  standardQuantityRequired: number;
  requiresExpirationDate: boolean;
  normativeReference: string;
  isActive: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateVehicleSafetyEquipmentDto {
  companyId: number;
  equipmentCode: string;
  equipmentName: string;
  category: string;
  isMandatoryForDispatch: boolean;
  standardQuantityRequired: number;
  requiresExpirationDate: boolean;
  normativeReference: string;
  notes?: string;
}

export interface PreTripInspectionDashboardSummaryDto {
  totalInspectionsConducted: number;
  totalApprovedDispatches: number;
  totalBlockedDispatches: number;
  totalSecurity17PointInspections: number;
  activeWorkOrdersGenerated: number;
  averageInspectionComplianceRate: number;
  expiredInspectionsCount: number;
}

export interface PettyCashFundResponseDto {
  id: number;
  companyId: number;
  fundCode: string;
  fundName: string;
  custodianEmployeeId: number;
  custodianFullName: string;
  assignedLimitAmount: number;
  currentBalance: number;
  pendingReplenishmentAmount: number;
  status: 'ACTIVA' | 'BLOQUEADA' | 'EN_ARQUEO' | 'CANCELADA' | string;
  generalLedgerAccount: string;
  bankAccountId?: number;
  operatingYardCode?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreatePettyCashFundDto {
  companyId: number;
  fundCode: string;
  fundName: string;
  custodianEmployeeId: number;
  custodianFullName: string;
  assignedLimitAmount: number;
  generalLedgerAccount: string;
  bankAccountId?: number;
  operatingYardCode?: string;
  notes?: string;
}

export interface UpdatePettyCashFundDto {
  id: number;
  fundName: string;
  custodianEmployeeId: number;
  custodianFullName: string;
  assignedLimitAmount: number;
  status: string;
  generalLedgerAccount: string;
  bankAccountId?: number;
  operatingYardCode?: string;
  notes?: string;
}

export interface PettyCashTransactionItemDto {
  itemNumber: number;
  conceptDescription: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  vatRate: number;
  vatAmount: number;
  retainedVatAmount: number;
  retainedIsrAmount: number;
  totalAmount: number;
  cfdiUuid?: string;
  fiscalExpenseAccount: string;
}
