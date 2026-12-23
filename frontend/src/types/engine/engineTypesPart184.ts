// Vortex ERP - Modular Engine Types Part 184
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PersonnelChecklistItemDto } from './engineTypesPart200';

export interface OperatingBaseDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  address: string;
  locationCity: string;
  state: string;
  radiusKm: number;
  isRegionalHub: boolean;
  accountingPrefix: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateOperatingBaseRequest {
  code: string;
  name: string;
  address: string;
  locationCity: string;
  state: string;
  radiusKm: number;
  isRegionalHub: boolean;
  accountingPrefix: string;
}

export interface CorporateDepartmentDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description: string;
  managerName: string;
  costCenterCode: string;
  order: number;
  status: string;
  createdAtUtc: string;
}

export interface CreateCorporateDepartmentRequest {
  code: string;
  name: string;
  description: string;
  managerName: string;
  costCenterCode: string;
  order: number;
}

export interface CorporateJobPositionDto {
  id: number;
  companyId: number;
  departmentId: number;
  departmentName: string;
  code: string;
  title: string;
  description: string;
  responsibilities: string;
  requiredSkills: string;
  riskLevel: string;
  workerCategory: string;
  minSalaryMxn: number;
  maxSalaryMxn: number;
  status: string;
  createdAtUtc: string;
}

export interface CreateCorporateJobPositionRequest {
  departmentId: number;
  code: string;
  title: string;
  description: string;
  responsibilities: string;
  requiredSkills: string;
  riskLevel: string;
  workerCategory: string;
  minSalaryMxn: number;
  maxSalaryMxn: number;
}

export interface PersonnelRequisitionDocumentEvidenceDto {
  id: number;
  companyId: number;
  requisitionId: number;
  checklistItemId: number;
  checklistItemDescription: string;
  candidateName: string;
  fileName: string;
  fileUrl: string;
  documentExpiryDateUtc?: string | null;
  verificationStatus: string;
  verifiedByName?: string | null;
  verificationNotes?: string | null;
  createdAtUtc: string;
}

export interface PersonnelRequisitionDto {
  id: number;
  companyId: number;
  folio: string;
  departmentId: number;
  departmentName: string;
  jobPositionId: number;
  jobPositionTitle: string;
  baseId: number;
  baseName: string;
  directBossName: string;
  positionsRequestedCount: number;
  contractType: string;
  requisitionReason: string;
  minOfferedSalaryMxn: number;
  maxOfferedSalaryMxn: number;
  requestedByName: string;
  hrApproverName?: string | null;
  hrApprovalDateUtc?: string | null;
  directorApproverName?: string | null;
  directorApprovalDateUtc?: string | null;
  status: string;
  rejectionReason?: string | null;
  internalCandidatePreferred: boolean;
  notes: string;
  createdAtUtc: string;
  evidences: PersonnelRequisitionDocumentEvidenceDto[];
}

export interface CreatePersonnelRequisitionRequest {
  departmentId: number;
  jobPositionId: number;
  baseId: number;
  directBossName: string;
  positionsRequestedCount: number;
  contractType: string;
  requisitionReason: string;
  minOfferedSalaryMxn: number;
  maxOfferedSalaryMxn: number;
  requestedByName: string;
  internalCandidatePreferred: boolean;
  notes: string;
}

export interface ApproveRequisitionByHrRequest {
  approverName: string;
}

export interface ApproveRequisitionByDirectorRequest {
  approverName: string;
}

export interface RejectRequisitionRequest {
  approverName: string;
  rejectionReason: string;
}

export interface PersonnelChecklistSectionDto {
  id: number;
  companyId: number;
  sectionCode: string;
  sectionName: string;
  order: number;
  targetWorkerCategory: string;
  isMandatory: boolean;
  status: string;
  createdAtUtc: string;
  items: PersonnelChecklistItemDto[];
}

export interface CreatePersonnelChecklistSectionRequest {
  sectionCode: string;
  sectionName: string;
  order: number;
  targetWorkerCategory: string;
  isMandatory: boolean;
}

export interface CreatePersonnelChecklistItemRequest {
  sectionId: number;
  itemCode: string;
  itemDescription: string;
  documentType: string;
  isMandatory: boolean;
  requiresFileAttachment: boolean;
  expiryValidationRequired: boolean;
  order: number;
}

export interface AttachRequisitionEvidenceRequest {
  checklistItemId: number;
  candidateName: string;
  fileName: string;
  fileUrl: string;
  documentExpiryDateUtc?: string | null;
  notes?: string | null;
}

export interface FreightCommercialKpis {
  activeAgreementsCount: number;
  totalAvailableDepositsMxn: number;
  pendingAuthorizationsCount: number;
  totalCreditNotesAvailableMxn: number;
  totalAppliedThisMonthMxn: number;
}

export interface CommercialAgreementProductDto {
  id: number;
  companyId: number;
  commercialAgreementId: number;
  productCode: string;
  productName: string;
  satProductCode: string;
  cargoSector: string;
  temperatureControl: string;
  agreedUnitRateMxn: number;
  billingUnit: string;
  requiresCofeprisPermit: boolean;
  status: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateCommercialAgreementProductRequest {
  commercialAgreementId: number;
  productCode: string;
  productName: string;
  satProductCode: string;
  cargoSector: string;
  temperatureControl: string;
  agreedUnitRateMxn: number;
  billingUnit: string;
  requiresCofeprisPermit: boolean;
  notes?: string;
}

export interface CommercialAgreementAddendumFolioDto {
  id: number;
  companyId: number;
  commercialAgreementId: number;
  folioNumber: string;
  addendumDescription: string;
  addendumVersion: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  adjustedFuelBasePriceMxn: number;
  generalRateAdjustmentPercentage: number;
  status: string;
  approvedBy: string;
  approvedAtUtc?: string | null;
  createdAtUtc: string;
}
