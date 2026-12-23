export interface NotificationFeedback {
  type: 'ok' | 'error';
  text: string;
}

export interface AutomatedReportsAndBiViewProps {
  companyId?: number;
}
