import React from 'react';
import { Truck, MapPin, AlertTriangle, Eye, Radio, CheckCircle2 } from 'lucide-react';
import { VortexButton, VortexEmptyState, useVortexI18n } from '../../components/vortex';
import { TripTrackingControlMasterDto } from '../../types/modular-engine';

export interface TripTrackingTowerTabProps {
  trips: TripTrackingControlMasterDto[];
  onOpenDetail: (trip: TripTrackingControlMasterDto) => void;
  onOpenIncident: (trip: TripTrackingControlMasterDto) => void;
  onOpenPing: (trip: TripTrackingControlMasterDto) => void;
  onOpenClose: (trip: TripTrackingControlMasterDto) => void;
}

export const TripTrackingTowerTab: React.FC<TripTrackingTowerTabProps> = ({
  trips,
  onOpenDetail,
  onOpenIncident,
  onOpenPing,
  onOpenClose,
}) => {
  const { t } = useVortexI18n();
  if (trips.length === 0) {
    return (
      <VortexEmptyState
        title="No hay viajes activos en monitoreo"
        description="Actualmente no existen bitácoras de viaje activas que coincidan con los filtros seleccionados."
      />
    );
  }

  return (
    <div className="mt-6 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      {trips.map((trip) => {
        const isCritical =
          trip.panicAlertActive || trip.status === 'AlertaCritica' || trip.securityRiskLevel >= 3;
        const isDelayed = trip.delayMinutes > 0;
        const progress =
          trip.totalDistanceKm > 0
            ? Math.min(100, Math.round((trip.coveredDistanceKm / trip.totalDistanceKm) * 100))
            : 0;

        return (
          <div
            key={trip.id}
            className={`bg-[var(--vtx-bgElevated)] rounded-xl border p-4 transition-all hover:border-[var(--vtx-semanticCryoBorder)] ${
              isCritical
                ? 'border-[var(--vtx-semanticCritBorder)] bg-[var(--vtx-semanticCritBg)] shadow-lg'
                : isDelayed
                ? 'border-[var(--vtx-semanticWarnBorder)] bg-[var(--vtx-semanticWarnBg)]'
                : 'border-[var(--vtx-borderStrong)]'
            }`}
          >
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)]">{trip.folio}</span>
                <span className="text-[10px] text-[var(--vtx-textMuted)] font-mono">({trip.assignmentOrderFolio})</span>
              </div>
              <span
                className={`text-[10px] font-semibold px-2 py-0.5 rounded-full ${
                  trip.status === 'EnTransito'
                    ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]'
                    : trip.status === 'AlertaCritica'
                    ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] animate-pulse'
                    : trip.status === 'Concluido'
                    ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                    : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
                }`}
              >
                {trip.status}
              </span>
            </div>

            <div className="mt-3 flex items-start gap-3">
              <div className="p-2 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderStrong)] text-[var(--vtx-textSecondary)]">
                <Truck className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              </div>
              <div className="flex-1 min-w-0">
                <p className="text-xs font-semibold text-[var(--vtx-textPrimary)] truncate">{trip.employeeFullName}</p>
                <p className="text-[11px] text-[var(--vtx-textMuted)]">
                  Tracto: <span className="text-[var(--vtx-textPrimary)] font-mono font-bold">{trip.vehicleEconomicNumber}</span> | Rem:{' '}
                  <span className="text-[var(--vtx-textPrimary)] font-mono">{trip.trailerEconomicNumber || 'N/A'}</span>
                </p>
                <p className="text-[11px] text-[var(--vtx-textMuted)] truncate">
                  {trip.originCity} → <span className="text-[var(--vtx-textPrimary)] font-semibold">{trip.destinationCity}</span>
                </p>
              </div>
            </div>

            <div className="mt-3">
              <div className="flex justify-between text-[10px] text-[var(--vtx-textMuted)] mb-1">
                <span>
                  Avance: {trip.coveredDistanceKm} / {trip.totalDistanceKm} km
                </span>
                <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{progress}%</span>
              </div>
              <div className="w-full bg-[var(--vtx-bgSurface)] rounded-full h-1.5 overflow-hidden border border-[var(--vtx-borderStrong)]">
                <div
                  className={`h-full transition-all ${
                    isCritical ? 'bg-[var(--vtx-semanticCritText)]' : isDelayed ? 'bg-[var(--vtx-semanticWarnText)]' : 'bg-[var(--vtx-semanticCryoText)]'
                  }`}
                  style={{ width: `${progress}%` }}
                />
              </div>
            </div>

            <div className="mt-3 grid grid-cols-3 gap-2 bg-[var(--vtx-bgSurface)] p-2 rounded-lg border border-[var(--vtx-borderStrong)] text-[11px]">
              <div>
                <span className="text-[9px] text-[var(--vtx-textMuted)] block">Velocidad</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{trip.lastSpeedKph} km/h</span>
              </div>
              <div>
                <span className="text-[9px] text-[var(--vtx-textMuted)] block">{t('Combustible')}</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{trip.lastFuelLevelPercentage}%</span>
              </div>
              <div>
                <span className="text-[9px] text-[var(--vtx-textMuted)] block">Demora</span>
                <span className={`font-bold ${trip.delayMinutes > 0 ? 'text-[var(--vtx-semanticWarnText)]' : 'text-[var(--vtx-semanticOkText)]'}`}>
                  {trip.delayMinutes} min
                </span>
              </div>
            </div>

            <div className="mt-2 flex items-center gap-1.5 text-[11px] text-[var(--vtx-textSecondary)]">
              <MapPin className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)] flex-shrink-0" />
              <span className="truncate">
                {trip.lastLocationDescription || trip.currentCheckpointName || 'Sin reporte reciente'}
              </span>
            </div>

            {(trip.panicAlertActive || trip.routeDeviationDetected) && (
              <div className="mt-2 p-2 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded text-[11px] text-[var(--vtx-semanticCritText)] flex items-center gap-2">
                <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)] flex-shrink-0 animate-bounce" />
                <span>
                  {trip.panicAlertActive && '¡BOTÓN DE PÁNICO ENCENDIDO! '}
                  {trip.routeDeviationDetected && 'DESVÍO DE RUTA DETECTADO.'}
                </span>
              </div>
            )}

            <div className="mt-3 pt-3 border-t border-[var(--vtx-borderStrong)] flex items-center justify-between gap-2">
              <VortexButton
                size="xs"
                variant="secondary"
                onClick={() => onOpenDetail(trip)}
                icon={Eye}
              >
                
                {t('Ver Detalle')}
              </VortexButton>

              <VortexButton
                size="xs"
                variant="danger"
                onClick={() => onOpenIncident(trip)}
                title="Reportar Incidente"
                icon={AlertTriangle}
              />

              <VortexButton
                size="xs"
                variant="cryo"
                onClick={() => onOpenPing(trip)}
                title="Simular Ping GPS"
                icon={Radio}
              />

              {trip.status !== 'Concluido' && (
                <VortexButton
                  size="xs"
                  variant="success"
                  onClick={() => onOpenClose(trip)}
                  title={t('Cerrar Viaje')}
                  icon={CheckCircle2}
                />
              )}
            </div>
          </div>
        );
      })}
    </div>
  );
};
