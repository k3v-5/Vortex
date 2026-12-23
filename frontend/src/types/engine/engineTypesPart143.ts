// Vortex ERP - Modular Engine Types Part 143
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CapitalizableAssetDto, FixedAssetCategoryDto } from './engineTypesPart142';

export interface AssetTelemetryPositionDto {
  id: number;
  companyId: number;
  assetId: number;
  economicNumber: string;
  latitude: number;
  longitude: number;
  altitudeMeters: number;
  speedKmh: number;
  headingDegrees: number;
  batteryLevelPercent: number;
  cumulativeOdometerKm: number;
  telematicsProvider: string;
  lastStreetOrHighway: string;
  municipalityOrZone: string;
  stateOrProvince: string;
  panicButtonPressed: boolean;
  ignitionOn: boolean;
  positionTimestampUtc: string;
}

export interface AssetBillingInvoiceDto {
  id: number;
  companyId: number;
  assetId?: number | null;
  assetEconomicNumber?: string;
  invoiceFolio: string;
  fiscalUuid: string;
  beneficiaryId: number;
  beneficiaryName: string;
  beneficiaryTaxId: string;
  invoiceDate: string;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  taxesAmount: number;
  totalAmount: number;
  conceptDescription: string;
  isExportUsa: boolean;
  accountingEntryFolio: string;
  isCancelled: boolean;
}

export interface AssetDepreciationPeriodDto {
  id: number;
  companyId: number;
  assetId: number;
  economicNumber: string;
  fiscalYear: number;
  fiscalMonth: number;
  openingBookValue: number;
  periodDepreciationAmount: number;
  accumulatedDepreciationAmount: number;
  endingBookValue: number;
  journalEntryFolio: string;
  isProcessed: boolean;
}

export interface FixedAssetsSummaryDto {
  totalAssets: number;
  activeMotorizedUnits: number;
  activeTrailers: number;
  assetsInMaintenance: number;
  inServiceTelematicsGps: number;
  totalCapitalizedValueMxn: number;
  totalAccumulatedDepreciationMxn: number;
  activeInvoicesCount: number;
}

export interface CapitalizableAssetDetailDto {
  asset: CapitalizableAssetDto;
  category?: FixedAssetCategoryDto | null;
  lastPosition?: AssetTelemetryPositionDto | null;
  depreciationPeriods: AssetDepreciationPeriodDto[];
  invoices: AssetBillingInvoiceDto[];
}

export interface CreateOrUpdateAssetPayload {
  categoryId: number;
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
  status: number;
  currentLocationOrHub: string;
  isMotorized: boolean;
  hasTelematicsGps: boolean;
}

export interface CreateAssetCategoryPayload {
  code: string;
  name: string;
  description: string;
  annualDepreciationRatePercent: number;
  accountingTemplateCode: string;
  isActive: boolean;
}

export interface IngestTelemetryPositionPayload {
  assetId: number;
  latitude: number;
  longitude: number;
  altitudeMeters: number;
  speedKmh: number;
  headingDegrees: number;
  batteryLevelPercent: number;
  cumulativeOdometerKm: number;
  telematicsProvider: string;
  lastStreetOrHighway: string;
  municipalityOrZone: string;
  stateOrProvince: string;
  panicButtonPressed: boolean;
  ignitionOn: boolean;
}

export interface RegisterAssetInvoicePayload {
  assetId?: number | null;
  invoiceFolio: string;
  fiscalUuid: string;
  beneficiaryId: number;
  beneficiaryName: string;
  beneficiaryTaxId: string;
  invoiceDate: string;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  taxesAmount: number;
  totalAmount: number;
  conceptDescription: string;
  isExportUsa: boolean;
  accountingEntryFolio: string;
}

export interface CalculateAssetDepreciationPayload {
  assetId: number;
  fiscalYear: number;
  fiscalMonth: number;
}

export interface PettyCashFundDto {
  id: number;
  companyId: number;
  fundCode: string;
  fundName: string;
  terminalOrHub: string;
  custodianEmployeeId: number;
  custodianEmployeeName: string;
  assignedAmount: number;
  currentBalance: number;
  currency: string;
  bankAccountCode: string;
  accountingAccountCode: string;
  status: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface PettyCashMovementDto {
  id: number;
  companyId: number;
  fundId: number;
  fundName: string;
  movementFolio: string;
  movementType: string;
  movementDate: string;
  requestingEmployeeId?: number | null;
  requestingEmployeeName: string;
  subtotalAmount: number;
  taxesAmount: number;
  totalAmount: number;
  beneficiaryOrPayee: string;
  conceptReason: string;
  referenceFolio: string;
  approvalStatus: string;
  approvedBy?: string | null;
  approvedAtUtc?: string | null;
  notes?: string | null;
  voucherCount: number;
  createdAtUtc: string;
}

export interface PettyCashVoucherDetailDto {
  id: number;
  companyId: number;
  movementId: number;
  expenseConceptId: number;
  expenseConceptCode: string;
  expenseConceptName: string;
  fiscalUuid: string;
  invoiceFolio: string;
  supplierTaxId: string;
  supplierName: string;
  subtotal: number;
  taxes: number;
  total: number;
  isDeductibleSat: boolean;
  attachmentFileName?: string | null;
  notes?: string | null;
}

export interface ExtraordinaryTripExpenseDto {
  id: number;
  companyId: number;
  tripAssignmentId?: number | null;
  tripFolio: string;
  driverEmployeeId: number;
  driverName: string;
  vehicleEconomicNumber: string;
  expenseDate: string;
  expenseCategory: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  justification: string;
  highwayLocationOrZone: string;
  isMassiveLoad: boolean;
  fiscalUuid: string;
  receiptFolio: string;
  status: string;
  approvedBy?: string | null;
  approvedAtUtc?: string | null;
  rejectionReason?: string | null;
  createdAtUtc: string;
}
