export type LegalDebtCollectionTabId =
  | 'litigations'
  | 'embargoes'
  | 'agreements'
  | 'installments'
  | 'writeoffs'
  | 'browsers';

export interface LegalDebtCollectionViewProps {
  companyId?: number;
}
