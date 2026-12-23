export type SpecializedPayrollTab = 'bonus' | 'ptu' | 'alimony' | 'fonacot' | 'provisions_tax';

export interface AdjustBonusFormState {
  daysWorked: number;
  dailySalary: number;
  nonFiscalBonus: number;
  reason: string;
}

export interface DisburseBonusFormState {
  paymentMethod: string;
  approvalToken: string;
}

export interface AdjustPtuFormState {
  daysWorked: number;
  annualSalary: number;
  reason: string;
}

export interface DisbursePtuFormState {
  approvalToken: string;
}

export interface SpecializedPayrollFeedback {
  type: 'success' | 'error';
  text: string;
}

export interface SpecializedPayrollProps {
  companyId?: number;
}
