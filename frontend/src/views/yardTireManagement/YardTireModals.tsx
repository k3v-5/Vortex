import React from 'react';
import { useYardTireState } from './useYardTireState';
import { useYardTireOperations } from './useYardTireOperations';
import { YardTireInventoryModals } from './YardTireInventoryModals';
import { YardTireMountingModals } from './YardTireMountingModals';
import { YardTireInspectionModals } from './YardTireInspectionModals';
import { YardTireRetreadModals } from './YardTireRetreadModals';

type YardTireState = ReturnType<typeof useYardTireState>;
type YardTireOps = ReturnType<typeof useYardTireOperations>;

interface YardTireModalsProps {
  state: YardTireState;
  ops: YardTireOps;
}

export const YardTireModals: React.FC<YardTireModalsProps> = ({ state, ops }) => {
  return (
    <>
      <YardTireInventoryModals
        state={state}
        handleCreateTire={ops.handleCreateTire}
      />
      <YardTireMountingModals
        state={state}
        handleMountTire={ops.handleMountTire}
        handleDismountTire={ops.handleDismountTire}
      />
      <YardTireInspectionModals
        state={state}
        handleRecordInspection={ops.handleRecordInspection}
        handleProcessRotation={ops.handleProcessRotation}
      />
      <YardTireRetreadModals
        state={state}
        handleCreateRetreadShipment={ops.handleCreateRetreadShipment}
        handleReceiveRetreadOrder={ops.handleReceiveRetreadOrder}
        handleRecordScrap={ops.handleRecordScrap}
      />
    </>
  );
};
