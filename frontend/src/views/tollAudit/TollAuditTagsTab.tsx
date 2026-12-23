import React from 'react';
import {
  VortexButton,
  VortexDataTable,
} from '../../components/vortex';
import {
  TollTagDto,
  VehicleTagAssignmentDto,
} from '../../types/modular-engine';
import { TollAuditState } from './useTollAuditState';
import {
  getTagColumns,
  getAssignmentColumns,
} from './tollAuditColumns';

interface TollAuditTagsTabProps {
  state: TollAuditState;
  onOpenRegisterTag: () => void;
  onOpenAssignTag: () => void;
}

export const TollAuditTagsTab: React.FC<TollAuditTagsTabProps> = ({
  state,
  onOpenRegisterTag,
  onOpenAssignTag,
}) => {
  const { tags, assignments } = state;

  const tagColumns = React.useMemo(() => getTagColumns(), []);
  const assignmentColumns = React.useMemo(() => getAssignmentColumns(), []);

  return (
    <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
      <div className="border border-[var(--vtx-borderDefault)] rounded-xl p-4 space-y-4">
        <div className="flex justify-between items-center">
          <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Dispositivos TAG de Telepeaje</h4>
          <VortexButton
            size="sm"
            variant="primary"
            onClick={onOpenRegisterTag}
          >
            + Registrar TAG
          </VortexButton>
        </div>
        <VortexDataTable<TollTagDto>
          columns={tagColumns}
          data={tags}
          emptyText="No hay TAGs registrados."
        />
      </div>

      <div className="border border-[var(--vtx-borderDefault)] rounded-xl p-4 space-y-4">
        <div className="flex justify-between items-center">
          <h4 className="font-bold text-[var(--vtx-textPrimary)] text-sm">Asignaciones Activas Unidad &harr; TAG</h4>
          <VortexButton
            size="sm"
            variant="primary"
            onClick={onOpenAssignTag}
          >
            + Asignar a Vehículo
          </VortexButton>
        </div>
        <VortexDataTable<VehicleTagAssignmentDto>
          columns={assignmentColumns}
          data={assignments}
          emptyText="No hay asignaciones registradas."
        />
      </div>
    </div>
  );
};
