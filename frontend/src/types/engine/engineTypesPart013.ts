// Vortex ERP - Modular Engine Types Part 13
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PhysicalInspectionItemDto } from './engineTypesPart012';

export interface PhysicalInspectionRecordDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  folio: string;
  inspectionDateUtc: string;
  tractorCode: string;
  trailerCode?: string;
  driverName: string;
  inspectorName: string;
  odometer: number;
  totalPointsInspected: number;
  passedPoints: number;
  failedPoints: number;
  hasCriticalFailures: boolean;
  resultStatus: string;
  passedNom068: boolean;
  remarks?: string;
  authorizedBy?: string;
  items: PhysicalInspectionItemDto[];
}

export interface PhysicalInspectionItemInput {
  category: string;
  pointDescription: string;
  isCritical: boolean;
  passed: boolean;
  observedValue?: string;
  defectSeverity: string;
  correctiveAction?: string;
}

export interface CreatePhysicalInspectionPayload {
  companyId: number;
  yardLocationId: number;
  tractorCode: string;
  trailerCode?: string;
  driverName: string;
  inspectorName: string;
  odometer: number;
  remarks?: string;
  items: PhysicalInspectionItemInput[];
}

export interface CtpatInspectionPointDto {
  id: number;
  pointNumber: number;
  sectionName: string;
  inspectionCriteria: string;
  isCompliant: boolean;
  anomalyDescription?: string;
  photoEvidenceUrl?: string;
}

export interface CtpatInspectionRecordDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  folio: string;
  inspectionDateUtc: string;
  tractorCode: string;
  trailerOrContainerCode: string;
  containerType: string;
  sealNumberIso17712: string;
  vvttMethodVerified: boolean;
  driverName: string;
  driverB1FastCard?: string;
  inspectorName: string;
  destinationCity: string;
  totalPointsEvaluated: number;
  pointsCompliant: number;
  hasAnomaliesOrTampering: boolean;
  status: string;
  securityAlertDispatched: boolean;
  digitalSignatureToken?: string;
  points: CtpatInspectionPointDto[];
}

export interface CtpatInspectionPointInput {
  pointNumber: number;
  sectionName: string;
  inspectionCriteria: string;
  isCompliant: boolean;
  anomalyDescription?: string;
  photoEvidenceUrl?: string;
}

export interface CreateCtpatInspectionPayload {
  companyId: number;
  yardLocationId: number;
  tractorCode: string;
  trailerOrContainerCode: string;
  containerType: string;
  sealNumberIso17712: string;
  vvttMethodVerified: boolean;
  driverName: string;
  driverB1FastCard?: string;
  inspectorName: string;
  destinationCity: string;
  points: CtpatInspectionPointInput[];
}

export interface YardMovementDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  yardName: string;
  folio: string;
  trailerOrContainerCode: string;
  originSpot: string;
  destinationSpot: string;
  hostlerUnitCode: string;
  hostlerDriverName: string;
  movementType: string;
  requestedAtUtc: string;
  startedAtUtc?: string;
  completedAtUtc?: string;
  status: string;
  priority: string;
  notes?: string;
}

export interface CreateYardMovementPayload {
  companyId: number;
  yardLocationId: number;
  trailerOrContainerCode: string;
  originSpot: string;
  destinationSpot: string;
  hostlerUnitCode: string;
  hostlerDriverName: string;
  movementType: string;
  priority: string;
  notes?: string;
}

export interface YardDashboardSummaryDto {
  totalYards: number;
  totalCapacitySlots: number;
  totalOccupiedSlots: number;
  availableSlots: number;
  todayGateIns: number;
  todayGateOuts: number;
  nom068InspectionsPassed: number;
  nom068InspectionsRejected: number;
  ctpatInspectionsApproved: number;
  ctpatSecurityAlerts: number;
  pendingYardMovements: number;
}

export interface VendorPortalAccountDto {
  id: number;
  companyId: number;
  vendorId: number;
  userName: string;
  contactName: string;
  contactEmail: string;
  contactPhone: string;
  isActive: boolean;
  canScheduleDocks: boolean;
  canSubmitInvoices: boolean;
  lastLoginAtUtc?: string;
  createdAtUtc: string;
}

export interface CreateVendorPortalAccountPayload {
  companyId: number;
  vendorId: number;
  userName: string;
  password: string;
  contactName: string;
  contactEmail: string;
  contactPhone: string;
  canScheduleDocks?: boolean;
  canSubmitInvoices?: boolean;
}

export interface VendorComplianceDocumentDto {
  id: number;
  companyId: number;
  vendorId: number;
  documentType: string;
  documentFolio: string;
  fileName: string;
  fileExtension: string;
  fileUrl: string;
  issueDate: string;
  expiryDate?: string;
  verificationStatus: string;
  rejectionReason?: string;
  verifiedBy?: string;
  verifiedAtUtc?: string;
}

export interface UploadComplianceDocumentPayload {
  companyId: number;
  vendorId: number;
  documentType: string;
  documentFolio: string;
  fileName: string;
  fileExtension: string;
  fileUrl: string;
  issueDate: string;
  expiryDate?: string;
}

export interface VerifyComplianceDocumentPayload {
  documentId: number;
  verificationStatus: string;
  rejectionReason?: string;
  verifiedBy: string;
}

export interface DockAppointmentDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  vendorId: number;
  folio: string;
  appointmentType: string;
  scheduledStartUtc: string;
  scheduledEndUtc: string;
  actualArrivalUtc?: string;
  actualDepartureUtc?: string;
  assignedDockDoor: string;
  vehiclePlates: string;
  driverName: string;
  driverPhone: string;
  cargoDescription: string;
  palletsOrPackagesCount: number;
  purchaseOrderId?: number;
  assignmentOrderId?: number;
  status: string;
  remarks: string;
  checkInBy?: string;
}
