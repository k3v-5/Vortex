import React from 'react';
import { Plus } from 'lucide-react';
import type { VehicleWeightAndDimensionAuditDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface WeightsTabProps {
  weightAudits: VehicleWeightAndDimensionAuditDto[];
  columns: VortexDataTableColumn<VehicleWeightAndDimensionAuditDto>[];
  onOpenNewWeightModal: () => void;
}

export const WeightsTab: React.FC<WeightsTabProps> = ({
  weightAudits,
  columns,
  onOpenNewWeightModal,
}) => {
  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-5 space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Auditoría de Báscula y Dimensiones NOM-012-SCT-2-2017</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Límites PBVM por tipo de camino (ET/A/B/C) y configuraciones C2, C3, T3-S2, T3-S2-R4 (Full)
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenNewWeightModal}
        >
          Auditoría de Báscula
        </VortexButton>
      </div>

      <VortexDataTable
        data={weightAudits}
        columns={columns}
        emptyMessage="No hay registros de auditoría de pesos y dimensiones."
      />
    </div>
  );
};
