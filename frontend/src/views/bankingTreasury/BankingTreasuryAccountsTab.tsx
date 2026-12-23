import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { CompanyBankAccount } from '../../types/modular-engine';
import { createAccountColumns } from './bankingTreasuryColumns';

interface BankingTreasuryAccountsTabProps {
  accounts: CompanyBankAccount[];
}

export const BankingTreasuryAccountsTab: React.FC<BankingTreasuryAccountsTabProps> = ({ accounts }) => {
  const columns = React.useMemo(() => createAccountColumns(), []);

  return (
    <VortexDataTable
      columns={columns}
      data={accounts}
      emptyMessage="No se encontraron cuentas bancarias registradas."
    />
  );
};
