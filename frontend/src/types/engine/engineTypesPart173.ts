// Vortex ERP - Modular Engine Types Part 173
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateWarrantyClaimRequest {
  companyId: number;
  claimFolio: string;
  policyId: number;
  vehicleVin: string;
  unitNumber: string;
  odometerKm: number;
  engineHours: number;
  dealerAgencyId?: number;
  serviceOrderId?: number;
  failureDateUtc: string;
  technicalDiagnosis: string;
  claimedPartsAmountMxn: number;
  claimedLaborAmountMxn: number;
  coreReturnTrackingNumber?: string;
}

export interface SettleWarrantyClaimRequest {
  id: number;
  companyId: number;
  approvedAmountMxn: number;
  status: string;
  approvalRejectionNotes?: string;
}

export interface AuthorizedDealerAgencyDto {
  id: number;
  companyId: number;
  dealerCode: string;
  legalBusinessName: string;
  tradeName: string;
  brandOem: string;
  stateProvince: string;
  city: string;
  fullAddress: string;
  latitude?: number;
  longitude?: number;
  emergencyPhone247: string;
  warrantyEmail: string;
  serviceManagerName: string;
  creditDays: number;
  creditLimitMxn: number;
  agreementStatus: string;
}

export interface CreateDealerAgencyRequest {
  companyId: number;
  dealerCode: string;
  legalBusinessName: string;
  tradeName: string;
  brandOem: string;
  stateProvince: string;
  city: string;
  fullAddress: string;
  latitude?: number;
  longitude?: number;
  emergencyPhone247: string;
  warrantyEmail: string;
  serviceManagerName: string;
  creditDays: number;
  creditLimitMxn: number;
}

export interface DealerServiceAgreementDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  dealerAgencyId: number;
  brandOem: string;
  agreedLaborHourlyRateMxn: number;
  originalPartsDiscountPercent: number;
  roadsideAssistanceSlaHours: number;
  towingDiscountPercent: number;
  creditDays: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  status: string;
  termsConditionsNotes?: string;
}

export interface CreateServiceAgreementRequest {
  companyId: number;
  agreementFolio: string;
  dealerAgencyId: number;
  brandOem: string;
  agreedLaborHourlyRateMxn: number;
  originalPartsDiscountPercent: number;
  roadsideAssistanceSlaHours: number;
  towingDiscountPercent: number;
  creditDays: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  termsConditionsNotes?: string;
}

export interface RecoveredWorkshopPartDto {
  id: number;
  companyId: number;
  recoveryFolio: string;
  sourceServiceOrderId?: number;
  sourceUnitNumber: string;
  partNumber: string;
  partDescription: string;
  brandManufacturer: string;
  componentCategory: string;
  physicalCondition: string;
  recoveryDateUtc: string;
  inspectionDateUtc?: string;
  qualityInspectorNotes?: string;
  recoveryCostMxn: number;
  estimatedRefurbishedValueMxn: number;
  status: string;
  warehouseBinLocation?: string;
}

export interface CreateRecoveredPartRequest {
  companyId: number;
  recoveryFolio: string;
  sourceServiceOrderId?: number;
  sourceUnitNumber: string;
  partNumber: string;
  partDescription: string;
  brandManufacturer: string;
  componentCategory: string;
  physicalCondition: string;
  recoveryCostMxn: number;
  estimatedRefurbishedValueMxn: number;
  warehouseBinLocation?: string;
}

export interface InspectRecoveredPartRequest {
  id: number;
  companyId: number;
  physicalCondition: string;
  qualityInspectorNotes: string;
  finalRefurbishedValueMxn: number;
  warehouseBinLocation?: string;
}

export interface VehicleVinWarrantyAssignmentDto {
  id: number;
  companyId: number;
  vehicleVin: string;
  unitNumber: string;
  unitType: string;
  brandModel: string;
  deliveryDateUtc: string;
  warrantyStartDateUtc: string;
  warrantyEndDateUtc: string;
  initialWarrantyKm: number;
  extendedWarrantyCovered: boolean;
  activeClaimsCount: number;
  totalRecoveredAmountMxn: number;
  status: string;
}

export interface CreateVinAssignmentRequest {
  companyId: number;
  vehicleVin: string;
  unitNumber: string;
  unitType: string;
  brandModel: string;
  deliveryDateUtc: string;
  warrantyStartDateUtc: string;
  warrantyEndDateUtc: string;
  initialWarrantyKm: number;
  extendedWarrantyCovered: boolean;
}

export interface FleetEquipmentTaxonomyKpis {
  totalManufacturers: number;
  totalActiveBrands: number;
  totalVehicleModels: number;
  totalProductFamilies: number;
  totalActiveSeries: number;
  totalTrackedSerialNumbers: number;
  totalCargoTypes: number;
  totalVehicleConfigs: number;
}

export interface EquipmentManufacturerDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  countryOfOrigin: string;
  category: string;
  taxId: string;
  contactEmail?: string;
  supportPhone?: string;
  websiteUrl?: string;
  isActive: boolean;
  requiresCertifiedTechnicians: boolean;
  hasDirectWarrantyChannel: boolean;
  notes?: string;
}

export interface CreateManufacturerRequest {
  companyId: number;
  code: string;
  name: string;
  countryOfOrigin: string;
  category: string;
  taxId: string;
  contactEmail?: string;
  supportPhone?: string;
  websiteUrl?: string;
  requiresCertifiedTechnicians: boolean;
  hasDirectWarrantyChannel: boolean;
  notes?: string;
}

export interface EquipmentBrandDto {
  id: number;
  companyId: number;
  manufacturerId: number;
  manufacturerName: string;
  code: string;
  name: string;
  segment: string;
  description?: string;
  isOemApproved: boolean;
  isActive: boolean;
}

export interface CreateBrandRequest {
  companyId: number;
  manufacturerId: number;
  code: string;
  name: string;
  segment: string;
  description?: string;
  isOemApproved: boolean;
}
