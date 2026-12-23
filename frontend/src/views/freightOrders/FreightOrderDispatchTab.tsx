import React from 'react';
import { VortexDataTable, type VortexDataTableColumn } from '../../components/vortex';
import type { CustomerFreightOrderDto } from '../../types/modular-engine';

interface FreightOrderDispatchTabProps {
  pendingDispatchOrders: CustomerFreightOrderDto[];
  columns: VortexDataTableColumn<CustomerFreightOrderDto>[];
}

export const FreightOrderDispatchTab: React.FC<FreightOrderDispatchTabProps> = ({
  pendingDispatchOrders,
  columns,
}) => {
  return (
    <div className="space-y-4">
      <div className="p-4 bg-[color:var(--vtx-semanticCryoBg)] border border-[color:var(--vtx-semanticCryoBorder)] rounded-lg flex items-center justify-between">
        <div>
          <h3 className="text-sm font-bold text-[color:var(--vtx-semanticCryoText)]">
            Monitor de Patio & Despacho Operativo
          </h3>
          <p className="text-xs text-[color:var(--vtx-semanticCryoText)] mt-0.5">
            Pedidos con asignación de tractor y operador confirmada, listos para carga física y salida a carretera.
          </p>
        </div>
        <span className="text-xl font-extrabold text-[color:var(--vtx-semanticCryoText)]">
          {pendingDispatchOrders.length}
        </span>
      </div>

      <VortexDataTable
        columns={columns}
        data={pendingDispatchOrders}
        emptyMessage="No hay pedidos en despacho actualmente."
      />
    </div>
  );
};
