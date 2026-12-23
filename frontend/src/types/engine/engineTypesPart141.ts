// Vortex ERP - Modular Engine Types Part 141
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface RecordDockDemurragePayload {
  yardDockBayId: number;
  assignmentOrderId?: number;
  unitEconomicNumber: string;
  trailerNumber: string;
  arrivalAtDockUtc: string;
  operationsStartUtc?: string;
  operationsEndUtc?: string;
  departureFromDockUtc?: string;
  allowedFreeMinutes: number;
  customerChargeAmount: number;
  justification?: string;
}

export interface EquipmentToolInspectionDto {
  id: number;
  companyId: number;
  gateAccessLogId?: number;
  unitEconomicNumber: string;
  trailerNumber?: string;
  operatorName: string;
  inspectionDateUtc: string;
  hasTarpaulins: boolean;
  tarpaulinsCount: number;
  hasChains: boolean;
  chainsCount: number;
  hasBinders: boolean;
  bindersCount: number;
  hasExtinguisher: boolean;
  hasReflectiveTriangles: boolean;
  hasToolkit: boolean;
  inspectionResult: string;
  observations?: string;
}

export interface RegisterEquipmentToolInspectionPayload {
  gateAccessLogId?: number;
  unitEconomicNumber: string;
  trailerNumber?: string;
  operatorName: string;
  hasTarpaulins: boolean;
  tarpaulinsCount: number;
  hasChains: boolean;
  chainsCount: number;
  hasBinders: boolean;
  bindersCount: number;
  hasExtinguisher: boolean;
  hasReflectiveTriangles: boolean;
  hasToolkit: boolean;
  inspectionResult: number; 
  observations?: string;
}

export interface YardControlSummaryDto {
  totalUnitsInYard: number;
  activeDocksOccupied: number;
  totalActiveDocks: number;
  demurrageAlertsCount: number;
  pendingSealAuditsCount: number;
  todayGateMovementsCount: number;
  averageDockStayMinutes: number;
}

export type DocumentPackageStatusType =
  | 'PENDIENTE'
  | 'EN_REVISION'
  | 'APROBADO_PARA_FACTURAR'
  | 'RECHAZADO'
  | 'INCOMPLETO'
  | 'LIBERADO_MESA_CONTROL';

export type DeliveryProofDocType =
  | 'CARTA_PORTE_FIRMADA'
  | 'REMISION_SELLADA_CLIENTE'
  | 'TICKET_BASCULA'
  | 'FOTO_DESCARGA'
  | 'ACTA_MERMA_DISCREPANCIA'
  | 'HOJA_INSPECCION'
  | 'OTRO';

export type DocumentValidationStatusType =
  | 'PENDIENTE'
  | 'VALIDADO'
  | 'RECHAZADO'
  | 'CON_DISCREPANCIA';

export interface TripDocumentPackageDto {
  id: number;
  companyId: number;
  folio: string;
  tripFolio: string;
  assignmentOrderFolio: string;
  clientId: number;
  clientName: string;
  origin: string;
  destination: string;
  driverName: string;
  tractorNumber: string;
  status: DocumentPackageStatusType;
  deliveryDateUtc?: string;
  totalRequiredDocuments: number;
  uploadedDocumentsCount: number;
  validatedDocumentsCount: number;
  rejectionReason?: string;
  isReleasedForBilling: boolean;
  releasedAtUtc?: string;
  releasedBy?: string;
  billingFolio?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface DeliveryProofDocumentDto {
  id: number;
  companyId: number;
  tripDocumentPackageId: number;
  documentType: DeliveryProofDocType;
  customDocumentTypeName: string;
  fileName: string;
  fileExtension: string;
  fileSizeBytes: number;
  storageUri: string;
  sha256Checksum: string;
  status: DocumentValidationStatusType;
  hasCustomerStamp: boolean;
  hasCustomerSignature: boolean;
  hasPhysicalDocumentReceived: boolean;
  physicalReceptionDateUtc?: string;
  discrepancyNotes?: string;
  validatedAtUtc?: string;
  validatedBy?: string;
  createdAtUtc: string;
}

export interface ClientDocumentRequirementDto {
  id: number;
  companyId: number;
  clientId: number;
  clientName: string;
  agreementFolio?: string;
  documentType: DeliveryProofDocType;
  requirementName: string;
  isMandatoryForBilling: boolean;
  requiresOriginalPhysicalCopy: boolean;
  physicalCopiesCount: number;
  maxDeliveryWindowHours: number;
  requiresCustomerSeal: boolean;
  requiresSignature: boolean;
  isActive: boolean;
}

export interface DocumentAttachmentGroupDto {
  id: number;
  companyId: number;
  groupCode: string;
  groupName: string;
  description: string;
  appliesTo: string;
  isActive: boolean;
}

export interface DocumentAuditRecordDto {
  id: number;
  companyId: number;
  tripDocumentPackageId: number;
  deliveryProofDocumentId?: number;
  action: string;
  performedBy: string;
  comments: string;
  previousStatus: string;
  newStatus: string;
  eventTimestampUtc: string;
}

export interface PodDocumentSummaryDto {
  totalPackages: number;
  pendingValidationPackages: number;
  approvedPackages: number;
  rejectedPackages: number;
  releasedForBillingPackages: number;
  totalUploadedProofs: number;
  validatedProofsToday: number;
  pendingProofsCount: number;
  complianceRatePercentage: number;
}

export interface TripDocumentPackageDetailDto {
  package: TripDocumentPackageDto;
  proofDocuments: DeliveryProofDocumentDto[];
  clientRequirements: ClientDocumentRequirementDto[];
  auditTrail: DocumentAuditRecordDto[];
}

export interface CreateOrUpdatePackagePayload {
  tripFolio: string;
  assignmentOrderFolio: string;
  clientId: number;
  clientName: string;
  origin: string;
  destination: string;
  driverName: string;
  tractorNumber: string;
  deliveryDateUtc?: string;
  notes?: string;
}

export interface UploadProofDocumentPayload {
  documentType: number; 
  customDocumentTypeName: string;
  fileName: string;
  fileExtension: string;
  fileSizeBytes: number;
  storageUri: string;
  sha256Checksum: string;
  hasCustomerStamp: boolean;
  hasCustomerSignature: boolean;
  hasPhysicalDocumentReceived: boolean;
}

export interface ValidateProofDocumentPayload {
  status: number; 
  hasCustomerStamp: boolean;
  hasCustomerSignature: boolean;
  hasPhysicalDocumentReceived: boolean;
  discrepancyNotes?: string;
  validatedBy: string;
}

export interface ReleasePackageForBillingPayload {
  releasedBy: string;
  billingFolio?: string;
  notes?: string;
}

export interface ConfigureClientRequirementPayload {
  clientId: number;
  clientName: string;
  agreementFolio?: string;
  documentType: number;
  requirementName: string;
  isMandatoryForBilling: boolean;
  requiresOriginalPhysicalCopy: boolean;
  physicalCopiesCount: number;
  maxDeliveryWindowHours: number;
  requiresCustomerSeal: boolean;
  requiresSignature: boolean;
  isActive: boolean;
}
