import React from 'react';
import type { FreightCommercialState } from './useFreightCommercialState';
import type { useFreightCommercialOperations } from './useFreightCommercialOperations';
import { FreightCommercialDepositModal } from './FreightCommercialDepositModal';
import { FreightCommercialRefundModal } from './FreightCommercialRefundModal';
import { FreightCommercialCreditNoteModal } from './FreightCommercialCreditNoteModal';
import { FreightCommercialPaymentAppModal } from './FreightCommercialPaymentAppModal';

interface FreightCommercialModalsProps {
  state: FreightCommercialState;
  operations: ReturnType<typeof useFreightCommercialOperations>;
}

export const FreightCommercialModals: React.FC<FreightCommercialModalsProps> = ({ state, operations }) => {
  return (
    <>
      <FreightCommercialDepositModal state={state} operations={operations} />
      <FreightCommercialRefundModal state={state} operations={operations} />
      <FreightCommercialCreditNoteModal state={state} operations={operations} />
      <FreightCommercialPaymentAppModal state={state} operations={operations} />
    </>
  );
};
