import React from 'react';
import { VortexBlockShell, VortexDataTable } from '../../components/vortex';
import type { WorkshopWorkOrderDto } from './types';
import { getWorkOrderColumns } from './workshopAndWarehouseColumns';

interface WorkOrdersTabProps {
  workOrders: WorkshopWorkOrderDto[];
  searchTerm: string;
  onSelectWorkOrder: (orderId: number) => void;
  onCompleteOrder: (order: WorkshopWorkOrderDto) => void;
}

export const WorkOrdersTab: React.FC<WorkOrdersTabProps> = ({
  workOrders,
  searchTerm,
  onSelectWorkOrder,
  onCompleteOrder,
}) => {
  const columns = React.useMemo(() => getWorkOrderColumns(onCompleteOrder), [onCompleteOrder]);

  const filteredOrders = React.useMemo(() => {
    const term = searchTerm.toLowerCase();
    return workOrders.filter(
      (o) =>
        o.workOrderNumber.toLowerCase().includes(term) ||
        o.unitCode.toLowerCase().includes(term) ||
        o.diagnosticNotes.toLowerCase().includes(term)
    );
  }, [workOrders, searchTerm]);

  return (
    <VortexBlockShell
      businessRulesKey="workshop"
      title="Tablero de Órdenes de Mantenimiento Mecánico de Flota"
    >
      <VortexDataTable
        data={filteredOrders}
        columns={columns}
        onRowClick={(o) => onSelectWorkOrder(o.id)}
        emptyMessage="No se han registrado órdenes de mantenimiento en el taller."
      />
    </VortexBlockShell>
  );
};
