export type AdvancedBillingCfdiTabId =
  | 'invoices'
  | 'preinvoicing'
  | 'vault'
  | 'cancellations'
  | 'conceptGroups';

export interface AdvancedBillingCfdiViewProps {
  companyId?: number;
}
