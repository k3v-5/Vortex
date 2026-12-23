import React from 'react';
import { PlusCircle, Flame } from 'lucide-react';
import {
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
  VortexStatusBadge,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TripTrackingLogEntryDto } from '../../types/modular-engine';

interface TrafficControlTrackingLogsTabProps {
  trackingLogs: TripTrackingLogEntryDto[];
  onOpenLogModal: () => void;
}

export const TrafficControlTrackingLogsTab: React.FC<TrafficControlTrackingLogsTabProps> = ({
  trackingLogs,
  onOpenLogModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Bitácora Cronológica de Eventos y Puntos de Control')}
      subtitle="Registro defensivo de checkpoints, combustible, odómetro y telemetría por viaje."
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenLogModal}
          icon={PlusCircle}
        >
          Registrar Evento
        </VortexButton>
      }
    >
      {trackingLogs.length === 0 ? (
        <VortexEmptyState
          title={t('No hay eventos en la bitácora')}
          description="Comienza registrando checkpoints, paradas intermedias o lecturas telemáticas."
        />
      ) : (
        <VortexDataTable<TripTrackingLogEntryDto>
          data={trackingLogs}
          keyExtractor={(log) => String(log.id)}
          columns={[
            {
              header: 'Fecha / Hora',
              key: 'eventTimestampUtc',
              render: (log) => (
                <span className="text-xs text-[var(--vtx-textSecondary)]">
                  {new Date(log.eventTimestampUtc).toLocaleString()}
                </span>
              ),
            },
            {
              header: 'Viaje / Tractor',
              key: 'tripFolio',
              render: (log) => (
                <div>
                  <span className="font-semibold text-[var(--vtx-textPrimary)] block">{log.tripFolio}</span>
                  <span className="text-xs text-[var(--vtx-textSecondary)]">{t('Unidad:')} {log.unitCode}</span>
                </div>
              ),
            },
            {
              header: 'Punto de Control',
              key: 'checkpointName',
              render: (log) => (
                <span className="text-[var(--vtx-textPrimary)] font-medium">
                  {log.checkpointName}
                </span>
              ),
            },
            {
              header: 'Tipo Evento',
              key: 'eventType',
              render: (log) => (
                <span className="inline-block px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgSurface)] text-[var(--vtx-textPrimary)] border border-[var(--vtx-borderDefault)] font-mono">
                  {log.eventType}
                </span>
              ),
            },
            {
              header: 'Odómetro',
              key: 'odometerKm',
              render: (log) => (
                <span className="text-xs font-mono">{log.odometerKm.toLocaleString()} KM</span>
              ),
            },
            {
              header: 'Velocidad',
              key: 'speedKmh',
              render: (log) => (
                <span className="text-xs font-mono">{log.speedKmh} KM/H</span>
              ),
            },
            {
              header: 'Combustible',
              key: 'fuelLevelPercent',
              render: (log) => (
                <div className="flex items-center gap-1.5 text-xs">
                  <Flame className="w-3.5 h-3.5 text-[var(--vtx-semanticWarnText)]" />
                  <span>{log.fuelLevelPercent}%</span>
                </div>
              ),
            },
            {
              header: 'Severidad',
              key: 'severityLevel',
              render: (log) => (
                <VortexStatusBadge
                  status={log.severityLevel}
                  labelOverride={log.severityLevel}
                />
              ),
            },
            {
              header: 'Observaciones',
              key: 'comments',
              render: (log) => (
                <span className="text-xs text-[var(--vtx-textSecondary)] max-w-sm truncate block">
                  {log.comments || '-'}
                </span>
              ),
            },
          ]}
        />
      )}
    </VortexBlockShell>
  );
};
