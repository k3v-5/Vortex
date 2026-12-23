export interface IncidentFormState {
  incidentFolio: string;
  incidentType: string;
  severityLevel: string;
  description: string;
  immediateActionTaken: string;
  tractorEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  locationCorridor: string;
  estimatedDamageCostMxn: string;
}

export interface ChecklistFormState {
  checklistFolio: string;
  inspectionType: string;
  tractorEconomicNumber: string;
  inspectorName: string;
  currentOdometerKm: string;
  allTiresApproved: boolean;
  brakesSystemApproved: boolean;
  lightsElectricalApproved: boolean;
  documentationCompleteApproved: boolean;
  criticalDefectsCount: string;
  overallAssessment: string;
  observations: string;
}

export interface EvidenceFormState {
  moduleName: string;
  associatedRecordFolio: string;
  fileName: string;
  fileExtension: string;
  fileSizeBytes: string;
  mimeType: string;
  storageRelativePath: string;
  sha256Hash: string;
  documentCategory: string;
}

export interface SavingsFormState {
  savingsPeriodYear: string;
  employeeId: string;
  employeeFullName: string;
  employeeTaxIdRfc: string;
  biweeklyContributionAmountMxn: string;
  companyMatchingPercentage: string;
}

export interface AdvanceFormState {
  consolidationFolio: string;
  operatorId: string;
  operatorFullName: string;
  unifiedRequestsCount: string;
  totalUnifiedAmountMxn: string;
  disbursementBankClabe: string;
}

export interface SupplementFormState {
  baseAgreementId: string;
  supplementFolio: string;
  clientBusinessName: string;
  supplementType: string;
  adjustedRateMxn: string;
  validFromUtc: string;
  validToUtc: string;
  notes: string;
}

export interface HelpFormState {
  articleCode: string;
  title: string;
  moduleSection: string;
  contentHtml: string;
  releaseVersion: string;
  isReleaseChangelog: boolean;
  targetUserRole: string;
}
