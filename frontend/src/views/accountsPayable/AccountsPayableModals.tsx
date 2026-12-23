import React from 'react';
import { AccountsPayableState } from './useAccountsPayableState';
import { AccountsPayableOperations } from './useAccountsPayableOperations';
import { AccountsPayableInvoiceModal } from './AccountsPayableInvoiceModal';
import { AccountsPayableContraReciboModals } from './AccountsPayableContraReciboModals';
import { AccountsPayableScheduleModal } from './AccountsPayableScheduleModal';

export interface AccountsPayableModalsProps {
  state: AccountsPayableState;
  operations: AccountsPayableOperations;
}

export const AccountsPayableModals: React.FC<AccountsPayableModalsProps> = ({
  state,
  operations,
}) => {
  return (
    <>
      <AccountsPayableInvoiceModal state={state} operations={operations} />
      <AccountsPayableContraReciboModals state={state} operations={operations} />
      <AccountsPayableScheduleModal state={state} operations={operations} />
    </>
  );
};
