// Vortex ERP - Modular Engine Types Part 148
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TelecomMobileDeviceDto {
  id: number;
  companyId: number;
  imei: string;
  serialNumber: string;
  brand: string;
  model: string;
  operatingSystem: string;
  storageCapacity: string;
  ramMemory: string;
  hasRuggedCase: boolean;
  purchaseCost: number;
  purchaseDate?: string | null;
  vendorName: string;
  status: string;
  notes?: string | null;
}

export interface CreateOrUpdateTelecomMobileDevicePayload {
  id?: number | null;
  imei: string;
  serialNumber: string;
  brand: string;
  model: string;
  operatingSystem: string;
  storageCapacity: string;
  ramMemory: string;
  hasRuggedCase: boolean;
  purchaseCost: number;
  purchaseDate?: string | null;
  vendorName: string;
  notes?: string | null;
}

export interface TelecomSimCardDto {
  id: number;
  companyId: number;
  telecomAccountId: number;
  telecomDataPlanId?: number | null;
  phoneNumber: string;
  iccidSimNumber: string;
  shortVpnExtension: string;
  billingCutDay: number;
  carrierProvider: string;
  contractStartDate?: string | null;
  contractEndDate?: string | null;
  status: string;
  remarks?: string | null;
}

export interface CreateOrUpdateTelecomSimCardPayload {
  id?: number | null;
  telecomAccountId: number;
  telecomDataPlanId?: number | null;
  phoneNumber: string;
  iccidSimNumber: string;
  shortVpnExtension: string;
  billingCutDay: number;
  carrierProvider: string;
  contractStartDate?: string | null;
  contractEndDate?: string | null;
  remarks?: string | null;
}

export interface TelecomAccessoryDto {
  id: number;
  companyId: number;
  accessoryCode: string;
  accessoryType: string;
  brand: string;
  modelOrPartNumber: string;
  commercialValue: number;
  physicalCondition: string;
  isAvailable: boolean;
}

export interface CreateOrUpdateTelecomAccessoryPayload {
  id?: number | null;
  accessoryCode: string;
  accessoryType: string;
  brand: string;
  modelOrPartNumber: string;
  commercialValue: number;
  physicalCondition: string;
  isAvailable: boolean;
}

export interface TelecomAssignmentDto {
  id: number;
  companyId: number;
  assignmentFolio: string;
  workerId: number;
  workerFullName: string;
  workerJobTitle: string;
  unitId?: number | null;
  unitEconomicNumber?: string | null;
  mobileDeviceId: number;
  deviceImei: string;
  deviceModel: string;
  simCardId: number;
  simPhoneNumber: string;
  assignmentDateUtc: string;
  returnDateUtc?: string | null;
  isAssignedToThirdParty: boolean;
  thirdPartySpecification?: string | null;
  responsiveAgreementSignedSha256: string;
  includesVehicleCharger: boolean;
  includesHeavyDutyCase: boolean;
  includesScreenProtector: boolean;
  status: string;
  returnConditionNotes?: string | null;
}

export interface AssignTelecomTerminalPayload {
  workerId: number;
  workerFullName: string;
  workerJobTitle: string;
  unitId?: number | null;
  unitEconomicNumber?: string | null;
  mobileDeviceId: number;
  simCardId: number;
  isAssignedToThirdParty: boolean;
  thirdPartySpecification?: string | null;
  responsiveAgreementSignedSha256: string;
  includesVehicleCharger: boolean;
  includesHeavyDutyCase: boolean;
  includesScreenProtector: boolean;
}

export interface ReturnTelecomTerminalPayload {
  assignmentId: number;
  returnConditionNotes: string;
  deviceInGoodCondition: boolean;
}

export interface TelecomBusinessLineDto {
  id: number;
  companyId: number;
  lineCode: string;
  lineName: string;
  subLineCode: string;
  subLineName: string;
  costCenterCode: string;
  systemComments: string;
  isActive: boolean;
}

export interface CreateOrUpdateTelecomBusinessLinePayload {
  id?: number | null;
  lineCode: string;
  lineName: string;
  subLineCode: string;
  subLineName: string;
  costCenterCode: string;
  systemComments: string;
}

export interface TelecomMobileAppAccessDto {
  id: number;
  companyId: number;
  workerId: number;
  workerNumber: string;
  workerFullName: string;
  appUsername: string;
  registeredImei: string;
  isAccessGranted: boolean;
  appVersionInstalled: string;
  lastLoginUtc?: string | null;
  mustResetPasswordOnNextLogin: boolean;
}

export interface ConfigureTelecomMobileAppAccessPayload {
  id?: number | null;
  workerId: number;
  workerNumber: string;
  workerFullName: string;
  appUsername: string;
  registeredImei: string;
  isAccessGranted: boolean;
  appVersionInstalled: string;
  mustResetPasswordOnNextLogin: boolean;
  newPassword?: string | null;
}

export interface TelecomSummaryDto {
  totalAccounts: number;
  totalActivePlans: number;
  totalDevicesInStock: number;
  totalDevicesAssigned: number;
  totalActiveSimCards: number;
  totalActiveAssignments: number;
  totalRegisteredAppUsers: number;
}

export interface FleetTeamCrewDto {
  id: number;
  companyId: number;
  teamCode: string;
  name: string;
  tractorUnitId: number;
  tractorUnitEconomicNumber: string;
  primaryOperatorId: number;
  primaryOperatorName: string;
  secondaryOperatorId?: number | null;
  secondaryOperatorName?: string | null;
  trailer1Id?: number | null;
  trailer1EconomicNumber?: string | null;
  trailer2Id?: number | null;
  trailer2EconomicNumber?: string | null;
  dollyId?: number | null;
  dollyEconomicNumber?: string | null;
  operatingBaseId?: number | null;
  operatingBaseName?: string | null;
  projectId?: number | null;
  projectName?: string | null;
  isMultipleTripsAllowed: boolean;
  isSpecializedHazmat: boolean;
  isRefrigeratedCertified: boolean;
  status: string;
  comments: string;
  createdAtUtc: string;
}
