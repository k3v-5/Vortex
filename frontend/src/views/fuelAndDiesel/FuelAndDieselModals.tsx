import React from 'react';
import type { FuelAndDieselState } from './useFuelAndDieselState';
import type { FuelAndDieselOperations } from './useFuelAndDieselOperations';
import { FuelAndDieselVoucherModals } from './FuelAndDieselVoucherModals';
import { FuelAndDieselChargeModals } from './FuelAndDieselChargeModals';

interface FuelAndDieselModalsProps {
  state: FuelAndDieselState;
  ops: FuelAndDieselOperations;
}

export const FuelAndDieselModals: React.FC<FuelAndDieselModalsProps> = ({ state, ops }) => {
  return (
    <>
      <FuelAndDieselVoucherModals state={state} ops={ops} />
      <FuelAndDieselChargeModals state={state} ops={ops} />
    </>
  );
};

export * from './FuelAndDieselVoucherModals';
export * from './FuelAndDieselChargeModals';
