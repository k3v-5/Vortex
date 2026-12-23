// Vortex ERP - Modular Engine Types Part 60
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { DriverPayrollSettlementStatus, DriverSettlementBankCode, DriverSettlementBonusDetailDto, DriverSettlementBonusType, DriverSettlementExpenseCategory, DriverSettlementExpenseLineDto } from './engineTypesPart059';

export interface DriverSettlementDocumentAuditDto {
  id: number;
  companyId: number;
  driverPayrollSettlementId: number;
  tripFolio: string;
  documentType: string;
  isPhysicallyReceived: boolean;
  digitalFileHash?: string | null;
  auditedByUser: string;
  auditedAtUtc: string;
  isApprovedForSettlement: boolean;
  observations?: string | null;
}

export interface DriverPayrollSettlementDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  periodNumber: number;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  driverEmployeeId: number;
  driverFullName: string;
  driverRfc: string;
  tractorUnitCode: string;
  settlementDateUtc: string;
  tripsCount: number;
  totalLoadedKm: number;
  totalEmptyKm: number;
  totalDistanceKm: number;
  initialOdometer: number;
  finalOdometer: number;
  actualDieselLiters: number;
  expectedDieselLiters: number;
  dieselYieldKmPerLiter: number;
  targetYieldKmPerLiter: number;
  freightTotalBilled: number;
  tripBaseSalary: number;
  mileageCommissions: number;
  performanceBonuses: number;
  extraordinaryReimbursements: number;
  totalPerceptions: number;
  advanceAmortizations: number;
  dieselExcessDeductions: number;
  tollDiscrepancyDeductions: number;
  yardAndDamageDeductions: number;
  personalLoanDeductions: number;
  savingsFundDeductions: number;
  taxWithholdings: number;
  totalDeductions: number;
  netPayableAmount: number;
  netFiscalAmount: number;
  netNonFiscalAmount: number;
  currency: string;
  status: DriverPayrollSettlementStatus;
  authorizedByUser?: string | null;
  authorizedAtUtc?: string | null;
  secondAuthorizedByUser?: string | null;
  secondAuthorizedAtUtc?: string | null;
  revokedByUser?: string | null;
  revokedAtUtc?: string | null;
  revocationReason?: string | null;
  cancellationReason?: string | null;
  notes?: string | null;
  bankLayoutToken?: string | null;
  speiTrackingKey?: string | null;
  disbursedAtUtc?: string | null;
  cfdiFiscalUuid?: string | null;
  cfdiStampedAtUtc?: string | null;
  emailNotificationSent: boolean;
  emailSentAtUtc?: string | null;
  digitalSecurityHashSha256?: string | null;
  createdAtUtc: string;
  bonuses?: DriverSettlementBonusDetailDto[];
  expenses?: DriverSettlementExpenseLineDto[];
  documentAudits?: DriverSettlementDocumentAuditDto[];
}

export interface CreateDriverPayrollSettlementDto {
  companyId: number;
  periodNumber: number;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  driverEmployeeId: number;
  driverFullName: string;
  driverRfc: string;
  tractorUnitCode: string;
  tripsCount: number;
  totalLoadedKm: number;
  totalEmptyKm: number;
  initialOdometer: number;
  finalOdometer: number;
  actualDieselLiters: number;
  expectedDieselLiters: number;
  targetYieldKmPerLiter: number;
  freightTotalBilled: number;
  tripBaseSalary: number;
  mileageCommissions: number;
  advanceAmortizations: number;
  dieselExcessDeductions: number;
  tollDiscrepancyDeductions: number;
  yardAndDamageDeductions: number;
  personalLoanDeductions: number;
  savingsFundDeductions: number;
  taxWithholdings: number;
  notes?: string | null;
}

export interface AuthorizeDriverPayrollSettlementDto {
  settlementId: number;
  authorizedByUser: string;
  isSecondLevelApproval?: boolean;
  notes?: string | null;
}

export interface RevokeDriverPayrollSettlementDto {
  settlementId: number;
  revokedByUser: string;
  revocationReason: string;
}

export interface CancelDriverPayrollSettlementDto {
  settlementId: number;
  user: string;
  cancellationReason: string;
}

export interface AddSettlementBonusDto {
  companyId: number;
  driverPayrollSettlementId: number;
  bonusType: DriverSettlementBonusType;
  bonusDescription: string;
  targetMetricValue: number;
  actualMetricValue: number;
  bonusAmount: number;
  approvedByUser: string;
  isFiscalExempt: boolean;
  notes?: string | null;
}

export interface AddSettlementExpenseDto {
  companyId: number;
  driverPayrollSettlementId: number;
  expenseCategory: DriverSettlementExpenseCategory;
  ticketInvoiceNumber: string;
  stationOrVendorName: string;
  expenseAmount: number;
  isReimbursable: boolean;
  voucherFolio?: string | null;
  approvedByUser: string;
  justification?: string | null;
}

export interface AuditSettlementDocumentDto {
  companyId: number;
  driverPayrollSettlementId: number;
  tripFolio: string;
  documentType: string;
  isPhysicallyReceived: boolean;
  digitalFileHash?: string | null;
  auditedByUser: string;
  isApprovedForSettlement: boolean;
  observations?: string | null;
}

export interface DriverSettlementBankBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  bankCode: DriverSettlementBankCode;
  sourceAccount: string;
  settlementsCount: number;
  totalAmountDisbursed: number;
  layoutFileName: string;
  layoutContentToken: string;
  dispersedByUser: string;
  dispersedAtUtc: string;
  status: string;
  errorSummary?: string | null;
}

export interface GenerateBankBatchDto {
  companyId: number;
  bankCode: DriverSettlementBankCode;
  sourceAccount: string;
  settlementIds: number[];
  dispersedByUser: string;
}

export interface DriverSettlementSummaryKpiDto {
  totalSettlementsCount: number;
  totalAmountPerceptions: number;
  totalAmountDeductions: number;
  totalNetDisbursed: number;
  pendingApprovalCount: number;
  authorizedReadyForSpeiCount: number;
  disbursedSpeiCount: number;
  stampedCfdiCount: number;
  totalDieselBonusGranted: number;
  pendingPodDocumentsCount: number;
}

export type PricingQuotationStatus = 
  | 'Draft'
  | 'Calculated'
  | 'PendingMarginApproval'
  | 'Approved'
  | 'SentToCustomer'
  | 'AcceptedByCustomer'
  | 'RejectedByCustomer'
  | 'Expired'
  | 'ConvertedToAgreement'
  | 'Cancelled';

export type PricingVehicleConfig =
  | 'TractorSingleTrailer'
  | 'TractorDoubleTrailerFull'
  | 'StraightTruckTorton'
  | 'Rabon'
  | 'ReeferRefrigerated'
  | 'HazmatIsoTank'
  | 'PlatformFlatbed';

export type CommercialServiceType =
  | 'FreightTransportation'
  | 'LoadingManeuver'
  | 'UnloadingManeuver'
  | 'DemurragePerHour'
  | 'StorageAndYard'
  | 'ArmedEscortCustody'
  | 'FerryCross';

export interface QuotationRouteStretchItemDto {
  id: number;
  quotationId: number;
  stretchSequence: number;
  originNode: string;
  destinationNode: string;
  stretchDistanceKm: number;
  stretchBaseCost: number;
  stretchTollCost: number;
  stretchFuelCost: number;
  estimatedHours: number;
}
