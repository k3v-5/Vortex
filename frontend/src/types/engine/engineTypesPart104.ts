// Vortex ERP - Modular Engine Types Part 104
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateNom068CertificationRequest {
  companyId: number;
  trailerNumber: string;
  trailerVin: string;
  plates: string;
  authorizedInspectionUnit: string;
  technicianLicense: string;
  stickerNumber: string;
  brakesScore: number;
  suspensionScore: number;
  tiresScore: number;
  lightsAndElectricalScore: number;
  observations?: string;
}

export interface IsoQualityDocumentDto {
  id: number;
  companyId: number;
  documentCode: string;
  title: string;
  hierarchyLevel: string;
  documentTypeId: number;
  documentTypeName: string;
  responsibleDepartmentId: number;
  departmentName: string;
  responsibleAuthor: string;
  responsibleReviewer?: string;
  responsibleApprover?: string;
  revisionNumber: number;
  releaseDate?: string;
  effectiveDate?: string;
  expirationDate?: string;
  nextReviewDate?: string;
  locationArea: string;
  retentionPolicyId?: number;
  retentionPolicyName: string;
  fileName: string;
  fileExtension: string;
  filePath: string;
  fileSizeBytes: number;
  fileHashSha256: string;
  status: string;
}

export interface CreateIsoQualityDocumentRequest {
  documentCode: string;
  title: string;
  hierarchyLevel: string;
  documentTypeId: number;
  documentTypeName: string;
  responsibleDepartmentId: number;
  departmentName: string;
  responsibleAuthor: string;
  responsibleReviewer: string;
  responsibleApprover: string;
  releaseDate?: string;
  locationArea: string;
  retentionPolicyId?: number;
  retentionPolicyName: string;
  fileName: string;
  fileExtension: string;
}

export interface IsoRetentionPolicyDto {
  id: number;
  companyId: number;
  policyCode: string;
  policyName: string;
  description: string;
  activeArchiveYears: number;
  inactiveArchiveYears: number;
  finalDispositionMethod: string;
  legalBasis: string;
  status: string;
}

export interface CreateRetentionPolicyRequest {
  policyCode: string;
  policyName: string;
  description: string;
  activeArchiveYears: number;
  inactiveArchiveYears: number;
  finalDispositionMethod: string;
  legalBasis: string;
}

export interface IsoDocumentTypeDto {
  id: number;
  companyId: number;
  typeCode: string;
  typeName: string;
  description: string;
  hierarchyRank: number;
  mandatoryApprovalFlow: boolean;
  status: string;
}

export interface CreateIsoDocumentTypeRequest {
  typeCode: string;
  typeName: string;
  description: string;
  hierarchyRank: number;
  mandatoryApprovalFlow: boolean;
}

export interface IsoHierarchyDto {
  id: number;
  companyId: number;
  hierarchyCode: string;
  levelName: string;
  description: string;
  processArea: string;
  status: string;
}

export interface CreateHierarchyRequest {
  hierarchyCode: string;
  levelName: string;
  description: string;
  processArea: string;
}

export interface IsoUncontrolledCopyDto {
  id: number;
  companyId: number;
  isoDocumentId: number;
  documentCode: string;
  documentTitle: string;
  requesterName: string;
  departmentName: string;
  purposeReason: string;
  issueDate: string;
  watermarkText: string;
  copiesIssued: number;
  authorizedBy: string;
  digitalSignatureHash: string;
  status: string;
}

export interface IssueUncontrolledCopyRequest {
  isoDocumentId: number;
  requesterName: string;
  departmentName: string;
  purposeReason: string;
  copiesIssued: number;
  authorizedBy: string;
}

export interface PersonnelChecklistDto {
  id: number;
  companyId: number;
  checklistCode: string;
  checklistName: string;
  targetJobRole: string;
  description: string;
  isMandatoryForHire: boolean;
  isMandatoryForDispatch: boolean;
  status: string;
  sectionCount: number;
  itemCount: number;
}

export interface CreatePersonnelChecklistRequest {
  checklistCode: string;
  checklistName: string;
  targetJobRole: string;
  description: string;
  isMandatoryForHire: boolean;
  isMandatoryForDispatch: boolean;
}

export interface CreatePersonnelItemRequest {
  sectionId: number;
  itemCode: string;
  requirementName: string;
  isMandatory: boolean;
  requiresExpirationDate: boolean;
  validityPeriodMonths: number;
  alertThresholdDays: number;
  appliesToCategory: string;
}

export interface DigitalAttachmentDto {
  id: number;
  companyId: number;
  entityType: string;
  entityId: string;
  folio: string;
  documentCategory: string;
  documentTypeName: string;
  fileName: string;
  fileExtension: string;
  filePath: string;
  fileSizeBytes: number;
  effectiveDate?: string;
  expirationDate?: string;
  coverageType: string;
  policyNumber: string;
  insuranceAmount: number;
  validationStatus: string;
  validatedBy?: string;
  validationDate?: string;
  notes?: string;
  fileHashSha256: string;
}

export interface CreateDigitalAttachmentRequest {
  entityType: string;
  entityId: string;
  folio: string;
  documentCategory: string;
  documentTypeName: string;
  fileName: string;
  fileExtension: string;
  effectiveDate?: string;
  expirationDate?: string;
  coverageType?: string;
  policyNumber?: string;
  insuranceAmount?: number;
  notes?: string;
}

export interface TripDocumentDto {
  id: number;
  companyId: number;
  tripId: number;
  tripFolio: string;
  documentCode: string;
  documentName: string;
  documentFolio: string;
  isRequiredForDispatch: boolean;
  isSubmitted: boolean;
  submissionDate?: string;
  filePath: string;
  isValidated: boolean;
  validatedBy?: string;
  validationDate?: string;
  validationNotes?: string;
  fileHashSha256: string;
  status: string;
}
