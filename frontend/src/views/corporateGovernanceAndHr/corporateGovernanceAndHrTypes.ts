import {
  CreateCorporateShareholderRequest,
  CreateCorporateCompanyGroupRequest,
  SaveCompanyParameterSettingRequest,
  SaveOperatingBaseParameterRequest,
  CreateOperatingBaseRequest,
  CreateCorporateDepartmentRequest,
  CreateCorporateJobPositionRequest,
  CreatePersonnelRequisitionRequest,
  AttachRequisitionEvidenceRequest,
  CreatePersonnelChecklistSectionRequest,
  CreatePersonnelChecklistItemRequest,
} from '../../types/modular-engine';

export const initialShareholder: CreateCorporateShareholderRequest = {
  fullName: '',
  rfc: '',
  postalCode: '',
  nationality: 'MEXICANA',
  shareholdingPercentage: 0,
  sharesCount: 0,
  votingPowerPercentage: 0,
  boardRole: 'ACCIONISTA',
};

export const initialCompanyGroup: CreateCorporateCompanyGroupRequest = {
  groupCode: '',
  groupName: '',
  groupType: 'HOLDING',
  description: '',
  shareData: true,
  shareCompanies: true,
};

export const initialCompanyParam: SaveCompanyParameterSettingRequest = {
  parameterKey: '',
  parameterName: '',
  parameterValue: '',
  dataType: 'STRING',
  category: 'OPERACIONES',
  description: '',
  isEditable: true,
};

export const initialBaseParam: SaveOperatingBaseParameterRequest = {
  baseId: 0,
  parameterKey: '',
  parameterName: '',
  parameterValue: '',
  dataType: 'STRING',
  description: '',
};

export const initialOperatingBase: CreateOperatingBaseRequest = {
  code: '',
  name: '',
  address: '',
  locationCity: '',
  state: '',
  radiusKm: 0,
  isRegionalHub: false,
  accountingPrefix: '',
};

export const initialDepartment: CreateCorporateDepartmentRequest = {
  code: '',
  name: '',
  description: '',
  managerName: '',
  costCenterCode: '',
  order: 1,
};

export const initialJobPosition: CreateCorporateJobPositionRequest = {
  departmentId: 0,
  code: '',
  title: '',
  description: '',
  responsibilities: '',
  requiredSkills: '',
  riskLevel: 'CLASE_I',
  workerCategory: '',
  minSalaryMxn: 0,
  maxSalaryMxn: 0,
};

export const initialPersonnelRequisition: CreatePersonnelRequisitionRequest = {
  departmentId: 0,
  jobPositionId: 0,
  baseId: 0,
  directBossName: '',
  positionsRequestedCount: 0,
  contractType: 'PERMANENTE',
  requisitionReason: '',
  minOfferedSalaryMxn: 0,
  maxOfferedSalaryMxn: 0,
  requestedByName: '',
  internalCandidatePreferred: false,
  notes: '',
};

export const initialRequisitionEvidence: AttachRequisitionEvidenceRequest = {
  checklistItemId: 0,
  candidateName: '',
  fileName: '',
  fileUrl: '',
  documentExpiryDateUtc: null,
  notes: '',
};

export const initialChecklistSection: CreatePersonnelChecklistSectionRequest = {
  sectionCode: '',
  sectionName: '',
  order: 1,
  targetWorkerCategory: '',
  isMandatory: true,
};

export const initialChecklistItem: CreatePersonnelChecklistItemRequest = {
  sectionId: 0,
  itemCode: '',
  itemDescription: '',
  documentType: '',
  isMandatory: true,
  requiresFileAttachment: true,
  expiryValidationRequired: true,
  order: 1,
};
