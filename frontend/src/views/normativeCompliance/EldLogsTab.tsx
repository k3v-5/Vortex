import React from 'react';
import { Plus } from 'lucide-react';
import type { DriverElectronicLogRecordDto } from './types';
import {
  VortexButton,
  VortexDataTable,
  type VortexDataTableColumn,
} from '../../components/vortex';

interface EldLogsTabProps {
  eldLogs: DriverElectronicLogRecordDto[];
  columns: VortexDataTableColumn<DriverElectronicLogRecordDto>[];
  onOpenNewEldModal: () => void;
}

export const EldLogsTab: React.FC<EldLogsTabProps> = ({
  eldLogs,
  columns,
  onOpenNewEldModal,
}) => {
  return (
    <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm p-5 space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bitácora Electrónica de Horas de Servicio del Conductor (Horas de Servicio / ELD)</h2>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Control de fatiga: Máximo 5h conducción continua con pausa obligatoria de 30 min &bull; Descanso mínimo de 8h/10h
          </p>
        </div>
        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenNewEldModal}
        >
          Registrar Evento ELD
        </VortexButton>
      </div>

      <VortexDataTable
        data={eldLogs}
        columns={columns}
        emptyMessage="No hay eventos de bitácora electrónica registrados."
      />
    </div>
  );
};
