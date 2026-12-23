import React from 'react';
import { Plus } from 'lucide-react';
import type { PhysicalMechanicalInspectionDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface InspectionsTabProps {
  inspections: PhysicalMechanicalInspectionDto[];
  columns: VortexDataTableColumn<PhysicalMechanicalInspectionDto>[];
  onOpenNewInspectionModal: () => void;
}

export const InspectionsTab: React.FC<InspectionsTabProps> = ({
  inspections,
  columns,
  onOpenNewInspectionModal,
}) => {
  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-5 space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Inspecciones Físico-Mecánicas y Dictámenes UVA</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Puntos de revisión: Frenos, Dirección, Suspensión, Llantas, Quinta Rueda, Luces y Seguridad Vial
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenNewInspectionModal}
        >
          Nueva Inspección
        </VortexButton>
      </div>

      <VortexDataTable
        data={inspections}
        columns={columns}
        emptyMessage="No se encontraron inspecciones físico-mecánicas registradas."
      />
    </div>
  );
};
