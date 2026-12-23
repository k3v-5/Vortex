// Vortex ERP - Modular Engine Types Part 66
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { SubcontractorAdvanceStatus, SubcontractorAgreementStatus } from './engineTypesPart065';

export interface CreateSubcontractorCarrierRequest {
  companyId: number;
  code: string;
  legalName: string;
  tradeName: string;
  rfc: string;
  taxRegime: string;
  postalCode: string;
  street: string;
  exteriorNumber: string;
  interiorNumber?: string;
  neighborhood: string;
  municipality: string;
  state: string;
  phoneNumber: string;
  email: string;
  sctPermitType: string;
  sctPermitNumber: string;
  defaultCommissionPercentage: number;
  allowsAdvances: boolean;
  allowsFuelVouchers: boolean;
}

export interface SubcontractorBankAccountDto {
  id: number;
  subcontractorCarrierId: number;
  bankName: string;
  bankCode: string;
  accountNumber: string;
  clabe: string;
  currency: string;
  beneficiaryName: string;
  alias: string;
  isDefault: boolean;
  isActive: boolean;
}

export interface CreateSubcontractorBankAccountRequest {
  subcontractorCarrierId: number;
  bankName: string;
  bankCode: string;
  accountNumber: string;
  clabe: string;
  currency: string;
  beneficiaryName: string;
  alias: string;
  isDefault: boolean;
}

export interface SubcontractorVehicleAssignmentDto {
  id: number;
  subcontractorCarrierId: number;
  carrierName: string;
  assignmentOrderId: number;
  unitEconomicNumber: string;
  unitPlate: string;
  unitYear: string;
  vehicleConfiguration: string;
  insuranceCompany: string;
  insurancePolicyNumber: string;
  insuranceExpirationUtc: string;
  operatorFullName: string;
  operatorRfc: string;
  operatorLicenseNumber: string;
  trailer1Plate?: string;
  trailer1Subtype?: string;
  trailer2Plate?: string;
  trailer2Subtype?: string;
  isInsuranceExpired: boolean;
}

export interface AssignSubcontractorVehicleRequest {
  subcontractorCarrierId: number;
  assignmentOrderId: number;
  unitEconomicNumber: string;
  unitPlate: string;
  unitYear: string;
  vehicleConfiguration: string;
  insuranceCompany: string;
  insurancePolicyNumber: string;
  insuranceExpirationUtc: string;
  operatorFullName: string;
  operatorRfc: string;
  operatorLicenseNumber: string;
  trailer1Plate?: string;
  trailer1Subtype?: string;
  trailer2Plate?: string;
  trailer2Subtype?: string;
}

export interface SubcontractorTripAgreementDto {
  id: number;
  companyId: number;
  subcontractorCarrierId: number;
  carrierName: string;
  carrierRfc: string;
  orderId: number;
  orderFolio: string;
  routeDescription: string;
  freightSubtotal: number;
  vatRate: number;
  vatAmount: number;
  vatRetentionRate: number;
  vatRetentionAmount: number;
  totalAgreedAmount: number;
  advancesPaidAmount: number;
  pendingBalanceAmount: number;
  currency: string;
  status: SubcontractorAgreementStatus;
  providerInvoiceUuid?: string;
  providerInvoiceAmount?: number;
  isReconciled: boolean;
  reconciledAtUtc?: string;
  reconciledByUser?: string;
  securityHashSha256: string;
  advancesCount: number;
}

export interface CreateSubcontractorTripAgreementRequest {
  companyId: number;
  subcontractorCarrierId: number;
  orderId: number;
  orderFolio: string;
  routeDescription: string;
  freightSubtotal: number;
  vatRate?: number;
  vatRetentionRate?: number;
}

export interface SubcontractorTripAdvanceDto {
  id: number;
  subcontractorTripAgreementId: number;
  orderFolio: string;
  amount: number;
  concept: string;
  disbursementMethod: string;
  bankReference: string;
  status: SubcontractorAdvanceStatus;
  authorizedByUser?: string;
  authorizedAtUtc?: string;
  createdAtUtc: string;
  securityHashSha256: string;
}

export interface RequestSubcontractorAdvanceRequest {
  subcontractorTripAgreementId: number;
  amount: number;
  concept: string;
  disbursementMethod: string;
  bankReference: string;
}

export interface ReconcileTripInvoiceRequest {
  agreementId: number;
  providerInvoiceUuid: string;
  providerInvoiceAmount: number;
  user?: string;
}

export interface SubcontractorLogisticsTrackingDto {
  id: number;
  subcontractorCarrierId: number;
  orderId: number;
  checkpointLocation: string;
  eventDescription: string;
  systemNotes: string;
  eventTimestampUtc: string;
}

export interface CreateLogisticsTrackingRequest {
  subcontractorCarrierId: number;
  orderId: number;
  checkpointLocation: string;
  eventDescription: string;
  systemNotes?: string;
}

export interface SubcontractorDashboardKpisDto {
  totalCarriers: number;
  activeCarriers: number;
  activeAgreements: number;
  totalAgreedFreight: number;
  totalAdvancesDispersed: number;
  totalPendingBalance: number;
  reconciledInvoicesCount: number;
}

export type TollTagStatus = 'Active' | 'Inactive' | 'Blocked' | 'Suspended' | 'Lost';

export type TollCrossingStatus = 'Pending' | 'Reconciled' | 'DiscrepancyAxles' | 'UnauthorizedCrossing' | 'InClarification' | 'DeductedFromDriver' | 'DeductedFromSubcontractor';

export type GpsVerificationStatus = 'Matched' | 'TimeDiscrepancy' | 'RouteDeviation' | 'NotDetected';

export type TollStatementStatus = 'Imported' | 'PartiallyReconciled' | 'FullyReconciled' | 'Closed';

export type TollDiscrepancyType = 'AxleMismatch' | 'UnauthorizedBooth' | 'TimeDeviationGps' | 'DuplicateCharge' | 'RateOvercharge';

export type TollDiscrepancyResolution = 'Pending' | 'OperatorDeduction' | 'CarrierDeduction' | 'ConcessionaireCreditNote' | 'CompanyAbsorbed';

export interface ElectronicTollBoothDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  sctName: string;
  concessionaireProviderId: number;
  providerName: string;
  routeType: string;
  standardAxleClass: string;
  rate2Axles: number;
  rate3Axles: number;
  rate4Axles: number;
  rate5Axles: number;
  rate6Axles: number;
  rate7Axles: number;
  rate8Axles: number;
  rate9Axles: number;
  taxRate: number;
  isActive: boolean;
  latitude: number;
  longitude: number;
  comments: string;
}

export interface CreateTollBoothCommand {
  code: string;
  name: string;
  sctName: string;
  concessionaireProviderId: number;
  providerName: string;
  routeType: string;
  standardAxleClass: string;
  rate2Axles: number;
  rate3Axles: number;
  rate4Axles: number;
  rate5Axles: number;
  rate6Axles: number;
  rate7Axles: number;
  rate8Axles: number;
  rate9Axles: number;
  taxRate: number;
  latitude: number;
  longitude: number;
  comments: string;
}
