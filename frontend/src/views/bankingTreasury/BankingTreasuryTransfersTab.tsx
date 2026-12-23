import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { BankInternalTransfer } from '../../types/modular-engine';
import { createTransferColumns } from './bankingTreasuryColumns';

interface BankingTreasuryTransfersTabProps {
  transfers: BankInternalTransfer[];
}

export const BankingTreasuryTransfersTab: React.FC<BankingTreasuryTransfersTabProps> = ({ transfers }) => {
  const columns = React.useMemo(() => createTransferColumns(), []);

  return (
    <VortexDataTable
      columns={columns}
      data={transfers}
      emptyMessage="No se han registrado traspasos entre cuentas bancarias."
    />
  );
};
