import React from 'react';
import { Radio, PlusCircle } from 'lucide-react';
import { VortexModal, VortexButton, useVortexI18n } from '../../components/vortex';
import {
  TripTrackingControlMasterDto,
  TripTrackingIncidentLogDto,
} from '../../types/modular-engine';

export interface TripTrackingDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedTrip: TripTrackingControlMasterDto | null;
  onRecordArrival: (checkpointId: number) => void;
  onOpenAddIncident: (trip: TripTrackingControlMasterDto) => void;
  onOpenResolveIncident: (trip: TripTrackingControlMasterDto, inc: TripTrackingIncidentLogDto) => void;
}

export const TripTrackingDetailModal: React.FC<TripTrackingDetailModalProps> = ({
  isOpen,
  onClose,
  selectedTrip,
  onRecordArrival,
  onOpenAddIncident,
  onOpenResolveIncident,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedTrip) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={
        <div className="flex items-center gap-2">
          <Radio className="w-5 h-5 text-[var(--vtx-semanticCryoText)] animate-pulse" />
          <span>Bitácora de Monitoreo: {selectedTrip.folio}</span>
        </div>
      }
      subtitle={`Orden de Asignación: ${selectedTrip.assignmentOrderFolio}`}
      maxWidthClass="max-w-4xl"
    >
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-4">
        <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
          <h4 className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider mb-2">
            Datos de Viaje
          </h4>
          <div className="space-y-1.5 text-xs">
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">{t('Operador:')}</span>
              <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedTrip.employeeFullName}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Tracto / Remolque:</span>
              <span className="font-mono text-[var(--vtx-textPrimary)]">
                {selectedTrip.vehicleEconomicNumber} / {selectedTrip.trailerEconomicNumber || 'N/A'}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">{t('Ruta:')}</span>
              <span className="text-[var(--vtx-textPrimary)]">
                {selectedTrip.originCity} → {selectedTrip.destinationCity}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Distancia Total:</span>
              <span className="font-mono text-[var(--vtx-textPrimary)]">{selectedTrip.totalDistanceKm} km</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Recorrido:</span>
              <span className="font-mono text-[var(--vtx-semanticCryoText)]">{selectedTrip.coveredDistanceKm} km</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Restante:</span>
              <span className="font-mono text-[var(--vtx-semanticWarnText)]">{selectedTrip.remainingDistanceKm} km</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">{t('Estatus:')}</span>
              <span className="font-bold text-[var(--vtx-semanticCryoText)]">{selectedTrip.status}</span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Demora Acumulada:</span>
              <span className="font-bold text-[var(--vtx-semanticWarnText)]">{selectedTrip.delayMinutes} min</span>
            </div>
            {selectedTrip.digitalSealSha256 && (
              <div className="pt-2 border-t border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)] block text-[10px]">
                  Folio de Control de Cierre:
                </span>
                <span className="font-mono text-[10px] text-[var(--vtx-semanticOkText)] break-all">
                  {selectedTrip.digitalSealSha256}
                </span>
              </div>
            )}
          </div>
        </div>

        <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
          <h4 className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider mb-2">
            Última Telemetría GPS Satelital
          </h4>
          <div className="space-y-1.5 text-xs">
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Ubicación GPS:</span>
              <span className="font-mono text-[var(--vtx-textPrimary)]">
                {selectedTrip.lastLatitude}, {selectedTrip.lastLongitude}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">{t('Descripción:')}</span>
              <span className="text-[var(--vtx-textPrimary)] truncate">
                {selectedTrip.lastLocationDescription || 'Sin datos'}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Velocidad:</span>
              <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                {selectedTrip.lastSpeedKph} km/h
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Nivel Combustible:</span>
              <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                {selectedTrip.lastFuelLevelPercentage}%
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Nivel de Riesgo:</span>
              <span className="font-bold text-[var(--vtx-semanticWarnText)]">
                
                {t('Nivel')} {selectedTrip.securityRiskLevel}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Alerta de Pánico:</span>
              <span
                className={
                  selectedTrip.panicAlertActive ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-semanticOkText)]'
                }
              >
                {selectedTrip.panicAlertActive ? 'ACTIVA' : 'Normal'}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Desvío de Ruta:</span>
              <span
                className={
                  selectedTrip.routeDeviationDetected
                    ? 'text-[var(--vtx-semanticCritText)] font-bold'
                    : 'text-[var(--vtx-semanticOkText)]'
                }
              >
                {selectedTrip.routeDeviationDetected ? 'DETECTADO' : 'En Corredor'}
              </span>
            </div>
            <div className="flex justify-between">
              <span className="text-[var(--vtx-textMuted)]">Último Ping:</span>
              <span className="text-[var(--vtx-textMuted)]">
                {selectedTrip.lastPingUtc
                  ? new Date(selectedTrip.lastPingUtc).toLocaleString()
                  : 'N/A'}
              </span>
            </div>
          </div>
        </div>
      </div>

      <div className="mt-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <h4 className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider mb-3">
          Checkpoints y Casetas de Ruta
        </h4>
        <div className="space-y-2">
          {selectedTrip.checkpoints.map((cp) => (
            <div
              key={cp.id}
              className="p-2.5 bg-[var(--vtx-bgElevated)] rounded border border-[var(--vtx-borderStrong)] flex items-center justify-between text-xs"
            >
              <div>
                <span className="font-bold text-[var(--vtx-textPrimary)]">
                  #{cp.sequenceOrder} {cp.name}
                </span>
                <span className="text-[var(--vtx-textMuted)] ml-2">
                  ({cp.city}, {cp.state} - {cp.distanceKmFromOrigin} km)
                </span>
                <div className="text-[11px] text-[var(--vtx-textMuted)] mt-0.5">
                  Plan: {new Date(cp.plannedArrivalUtc).toLocaleTimeString()} | Real:{' '}
                  {cp.actualArrivalUtc
                    ? new Date(cp.actualArrivalUtc).toLocaleTimeString()
                    : 'Pendiente'}
                </div>
              </div>
              <div className="flex items-center gap-2">
                <span
                  className={`text-[10px] px-2 py-0.5 rounded font-semibold ${
                    cp.status === 'Completado'
                      ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      : cp.status === 'Arribado'
                      ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                      : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textMuted)]'
                  }`}
                >
                  {cp.status}
                </span>
                {cp.status === 'Pendiente' && (
                  <div className="mt-2">
                    <VortexButton
                      size="xs"
                      variant="primary"
                      onClick={() => onRecordArrival(cp.id)}
                    >
                      Arribar
                    </VortexButton>
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="mt-4 bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderStrong)]">
        <div className="flex items-center justify-between mb-3">
          <h4 className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider">
            Bitácora de Incidentes de este Viaje
          </h4>
          <VortexButton
            size="xs"
            variant="danger"
            onClick={() => onOpenAddIncident(selectedTrip)}
            icon={PlusCircle}
          >
            Agregar Alerta
          </VortexButton>
        </div>
        <div className="space-y-2">
          {selectedTrip.incidents.length === 0 ? (
            <p className="text-xs text-[var(--vtx-textMuted)] italic">
              No hay incidentes reportados en este viaje.
            </p>
          ) : (
            selectedTrip.incidents.map((inc) => (
              <div
                key={inc.id}
                className="p-2.5 bg-[var(--vtx-bgElevated)] rounded border border-[var(--vtx-borderStrong)] flex items-center justify-between text-xs"
              >
                <div>
                  <div className="flex items-center gap-2">
                    <span
                      className={`text-[9px] font-bold px-1.5 py-0.5 rounded ${
                        inc.severity === 'Critica'
                          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
                          : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                      }`}
                    >
                      {inc.severity}
                    </span>
                    <span className="font-bold text-[var(--vtx-textPrimary)]">{inc.incidentType}</span>
                    <span className="text-[var(--vtx-textMuted)] text-[10px]">
                      {new Date(inc.reportedAtUtc).toLocaleTimeString()}
                    </span>
                  </div>
                  <p className="text-[var(--vtx-textSecondary)] mt-1">{inc.description}</p>
                </div>
                {!inc.isResolved && (
                  <VortexButton
                    size="xs"
                    variant="success"
                    onClick={() => onOpenResolveIncident(selectedTrip, inc)}
                  >
                    
                    {t('Resolver')}
                  </VortexButton>
                )}
              </div>
            ))
          )}
        </div>
      </div>
    </VortexModal>
  );
};
