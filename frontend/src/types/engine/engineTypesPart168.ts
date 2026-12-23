// Vortex ERP - Modular Engine Types Part 168
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CostCenterDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description: string;
  businessUnitId?: number;
  businessUnitName: string;
  address: string;
  costType: string;
  status: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateCostCenterRequest {
  companyId: number;
  code: string;
  name: string;
  description: string;
  businessUnitId?: number;
  businessUnitName: string;
  address: string;
  costType: string;
}

export interface UpdateCostCenterRequest {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description: string;
  businessUnitId?: number;
  businessUnitName: string;
  address: string;
  costType: string;
  status: string;
  isActive: boolean;
}

export interface AnnualBudgetDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  accountId: number;
  accountCode: string;
  accountDescription: string;
  costCenterId?: number;
  costCenterCode: string;
  january: number;
  february: number;
  march: number;
  april: number;
  may: number;
  june: number;
  july: number;
  august: number;
  september: number;
  october: number;
  november: number;
  december: number;
  totalAnnualBudget: number;
  totalExecutedAmount: number;
  executionVariancePercentage: number;
  status: string;
  observations: string;
  createdAtUtc: string;
}

export interface CreateAnnualBudgetRequest {
  companyId: number;
  fiscalYear: number;
  accountId: number;
  accountCode: string;
  accountDescription: string;
  costCenterId?: number;
  costCenterCode: string;
  january: number;
  february: number;
  march: number;
  april: number;
  may: number;
  june: number;
  july: number;
  august: number;
  september: number;
  october: number;
  november: number;
  december: number;
  observations: string;
}

export interface BudgetOperationalGoalDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  conceptId: number;
  conceptCode: string;
  conceptName: string;
  unitOfMeasure: string;
  targetCategory: string;
  januaryTarget: number;
  februaryTarget: number;
  marchTarget: number;
  aprilTarget: number;
  mayTarget: number;
  juneTarget: number;
  julyTarget: number;
  augustTarget: number;
  septemberTarget: number;
  octoberTarget: number;
  novemberTarget: number;
  decemberTarget: number;
  annualTargetTotal: number;
  achievedActualTotal: number;
  compliancePercentage: number;
  status: string;
  createdAtUtc: string;
}

export interface CreateBudgetGoalRequest {
  companyId: number;
  fiscalYear: number;
  conceptId: number;
  conceptCode: string;
  conceptName: string;
  unitOfMeasure: string;
  targetCategory: string;
  januaryTarget: number;
  februaryTarget: number;
  marchTarget: number;
  aprilTarget: number;
  mayTarget: number;
  juneTarget: number;
  julyTarget: number;
  augustTarget: number;
  septemberTarget: number;
  octoberTarget: number;
  novemberTarget: number;
  decemberTarget: number;
}

export interface FinancialRatioAnalysisDto {
  id: number;
  companyId: number;
  fiscalPeriod: string;
  liquidityRatio: number;
  acidTestRatio: number;
  workingCapital: number;
  debtToEquityRatio: number;
  operatingMarginPercentage: number;
  netMarginPercentage: number;
  returnOnAssetsRoa: number;
  returnOnEquityRoe: number;
  calculatedAtUtc: string;
  evaluatorUser: string;
  financialHealthGrade: string;
  executiveSummaryNotes: string;
}

export interface CalculateFinancialRatiosRequest {
  companyId: number;
  fiscalPeriod: string;
  currentAssets: number;
  currentLiabilities: number;
  inventoryAmount: number;
  totalLiabilities: number;
  stockholdersEquity: number;
  netSales: number;
  operatingIncome: number;
  netIncome: number;
  totalAssets: number;
  evaluatorUser: string;
  executiveSummaryNotes: string;
}

export interface CashFlowForecastScheduleDto {
  id: number;
  companyId: number;
  forecastFolio: string;
  forecastType: string;
  partnerId: number;
  partnerName: string;
  invoiceNumber: string;
  invoiceFiscalUuid: string;
  dueDateUtc: string;
  forecastedPaymentDateUtc: string;
  actualPaymentDateUtc?: string;
  expectedAmount: number;
  actualReceivedAmount: number;
  currency: string;
  varianceAmount: number;
  probabilityPercentage: number;
  status: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateCashFlowForecastRequest {
  companyId: number;
  forecastType: string;
  partnerId: number;
  partnerName: string;
  invoiceNumber: string;
  invoiceFiscalUuid: string;
  dueDateUtc: string;
  forecastedPaymentDateUtc: string;
  expectedAmount: number;
  currency: string;
  probabilityPercentage: number;
  notes: string;
}

export interface ReconcileCashFlowForecastRequest {
  forecastId: number;
  companyId: number;
  actualReceivedAmount: number;
  paymentDateUtc: string;
  notes: string;
}

export interface TaxFuelIepsCostParameterDto {
  id: number;
  companyId: number;
  fuelTypeId: number;
  fuelTypeDescription: string;
  decreeDateUtc: string;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  incentiveAmountPerLiter: number;
  quotaAmountPerLiter: number;
  netEffectiveFuelTaxPerLiter: number;
  legalDecreeReference: string;
  observations: string;
  status: string;
  createdAtUtc: string;
}
