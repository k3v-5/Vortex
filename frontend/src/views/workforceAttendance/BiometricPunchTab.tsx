import React from 'react';
import { Fingerprint } from 'lucide-react';
import { BiometricAttendanceLogDto } from '../../types/modular-engine';
import {
  VortexButton,
  VortexBlockShell,
  VortexEmptyState,
  VortexSpinner,
  VortexDataTable,
  VortexDataTableColumn
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface BiometricPunchTabProps {
  loading: boolean;
  punchesList: BiometricAttendanceLogDto[];
  columns: VortexDataTableColumn<BiometricAttendanceLogDto>[];
  onOpenModal: () => void;
}

export const BiometricPunchTab: React.FC<BiometricPunchTabProps> = ({
  loading,
  punchesList,
  columns,
  onOpenModal
}) => (
  <div className="space-y-4">
    <div className="flex justify-between items-center">
      <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
        Bitácora de Checadas Biométricas y Asistencia
      </h3>
      <VortexButton variant="primary" onClick={onOpenModal}>
        <Fingerprint className="w-4 h-4 mr-2" /> Registrar Checada
      </VortexButton>
    </div>

    <VortexBlockShell title="Últimos Marcajes en Reloj Checador">
      {loading ? (
        <div className="p-8 flex justify-center"><VortexSpinner size="lg" /></div>
      ) : punchesList.length === 0 ? (
        <VortexEmptyState title="Sin checadas" description="No hay marcajes registrados hoy." />
      ) : (
        <VortexDataTable columns={columns} data={punchesList} rowKey="id" />
      )}
    </VortexBlockShell>

    <DynamicBrowserGrid browserKey="log-checadas-biometrico-grid" />
  </div>
);
