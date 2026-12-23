export type PayrollIncidentsTabId = 'incidencias' | 'programados' | 'ajustes' | 'layouts' | 'tesoreria';

export interface FeedbackMessage {
  text: string;
  type: 'success' | 'error';
}
