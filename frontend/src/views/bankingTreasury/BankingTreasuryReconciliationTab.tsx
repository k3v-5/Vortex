import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { BankConciliationAuditRecord } from '../../types/modular-engine';
import { createConciliationColumns } from './bankingTreasuryColumns';

interface BankingTreasuryReconciliationTabProps {
  conciliations: BankConciliationAuditRecord[];
}

export const BankingTreasuryReconciliationTab: React.FC<BankingTreasuryReconciliationTabProps> = ({ conciliations }) => {
  const columns = React.useMemo(() => createConciliationColumns(), []);

  return (
    <div className="space-y-6">
      <div>
        <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] uppercase tracking-wider mb-3">
          Historial de Cierres de Conciliación con Sello Digital
        </h4>
        <VortexDataTable
          columns={columns}
          data={conciliations}
          emptyMessage="No se han cerrado conciliaciones para este periodo. Importe un extracto o ejecute la auto-conciliación."
        />
      </div>
    </div>
  );
};
