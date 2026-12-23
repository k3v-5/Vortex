// Vortex ERP - Modular Engine Types Part 36
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateMobileTelephonyDataPlanDto {
  planName: string;
  includedMinutesAllCarriers?: string;
  includedMinutesVpn?: string;
  includedSms?: string;
  includedDataGigabytes?: string;
  monthlyRentPrice: number;
  isUnlimitedSocialMedia: boolean;
  speedThrottleAfterCapKbps?: number;
  notes?: string;
}

export interface MobileTelephonyAssignmentDto {
  id: number;
  companyId: number;
  assignmentFolio: string;
  employeeId?: number;
  employeeFullName: string;
  simChipId?: number;
  simChipPhoneNumber: string;
  deviceId?: number;
  deviceModelAndImei: string;
  assignedToThirdParty: boolean;
  thirdPartySpecification?: string;
  utilityVehicleId?: number;
  utilityVehicleEconomicNumber?: string;
  assignmentDateUtc: string;
  returnDateUtc?: string;
  returnCondition?: string;
  status: 'ACTIVO' | 'DEVUELTO' | 'EXTRAVIADO_ROBADO' | 'DANADO_REPARACION';
  digitalBailmentToken: string;
  driverSignatureUrl?: string;
  deductionAmountPayroll?: number;
  deductionReason?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateMobileTelephonyAssignmentDto {
  employeeId?: number;
  employeeFullName?: string;
  simChipId?: number;
  deviceId?: number;
  assignedToThirdParty: boolean;
  thirdPartySpecification?: string;
  utilityVehicleId?: number;
  utilityVehicleEconomicNumber?: string;
  digitalBailmentToken?: string;
  driverSignatureUrl?: string;
  notes?: string;
}

export interface ProcessAssignmentReturnDto {
  returnCondition: string;
  notes?: string;
}

export interface ReportLossOrDamageDto {
  status: 'EXTRAVIADO_ROBADO' | 'DANADO_REPARACION';
  hasPoliceReport: boolean;
  isNegligentDamage: boolean;
  employeeMonthlySalary: number;
  deductionReason?: string;
  notes?: string;
}

export interface MobileTelephonyCorporateAccountDto {
  id: number;
  companyId: number;
  accountNumber: string;
  accountDescription: string;
  isParentAccount: boolean;
  carrierName: string;
  creditLimitAmount: number;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateMobileTelephonyCorporateAccountDto {
  accountNumber: string;
  accountDescription: string;
  isParentAccount: boolean;
  carrierName: string;
  creditLimitAmount: number;
  notes?: string;
}

export interface MobileTelephonyAccessoryDto {
  id: number;
  companyId: number;
  accessoryType: string;
  brand: string;
  serialNumber: string;
  conditionState: string;
  description: string;
  commercialValue: number;
  supplier: string;
  purchaseDateUtc: string;
  status: string;
  currentAssignmentId?: number;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateMobileTelephonyAccessoryDto {
  accessoryType: string;
  brand: string;
  serialNumber?: string;
  conditionState?: string;
  description?: string;
  commercialValue: number;
  supplier?: string;
  purchaseDateUtc: string;
  currentAssignmentId?: number;
  notes?: string;
}

export interface MobileTelephonyDashboardSummaryDto {
  totalDevices: number;
  availableDevices: number;
  assignedDevices: number;
  devicesInRepair: number;
  totalChips: number;
  activeChips: number;
  totalAssignments: number;
  activeAssignments: number;
  lostOrDamagedCount: number;
  totalCommercialAssetValue: number;
}

export interface YardBayTerminalDto {
  id: number;
  companyId: number;
  yardCode: string;
  yardName: string;
  address: string;
  city: string;
  state: string;
  totalSlotsCapacity: number;
  totalRampBaysCapacity: number;
  yardType: string;
  status: string;
  managerContactName?: string;
  contactPhone?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateYardBayTerminalDto {
  yardCode: string;
  yardName: string;
  address: string;
  city: string;
  state: string;
  totalSlotsCapacity: number;
  totalRampBaysCapacity: number;
  yardType: string;
  managerContactName?: string;
  contactPhone?: string;
  notes?: string;
}

export interface UpdateYardBayTerminalDto {
  yardName: string;
  address: string;
  city: string;
  state: string;
  totalSlotsCapacity: number;
  totalRampBaysCapacity: number;
  yardType: string;
  status: string;
  managerContactName?: string;
  contactPhone?: string;
  notes?: string;
}

export interface YardBaySlotDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  slotNumber: string;
  blockZone: string;
  slotType: string;
  occupancyStatus: string;
  currentUnitEconomicNumber?: string;
  currentTrailerEconomicNumber?: string;
  currentVinOrContainer?: string;
  occupiedSinceUtc?: string;
  dwellTimeMinutes: number;
  isDwellTimeExceeded: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateYardBaySlotDto {
  yardLocationId: number;
  slotNumber: string;
  blockZone: string;
  slotType: string;
  notes?: string;
}

export interface UpdateYardBaySlotDto {
  slotNumber: string;
  blockZone: string;
  slotType: string;
  occupancyStatus: string;
  notes?: string;
}

export interface AssignSlotOccupantDto {
  currentUnitEconomicNumber?: string;
  currentTrailerEconomicNumber?: string;
  currentVinOrContainer?: string;
  notes?: string;
}

export interface YardGateAccessDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  accessFolio: string;
  accessType: string;
  unitEconomicNumber: string;
  trailer1EconomicNumber?: string;
  trailer2EconomicNumber?: string;
  dollyEconomicNumber?: string;
  driverFullName: string;
  driverLicenseNumber?: string;
  odometerKm: number;
  fuelLevelPercentage: number;
  securitySealNumber?: string;
  inspection17PointsPassed: boolean;
  inspectionObservations?: string;
  visitReason: string;
  accessDateUtc: string;
  gateGuardUser: string;
  status: string;
  notes?: string;
  createdAtUtc: string;
}
