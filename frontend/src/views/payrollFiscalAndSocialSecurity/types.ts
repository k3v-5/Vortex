export type PayrollFiscalTabId = 'isr' | 'imss' | 'canacar' | 'variability' | 'sua_simulator';

export interface FeedbackMessage {
  type: 'success' | 'error';
  text: string;
}
