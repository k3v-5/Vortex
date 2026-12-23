import React from 'react';
import { ThirdPartyCarrierState } from './useThirdPartyCarrierState';
import { ThirdPartyCarrierOperations } from './useThirdPartyCarrierOperations';
import { ThirdPartyCarrierFormModals } from './ThirdPartyCarrierFormModals';
import { ThirdPartyCarrierTripModals } from './ThirdPartyCarrierTripModals';
import { ThirdPartyCarrierSettlementModals } from './ThirdPartyCarrierSettlementModals';

export interface ThirdPartyCarrierModalsProps {
  state: ThirdPartyCarrierState;
  operations: ThirdPartyCarrierOperations;
}

export const ThirdPartyCarrierModals: React.FC<ThirdPartyCarrierModalsProps> = ({
  state,
  operations,
}) => {
  return (
    <>
      <ThirdPartyCarrierFormModals state={state} operations={operations} />
      <ThirdPartyCarrierTripModals state={state} operations={operations} />
      <ThirdPartyCarrierSettlementModals state={state} operations={operations} />
    </>
  );
};
