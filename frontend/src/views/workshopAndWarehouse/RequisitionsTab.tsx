import React from 'react';
import { VortexBlockShell, VortexDataTable } from '../../components/vortex';
import type { WorkOrderPartRequisitionDto } from './types';
import { getPartRequisitionColumns } from './workshopAndWarehouseColumns';

interface RequisitionsTabProps {
  partRequisitions: WorkOrderPartRequisitionDto[];
  selectedWorkOrderId: number;
  onDispatchPart: (requisition: WorkOrderPartRequisitionDto) => void;
}

export const RequisitionsTab: React.FC<RequisitionsTabProps> = ({
  partRequisitions,
  selectedWorkOrderId,
  onDispatchPart,
}) => {
  const columns = React.useMemo(() => getPartRequisitionColumns(onDispatchPart), [onDispatchPart]);

  const title = `Refacciones Requisitadas y Despachadas ${
    selectedWorkOrderId > 0 ? `(Orden ID #${selectedWorkOrderId})` : ''
  }`;

  return (
    <VortexBlockShell title={title}>
      <VortexDataTable
        data={partRequisitions}
        columns={columns}
        emptyMessage="No hay refacciones requisitadas para esta orden de trabajo."
      />
    </VortexBlockShell>
  );
};
