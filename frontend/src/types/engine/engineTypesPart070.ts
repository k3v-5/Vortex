// Vortex ERP - Modular Engine Types Part 70
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { InspectionComponentCategory, InspectionDefectSeverity, InspectionOverallResult } from './engineCoreTypes';

export interface YardManagementKpisDto {
  totalYards: number;
  activeVehiclesInYard: number;
  totalSlots: number;
  occupiedSlots: number;
  yardOccupancyPercentage: number;
  pendingShuntMovements: number;
  completedMovementsToday: number;
  criticalDwellAlertsCount: number;
  totalDemurrageGeneratedMonth: number;
}

export interface PhysicalInspectionFormatDto {
  id: number;
  companyId: number;
  formatCode: string;
  formatName: string;
  targetVehicleType: string;
  totalChecklistPoints: number;
  isSctOfficialNom068: boolean;
  isActive: boolean;
  description: string;
  createdAtUtc: string;
}

export interface CreatePhysicalInspectionFormatCommand {
  formatCode: string;
  formatName: string;
  targetVehicleType: string;
  totalChecklistPoints: number;
  isSctOfficialNom068: boolean;
  description?: string;
}

export interface Nom068PhysicalInspectionDto {
  id: number;
  companyId: number;
  inspectionFormatId: number;
  inspectionFolio: string;
  unitId: number;
  unitEconomicNumber: string;
  licensePlate: string;
  trailer1Id?: number;
  trailer1Number?: string;
  trailer2Id?: number;
  trailer2Number?: string;
  dollyId?: number;
  dollyNumber?: string;
  inspectorUserId: number;
  inspectorName: string;
  sctVerificationCenterNumber: string;
  certificateNumber: string;
  inspectionDateUtc: string;
  odometerKm: number;
  overallResult: InspectionOverallResult;
  overallResultLabel: string;
  criticalDefectsCount: number;
  minorDefectsCount: number;
  canCirculate: boolean;
  expirationDateUtc: string;
  sctStickerNumber: string;
  inspectionSignatureSha256: string;
  observations: string;
  checklistItems: PhysicalInspectionChecklistItemDto[];
  damageEvidences: InspectionDamageEvidenceDto[];
}

export interface CreateNom068PhysicalInspectionCommand {
  inspectionFormatId: number;
  unitId: number;
  unitEconomicNumber: string;
  licensePlate: string;
  trailer1Id?: number;
  trailer1Number?: string;
  trailer2Id?: number;
  trailer2Number?: string;
  dollyId?: number;
  dollyNumber?: string;
  inspectorUserId: number;
  inspectorName: string;
  sctVerificationCenterNumber?: string;
  certificateNumber?: string;
  inspectionDateUtc: string;
  odometerKm: number;
  sctStickerNumber?: string;
  observations?: string;
  items?: CreatePhysicalInspectionChecklistItemCommand[];
  evidences?: CreateInspectionDamageEvidenceCommand[];
}

export interface PhysicalInspectionChecklistItemDto {
  id: number;
  companyId: number;
  physicalMechanicalInspectionId: number;
  category: InspectionComponentCategory;
  categoryLabel: string;
  itemNumber: number;
  itemName: string;
  standardSpecification: string;
  isCompliant: boolean;
  defectSeverity: InspectionDefectSeverity;
  defectSeverityLabel: string;
  defectDescription: string;
  correctiveActionTaken: string;
  generatedWorkOrderId?: number;
}

export interface CreatePhysicalInspectionChecklistItemCommand {
  category: InspectionComponentCategory;
  itemNumber: number;
  itemName: string;
  standardSpecification?: string;
  isCompliant: boolean;
  defectSeverity: InspectionDefectSeverity;
  defectDescription?: string;
  correctiveActionTaken?: string;
}

export interface PreTripInspectionRecordDto {
  id: number;
  companyId: number;
  preTripFolio: string;
  unitId: number;
  unitEconomicNumber: string;
  operatorId: number;
  operatorName: string;
  supervisorId?: number;
  supervisorName?: string;
  assignmentOrderId?: number;
  inspectionDateTimeUtc: string;
  odometerKm: number;
  trafficLightStatus: string;
  isApprovedForDispatch: boolean;
  requiresImmediateShopWorkOrder: boolean;
  preTripSignatureSha256: string;
  comments: string;
  items: PreTripChecklistItemDto[];
}

export interface CreatePreTripInspectionRecordCommand {
  unitId: number;
  unitEconomicNumber: string;
  operatorId: number;
  operatorName: string;
  supervisorId?: number;
  supervisorName?: string;
  assignmentOrderId?: number;
  odometerKm: number;
  comments?: string;
  items?: CreatePreTripChecklistItemCommand[];
}

export interface PreTripChecklistItemDto {
  id: number;
  companyId: number;
  preTripInspectionRecordId: number;
  activitySequence: number;
  activityName: string;
  isOk: boolean;
  isNotGoodNg: boolean;
  associatedWorkOrderId?: number;
  comments: string;
}

export interface CreatePreTripChecklistItemCommand {
  activitySequence: number;
  activityName: string;
  isOk: boolean;
  isNotGoodNg: boolean;
  comments?: string;
}

export interface InspectionDamageEvidenceDto {
  id: number;
  companyId: number;
  physicalMechanicalInspectionId: number;
  componentReference: string;
  positionNumber: number;
  damageType: string;
  photoEvidenceUrl: string;
  observations: string;
  isCriticalEvidence: boolean;
  createdAtUtc: string;
}

export interface CreateInspectionDamageEvidenceCommand {
  componentReference: string;
  positionNumber: number;
  damageType: string;
  photoEvidenceUrl: string;
  observations?: string;
  isCriticalEvidence: boolean;
}

export interface VerifyTirePressureCommand {
  unitId: number;
  unitEconomicNumber: string;
  tirePosition: number;
  measuredPsi: number;
  standardPsi: number;
}

export interface VerifyTirePressureResult {
  isCompliant: boolean;
  measuredPsi: number;
  standardPsi: number;
  differencePsi: number;
  maxAllowedTolerancePsi: number;
  statusDescription: string;
}

export interface PhysicalInspectionDashboardSummaryDto {
  totalInspectionsCount: number;
  passedCount: number;
  passedWithObservationsCount: number;
  outOfServiceCount: number;
  activePreTripsToday: number;
  approvedPreTripsCount: number;
  blockedPreTripsCount: number;
  criticalDefectsDetected: number;
  sctCompliancePercentage: number;
}

export type PayrollPeriodType = 'Semanal' | 'Catorcenal' | 'Quincenal' | 'Mensual' | 'Extraordinaria';

export type PayrollPeriodStatus = 'Borrador' | 'Calculado' | 'Autorizado' | 'Dispersado' | 'Cancelado';

export type PayrollReceiptStatus = 'Calculado' | 'Timbrado' | 'Cancelado' | 'ErrorTimbrado';

export type PayrollPerceptionTypeSat = 'SueldosSalarios' | 'SeptimoDia' | 'HorasExtra' | 'PrimaDominical' | 'PrimaVacacional' | 'Aguinaldo' | 'BonoPuntualidad' | 'BonoAsistencia' | 'ValesDespensa' | 'Otros';

export type PayrollDeductionTypeSat = 'SeguridadSocialImss' | 'IsrRetencion' | 'AportacionInfonavit' | 'AmortizacionInfonavit' | 'CuotaSindical' | 'PrestamoPersonal' | 'FondoAhorro' | 'PensionAlimenticia' | 'Otros';
