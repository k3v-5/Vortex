export type AdvancedInventoryTabId =
  | 'audits'
  | 'transfers'
  | 'urea'
  | 'valuation'
  | 'kits'
  | 'reorder-sim'
  | 'browsers'
  | 'adjustments';

export interface AdvancedInventoryViewProps {
  companyId?: number;
}
