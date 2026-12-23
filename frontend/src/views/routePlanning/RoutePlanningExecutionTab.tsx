import React from 'react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { RouteLegExecutionLogDto } from '../../types/modular-engine';

interface RoutePlanningExecutionTabProps {
  executionLogs: RouteLegExecutionLogDto[];
  columns: VortexDataTableColumn<RouteLegExecutionLogDto>[];
  onNewExecution: () => void;
}

export const RoutePlanningExecutionTab: React.FC<RoutePlanningExecutionTabProps> = ({
  executionLogs,
  columns,
  onNewExecution,
}) => {
  return (
    <div className="mt-6 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden">
      <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex justify-between items-center bg-[var(--vtx-bgElevated)]">
        <div>
          <h2 className="font-semibold text-[var(--vtx-textPrimary)]">Bitácora de Ejecución de Tramos en Vivo</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Monitoreo de kilómetros reales vs estándar, rendimiento y detección automática de desvíos
          </p>
        </div>
        <VortexButton
          variant="primary"
          onClick={onNewExecution}
        >
          + Registrar Ejecución de Tramo
        </VortexButton>
      </div>

      <VortexDataTable
        data={executionLogs}
        columns={columns}
        emptyMessage="No hay registros de ejecución de tramo almacenados."
      />
    </div>
  );
};
