// Vortex ERP - Modular Engine Types Part 31
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CrossDockStatus, FirstMilePickupStatus, PickupIncidentType } from './engineTypesPart030';

export interface PickupWaybillPackageItemDto {
  id: number;
  firstMilePickupOrderId: number;
  waybillTrackingCode: string;
  productDescription: string;
  packagingTypeCode: string;
  quantityPieces: number;
  grossWeightKg: number;
  lengthCm: number;
  widthCm: number;
  heightCm: number;
  volumetricWeightKg: number;
  billableWeightKg: number;
  satProductServiceCode: string;
  isHazardousMaterial: boolean;
  unHazardousCode?: string;
  declaredCommercialValue: number;
  isScannedAtPickup: boolean;
  scannedAtPickupDateUtc?: string;
  isScannedAtCrossDockHub: boolean;
  scannedAtCrossDockHubDateUtc?: string;
  barcodeToken: string;
}

export interface PickupDeliveryIncidentRecordDto {
  id: number;
  firstMilePickupOrderId: number;
  incidentFolio: string;
  incidentType: PickupIncidentType;
  reportedAtUtc: string;
  reportedByDriverName: string;
  detailedDescription: string;
  evidencePhotoUrl?: string;
  resolutionStatus: string;
  resolutionNotes?: string;
  delayTimeInMinutes: number;
}

export interface FirstMilePickupOrderDto {
  id: number;
  companyId: number;
  pickupFolio: string;
  orderId?: number;
  customerId: number;
  customerRfc: string;
  customerBusinessName: string;
  originLocationCode: string;
  originAddress: string;
  contactPerson: string;
  contactPhone: string;
  scheduledPickupDateUtc: string;
  timeWindowStart?: string;
  timeWindowEnd?: string;
  actualArrivalDateUtc?: string;
  actualDepartureDateUtc?: string;
  status: FirstMilePickupStatus;
  assignedDriverEmployeeId?: number;
  assignedDriverName?: string;
  assignedTractorEconomicNumber?: string;
  totalPackagesCount: number;
  totalGrossWeightKg: number;
  totalVolumetricWeightKg: number;
  serviceAgreedAmount: number;
  currency: string;
  digitalProofOfDeliveryPodToken?: string;
  receiverSignatureName?: string;
  generalNotes?: string;
  packages: PickupWaybillPackageItemDto[];
  incidents: PickupDeliveryIncidentRecordDto[];
}

export interface AddPackageToPickupDto {
  waybillTrackingCode: string;
  productDescription: string;
  packagingTypeCode: string;
  quantityPieces: number;
  grossWeightKg: number;
  lengthCm: number;
  widthCm: number;
  heightCm: number;
  satProductServiceCode: string;
  isHazardousMaterial: boolean;
  unHazardousCode?: string;
  declaredCommercialValue: number;
}

export interface CreateFirstMilePickupOrderDto {
  companyId: number;
  pickupFolio: string;
  orderId?: number;
  customerId: number;
  customerRfc: string;
  customerBusinessName: string;
  originLocationCode: string;
  originAddress: string;
  contactPerson: string;
  contactPhone: string;
  scheduledPickupDateUtc: string;
  timeWindowStart?: string;
  timeWindowEnd?: string;
  assignedDriverEmployeeId?: number;
  assignedDriverName?: string;
  assignedTractorEconomicNumber?: string;
  serviceAgreedAmount: number;
  currency?: string;
  generalNotes?: string;
  packages: AddPackageToPickupDto[];
}

export interface CompletePickupOrderDto {
  id: number;
  actualDepartureDateUtc: string;
  receiverSignatureName: string;
  digitalProofOfDeliveryPodToken: string;
  completedByUser: string;
}

export interface CancelFirstMilePickupDto {
  cancelledByUser: string;
  reason: string;
}

