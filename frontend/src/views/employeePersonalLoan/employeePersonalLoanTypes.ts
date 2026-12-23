import {
  EmployeePersonalLoanDto,
  LoanAgreementTypeDto,
  PersonalLoanInstallmentDto,
  EmployeeSalaryAdvanceDto,
  PersonalLoanSettlementDto,
  SimulatedLoanScheduleResultDto,
  CreatePersonalLoanRequestDto,
  CreateLoanAgreementTypeDto,
  CreateSalaryAdvanceDto,
} from '../../types/modular-engine';

export type EmployeePersonalLoanTabId = 'autoriza' | 'prestamos' | 'convenios' | 'anticipos' | 'finiquitos';

export interface SettlementFormState {
  loanId: number;
  discount: number;
  paymentMethod: string;
  notes: string;
}

export interface EmployeePersonalLoanViewProps {
  companyId?: number;
}

export type {
  EmployeePersonalLoanDto,
  LoanAgreementTypeDto,
  PersonalLoanInstallmentDto,
  EmployeeSalaryAdvanceDto,
  PersonalLoanSettlementDto,
  SimulatedLoanScheduleResultDto,
  CreatePersonalLoanRequestDto,
  CreateLoanAgreementTypeDto,
  CreateSalaryAdvanceDto,
};
