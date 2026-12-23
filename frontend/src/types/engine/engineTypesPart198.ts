// Vortex ERP - Modular Engine Types Part 198
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface OperationalRemittanceAuditDto {
  id: number;
  companyId: number;
  remittanceFolio: string;
  originTerminalName: string;
  destinationTerminalName: string;
  totalAmountMxn: number;
  courierTrackingReference: string;
  authorizedByUserId: string;
  dispatchedAtUtc: string;
  receivedAtUtc?: string;
  status: string;
}

export interface CreateRemittanceRequest {
  remittanceFolio: string;
  originTerminalName: string;
  destinationTerminalName: string;
  totalAmountMxn: number;
  courierTrackingReference: string;
}

export interface FleetFuelElectronicCardDto {
  id: number;
  companyId: number;
  cardNumberMasked: string;
  cardProviderName: string;
  assignedTractorPlates: string;
  assignedEconomicNumber: string;
  monthlySpendingLimitMxn: number;
  currentMonthSpentMxn: number;
  availableBalanceMxn: number;
  expirationDateUtc: string;
  status: string;
}

export interface AssignFleetFuelCardRequest {
  cardNumberMasked: string;
  cardProviderName: string;
  assignedTractorPlates: string;
  assignedEconomicNumber: string;
  monthlySpendingLimitMxn: number;
  expirationDateUtc: string;
}

export interface WeeklyKilometerLogDto {
  id: number;
  companyId: number;
  tractorEconomicNumber: string;
  calendarWeekNumber: number;
  calendarYear: number;
  startOdometerKm: number;
  endOdometerKm: number;
  totalTraveledKm: number;
  litersConsumedDiesel: number;
  fuelEfficiencyKmPerLiter: number;
  routeCorridor: string;
  status: string;
}

export interface LogWeeklyKilometersRequest {
  tractorEconomicNumber: string;
  calendarWeekNumber: number;
  calendarYear: number;
  startOdometerKm: number;
  endOdometerKm: number;
  litersConsumedDiesel: number;
  routeCorridor: string;
}

export interface OperatorDailySalesSummaryDto {
  id: number;
  companyId: number;
  operatorId: number;
  operatorFullName: string;
  operationalDateUtc: string;
  completedTripsCount: number;
  freightBilledAmountMxn: number;
  accessorialsAmountMxn: number;
  totalDailyRevenueMxn: number;
  driverEarnedCommissionMxn: number;
  status: string;
}

export interface BusinessUnitPerformanceSummaryDto {
  id: number;
  companyId: number;
  businessUnitCode: string;
  businessUnitName: string;
  fiscalMonth: number;
  fiscalYear: number;
  grossRevenuesMxn: number;
  operatingCostsMxn: number;
  operatingMarginMxn: number;
  profitMarginPercent: number;
  activeFleetCount: number;
  status: string;
}

export interface TraineeOperatorPayrollPeriodDto {
  id: number;
  companyId: number;
  periodCode: string;
  trainingProgramType: string;
  startDateUtc: string;
  endDateUtc: string;
  enrolledTraineesCount: number;
  totalDisbursedPayrollMxn: number;
  averageGraduationGrade: number;
  status: string;
}

export interface CreateTraineePayrollPeriodRequest {
  periodCode: string;
  trainingProgramType: string;
  startDateUtc: string;
  endDateUtc: string;
  enrolledTraineesCount: number;
  totalDisbursedPayrollMxn: number;
  averageGraduationGrade: number;
}

export interface CommercialChannelsKpiSummaryDto {
  activeSalesChannelsCount: number;
  activeAccountExecutivesCount: number;
  totalAccruedAgentCommissionsMxn: number;
  inTransitRemittancesAmountMxn: number;
  activeFuelCardsCount: number;
  averageFleetFuelEfficiencyKmPerLiter: number;
  traineesInAcademyCount: number;
}

export interface OperationalIncidentReportDto {
  id: number;
  companyId: number;
  incidentFolio: string;
  incidentType: string;
  severityLevel: string;
  description: string;
  immediateActionTaken: string;
  tractorEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  locationCorridor: string;
  estimatedDamageCostMxn: number;
  reportedByUserId: string;
  incidentDateUtc: string;
  status: string;
}

export interface CreateIncidentReportRequest {
  incidentFolio: string;
  incidentType: string;
  severityLevel: string;
  description: string;
  immediateActionTaken: string;
  tractorEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  locationCorridor: string;
  estimatedDamageCostMxn: number;
}

export interface VehicleInspectionChecklistDto {
  id: number;
  companyId: number;
  checklistFolio: string;
  inspectionType: string;
  tractorEconomicNumber: string;
  inspectorName: string;
  currentOdometerKm: number;
  allTiresApproved: boolean;
  brakesSystemApproved: boolean;
  lightsElectricalApproved: boolean;
  documentationCompleteApproved: boolean;
  criticalDefectsCount: number;
  overallAssessment: string;
  observations: string;
  inspectionDateUtc: string;
  status: string;
}

export interface CreateInspectionChecklistRequest {
  checklistFolio: string;
  inspectionType: string;
  tractorEconomicNumber: string;
  inspectorName: string;
  currentOdometerKm: number;
  allTiresApproved: boolean;
  brakesSystemApproved: boolean;
  lightsElectricalApproved: boolean;
  documentationCompleteApproved: boolean;
  criticalDefectsCount: number;
  overallAssessment: string;
  observations: string;
}

export interface DigitalEvidenceAttachmentDto {
  id: number;
  companyId: number;
  moduleName: string;
  associatedRecordFolio: string;
  fileName: string;
  fileExtension: string;
  fileSizeBytes: number;
  mimeType: string;
  storageRelativePath: string;
  sha256Hash: string;
  documentCategory: string;
  uploadedByUserId: string;
  status: string;
  createdAtUtc: string;
}

export interface UploadEvidenceAttachmentRequest {
  moduleName: string;
  associatedRecordFolio: string;
  fileName: string;
  fileExtension: string;
  fileSizeBytes: number;
  mimeType: string;
  storageRelativePath: string;
  sha256Hash: string;
  documentCategory: string;
}

export interface UnitOfMeasurementSatDto {
  id: number;
  companyId: number;
  satCode: string;
  unitName: string;
  description: string;
  symbol: string;
  isActiveForCartaPorte: boolean;
}

export interface HazmatPackagingSatCatalogDto {
  id: number;
  companyId: number;
  satHazmatCode: string;
  hazmatName: string;
  hazardClassNumber: string;
  packagingGroupCode: string;
  packagingTypeCode: string;
  requiresSpecialAuthorizationSct: boolean;
  status: string;
}
