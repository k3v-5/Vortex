import React from 'react';
import { VortexDataTable, type VortexDataTableColumn } from '../../components/vortex';
import type { FreightOrderCloningLogDto } from '../../types/modular-engine';

interface FreightOrderCloningTabProps {
  cloningLogs: FreightOrderCloningLogDto[];
  columns: VortexDataTableColumn<FreightOrderCloningLogDto>[];
}

export const FreightOrderCloningTab: React.FC<FreightOrderCloningTabProps> = ({
  cloningLogs,
  columns,
}) => {
  return (
    <div className="space-y-4">
      <div className="p-4 bg-[color:var(--vtx-semanticCryoBg)] border border-[color:var(--vtx-semanticCryoBorder)] rounded-lg flex items-center justify-between">
        <div>
          <h3 className="text-sm font-bold text-[color:var(--vtx-semanticCryoText)]">
            Bitácora de Clonación Recurrente de Fletes
          </h3>
          <p className="text-xs text-[color:var(--vtx-semanticCryoText)] mt-0.5">
            Historial de replicación de pedidos de clientes recurrentes bajo convenios comerciales, duplicando origen, destino, mercancías y tarifas acordadas.
          </p>
        </div>
        <span className="text-xl font-extrabold text-[color:var(--vtx-semanticCryoText)]">
          {cloningLogs.length}
        </span>
      </div>

      <VortexDataTable
        columns={columns}
        data={cloningLogs}
        emptyMessage="No hay registros de clonación de pedidos para esta empresa."
      />
    </div>
  );
};
