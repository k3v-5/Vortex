export type OperationalTrackingTab =
  | 'active-trips'
  | 'reefer-telemetry'
  | 'checkpoints-events'
  | 'incidents-deviations'
  | 'browsers-lookups';

export interface OperationalTrackingViewProps {
  companyId?: number;
}
