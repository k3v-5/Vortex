export type PayrollManagementTabId = 'periodos' | 'recibos' | 'conceptos' | 'calculadora' | 'dispersion';

export interface FeedbackMessage {
  type: 'success' | 'error';
  text: string;
}
