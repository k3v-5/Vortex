export type PayrollRunsAndTaxAuditTabId =
  | 'runs'
  | 'variability'
  | 'confronta'
  | 'stateTaxes'
  | 'crossBorder';

export interface FeedbackMessage {
  type: 'success' | 'error' | 'info';
  text: string;
}
