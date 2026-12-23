import React from 'react';
import { VortexDataTable, VortexDataTableColumn } from '../../components/vortex';
import { TollDisputeClaimDto } from '../../types/modular-engine';

interface TollBoothsAndTagsDisputesTabProps {
  disputes: TollDisputeClaimDto[];
  columns: VortexDataTableColumn<TollDisputeClaimDto>[];
}

export const TollBoothsAndTagsDisputesTab: React.FC<TollBoothsAndTagsDisputesTabProps> = ({
  disputes,
  columns,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bitácora de Reclamaciones por Cobros Indebidos</h2>
      </div>

      <VortexDataTable<TollDisputeClaimDto>
        columns={columns}
        data={disputes}
        emptyText="No hay reclamaciones de caseta registradas."
      />
    </div>
  );
};
