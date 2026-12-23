// Vortex ERP - Modular Engine Types Part 142
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ManageAttachmentGroupPayload {
  groupCode: string;
  groupName: string;
  description: string;
  appliesTo: string;
  isActive: boolean;
}

export interface DistributionCenterDto {
  id: number;
  companyId: number;
  code: string;
  commercialName: string;
  legalName: string;
  taxId: string;
  foreignTaxId: string;
  fiscalResidence: string;
  facilityType: string;
  brandManufacturer: string;
  zone: string;
  isActive: boolean;
  isBorderCrossing: boolean;
  isSeaport: boolean;
  isWarehouse: boolean;
  requiresSatCartaPorteValidation: boolean;
  createdAtUtc: string;
}

export interface DistributionFacilityAddressDto {
  id: number;
  companyId: number;
  distributionCenterId: number;
  streetAndNumber: string;
  exteriorNumber: string;
  interiorNumber: string;
  neighborhood: string;
  zipCode: string;
  city: string;
  state: string;
  country: string;
  municipality: string;
  latitude: number;
  longitude: number;
  geofenceRadiusMeters: number;
  validateDeliveryCoordinates: boolean;
  coordinateToleranceMeters: number;
}

export interface DistributionOperatingScheduleDto {
  id: number;
  companyId: number;
  distributionCenterId: number;
  receptionHours: string;
  contactPerson: string;
  phoneNumber: string;
  managerEmail: string;
  secondaryEmail: string;
  notificationAlertsEnabled: boolean;
  automaticDocDeliveryEnabled: boolean;
  remarks: string;
}

export interface DistributionClientAssignmentDto {
  id: number;
  companyId: number;
  distributionCenterId: number;
  clientId: number;
  clientCode: string;
  clientName: string;
  agreementCode: string;
  groupingCode: string;
  isActive: boolean;
}

export interface DistributionSlaAgreementDto {
  id: number;
  companyId: number;
  distributionCenterId: number;
  agreementFolio: string;
  serviceLevelName: string;
  maxUnloadingWindowMinutes: number;
  maxDamageClaimHours: number;
  strictCoordinateValidation: boolean;
  requiresSatCartaPorteValidation: boolean;
  isActive: boolean;
}

export interface DistributionPortalUserDto {
  id: number;
  companyId: number;
  distributionCenterId: number;
  username: string;
  email: string;
  fullName: string;
  role: string;
  isPortalAccessEnabled: boolean;
  lastAccessUtc?: string | null;
  isActive: boolean;
}

export interface DistributionSummaryDto {
  totalFacilities: number;
  activeDealers: number;
  activeCedis: number;
  seaportsAndBorderCrossings: number;
  totalClientAssignments: number;
  slaAgreementsConfigured: number;
  portalUsersActive: number;
}

export interface DistributionFacilityDetailDto {
  center: DistributionCenterDto;
  address?: DistributionFacilityAddressDto | null;
  schedule?: DistributionOperatingScheduleDto | null;
  clientAssignments: DistributionClientAssignmentDto[];
  slaAgreements: DistributionSlaAgreementDto[];
  portalUsers: DistributionPortalUserDto[];
}

export interface CreateOrUpdateDistributionCenterPayload {
  code: string;
  commercialName: string;
  legalName: string;
  taxId: string;
  foreignTaxId: string;
  fiscalResidence: string;
  facilityType: number;
  brandManufacturer: string;
  zone: string;
  isActive: boolean;
  isBorderCrossing: boolean;
  isSeaport: boolean;
  isWarehouse: boolean;
  requiresSatCartaPorteValidation: boolean;
}

export interface ConfigureFacilityAddressPayload {
  streetAndNumber: string;
  exteriorNumber: string;
  interiorNumber: string;
  neighborhood: string;
  zipCode: string;
  city: string;
  state: string;
  country: string;
  municipality: string;
  latitude: number;
  longitude: number;
  geofenceRadiusMeters: number;
  validateDeliveryCoordinates: boolean;
  coordinateToleranceMeters: number;
}

export interface ConfigureOperatingSchedulePayload {
  receptionHours: string;
  contactPerson: string;
  phoneNumber: string;
  managerEmail: string;
  secondaryEmail: string;
  notificationAlertsEnabled: boolean;
  automaticDocDeliveryEnabled: boolean;
  remarks: string;
}

export interface AssignClientPayload {
  clientId: number;
  clientCode: string;
  clientName: string;
  agreementCode: string;
  groupingCode: string;
}

export interface ConfigureSlaAgreementPayload {
  agreementFolio: string;
  serviceLevelName: string;
  maxUnloadingWindowMinutes: number;
  maxDamageClaimHours: number;
  strictCoordinateValidation: boolean;
  requiresSatCartaPorteValidation: boolean;
}

export interface RegisterPortalUserPayload {
  username: string;
  email: string;
  fullName: string;
  role: string;
}

export interface ProximityValidationRequest {
  distributionCenterId: number;
  deliveryLatitude: number;
  deliveryLongitude: number;
}

export interface ProximityValidationResult {
  isWithinGeofence: boolean;
  distanceMeters: number;
  allowedToleranceMeters: number;
  facilityName: string;
  message: string;
}

export interface FixedAssetCategoryDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description: string;
  annualDepreciationRatePercent: number;
  accountingTemplateCode: string;
  isActive: boolean;
}

export interface CapitalizableAssetDto {
  id: number;
  companyId: number;
  categoryId: number;
  categoryName: string;
  assetCode: string;
  economicNumber: string;
  serialVinNumber: string;
  licensePlates: string;
  brand: string;
  model: string;
  modelYear: number;
  capacity: string;
  description: string;
  acquisitionDate: string;
  acquisitionCost: number;
  currency: string;
  exchangeRate: number;
  salvageValue: number;
  status: string;
  currentLocationOrHub: string;
  isMotorized: boolean;
  hasTelematicsGps: boolean;
  createdAtUtc: string;
}
