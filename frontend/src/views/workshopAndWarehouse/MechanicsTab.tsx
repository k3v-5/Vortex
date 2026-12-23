import React from 'react';
import { VortexBlockShell, VortexDataTable } from '../../components/vortex';
import type { MechanicLaborActionDto } from './types';
import { mechanicLaborColumns } from './workshopAndWarehouseColumns';

interface MechanicsTabProps {
  mechanicActions: MechanicLaborActionDto[];
  selectedWorkOrderId: number;
}

export const MechanicsTab: React.FC<MechanicsTabProps> = ({
  mechanicActions,
  selectedWorkOrderId,
}) => {
  const title = `Mano de Obra y Horas Hombre Invertidas ${
    selectedWorkOrderId > 0 ? `(Orden ID #${selectedWorkOrderId})` : ''
  }`;

  return (
    <VortexBlockShell title={title}>
      <VortexDataTable
        data={mechanicActions}
        columns={mechanicLaborColumns}
        emptyMessage="No se han registrado actividades mecánicas en esta orden de trabajo."
      />
    </VortexBlockShell>
  );
};
