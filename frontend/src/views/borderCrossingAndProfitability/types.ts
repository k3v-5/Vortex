import {
  BorderCrossingTransferItem,
  ProfitabilityExecutiveSummary,
  TripProfitabilityRecordItem,
  CreateBorderCrossingPayload,
  CalculateTripProfitabilityPayload
} from '../../types/modular-engine';

export type {
  BorderCrossingTransferItem,
  ProfitabilityExecutiveSummary,
  TripProfitabilityRecordItem,
  CreateBorderCrossingPayload,
  CalculateTripProfitabilityPayload
};

export type BorderCrossingTabType = 'transfers' | 'dryrun' | 'profitability';

export interface BorderCrossingStatusMessage {
  text: string;
  type: 'success' | 'error';
}
