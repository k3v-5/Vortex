import React from 'react';
import { TrailerInterchangeState } from './useTrailerInterchangeState';
import { TrailerInterchangeRecordModals } from './TrailerInterchangeRecordModals';
import { TrailerInterchangeDamageModals } from './TrailerInterchangeDamageModals';
import { TrailerInterchangeYardModals } from './TrailerInterchangeYardModals';
import { TrailerInterchangeLineAndTractorModals } from './TrailerInterchangeLineAndTractorModals';

interface TrailerInterchangeModalsProps {
  state: TrailerInterchangeState;
  onCreateInterchange: (e: React.FormEvent) => void;
  onCloseInterchange: (e: React.FormEvent) => void;
  onAddDamage: (e: React.FormEvent) => void;
  onRegisterMovement: (e: React.FormEvent) => void;
  onCreateLine: (e: React.FormEvent) => void;
  onRegisterTractor: (e: React.FormEvent) => void;
  formatCurrency: (amount: number) => string;
}

export const TrailerInterchangeModals: React.FC<TrailerInterchangeModalsProps> = ({
  state,
  onCreateInterchange,
  onCloseInterchange,
  onAddDamage,
  onRegisterMovement,
  onCreateLine,
  onRegisterTractor,
  formatCurrency
}) => {
  return (
    <>
      <TrailerInterchangeRecordModals
        state={state}
        onCreateInterchange={onCreateInterchange}
        onCloseInterchange={onCloseInterchange}
        formatCurrency={formatCurrency}
      />
      <TrailerInterchangeDamageModals
        state={state}
        onAddDamage={onAddDamage}
      />
      <TrailerInterchangeYardModals
        state={state}
        onRegisterMovement={onRegisterMovement}
        formatCurrency={formatCurrency}
      />
      <TrailerInterchangeLineAndTractorModals
        state={state}
        onCreateLine={onCreateLine}
        onRegisterTractor={onRegisterTractor}
      />
    </>
  );
};
