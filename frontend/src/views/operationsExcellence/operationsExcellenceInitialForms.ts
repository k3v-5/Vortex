import type {
  IncidentFormState,
  ChecklistFormState,
  EvidenceFormState,
  SavingsFormState,
  AdvanceFormState,
  SupplementFormState,
  HelpFormState,
} from './types';

export const INITIAL_INCIDENT_FORM: IncidentFormState = {
  incidentFolio: '',
  incidentType: 'MECANICA',
  severityLevel: 'MEDIA',
  description: '',
  immediateActionTaken: '',
  tractorEconomicNumber: '',
  trailerEconomicNumber: '',
  operatorName: '',
  locationCorridor: '',
  estimatedDamageCostMxn: '',
};

export const INITIAL_CHECKLIST_FORM: ChecklistFormState = {
  checklistFolio: '',
  inspectionType: 'PRE_VIAJE_CTPAT',
  tractorEconomicNumber: '',
  inspectorName: '',
  currentOdometerKm: '',
  allTiresApproved: true,
  brakesSystemApproved: true,
  lightsElectricalApproved: true,
  documentationCompleteApproved: true,
  criticalDefectsCount: '0',
  overallAssessment: 'APROBADO',
  observations: '',
};

export const INITIAL_EVIDENCE_FORM: EvidenceFormState = {
  moduleName: 'CARTA_PORTE',
  associatedRecordFolio: '',
  fileName: '',
  fileExtension: '',
  fileSizeBytes: '',
  mimeType: '',
  storageRelativePath: '',
  sha256Hash: '',
  documentCategory: 'ACUSE_CLIENTE',
};

export const INITIAL_SAVINGS_FORM: SavingsFormState = {
  savingsPeriodYear: '2026',
  employeeId: '',
  employeeFullName: '',
  employeeTaxIdRfc: '',
  biweeklyContributionAmountMxn: '',
  companyMatchingPercentage: '100',
};

export const INITIAL_ADVANCE_FORM: AdvanceFormState = {
  consolidationFolio: '',
  operatorId: '',
  operatorFullName: '',
  unifiedRequestsCount: '',
  totalUnifiedAmountMxn: '',
  disbursementBankClabe: '',
};

export const INITIAL_SUPPLEMENT_FORM: SupplementFormState = {
  baseAgreementId: '',
  supplementFolio: '',
  clientBusinessName: '',
  supplementType: 'ADENDA_TARIFA',
  adjustedRateMxn: '',
  validFromUtc: new Date().toISOString(),
  validToUtc: new Date(Date.now() + 365 * 86400000).toISOString(),
  notes: '',
};

export const INITIAL_HELP_FORM: HelpFormState = {
  articleCode: '',
  title: '',
  moduleSection: 'OPERACIONES',
  contentHtml: '',
  releaseVersion: '',
  isReleaseChangelog: false,
  targetUserRole: 'TODOS',
};
