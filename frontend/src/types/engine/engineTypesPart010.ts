// Vortex ERP - Modular Engine Types Part 10
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { BankReconciliationRecordItem, BankStatementItem } from './engineTypesPart009';

export interface CashFlowForecastItem {
  id: number;
  companyId: number;
  bankAccountId: number;
  bankAccountAlias: string;
  forecastDateUtc: string;
  forecastWeekNumber: number;
  forecastYear: number;
  flowType: 'INGRESO' | 'EGRESO' | string;
  category: string;
  concept: string;
  projectedAmountMxn: number;
  actualExecutedAmountMxn: number;
  varianceMxn: number;
  certaintyLevel: 'ALTO' | 'MEDIO' | 'ESTIMADO' | string;
  status: 'PROYECTADO' | 'EJECUTADO_CONCILIADO' | 'DESVIADO' | 'CANCELADO' | string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateCashFlowForecastItemPayload {
  bankAccountId: number;
  bankAccountAlias: string;
  forecastDateUtc: string;
  flowType: 'INGRESO' | 'EGRESO' | string;
  category: string;
  concept: string;
  projectedAmountMxn: number;
  certaintyLevel: 'ALTO' | 'MEDIO' | 'ESTIMADO' | string;
  notes?: string;
}

export interface WeeklyCashFlowSummary {
  weekNumber: number;
  weekStartDateUtc: string;
  weekEndDateUtc: string;
  projectedInflowsMxn: number;
  projectedOutflowsMxn: number;
  netOperatingFlowMxn: number;
  projectedEndingBalanceMxn: number;
  liquidityStatus: string;
  alertMessage: string;
}

export interface CashFlowForecastProjection {
  currentOperatingBalanceMxn: number;
  minimumRequiredReserveMxn: number;
  totalProjectedInflowsMxn: number;
  totalProjectedOutflowsMxn: number;
  finalProjectedBalanceMxn: number;
  globalLiquidityStatus: string;
  liquidityAlertMessage: string;
  weeklyBreakdown: WeeklyCashFlowSummary[];
  forecastItems: CashFlowForecastItem[];
}

export interface BankReconciliationDashboardSummary {
  totalPendingStatementItemsCount: number;
  totalPendingStatementAmountMxn: number;
  activeReconciliationRecordsCount: number;
  currentConsolidatedBankBalanceMxn: number;
  currentConsolidatedBookBalanceMxn: number;
  totalReconciliationDifferenceMxn: number;
  currentCashReserveMxn: number;
  cashFlowLiquidityStatus: string;
  recentReconciliations: BankReconciliationRecordItem[];
  recentStatementItems: BankStatementItem[];
  upcomingForecastItems: CashFlowForecastItem[];
}

export interface FixedAssetDto {
  id: number;
  companyId: number;
  assetCode: string;
  description: string;
  assetType: string;
  acquisitionDateUtc: string;
  originalAcquisitionCost: number;
  residualValue: number;
  annualDepreciationRate: number;
  depreciationMethod: string;
  accumulatedDepreciation: number;
  currentBookValue: number;
  usefulLifeMonths: number;
  depreciatedMonths: number;
  serialOrVin: string;
  associatedUnitId?: number;
  associatedUnitNumber?: string;
  costCenter: string;
  physicalLocation: string;
  status: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateFixedAssetRequest {
  companyId: number;
  assetCode: string;
  description: string;
  assetType: string;
  acquisitionDateUtc: string;
  originalAcquisitionCost: number;
  residualValue: number;
  serialOrVin?: string;
  associatedUnitId?: number;
  associatedUnitNumber?: string;
  costCenter?: string;
  physicalLocation?: string;
  notes?: string;
}

export interface GenerateDepreciationRequest {
  fixedAssetId: number;
  fiscalYear: number;
  fiscalPeriodMonth: number;
  notes?: string;
}

export interface FixedAssetDepreciationDto {
  id: number;
  companyId: number;
  fixedAssetId: number;
  fiscalYear: number;
  fiscalPeriodMonth: number;
  calculationDateUtc: string;
  depreciatedAmount: number;
  priorBookValue: number;
  newBookValue: number;
  appliedRatePercentage: number;
  accountingDebitAccount: string;
  accountingCreditAccount: string;
  status: string;
  notes: string;
}

export interface TireAssetDto {
  id: number;
  companyId: number;
  tireCode: string;
  serialNumber: string;
  brand: string;
  model: string;
  size: string;
  tireType: string;
  purchaseDateUtc: string;
  purchaseCost: number;
  originalTreadDepthMm: number;
  currentTreadDepthMm: number;
  retreadCount: number;
  maxAllowedRetreads: number;
  currentUnitId?: number;
  currentUnitNumber?: string;
  axlePosition: string;
  isSteerAxle: boolean;
  installationOdometerKm?: number;
  currentOdometerKm?: number;
  totalAccumulatedKm: number;
  costPerKilometer: number;
  conditionStatus: 'EXCELENTE' | 'BUENA' | 'ALERTA_ROTACION_PREVENTIVA' | 'RETIRO_OBLIGATORIO_DESGASTE' | 'FUERA_DE_PARAMETRO_RENOVADOS' | string;
  lastInspectionDateUtc?: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateTireAssetRequest {
  companyId: number;
  tireCode: string;
  serialNumber: string;
  brand: string;
  model: string;
  size: string;
  tireType?: string;
  purchaseDateUtc: string;
  purchaseCost: number;
  originalTreadDepthMm: number;
  notes?: string;
}

export interface InspectTireRequest {
  tireAssetId: number;
  inspectionDateUtc: string;
  inspectorName: string;
  measuredTreadDepthMm: number;
  measuredPressurePsi: number;
  wearPattern: string;
  hasDamage: boolean;
  damageDescription?: string;
  actionRecommended: string;
  technicalDiagnosis?: string;
}

export interface TireInspectionDto {
  id: number;
  companyId: number;
  tireAssetId: number;
  inspectionDateUtc: string;
  inspectorName: string;
  measuredTreadDepthMm: number;
  measuredPressurePsi: number;
  wearPattern: string;
  hasDamage: boolean;
  damageDescription: string;
  actionRecommended: string;
  technicalDiagnosis: string;
  createdAtUtc: string;
}

export interface MountTireRequest {
  tireAssetId: number;
  unitId: number;
  unitNumber: string;
  axlePosition: string;
  isSteerAxle: boolean;
  installationOdometerKm: number;
}

export interface RetreadTireRequest {
  tireAssetId: number;
  retreadDateUtc: string;
  retreadProviderId?: number;
  retreadProviderName?: string;
  treadBandModel: string;
  initialTreadDepthMm: number;
  retreadCost: number;
  cascoInspectionPassed: boolean;
  warrantyMonths: number;
  notes?: string;
}

export interface TireRetreadLogDto {
  id: number;
  companyId: number;
  tireAssetId: number;
  retreadDateUtc: string;
  retreadCycleNumber: number;
  retreadProviderId?: number;
  retreadProviderName: string;
  treadBandModel: string;
  initialTreadDepthMm: number;
  retreadCost: number;
  cascoInspectionPassed: boolean;
  warrantyMonths: number;
  notes: string;
  createdAtUtc: string;
}
