import React from 'react';
import { Plus } from 'lucide-react';
import { TimeOffRequestDto } from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexEmptyState,
  VortexSpinner,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface TimeOffTabProps {
  loading: boolean;
  timeOffList: TimeOffRequestDto[];
  columns: VortexDataTableColumn<TimeOffRequestDto>[];
  onOpenModal: () => void;
}

export const TimeOffTab: React.FC<TimeOffTabProps> = ({
  loading,
  timeOffList,
  columns,
  onOpenModal
}) => (
  <div className="space-y-4">
    <div className="flex justify-between items-center">
      <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
        Permisos, Vacaciones y Licencias Laborales
      </h3>
      <VortexButton variant="primary" onClick={onOpenModal}>
        <Plus className="w-4 h-4 mr-2" /> Solicitar Permiso
      </VortexButton>
    </div>

    <VortexBlockShell title="Solicitudes de Time OFF Activas">
      {loading ? (
        <div className="p-8 flex justify-center"><VortexSpinner size="lg" /></div>
      ) : timeOffList.length === 0 ? (
        <VortexEmptyState title="Sin permisos" description="No hay solicitudes de Time OFF registradas." />
      ) : (
        <VortexDataTable columns={columns} data={timeOffList} rowKey="id" />
      )}
    </VortexBlockShell>

    <DynamicBrowserGrid browserKey="time-off-autoriza-grid" />
  </div>
);
