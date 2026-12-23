import {
  CreateCostCenterRequest,
  CreateAnnualBudgetRequest,
  CreateBudgetGoalRequest,
  CalculateFinancialRatiosRequest,
  CreateCashFlowForecastRequest,
  CreateTaxFuelIepsCostParameterRequest,
} from '../../types/modular-engine';

export type CostAccountingTab =
  | 'centros_costo'
  | 'presupuesto_anual'
  | 'metas_operativas'
  | 'razones_financieras'
  | 'flujo_efectivo'
  | 'costo_ieps';

export interface CostAccountingAndBudgetViewProps {
  companyId?: number;
}

export const initialCostCenterForm = (companyId: number): CreateCostCenterRequest => ({
  companyId,
  code: '',
  name: '',
  description: '',
  businessUnitName: '',
  address: '',
  costType: 'Operativo',
});

export const initialBudgetForm = (companyId: number): CreateAnnualBudgetRequest => ({
  companyId,
  fiscalYear: 2026,
  accountId: 0,
  accountCode: '',
  accountDescription: '',
  costCenterCode: '',
  january: 0,
  february: 0,
  march: 0,
  april: 0,
  may: 0,
  june: 0,
  july: 0,
  august: 0,
  september: 0,
  october: 0,
  november: 0,
  december: 0,
  observations: '',
});

export const initialGoalForm = (companyId: number): CreateBudgetGoalRequest => ({
  companyId,
  fiscalYear: 2026,
  conceptId: 0,
  conceptCode: '',
  conceptName: '',
  unitOfMeasure: 'KM_L',
  targetCategory: 'Rendimiento',
  januaryTarget: 0,
  februaryTarget: 0,
  marchTarget: 0,
  aprilTarget: 0,
  mayTarget: 0,
  juneTarget: 0,
  julyTarget: 0,
  augustTarget: 0,
  septemberTarget: 0,
  octoberTarget: 0,
  novemberTarget: 0,
  decemberTarget: 0,
});

export const initialRatiosForm = (companyId: number): CalculateFinancialRatiosRequest => ({
  companyId,
  fiscalPeriod: '',
  currentAssets: 0,
  currentLiabilities: 0,
  inventoryAmount: 0,
  totalLiabilities: 0,
  stockholdersEquity: 0,
  netSales: 0,
  operatingIncome: 0,
  netIncome: 0,
  totalAssets: 0,
  evaluatorUser: '',
  executiveSummaryNotes: '',
});

export const initialForecastForm = (companyId: number): CreateCashFlowForecastRequest => ({
  companyId,
  forecastType: 'Cobranza',
  partnerId: 0,
  partnerName: '',
  invoiceNumber: '',
  invoiceFiscalUuid: '',
  dueDateUtc: new Date(Date.now() + 15 * 86400000).toISOString(),
  forecastedPaymentDateUtc: new Date(Date.now() + 10 * 86400000).toISOString(),
  expectedAmount: 0,
  currency: 'MXN',
  probabilityPercentage: 0,
  notes: '',
});

export const initialIepsForm = (companyId: number): CreateTaxFuelIepsCostParameterRequest => ({
  companyId,
  fuelTypeId: 0,
  fuelTypeDescription: '',
  decreeDateUtc: new Date().toISOString(),
  effectiveStartDateUtc: new Date().toISOString(),
  effectiveEndDateUtc: new Date(Date.now() + 7 * 86400000).toISOString(),
  incentiveAmountPerLiter: 0,
  quotaAmountPerLiter: 0,
  legalDecreeReference: '',
  observations: '',
});
