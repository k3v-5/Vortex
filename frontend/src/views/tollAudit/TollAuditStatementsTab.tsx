import React from 'react';
import {
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import { TollConcessionaireStatementDto } from '../../types/modular-engine';
import { TollAuditState } from './useTollAuditState';
import { getStatementColumns } from './tollAuditColumns';

interface TollAuditStatementsTabProps {
  state: TollAuditState;
  onOpenNewStatement: () => void;
  onOpenReconcileStatement: (s: TollConcessionaireStatementDto) => void;
}

export const TollAuditStatementsTab: React.FC<TollAuditStatementsTabProps> = ({
  state,
  onOpenNewStatement,
  onOpenReconcileStatement,
}) => {
  const { statements } = state;

  const statementColumns = React.useMemo(
    () => getStatementColumns(onOpenReconcileStatement),
    [onOpenReconcileStatement]
  );

  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <div>
          <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Estados de Cuenta de Concesionarias de Peaje</h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Conciliación contra CFDI SAT, validación de UUID y cuadre fiscal.
          </p>
        </div>
        <VortexButton
          variant="primary"
          onClick={onOpenNewStatement}
        >
          + Registrar Estado de Cuenta
        </VortexButton>
      </div>

      <VortexDataTable<TollConcessionaireStatementDto>
        columns={statementColumns}
        data={statements}
        emptyText="No hay estados de cuenta registrados."
      />
    </div>
  );
};
