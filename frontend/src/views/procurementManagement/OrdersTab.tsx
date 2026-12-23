import React from 'react';
import { Plus } from 'lucide-react';
import type { ProcurementOrderDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface OrdersTabProps {
  orders: ProcurementOrderDto[];
  columns: VortexDataTableColumn<ProcurementOrderDto>[];
  onOpenNewOrderModal: () => void;
}

export const OrdersTab: React.FC<OrdersTabProps> = ({
  orders,
  columns,
  onOpenNewOrderModal,
}) => {
  return (
    <div className="space-y-4">
      <div className="flex justify-between items-center">
        <h2 className="text-lg font-semibold text-[color:var(--vtx-textPrimary)] text-[var(--vtx-textPrimary)]">
          Gestión de Órdenes de Compra (OC)
        </h2>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={onOpenNewOrderModal}
        >
          <Plus className="w-4 h-4 mr-2" />
          Nueva Orden de Compra
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={orders}
        emptyText="No hay órdenes de compra registradas para esta empresa."
        rowKey="id"
      />
    </div>
  );
};
