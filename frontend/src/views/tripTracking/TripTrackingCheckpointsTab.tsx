import React from 'react';
import { MapPin } from 'lucide-react';
import { VortexButton, VortexEmptyState, useVortexI18n } from '../../components/vortex';
import { TripTrackingControlMasterDto } from '../../types/modular-engine';

export interface TripTrackingCheckpointsTabProps {
  trips: TripTrackingControlMasterDto[];
  onRecordArrival: (trip: TripTrackingControlMasterDto, checkpointId: number) => void;
  onUpdateOperationState?: (
    trip: TripTrackingControlMasterDto,
    checkpointId: number,
    state: 'CARGANDO' | 'DESCARGANDO' | 'COMPLETADO'
  ) => void;
}

export const TripTrackingCheckpointsTab: React.FC<TripTrackingCheckpointsTabProps> = ({
  trips,
  onRecordArrival,
  onUpdateOperationState,
}) => {
  const { t } = useVortexI18n();
  if (trips.length === 0) {
    return (
      <VortexEmptyState
        title={t('No hay checkpoints que mostrar')}
        description="No existen bitácoras activas registradas con checkpoints pendientes."
      />
    );
  }

  return (
    <div className="mt-6 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-4">
      <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-4 flex items-center gap-2">
        <MapPin className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
        Control de Checkpoints y Casetas por Viaje
      </h3>
      <div className="space-y-4">
        {trips.map((trip) => (
          <div key={trip.id} className="p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderStrong)]">
            <div className="flex items-center justify-between mb-2">
              <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)]">
                {trip.folio} - {trip.employeeFullName} ({trip.vehicleEconomicNumber})
              </span>
              <span className="text-xs text-[var(--vtx-textMuted)]">
                Punto actual:{' '}
                <strong className="text-[var(--vtx-textPrimary)]">{trip.currentCheckpointName || 'Origen'}</strong>
              </span>
            </div>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
              {trip.checkpoints.map((cp) => (
                <div
                  key={cp.id}
                  className="p-2.5 bg-[var(--vtx-bgElevated)] rounded border border-[var(--vtx-borderStrong)] text-xs flex flex-col justify-between"
                >
                  <div>
                    <div className="flex items-center justify-between">
                      <span className="font-bold text-[var(--vtx-textPrimary)]">
                        #{cp.sequenceOrder} {cp.name}
                      </span>
                      <span
                        className={`text-[10px] px-1.5 py-0.5 rounded ${
                          cp.status === 'Completado'
                            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                            : cp.status === 'Arribado'
                            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                            : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]'
                        }`}
                      >
                        {cp.status}
                      </span>
                    </div>
                    <p className="text-[11px] text-[var(--vtx-textMuted)] mt-1">
                      {cp.city}, {cp.state} - {cp.distanceKmFromOrigin} km
                    </p>
                    <p className="text-[11px] text-[var(--vtx-textMuted)]">
                      Plan: {new Date(cp.plannedArrivalUtc).toLocaleTimeString()}
                    </p>
                    {cp.actualArrivalUtc && (
                      <p className="text-[11px] text-[var(--vtx-semanticOkText)]">
                        Real: {new Date(cp.actualArrivalUtc).toLocaleTimeString()}
                      </p>
                    )}
                  </div>
                  {cp.status === 'Pendiente' && (
                    <div className="mt-2">
                      <VortexButton
                        size="xs"
                        variant="primary"
                        onClick={() => onRecordArrival(trip, cp.id)}
                      >
                        Marcar Arribo
                      </VortexButton>
                    </div>
                  )}
                  {(cp.status === 'Arribado' || cp.status === 'EnOperacion') && onUpdateOperationState && (
                    <div className="mt-2 flex flex-wrap gap-1.5">
                      <VortexButton size="xs" variant="secondary" onClick={() => onUpdateOperationState(trip, cp.id, 'CARGANDO')}>
                        Cargando
                      </VortexButton>
                      <VortexButton size="xs" variant="secondary" onClick={() => onUpdateOperationState(trip, cp.id, 'DESCARGANDO')}>
                        Descargando
                      </VortexButton>
                      <VortexButton size="xs" variant="success" onClick={() => onUpdateOperationState(trip, cp.id, 'COMPLETADO')}>
                        Completar
                      </VortexButton>
                    </div>
                  )}
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
