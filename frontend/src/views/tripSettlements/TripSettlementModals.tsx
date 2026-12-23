import React from 'react';
import type { TripSettlementState } from './useTripSettlementState';
import type { useTripSettlementOperations } from './useTripSettlementOperations';
import { TripSettlementNewModal } from './TripSettlementNewModal';
import { TripSettlementDetailModal } from './TripSettlementDetailModal';
import { TripSettlementActionModals } from './TripSettlementActionModals';

interface TripSettlementModalsProps {
  state: TripSettlementState;
  operations: ReturnType<typeof useTripSettlementOperations>;
}

export const TripSettlementModals: React.FC<TripSettlementModalsProps> = ({ state, operations }) => {
  return (
    <>
      <TripSettlementNewModal state={state} operations={operations} />
      <TripSettlementDetailModal state={state} />
      <TripSettlementActionModals state={state} operations={operations} />
    </>
  );
};
