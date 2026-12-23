import {
  SavingsContributionRecordDto,
  CreateSavingsContributionRequest,
  SavingsPeriodCycleDto,
  CreateSavingsPeriodCycleRequest,
  EnrollAllEmployeesToSavingsCycleRequest,
  SavingsLoanApplicationDto,
  RequestSavingsLoanApplication,
  TripartiteApproveLoanRequest,
  RecordLoanPaymentRequest,
  FinancialRunProjectionDto,
  CafeteriaMenuItemDto,
  CreateCafeteriaMenuItemRequest,
  CafeteriaMealTicketDto,
  IssueMealTicketRequest,
  OperatorAnnualSocialSecurityDeductionDto,
  CalculateOperatorAnnualDeductionRequest,
} from '../../types/modular-engine';

export type {
  SavingsContributionRecordDto,
  CreateSavingsContributionRequest,
  SavingsPeriodCycleDto,
  CreateSavingsPeriodCycleRequest,
  EnrollAllEmployeesToSavingsCycleRequest,
  SavingsLoanApplicationDto,
  RequestSavingsLoanApplication,
  TripartiteApproveLoanRequest,
  RecordLoanPaymentRequest,
  FinancialRunProjectionDto,
  CafeteriaMenuItemDto,
  CreateCafeteriaMenuItemRequest,
  CafeteriaMealTicketDto,
  IssueMealTicketRequest,
  OperatorAnnualSocialSecurityDeductionDto,
  CalculateOperatorAnnualDeductionRequest,
};

export type SavingsActiveTab = 'savings' | 'loans' | 'runs' | 'cafeteria' | 'imss';

export interface SavingsMetrics {
  totalSavingsFund: number;
  totalLoansOutstanding: number;
  totalMealTicketsUsed: number;
  totalCafeteriaSubsidies: number;
  activeLoansCount: number;
}
