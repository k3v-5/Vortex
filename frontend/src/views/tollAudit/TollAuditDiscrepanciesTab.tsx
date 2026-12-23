import React from 'react';
import { VortexDataTable } from '../../components/vortex';
import { TollDiscrepancyAuditDto } from '../../types/modular-engine';
import { TollAuditState } from './useTollAuditState';
import { getDiscrepancyColumns } from './tollAuditColumns';

interface TollAuditDiscrepanciesTabProps {
  state: TollAuditState;
  onOpenResolveDiscrepancy: (d: TollDiscrepancyAuditDto) => void;
}

export const TollAuditDiscrepanciesTab: React.FC<TollAuditDiscrepanciesTabProps> = ({
  state,
  onOpenResolveDiscrepancy,
}) => {
  const { discrepancies } = state;

  const discrepancyColumns = React.useMemo(
    () => getDiscrepancyColumns(onOpenResolveDiscrepancy),
    [onOpenResolveDiscrepancy]
  );

  return (
    <div className="space-y-4">
      <div>
        <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">
          Discrepancias Detectadas por Cruces No Autorizados o Variación de Ejes
        </h3>
        <p className="text-xs text-[var(--vtx-textMuted)]">
          Resolución de cobros indebidos mediante nota de crédito de concesionaria, absorción o descuento a operador / permisionario.
        </p>
      </div>

      <VortexDataTable<TollDiscrepancyAuditDto>
        columns={discrepancyColumns}
        data={discrepancies}
        emptyText="Cero discrepancias activas pendientes de resolución."
      />
    </div>
  );
};
