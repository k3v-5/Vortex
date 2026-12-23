export type AccountingActiveTab = 'vouchers' | 'trialBalance' | 'accounts' | 'periods';

export interface AccountingNotification {
  type: 'success' | 'error' | 'info';
  message: string;
}
