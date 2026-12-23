import React from 'react';
import {
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { RouteLegDto } from '../../types/modular-engine';

interface RoutePlanningLegsTabProps {
  legs: RouteLegDto[];
  columns: VortexDataTableColumn<RouteLegDto>[];
  onNewLeg: () => void;
}

export const RoutePlanningLegsTab: React.FC<RoutePlanningLegsTabProps> = ({
  legs,
  columns,
  onNewLeg,
}) => {
  return (
    <div className="mt-6 bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden">
      <div className="p-4 border-b border-[var(--vtx-borderDefault)] flex justify-between items-center bg-[var(--vtx-bgElevated)]">
        <div>
          <h2 className="font-semibold text-[var(--vtx-textPrimary)]">Catálogo Canónico de Tramos Carreteros & Urbanos</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Módulos elementales reutilizables para composición de itinerarios
          </p>
        </div>
        <VortexButton onClick={onNewLeg}>
          + Nuevo Tramo Carretero
        </VortexButton>
      </div>

      <VortexDataTable
        data={legs}
        columns={columns}
        emptyMessage="No hay tramos registrados."
      />
    </div>
  );
};
