// Vortex ERP - Modular Engine Types Part 164
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface RegisterIncidentAgreementPayload {
  companyId: number;
  workerId: number;
  workerEmployeeNumber: string;
  workerFullName: string;
  incidentDate: string;
  incidentCategory: string;
  descriptionOfFacts: string;
  settlementTerms: string;
  humanResourcesRepresentative: string;
  unionRepresentative: string;
}

export interface HealthAndQualityLookupItemDto {
  id: number;
  companyId: number;
  categoryGroup: string;
  code: string;
  name: string;
  description: string;
  parentId?: number | null;
  isRevisionCheck: boolean;
  status: string;
}

export interface HealthAndQualityKpiSummaryDto {
  totalClinicalEvaluationsCount: number;
  fitDriversCount: number;
  temporaryUnfitDriversCount: number;
  activeTrainingCoursesCount: number;
  enrolledWorkersCount: number;
  driverFitnessRatePercentage: number;
}

export interface IsoQualityKpiSummaryDto {
  totalControlledDocumentsCount: number;
  activeArchiveLocationsCount: number;
  uncontrolledCopiesIssuedCount: number;
  slaCompliantDeliveriesCount: number;
  slaComplianceRatePercentage: number;
  calibratedVolumetricTanksCount: number;
}

export interface IsoArchiveLocationDto {
  id: number;
  companyId: number;
  locationCode: string;
  locationName: string;
  description: string;
  physicalBuilding: string;
  rackOrVaultShelf: string;
  isCloudStorage: boolean;
  storageBucketUrl: string;
  status: string;
}

export interface CreateArchiveLocationPayload {
  companyId: number;
  locationCode: string;
  locationName: string;
  description: string;
  physicalBuilding: string;
  rackOrVaultShelf: string;
  isCloudStorage: boolean;
  storageBucketUrl: string;
}

export interface IsoDocumentPermissionDto {
  id: number;
  companyId: number;
  documentId?: number | null;
  documentCode?: string | null;
  departmentId?: number | null;
  departmentName?: string | null;
  userId: number;
  userLogin: string;
  userFullName: string;
  canRead: boolean;
  canDownloadPdf: boolean;
  canRequestPrintedCopy: boolean;
  canApproveOrReview: boolean;
  hasPricingAccess: boolean;
  status: string;
}

export interface GrantDocumentPermissionPayload {
  companyId: number;
  documentId?: number | null;
  documentCode?: string | null;
  departmentId?: number | null;
  departmentName?: string | null;
  userId: number;
  userLogin: string;
  userFullName: string;
  canRead: boolean;
  canDownloadPdf: boolean;
  canRequestPrintedCopy: boolean;
  canApproveOrReview: boolean;
  hasPricingAccess: boolean;
}

export interface QualityDeliveryEstimateDto {
  id: number;
  companyId: number;
  orderId: number;
  orderFolio: string;
  clientName: string;
  contractualScheduledDate: string;
  estimatedDeliveryDateUtc: string;
  calculationMethod: string;
  confidencePercentage: number;
  isSlaCompliant: boolean;
  riskLevel: string;
  qualityAssuranceNotes: string;
  status: string;
}

export interface EstimateDeliveryDatePayload {
  companyId: number;
  orderId: number;
  orderFolio: string;
  clientName: string;
  contractualScheduledDate: string;
  estimatedDeliveryDateUtc: string;
  calculationMethod: string;
  confidencePercentage: number;
  qualityAssuranceNotes: string;
}

export interface VolumetricParameterDto {
  id: number;
  companyId: number;
  parameterCode: string;
  tankEquipmentType: string;
  fluidType: string;
  maxGrossCapacityLiters: number;
  expansionTolerancePercentage: number;
  vaporRecoverySystemRequired: boolean;
  calibrationFrequencyMonths: number;
  lastCalibrationDate?: string | null;
  nextCalibrationDueDate?: string | null;
  calibrationCertificateFolio: string;
  accreditedLabName: string;
  status: string;
}

export interface CreateVolumetricParameterPayload {
  companyId: number;
  parameterCode: string;
  tankEquipmentType: string;
  fluidType: string;
  maxGrossCapacityLiters: number;
  expansionTolerancePercentage: number;
  vaporRecoverySystemRequired: boolean;
  calibrationFrequencyMonths: number;
  lastCalibrationDate?: string | null;
  calibrationCertificateFolio: string;
  accreditedLabName: string;
}

export interface DeliveryLocationQualityDto {
  id: number;
  companyId: number;
  locationCode: string;
  locationName: string;
  fullAddress: string;
  latitude: number;
  longitude: number;
  geofenceRadiusMeters: number;
  standardUnloadingTimeMinutesSla: number;
  requiresSafetyPpeGear: boolean;
  specialEntryProtocols: string;
  status: string;
}

export interface CreateDeliveryLocationQualityPayload {
  companyId: number;
  locationCode: string;
  locationName: string;
  fullAddress: string;
  latitude: number;
  longitude: number;
  geofenceRadiusMeters: number;
  standardUnloadingTimeMinutesSla: number;
  requiresSafetyPpeGear: boolean;
  specialEntryProtocols: string;
}

export interface IsoUncontrolledCopyLogDto {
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

export interface IssueUncontrolledCopyPayload {
  companyId: number;
  isoDocumentId: number;
  documentCode: string;
  documentTitle: string;
  requesterName: string;
  departmentName: string;
  purposeReason: string;
  copiesIssued: number;
}

export interface ImssIdseSummaryKpiDto {
  totalAltasPendientes: number;
  totalBajasPendientes: number;
  totalModificacionesPendientes: number;
  totalLotesGenerados: number;
  totalUsuariosActivos: number;
  totalReportesProgramados: number;
}
