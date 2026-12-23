// Vortex ERP - Modular Engine Types Part 197
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface LogMachineryWorkTaskRequest {
  machineryUnitId: number;
  shippingOrderId?: number;
  taskCode: string;
  taskDescription: string;
  workDate: string;
  initialHourMeter: number;
  finalHourMeter: number;
  hourlyRate: number;
  operatorEmployeeId: number;
  operatorName: string;
  supervisorNotes?: string;
}

export interface FerryCrossingTransitRecordDto {
  id: number;
  companyId: number;
  crossingFolio: string;
  ferryShippingLine: string;
  routePath: string;
  vesselName: string;
  departureScheduledUtc: string;
  arrivalActualUtc?: string;
  tractorPlates: string;
  trailerPlates?: string;
  crossingFareAmount: number;
  bookingConfirmationCode: string;
  status: string;
  driverName?: string;
  createdAtUtc: string;
}

export interface RegisterFerryCrossingRequest {
  crossingFolio: string;
  ferryShippingLine: string;
  routePath: string;
  vesselName: string;
  departureScheduledUtc: string;
  tractorPlates: string;
  trailerPlates?: string;
  crossingFareAmount: number;
  bookingConfirmationCode: string;
  driverName?: string;
}

export interface SanitaryLandfillHaulageUnitDto {
  id: number;
  companyId: number;
  economicNumber: string;
  vehiclePlates: string;
  environmentalPermitNumber: string;
  landfillFacilityName: string;
  authorizedVolumeCapacityM3: number;
  maxGrossPayloadTons: number;
  permitExpirationDate: string;
  authorizedWasteCategory: string;
  hasTarpCoverVerification: boolean;
  status: string;
  createdAtUtc: string;
}

export interface RegisterLandfillUnitRequest {
  economicNumber: string;
  vehiclePlates: string;
  environmentalPermitNumber: string;
  landfillFacilityName: string;
  authorizedVolumeCapacityM3: number;
  maxGrossPayloadTons: number;
  permitExpirationDate: string;
  authorizedWasteCategory: string;
  hasTarpCoverVerification: boolean;
}

export interface CofeprisSanitaryRegulatoryProfileDto {
  id: number;
  companyId: number;
  shippingOrderId: number;
  sectorCofeprisCode: string;
  sectorDescription: string;
  activeIngredientName: string;
  chemicalFormalName: string;
  sanitaryRegistrationFolio: string;
  vucemImportPermitFolio: string;
  casChemicalAbstractNumber: string;
  requiresColdChainMonitoring: boolean;
  targetTemperatureCelsius?: number;
  maxTemperatureToleranceCelsius?: number;
  status: string;
  createdAtUtc: string;
}

export interface SetCofeprisProfileRequest {
  shippingOrderId: number;
  sectorCofeprisCode: string;
  sectorDescription: string;
  activeIngredientName: string;
  chemicalFormalName: string;
  sanitaryRegistrationFolio: string;
  vucemImportPermitFolio: string;
  casChemicalAbstractNumber: string;
  requiresColdChainMonitoring: boolean;
  targetTemperatureCelsius?: number;
  maxTemperatureToleranceCelsius?: number;
}

export interface SpecializedTankerOrderDto {
  id: number;
  companyId: number;
  shippingOrderId: number;
  tankerEconomicNumber: string;
  capacityLiters: number;
  tankMaterialGrade: string;
  compartmentsCount: number;
  isFoodGradeCertified: boolean;
  hasVaporRecoverySystem: boolean;
  washoutCertificateFolio: string;
  washoutCertificateDate: string;
  status: string;
  createdAtUtc: string;
}

export interface AssignSpecializedTankerRequest {
  shippingOrderId: number;
  tankerEconomicNumber: string;
  capacityLiters: number;
  tankMaterialGrade: string;
  compartmentsCount: number;
  isFoodGradeCertified: boolean;
  hasVaporRecoverySystem: boolean;
  washoutCertificateFolio: string;
}

export interface MachineryOperationBeneficiaryTypeDto {
  id: number;
  companyId: number;
  operationCode: string;
  operationName: string;
  beneficiaryCategory: string;
  allowsDifferentialRates: boolean;
  requiresSupervisorDigitalSign: boolean;
  status: string;
  createdAtUtc: string;
}

export interface CreateBeneficiaryTypeRequest {
  operationCode: string;
  operationName: string;
  beneficiaryCategory: string;
  allowsDifferentialRates: boolean;
  requiresSupervisorDigitalSign: boolean;
}

export interface IndustrialMachineryKpiSummaryDto {
  totalWeighingNetTonsToday: number;
  activeCollectionOrdersCount: number;
  availableMachineryUnitsCount: number;
  ferryCrossingsBookedCount: number;
  validatedCofeprisProfilesCount: number;
}

export interface CommercialSalesChannelDto {
  id: number;
  companyId: number;
  channelCode: string;
  channelName: string;
  description: string;
  defaultCommissionRatePercent: number;
  requiresManagerApproval: boolean;
  status: string;
  createdAtUtc: string;
}

export interface CreateCommercialSalesChannelRequest {
  channelCode: string;
  channelName: string;
  description: string;
  defaultCommissionRatePercent: number;
  requiresManagerApproval: boolean;
}

export interface CommercialReturnReasonDto {
  id: number;
  companyId: number;
  returnTypeCode: string;
  returnTypeName: string;
  category: string;
  generatesCreditNote: boolean;
  requiresClaimInspection: boolean;
  status: string;
}

export interface CreateCommercialReturnReasonRequest {
  returnTypeCode: string;
  returnTypeName: string;
  category: string;
  generatesCreditNote: boolean;
  requiresClaimInspection: boolean;
}

export interface AccountExecutiveRelationshipDto {
  id: number;
  companyId: number;
  executiveCode: string;
  executiveName: string;
  executiveEmail: string;
  clientId: number;
  clientBusinessName: string;
  commissionSplitPercent: number;
  assignmentDateUtc: string;
  status: string;
}

export interface AssignAccountExecutiveRequest {
  executiveCode: string;
  executiveName: string;
  executiveEmail: string;
  clientId: number;
  clientBusinessName: string;
  commissionSplitPercent: number;
}

export interface ExternalCommissionAgentRecordDto {
  id: number;
  companyId: number;
  agentCode: string;
  agentFullName: string;
  taxIdRfc: string;
  bankClabe: string;
  totalSalesAttributedMxn: number;
  commissionAccruedMxn: number;
  commissionPaidMxn: number;
  balanceOutstandingMxn: number;
  status: string;
}

export interface RegisterCommissionAgentRequest {
  agentCode: string;
  agentFullName: string;
  taxIdRfc: string;
  bankClabe: string;
}
