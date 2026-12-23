export interface AdvancedFreightOrdersViewProps {
  companyId?: number;
}

export type AdvancedFreightOrdersTab =
  | 'ediBatches'
  | 'loadPlans'
  | 'pendingDispatch'
  | 'extraCharges'
  | 'auditReport';
