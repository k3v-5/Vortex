import {
  SavingsFundCycleDto,
  CreateSavingsFundCycleDto,
  EmployeeSavingsAccountDto,
  EnrollEmployeeSavingsAccountDto,
  SavingsBeneficiaryDto,
  CreateSavingsBeneficiaryDto,
  SavingsContributionDto,
  CreateSavingsContributionDto,
  SavingsLoanDto,
  RequestSavingsLoanDto,
  AuthorizeSavingsLoanDto,
  DisburseSavingsLoanDto,
  SavingsLoanPaymentDto,
  RecordSavingsLoanPaymentDto,
  EmployeeSavingsDashboardSummaryDto,
} from '../../types/modular-engine';

export type EmployeeSavingsFundTab = 'accounts' | 'loans' | 'contributions' | 'cycles' | 'committee';

export interface EmployeeSavingsFundViewProps {
  companyId?: number;
}

export type {
  SavingsFundCycleDto,
  CreateSavingsFundCycleDto,
  EmployeeSavingsAccountDto,
  EnrollEmployeeSavingsAccountDto,
  SavingsBeneficiaryDto,
  CreateSavingsBeneficiaryDto,
  SavingsContributionDto,
  CreateSavingsContributionDto,
  SavingsLoanDto,
  RequestSavingsLoanDto,
  AuthorizeSavingsLoanDto,
  DisburseSavingsLoanDto,
  SavingsLoanPaymentDto,
  RecordSavingsLoanPaymentDto,
  EmployeeSavingsDashboardSummaryDto,
};
