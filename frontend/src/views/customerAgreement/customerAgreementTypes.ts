export type CustomerAgreementTab = 'agreements' | 'tariffs' | 'partners' | 'settlements' | 'differentials';

export interface CompanyOption {
  value: string;
  label: string;
}

export interface CustomerAgreementViewProps {
  companyId?: number;
}
