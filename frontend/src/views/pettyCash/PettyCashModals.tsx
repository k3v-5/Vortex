import React from 'react';
import { usePettyCashState } from './usePettyCashState';
import { usePettyCashOperations } from './usePettyCashOperations';
import { PettyCashFundModals } from './PettyCashFundModals';
import { PettyCashReplenishModals } from './PettyCashReplenishModals';
import { PettyCashAuditModals } from './PettyCashAuditModals';
import { PettyCashProofAndEvidenceModals } from './PettyCashProofAndEvidenceModals';

type PettyCashState = ReturnType<typeof usePettyCashState>;
type PettyCashOperations = ReturnType<typeof usePettyCashOperations>;

interface PettyCashModalsProps {
  state: PettyCashState;
  operations: PettyCashOperations;
}

export const PettyCashModals: React.FC<PettyCashModalsProps> = ({ state, operations }) => {
  return (
    <>
      <PettyCashFundModals state={state} operations={operations} />
      <PettyCashReplenishModals state={state} operations={operations} />
      <PettyCashAuditModals state={state} operations={operations} />
      <PettyCashProofAndEvidenceModals state={state} operations={operations} />
    </>
  );
};
