import React from 'react';
import { TireLifecycleInventoryAndMountModals } from './TireLifecycleInventoryAndMountModals';
import { TireLifecycleInspectionAndScrapModals } from './TireLifecycleInspectionAndScrapModals';
import { TireLifecycleRetreadModals } from './TireLifecycleRetreadModals';
import type { useTireLifecycleAndRetreadState } from './useTireLifecycleAndRetreadState';
import type { useTireLifecycleAndRetreadOperations } from './useTireLifecycleAndRetreadOperations';

interface TireLifecycleAndRetreadModalsProps {
  state: ReturnType<typeof useTireLifecycleAndRetreadState>;
  operations: ReturnType<typeof useTireLifecycleAndRetreadOperations>;
}

export const TireLifecycleAndRetreadModals: React.FC<TireLifecycleAndRetreadModalsProps> = ({
  state,
  operations
}) => {
  return (
    <>
      <TireLifecycleInventoryAndMountModals state={state} operations={operations} />
      <TireLifecycleInspectionAndScrapModals state={state} operations={operations} />
      <TireLifecycleRetreadModals state={state} operations={operations} />
    </>
  );
};
