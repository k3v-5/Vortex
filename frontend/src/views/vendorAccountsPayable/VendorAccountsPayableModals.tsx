import React from 'react';
import type { VortexThemeTokens } from '../../components/vortex';
import type { VendorAccountsPayableState } from './useVendorAccountsPayableState';
import type { VendorAccountsPayableOperations } from './useVendorAccountsPayableOperations';
import { VendorAccountsPayableFormModals } from './VendorAccountsPayableFormModals';
import { VendorAccountsPayableActionModals } from './VendorAccountsPayableActionModals';

interface VendorAccountsPayableModalsProps {
  state: VendorAccountsPayableState;
  operations: VendorAccountsPayableOperations;
  tokens: VortexThemeTokens;
}

export const VendorAccountsPayableModals: React.FC<VendorAccountsPayableModalsProps> = ({
  state,
  operations,
  tokens,
}) => (
  <>
    <VendorAccountsPayableFormModals
      state={state}
      operations={operations}
      tokens={tokens}
    />
    <VendorAccountsPayableActionModals
      state={state}
      operations={operations}
      tokens={tokens}
    />
  </>
);
