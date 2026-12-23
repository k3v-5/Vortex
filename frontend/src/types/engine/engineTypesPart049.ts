// Vortex ERP - Modular Engine Types Part 49
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateFonacotRetentionCreditRequest {
  creditNumber: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  rfc: string;
  totalInstallmentsCount: number;
  currentInstallmentNumber: number;
  monthlyRetentionAmount: number;
  totalCreditAmount: number;
  confrontaDiscrepancyNotes?: string | null;
  companyId: number;
}

export interface SocialSecurityTaxReportDto {
  id: number;
  reportFolio: string;
  fiscalYear: number;
  fiscalMonth: number;
  fiscalBimonth?: number | null;
  employerRegistrationNumber: string;
  workRiskPremiumRate: number;
  activeWorkersCount: number;
  totalBaseContributionSalarySbc: number;
  totalEmployerImssQuota: number;
  totalWorkerImssQuota: number;
  totalRcvQuota: number;
  totalInfonavitHousingContribution: number;
  totalInfonavitLoanAmortization: number;
  totalFonacotRetention: number;
  totalIsrWithholdingAmount: number;
  grandTotalSettlementAmount: number;
  settlementStatus: string;
  bankPaymentReferenceSipare?: string | null;
  paymentDateUtc?: string | null;
  companyId: number;
}

export interface GenerateSocialSecurityTaxReportRequest {
  fiscalYear: number;
  fiscalMonth: number;
  employerRegistrationNumber: string;
  companyId: number;
}

export interface SocialSecurityMetricsSummaryDto {
  totalAffiliatedWorkers: number;
  pendingIdseMovementsCount: number;
  activeMedicalDisabilitiesCount: number;
  totalMonthlyImssEstimatedQuota: number;
  activeInfonavitCreditsCount: number;
  activeFonacotCreditsCount: number;
}

export type ToolEquipmentCategoryType =
  | 'HerramientasTallerMecanico'
  | 'AccesoriosCabinaNOM068'
  | 'TelefoniaCelularYSim'
  | 'EquipoComputoYScanners'
  | 'SeguridadVialYHazmat';

export type ToolItemStatus =
  | 'Disponible'
  | 'Asignado'
  | 'EnReparacion'
  | 'Extraviado'
  | 'BajaDefinitiva';

export type AssignmentType =
  | 'Colaborador'
  | 'Unidad'
  | 'MixtoColaboradorYUnidad';

export type AssignmentStatus =
  | 'Vigente'
  | 'Devuelto'
  | 'Reasignado'
  | 'ConFaltantes'
  | 'Cancelado';

export type ItemCondition =
  | 'Nuevo'
  | 'Bueno'
  | 'Regular'
  | 'Danado'
  | 'Inservible';

export type AuditResultStatus =
  | 'Conforme'
  | 'ConObservaciones'
  | 'NoConformeFaltantes';

export interface ToolEquipmentCategoryDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description?: string | null;
  categoryType: number | ToolEquipmentCategoryType;
  categoryTypeName: string;
  requiresSerialNumber: boolean;
  requiresNom068Inspection: boolean;
  inspectionFrequencyDays: number;
  isActive: boolean;
}

export interface CreateToolEquipmentCategoryRequest {
  companyId: number;
  code: string;
  name: string;
  description?: string | null;
  categoryType: number;
  requiresSerialNumber: boolean;
  requiresNom068Inspection: boolean;
  inspectionFrequencyDays: number;
}

export interface UpdateToolEquipmentCategoryRequest {
  id: number;
  companyId: number;
  name: string;
  description?: string | null;
  categoryType: number;
  requiresSerialNumber: boolean;
  requiresNom068Inspection: boolean;
  inspectionFrequencyDays: number;
  isActive: boolean;
}

export interface ToolEquipmentItemDto {
  id: number;
  companyId: number;
  categoryId: number;
  categoryName: string;
  categoryType: number | ToolEquipmentCategoryType;
  itemCode: string;
  name: string;
  serialNumber?: string | null;
  brand?: string | null;
  model?: string | null;
  description?: string | null;
  imeiNumber?: string | null;
  simCardNumber?: string | null;
  phoneNumber?: string | null;
  macAddress?: string | null;
  commercialValue: number;
  replacementCost: number;
  status: number | ToolItemStatus;
  statusName: string;
  currentCondition: number | ItemCondition;
  conditionName: string;
  warehouseId?: number | null;
  warehouseLocation?: string | null;
  purchaseDate?: string | null;
  warrantyExpirationDate?: string | null;
}

export interface CreateToolEquipmentItemRequest {
  companyId: number;
  categoryId: number;
  itemCode: string;
  name: string;
  serialNumber?: string | null;
  brand?: string | null;
  model?: string | null;
  description?: string | null;
  imeiNumber?: string | null;
  simCardNumber?: string | null;
  phoneNumber?: string | null;
  macAddress?: string | null;
  commercialValue: number;
  replacementCost: number;
  status: number;
  currentCondition: number;
  warehouseId?: number | null;
  warehouseLocation?: string | null;
  purchaseDate?: string | null;
  warrantyExpirationDate?: string | null;
}

export interface UpdateToolEquipmentItemRequest {
  id: number;
  companyId: number;
  categoryId: number;
  name: string;
  serialNumber?: string | null;
  brand?: string | null;
  model?: string | null;
  description?: string | null;
  imeiNumber?: string | null;
  simCardNumber?: string | null;
  phoneNumber?: string | null;
  macAddress?: string | null;
  commercialValue: number;
  replacementCost: number;
  status: number;
  currentCondition: number;
  warehouseId?: number | null;
  warehouseLocation?: string | null;
}

export interface ToolEquipmentAssignmentItemDto {
  id: number;
  assignmentId: number;
  toolEquipmentItemId: number;
  itemCode: string;
  itemName: string;
  serialNumber?: string | null;
  brand?: string | null;
  model?: string | null;
  quantityAssigned: number;
  quantityReturned: number;
  unitCost: number;
  conditionAtDelivery: number | ItemCondition;
  conditionAtReturn?: number | ItemCondition | null;
  isChargeableToEmployee: boolean;
  penaltyChargeAmount: number;
  chargePayrollNotes?: string | null;
  observations?: string | null;
  status: string;
}

export interface ToolEquipmentAssignmentDto {
  id: number;
  companyId: number;
  folio: string;
  assignmentType: number | AssignmentType;
  assignmentTypeName: string;
  employeeId?: number | null;
  employeeFullName?: string | null;
  employeePosition?: string | null;
  unitId?: number | null;
  unitPlateOrEco?: string | null;
  assignmentDate: string;
  expectedReturnDate?: string | null;
  actualReturnDate?: string | null;
  status: number | AssignmentStatus;
  statusName: string;
  notes?: string | null;
  digitalSignatureHash?: string | null;
  responsibleSignerName?: string | null;
  signedAtUtc?: string | null;
  itemsCount: number;
  totalAssignedCost: number;
  details: ToolEquipmentAssignmentItemDto[];
}
