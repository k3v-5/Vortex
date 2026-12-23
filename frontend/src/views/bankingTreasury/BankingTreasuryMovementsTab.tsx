import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { BankMovementSummary } from '../../types/modular-engine';
import { createMovementColumns } from './bankingTreasuryColumns';

interface BankingTreasuryMovementsTabProps {
  movements: BankMovementSummary[];
}

export const BankingTreasuryMovementsTab: React.FC<BankingTreasuryMovementsTabProps> = ({ movements }) => {
  const columns = React.useMemo(() => createMovementColumns(), []);

  return (
    <VortexDataTable
      columns={columns}
      data={movements}
      emptyMessage="No hay movimientos registrados para el filtro seleccionado."
    />
  );
};
