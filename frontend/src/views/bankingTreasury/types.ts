export type BankingTreasuryTab =
  | 'accounts'
  | 'movements'
  | 'reconciliation'
  | 'transfers'
  | 'beneficiariesAndLayouts';

export interface BankingTreasuryViewProps {
  companyId?: number;
}
