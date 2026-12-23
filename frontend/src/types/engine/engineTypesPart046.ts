// Vortex ERP - Modular Engine Types Part 46
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { UniformIssuanceType, UniformItemCategory, UniformReturnReason } from './engineTypesPart045';

export type UniformSecurityDisposition =
  | 'DestruccionInsignias'
  | 'LavadoYReutilizacion'
  | 'BajaTotalDesecho'
  | string;

export interface UniformPpeItemDto {
  id: number;
  itemCode: string;
  name: string;
  category: UniformItemCategory;
  standardNorm: string;
  unitCost: number;
  replacementCycleMonths: number;
  isMandatoryReturnOnSeparation: boolean;
  stockQuantity: number;
  reorderPoint: number;
  yardLocation: string;
  isActive: boolean;
  companyId: number;
}

export interface CreateUniformPpeItemRequest {
  itemCode: string;
  name: string;
  category: UniformItemCategory | number;
  standardNorm: string;
  unitCost: number;
  replacementCycleMonths: number;
  isMandatoryReturnOnSeparation: boolean;
  stockQuantity: number;
  reorderPoint: number;
  yardLocation: string;
  companyId: number;
}

export interface UpdateUniformPpeItemRequest {
  id: number;
  name: string;
  category: UniformItemCategory | number;
  standardNorm: string;
  unitCost: number;
  replacementCycleMonths: number;
  isMandatoryReturnOnSeparation: boolean;
  stockQuantity: number;
  reorderPoint: number;
  yardLocation: string;
  isActive: boolean;
}

export interface EmployeeUniformProfileDto {
  id: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  shirtSize: string;
  pantsSize: string;
  shoeSize: string;
  reflectiveVestSize: string;
  jacketSize: string;
  lastIssuanceDate?: string | null;
  nextScheduledIssuanceDate?: string | null;
  remarks?: string | null;
  isActive: boolean;
  companyId: number;
}

export interface SaveEmployeeUniformProfileRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  shirtSize: string;
  pantsSize: string;
  shoeSize: string;
  reflectiveVestSize: string;
  jacketSize: string;
  remarks?: string | null;
  companyId: number;
}

export interface UniformIssuanceItemDto {
  id: number;
  issuanceOrderId: number;
  uniformPpeItemId: number;
  itemCode: string;
  itemName: string;
  category: UniformItemCategory;
  standardNorm: string;
  size: string;
  quantity: number;
  unitCost: number;
  totalCost: number;
  serialOrLotNumber?: string | null;
  lifecycleExpiryDate: string;
  isReturned: boolean;
  status: string;
}

export interface CreateUniformIssuanceItemRequest {
  uniformPpeItemId: number;
  size: string;
  quantity: number;
  serialOrLotNumber?: string | null;
}

export interface UniformIssuanceOrderDto {
  id: number;
  folio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  issuanceDate: string;
  issuanceType: UniformIssuanceType;
  deliveryYard: string;
  status: string;
  totalPieces: number;
  totalValue: number;
  employeeSignatureAcuse: string;
  deliveredByUserId: string;
  remarks?: string | null;
  items: UniformIssuanceItemDto[];
  companyId: number;
}

export interface CreateUniformIssuanceOrderRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  issuanceType: UniformIssuanceType | number;
  deliveryYard: string;
  deliveredByUserId: string;
  remarks?: string | null;
  items: CreateUniformIssuanceItemRequest[];
  companyId: number;
}

export interface UniformReturnRecordDto {
  id: number;
  folio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  returnDate: string;
  reason: UniformReturnReason;
  totalItemsExpected: number;
  totalItemsReturned: number;
  totalItemsMissingOrDamaged: number;
  penaltyDeductionAmount: number;
  isPayrollDeductionAuthorized: boolean;
  inspectorUserId: string;
  securityDisposition: UniformSecurityDisposition;
  remarks?: string | null;
  companyId: number;
}

export interface CreateUniformReturnRecordRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  reason: UniformReturnReason | number;
  totalItemsExpected: number;
  totalItemsReturned: number;
  totalItemsMissingOrDamaged: number;
  missingItemsCost: number;
  isPayrollDeductionAuthorized: boolean;
  inspectorUserId: string;
  securityDisposition: UniformSecurityDisposition | number;
  remarks?: string | null;
  companyId: number;
}

export interface UniformInventoryItemDto {
  uniformPpeItemId: number;
  itemCode: string;
  name: string;
  category: UniformItemCategory;
  standardNorm: string;
  stockQuantity: number;
  reorderPoint: number;
  yardLocation: string;
  needsReorder: boolean;
  unitCost: number;
  totalValuation: number;
}

export interface UniformPayrollChargeReportDto {
  id: number;
  folio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  returnDate: string;
  missingItemsCount: number;
  penaltyDeductionAmount: number;
  isPayrollDeductionAuthorized: boolean;
  inspectorUserId: string;
  remarks: string;
}

export interface UniformMetricsSummaryDto {
  totalCatalogItems: number;
  totalActiveProfiles: number;
  totalIssuancesThisMonth: number;
  totalPiecesDelivered: number;
  lowStockAlertCount: number;
  totalPayrollDeductionPending: number;
}

export type TrainingModality = 'Presencial' | 'VirtualEnVivo' | 'AutodirigidoEnLinea' | 'Hibrido';

export type TrainingCourseStatus = 'Borrador' | 'Programado' | 'EnCurso' | 'Concluido' | 'Cancelado';

export type EnrollmentStatus = 'Inscrito' | 'Asistiendo' | 'Completado' | 'Reprobado' | 'Cancelado';

export type CertificationResult = 'Acreditado' | 'NoAcreditado' | 'PendienteEvaluacion';

export type TrainingProgramType =
  | 'OperadorAprendizEscuelita'
  | 'ActualizacionDefensiva'
  | 'CertificacionCtpatOea'
  | 'MaterialesPeligrososHazmat'
  | 'InduccionInstitucional'
  | 'EspecialidadReeferCadenaFrio';

export type TrainingEvidenceType =
  | 'ConstanciaDc3Firmada'
  | 'DiplomaCertificadoAcreditacion'
  | 'ListaAsistenciaFirmada'
  | 'EvidenciaFotograficaCapacitacion'
  | 'EvaluacionExamenFisicoEscrito'
  | 'LicenciaAptoMedico';
