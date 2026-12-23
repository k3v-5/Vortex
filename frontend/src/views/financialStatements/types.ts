import {
  FinancialStatementConfigurationDto,
  FinancialStatementReportResultDto,
  TrialBalanceReportResultDto,
  AccountingPeriodControlDto,
  CompanyAccountingParameterDto,
  AccountingAuxiliaryLedgerResultDto,
  FinancialStatementKpisDto,
} from '../../types/modular-engine';

export interface FinancialStatementsViewProps {
  companyId?: number;
}

export interface NewConfigState {
  name: string;
  statementType: string;
  accountantName: string;
  professionalLicense: string;
  authorizerName: string;
  authorizerPosition: string;
  reportLegend: string;
  compareAgainstBudget: boolean;
}

export interface ClosePeriodState {
  fiscalYear: number;
  fiscalMonth: number;
  authorizationTokenHmac: string;
}

export interface TransferDataState {
  sourceMovementId: number;
  sourceAccountCode: string;
  targetAccountCode: string;
  amountMxn: string;
  reclassificationReason: string;
  authorizationTokenHmac: string;
}

export type {
  FinancialStatementConfigurationDto,
  FinancialStatementReportResultDto,
  TrialBalanceReportResultDto,
  AccountingPeriodControlDto,
  CompanyAccountingParameterDto,
  AccountingAuxiliaryLedgerResultDto,
  FinancialStatementKpisDto,
};
