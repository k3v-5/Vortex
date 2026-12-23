import React from 'react';
import { VortexDataTable, type VortexDataTableColumn } from '../../components/vortex';
import type { CustomerFreightOrderDto } from '../../types/modular-engine';

interface FreightOrderInvoicingTabProps {
  pendingInvoicingOrders: CustomerFreightOrderDto[];
  columns: VortexDataTableColumn<CustomerFreightOrderDto>[];
}

export const FreightOrderInvoicingTab: React.FC<FreightOrderInvoicingTabProps> = ({
  pendingInvoicingOrders,
  columns,
}) => {
  return (
    <div className="space-y-4">
      <div className="p-4 bg-[color:var(--vtx-semanticCryoBg)] border border-[color:var(--vtx-semanticCryoBorder)] rounded-lg flex items-center justify-between">
        <div>
          <h3 className="text-sm font-bold text-[color:var(--vtx-semanticCryoText)]">
            Auditoría de Entregas & Pedidos por Facturar CFDI 4.0
          </h3>
          <p className="text-xs text-[color:var(--vtx-semanticCryoText)] mt-0.5">
            Viajes entregados a satisfacción del cliente con evidencia física recibida, listos para timbrado fiscal con Carta Porte 3.1.
          </p>
        </div>
        <span className="text-xl font-extrabold text-[color:var(--vtx-semanticCryoText)]">
          {pendingInvoicingOrders.length}
        </span>
      </div>

      <VortexDataTable
        columns={columns}
        data={pendingInvoicingOrders}
        emptyMessage="No hay pedidos entregados pendientes de facturar en este momento."
      />
    </div>
  );
};
