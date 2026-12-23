// Vortex ERP - Modular Engine Types Part 109
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { BankStatementRowDto } from './engineTypesPart108';

export interface ImportBankStatementRequestDto {
  periodId: number;
  bankAccountId: number;
  rows: BankStatementRowDto[];
}

export interface AutoReconciliationExecutionResultDto {
  totalImportedItems: number;
  totalMatchedItems: number;
  totalRemainingUnmatched: number;
  matchedVolumeAmount: number;
  discrepancyRemaining: number;
  summaryMessage: string;
}

export interface BankingKpiSummaryDto {
  totalInstitutions: number;
  totalActiveAccounts: number;
  totalLiquidityMxn: number;
  totalLiquidityUsd: number;
  pendingTransfersCount: number;
  activeReconciliationsCount: number;
  unreconciledMovementsCount: number;
}

export interface FixedAssetTypeDto {
  id: number;
  companyId: number;
  assetTypeCode: string;
  name: string;
  nameEnglish: string;
  status: string;
  showOnMap: boolean;
  maintenancePayableAccountId?: number;
  annualDepreciationPercentage: number;
  usefulLifeMonths: number;
}

export interface CreateFixedAssetTypeRequest {
  assetTypeCode: string;
  name: string;
  nameEnglish?: string;
  showOnMap: boolean;
  maintenancePayableAccountId?: number;
  annualDepreciationPercentage: number;
  usefulLifeMonths: number;
}

export interface FixedAssetInvoiceConceptDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  debitAccountId?: number;
  creditAccountId?: number;
  accountingAccountId?: number;
  countsForSales: boolean;
  isAutomaticMaintenanceService: boolean;
  status: string;
}

export interface CreateFixedAssetInvoiceConceptRequest {
  code: string;
  name: string;
  debitAccountId?: number;
  creditAccountId?: number;
  accountingAccountId?: number;
  countsForSales: boolean;
  isAutomaticMaintenanceService: boolean;
}

export interface FixedAssetDisposalInvoiceDto {
  id: number;
  companyId: number;
  invoiceFolio: string;
  series: string;
  assetId?: number;
  assetIdentifier: string;
  assetDescription: string;
  conceptId?: number;
  conceptName: string;
  buyerRfc: string;
  buyerName: string;
  currency: string;
  exchangeRate: number;
  salePrice: number;
  subtotal: number;
  taxRatePercentage: number;
  taxAmount: number;
  retentionAmount: number;
  total: number;
  originalCost: number;
  accumulatedDepreciation: number;
  netBookValueAtSale: number;
  accountingGainLoss: number;
  status: string;
  fiscalUuid: string;
  stampedAtUtc?: string | null;
  accountingPolicyId?: number;
  notes: string;
  cancellationReason?: string | null;
}

export interface CreateFixedAssetDisposalInvoiceRequest {
  assetId: number;
  conceptId: number;
  buyerRfc: string;
  buyerName: string;
  buyerTaxRegime: string;
  buyerPostalCode: string;
  currency: string;
  exchangeRate: number;
  salePrice: number;
  taxRatePercentage: number;
  notes: string;
  approvalToken?: string;
}

export interface FixedAssetAcquisitionInvoiceDto {
  id: number;
  companyId: number;
  providerInvoiceFolio: string;
  providerRfc: string;
  providerName: string;
  invoiceDateUtc: string;
  totalAmount: number;
  currency: string;
  assignedAssetId?: number;
  assignedAssetIdentifier: string;
  assignedOrderId?: number;
  orderFolio: string;
  status: string;
  notes: string;
}

export interface RegisterFixedAssetAcquisitionInvoiceRequest {
  providerInvoiceFolio: string;
  providerRfc: string;
  providerName: string;
  invoiceDateUtc: string;
  totalAmount: number;
  currency: string;
  assignedAssetId?: number;
  assignedOrderId?: number;
  notes: string;
}

export interface FixedAssetDepreciationLedgerDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalPeriodMonth: number;
  assetId: number;
  assetIdentifier: string;
  assetDescription: string;
  acquisitionCostMoi: number;
  priorAccumulatedDepreciation: number;
  monthlyDepreciationAmount: number;
  newAccumulatedDepreciation: number;
  currentBookValue: number;
  appliedMonthlyPercentage: number;
  accountingPolicyId: number;
  accountingPolicyFolio: string;
  policyStatus: string;
  periodIsClosed: boolean;
  canCancel: boolean;
  generatedAtUtc: string;
  generatedBy: string;
  canceledAtUtc?: string | null;
  canceledBy?: string | null;
  cancellationReason?: string | null;
}

export interface GenerateMonthlyDepreciationRequest {
  fiscalYear: number;
  fiscalPeriodMonth: number;
  assetId?: number;
  approvalToken?: string;
}

export interface CancelMonthlyDepreciationPolicyRequest {
  policyId: number;
  cancellationReason: string;
  approvalToken?: string;
}

export interface MobileAssetTelemetryPositionDto {
  id: number;
  companyId: number;
  assetId: number;
  economicNumber: string;
  brand: string;
  model: string;
  modelYear: number;
  plates: string;
  serialNumber: string;
  assetType: string;
  modemId?: number;
  latitude: number;
  longitude: number;
  locationDescription: string;
  speedKmH: number;
  speedLimitKmH: number;
  ignitionStatus: boolean;
  fuelLevelPercent: number;
  batteryVoltage: number;
  panicButtonPressed: boolean;
  inGeofence: boolean;
  geofenceName: string;
  operationalStatus: string;
  lastPingUtc: string;
  hasActiveTrip: boolean;
  activeTripId?: number;
  activeTripFolio: string;
}

export interface UpdateAssetTelemetryRequest {
  assetId: number;
  latitude: number;
  longitude: number;
  locationDescription: string;
  speedKmH: number;
  ignitionStatus: boolean;
  fuelLevelPercent: number;
  batteryVoltage: number;
  inGeofence: boolean;
  geofenceName?: string;
}

export interface AssetIdleUnitMonitoringDto {
  id: number;
  companyId: number;
  unitOrAssetId: number;
  economicNumber: string;
  unitStatus: string;
  yardId?: number;
  yardName: string;
  idleHours: number;
  idleReason: string;
  remarks: string;
  requiresSupervisorAuthorization: boolean;
  isAuthorizedToDispatch: boolean;
  authorizedBy?: string;
  authorizedAtUtc?: string;
}