export interface CrossDockHubConsolidationDto {
  id: number;
  companyId: number;
  hubManifestFolio: string;
  sourceHubWarehouseId: number;
  sourceHubWarehouseName: string;
  destinationHubWarehouseId: number;
  destinationHubWarehouseName: string;
  inboundArrivalDateUtc: string;
  sortingDockNumber: string;
  outboundLoadingDockNumber: string;
  totalConsolidatedPackages: number;
  totalConsolidatedWeightKg: number;
  linehaulTrunkAssignmentOrderId?: number;
  status: CrossDockStatus;
  supervisorEmployeeName: string;
  notes?: string;
}

export interface CreateCrossDockHubConsolidationDto {
  companyId: number;
  hubManifestFolio: string;
  sourceHubWarehouseId: number;
  sourceHubWarehouseName: string;
  destinationHubWarehouseId: number;
  destinationHubWarehouseName: string;
  sortingDockNumber: string;
  outboundLoadingDockNumber: string;
  totalConsolidatedPackages: number;
  totalConsolidatedWeightKg: number;
  linehaulTrunkAssignmentOrderId?: number;
  supervisorEmployeeName: string;
  notes?: string;
}

export interface UpdateCrossDockStatusDto {
  id: number;
  newStatus: CrossDockStatus;
  updatedByUser: string;
  notes?: string;
}

export interface ReportPickupIncidentDto {
  firstMilePickupOrderId: number;
  incidentFolio: string;
  incidentType: PickupIncidentType;
  reportedByDriverName: string;
  detailedDescription: string;
  evidencePhotoUrl?: string;
  delayTimeInMinutes: number;
}

export interface PickupZoneTariffAgreementDto {
  id: number;
  companyId: number;
  agreementCode: string;
  zoneName: string;
  zoneClassification: string;
  basePickupFee: number;
  includedWeightBaseKg: number;
  pricePerExcessKg: number;
  specialHandlingPalletFee: number;
  freeWaitTimeMinutes: number;
  detentionFeePerHour: number;
  isActive: boolean;
  notes?: string;
}

export interface CreatePickupZoneTariffAgreementDto {
  companyId: number;
  agreementCode: string;
  zoneName: string;
  zoneClassification: string;
  basePickupFee: number;
  includedWeightBaseKg: number;
  pricePerExcessKg: number;
  specialHandlingPalletFee: number;
  freeWaitTimeMinutes: number;
  detentionFeePerHour: number;
  notes?: string;
}

export interface FirstMilePickupDashboardSummaryDto {
  totalScheduledPickupsToday: number;
  totalActivePickupsInProgress: number;
  totalCompletedPickupsThisMonth: number;
  totalOpenIncidentsReported: number;
  totalConsolidatedHubManifests: number;
  totalBillableWeightHandledKg: number;
  totalPickupRevenueAmount: number;
  totalDetentionFeeAssessedAmount: number;
}

export type MedicalExamType = 'PreEmployment' | 'AnnualPeriodicSct' | 'PreTripFitnessGate' | 'PostAccidentReturn' | 'SpecialExit';

export type MedicalFitnessStatus = 'FitForDuty' | 'UnfitForDuty' | 'ConditionallyFitWithGlasses' | 'TemporarilySuspended';

export type DrugAlcoholTestReason = 'RandomPeriodic' | 'PreEmployment' | 'PostAccidentMandatory' | 'ReasonableSuspicion' | 'ReturnToDuty';

export type DrugTestType = 'BreathalyzerAlcohol' | 'DrugUrinePanel5Sct' | 'DrugUrinePanel10Dot' | 'HairFollicle';

export type DrugTestResultStatus = 'NegativeClean' | 'PositiveConfirmed' | 'DilutedAdulterated' | 'RefusalToTest';

export type SubstanceActionTaken = 'ClearedForDispatch' | 'SuspendedPendingConfirmation' | 'PermanentDisqualification' | 'RehabilitationReferral';

export type DisabilityType = 'WorkAccidentST7' | 'CommuteAccident' | 'OccupationalDiseaseST9' | 'GeneralIllness' | 'MaternityLeave';

export type DisabilityStatus = 'PendingApproval' | 'AuthorizedByHR' | 'Rejected' | 'ClosedReturnToWork';

export type Nom087FatigueStatus = 'FitToDriveClear' | 'CautionRestRecommended' | 'UnfitFatigueViolation';
