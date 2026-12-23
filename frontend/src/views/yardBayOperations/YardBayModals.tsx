import React from 'react';
import type { useYardBayState } from './useYardBayState';
import type { useYardBayOperations } from './useYardBayOperations';
import { YardBaySlotMovementModals } from './YardBaySlotMovementModals';
import { YardBayGateConfigModals } from './YardBayGateConfigModals';

interface YardBayModalsProps {
  state: ReturnType<typeof useYardBayState>;
  operations: ReturnType<typeof useYardBayOperations>;
}

export const YardBayModals: React.FC<YardBayModalsProps> = ({ state, operations }) => {
  return (
    <>
      <YardBaySlotMovementModals state={state} operations={operations} />
      <YardBayGateConfigModals state={state} operations={operations} />
    </>
  );
};
