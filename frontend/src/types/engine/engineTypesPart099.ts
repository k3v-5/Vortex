// Vortex ERP - Modular Engine Types Part 99
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface DieselFuelVoucherDto {
  id: number;
  companyId: number;
  folio: string;
  voucherType: string;
  voucherDateUtc: string;
  tripAssignmentId?: number;
  waybillNumber?: string;
  operatorId: number;
  operatorName: string;
  tractorUnitCode: string;
  reeferUnitCode?: string;
  fuelType: string;
  authorizedLiters: number;
  dispatchedLiters: number;
  pricePerLiter: number;
  totalAmount: number;
  currentOdometerKm: number;
  previousOdometerKm: number;
  estimatedYieldKmPerLiter: number;
  fuelAgreementId?: number;
  stationOrVendorName?: string;
  stationLocation?: string;
  status: string;
  authorizationToken?: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  dispatchedAtUtc?: string;
  dispatchedBy?: string;
  voidReason?: string;
  securityVerificationDigest: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateDieselFuelVoucherRequest {
  voucherType: string;
  tripAssignmentId?: number;
  waybillNumber?: string;
  operatorId: number;
  operatorName: string;
  tractorUnitCode: string;
  reeferUnitCode?: string;
  fuelType: string;
  authorizedLiters: number;
  pricePerLiter: number;
  currentOdometerKm: number;
  previousOdometerKm: number;
  fuelAgreementId?: number;
  stationOrVendorName?: string;
  stationLocation?: string;
  authorizationToken?: string;
}

export interface AuthorizeDieselFuelVoucherRequest {
  authorizationToken: string;
  notes?: string;
}

export interface DispatchDieselFuelVoucherRequest {
  dispatchedLiters: number;
  pricePerLiter: number;
  stationOrVendorName?: string;
  stationLocation?: string;
}

export interface VoidDieselFuelVoucherRequest {
  voidReason: string;
}

export interface FuelDispensationReconciliationDto {
  id: number;
  companyId: number;
  folio: string;
  dieselFuelVoucherId: number;
  voucherFolio: string;
  fuelInvoiceUuid: string;
  invoiceSeriesAndFolio: string;
  invoiceDateUtc: string;
  vendorName: string;
  vendorRfc: string;
  invoicedLiters: number;
  invoicedUnitPrice: number;
  invoicedTotalAmount: number;
  volumeVarianceLiters: number;
  amountVariance: number;
  reconciliationStatus: string;
  discrepancyReason?: string;
  reconciledBy?: string;
  reconciledAtUtc?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateFuelDispensationReconciliationRequest {
  dieselFuelVoucherId: number;
  fuelInvoiceUuid: string;
  invoiceSeriesAndFolio: string;
  invoiceDateUtc: string;
  vendorName: string;
  vendorRfc: string;
  invoicedLiters: number;
  invoicedUnitPrice: number;
  invoicedTotalAmount: number;
}

export interface ManeuverYardVoucherDto {
  id: number;
  companyId: number;
  folio: string;
  voucherDateUtc: string;
  tripAssignmentId?: number;
  waybillNumber?: string;
  yardOrStationLocation: string;
  operatorId?: number;
  operatorName?: string;
  crewLeaderName: string;
  maneuverCategory: string;
  description: string;
  rateAmount: number;
  taxAmount: number;
  totalPayable: number;
  status: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateManeuverYardVoucherRequest {
  tripAssignmentId?: number;
  waybillNumber?: string;
  yardOrStationLocation: string;
  operatorId?: number;
  operatorName?: string;
  crewLeaderName: string;
  maneuverCategory: string;
  description: string;
  rateAmount: number;
  taxAmount: number;
}

export interface AuthorizeManeuverVoucherRequest {
  notes?: string;
}

export interface FuelCardVoucherAuditLogDto {
  id: number;
  companyId: number;
  entityType: string;
  entityId: number;
  folio: string;
  actionType: string;
  eventTimestampUtc: string;
  performedByUser: string;
  detailsJson: string;
  securityVerificationDigest: string;
}

export interface FuelCardsAndVouchersSummaryDto {
  totalActiveCards: number;
  totalCreditAssigned: number;
  totalVouchersIssued: number;
  totalLitersAuthorized: number;
  totalFuelExpenseAmount: number;
  pendingReconciliationsCount: number;
  totalManeuverVouchersCount: number;
  totalManeuversAmount: number;
  reconciliationCompliancePercentage: number;
}

export interface TollBoothMasterDto {
  id: number;
  companyId: number;
  boothCode: string;
  name: string;
  concessionaire: string;
  highwaySection: string;
  state: string;
  municipality: string;
  latitude?: number;
  longitude?: number;
  rate2Axles: number;
  rate3Axles: number;
  rate4Axles: number;
  rate5Axles: number;
  rate6Axles: number;
  rate7Axles: number;
  rate8Axles: number;
  rate9Axles: number;
  iaveCode: string;
  requiresCfdi: boolean;
  status: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTollBoothMasterRequest {
  boothCode: string;
  name: string;
  concessionaire: string;
  highwaySection: string;
  state: string;
  municipality?: string;
  latitude?: number;
  longitude?: number;
  rate2Axles: number;
  rate3Axles: number;
  rate4Axles: number;
  rate5Axles: number;
  rate6Axles: number;
  rate7Axles: number;
  rate8Axles: number;
  rate9Axles: number;
  iaveCode?: string;
  requiresCfdi: boolean;
}

export interface UpdateTollBoothMasterRequest {
  name: string;
  concessionaire: string;
  highwaySection: string;
  state: string;
  municipality?: string;
  latitude?: number;
  longitude?: number;
  rate2Axles: number;
  rate3Axles: number;
  rate4Axles: number;
  rate5Axles: number;
  rate6Axles: number;
  rate7Axles: number;
  rate8Axles: number;
  rate9Axles: number;
  iaveCode?: string;
  requiresCfdi: boolean;
  status: string;
}
