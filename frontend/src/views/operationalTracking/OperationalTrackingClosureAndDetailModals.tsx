import React from 'react';
import { AlertTriangle } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexModal,
  VortexSpinner,
  VortexInput,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  TripLogDetailDto,
  FinishRoutePayload,
  TruncateRoutePayload,
} from '../../types/modular-engine';

interface OperationalTrackingClosureAndDetailModalsProps {
  targetTripId: number | null;
  isFinishModalOpen: boolean;
  setIsFinishModalOpen: (open: boolean) => void;
  finishForm: FinishRoutePayload;
  setFinishForm: React.Dispatch<React.SetStateAction<FinishRoutePayload>>;
  onFinishRoute: (e: React.FormEvent) => void;
  isTruncateModalOpen: boolean;
  setIsTruncateModalOpen: (open: boolean) => void;
  truncateForm: TruncateRoutePayload;
  setTruncateForm: React.Dispatch<React.SetStateAction<TruncateRoutePayload>>;
  onTruncateRoute: (e: React.FormEvent) => void;
  isDetailModalOpen: boolean;
  setIsDetailModalOpen: (open: boolean) => void;
  loadingDetail: boolean;
  selectedTripDetail: TripLogDetailDto | null;
}

export const OperationalTrackingClosureAndDetailModals: React.FC<OperationalTrackingClosureAndDetailModalsProps> = ({
  targetTripId,
  isFinishModalOpen,
  setIsFinishModalOpen,
  finishForm,
  setFinishForm,
  onFinishRoute,
  isTruncateModalOpen,
  setIsTruncateModalOpen,
  truncateForm,
  setTruncateForm,
  onTruncateRoute,
  isDetailModalOpen,
  setIsDetailModalOpen,
  loadingDetail,
  selectedTripDetail,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isFinishModalOpen}
        onClose={() => setIsFinishModalOpen(false)}
        title={`Conclusión de Viaje / Fin de Ruta — Viaje #${targetTripId}`}
      >
        <form onSubmit={onFinishRoute} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Al concluir la ruta, se validará que el odómetro final sea estrictamente mayor al odómetro inicial y que no existan alarmas de frío sin atender.
          </p>

          <VortexInput
            label="Odómetro Final Confirmado (km) *"
            type="number"
            required
            value={String(finishForm.finalOdometerKm)}
            onChange={(val) => setFinishForm({ ...finishForm, finalOdometerKm: parseInt(val) || 0 })}
          />

          <VortexInput
            label="Usuario Auditor *"
            required
            value={finishForm.user}
            onChange={(val) => setFinishForm({ ...finishForm, user: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={() => setIsFinishModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Concluir Ruta
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isTruncateModalOpen}
        onClose={() => setIsTruncateModalOpen(false)}
        title={`Interrupción / Truncado de Ruta — Viaje #${targetTripId}`}
      >
        <form onSubmit={onTruncateRoute} className="space-y-4">
          <div className="p-3 rounded-lg bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] text-xs flex items-center gap-2">
            <AlertTriangle className="w-4 h-4 flex-shrink-0" />
            <span>Esta acción cancelará el trayecto activo registrando el motivo en auditoría.</span>
          </div>

          <VortexTextarea
            label="Causal / Motivo de Ruta Truncada *"
            required
            rows={3}
            value={truncateForm.reason}
            onChange={(val) => setTruncateForm({ ...truncateForm, reason: val })}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
            <VortexButton variant="ghost" onClick={() => setIsTruncateModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Confirmar Truncado
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isDetailModalOpen}
        onClose={() => setIsDetailModalOpen(false)}
        title={`Detalle Operativo — Bitácora #${selectedTripDetail?.trip.id ?? ''}`}
      >
        {loadingDetail || !selectedTripDetail ? (
          <div className="flex justify-center p-8">
            <VortexSpinner size="lg" />
          </div>
        ) : (
          <div className="space-y-4 max-h-[70vh] overflow-y-auto pr-1">
            <div className="p-3 rounded-xl bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] grid grid-cols-2 md:grid-cols-4 gap-3 text-xs">
              <div>
                <span className="text-[var(--vtx-textMuted)] block">{t('Unidad:')}</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedTripDetail.trip.unitEconomicNumber}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">{t('Operador:')}</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedTripDetail.trip.operatorName}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">{t('Estatus:')}</span>
                <VortexStatusBadge status={selectedTripDetail.trip.status} />
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)] block">Odómetro Actual:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">
                  {(selectedTripDetail.trip.currentOdometerKm ?? selectedTripDetail.trip.initialOdometerKm).toLocaleString()} km
                </span>
              </div>
            </div>

            <div>
              <h4 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-textMuted)] mb-2">
                Escalas y Puntos de Control ({selectedTripDetail.checkpoints.length})
              </h4>
              {selectedTripDetail.checkpoints.length === 0 ? (
                <div className="p-3 text-center text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] rounded-lg">
                  Sin escalas registradas aún.
                </div>
              ) : (
                <div className="space-y-2">
                  {selectedTripDetail.checkpoints.map((cp) => (
                    <div
                      key={cp.id}
                      className="p-2.5 rounded-lg border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] flex items-center justify-between text-xs"
                    >
                      <div>
                        <div className="font-semibold text-[var(--vtx-textPrimary)]">
                          #{cp.checkpointSequence} — {cp.locationName} ({cp.checkpointType})
                        </div>
                        <div className="text-[10px] text-[var(--vtx-textMuted)]">
                          {cp.actualArrivalUtc ? new Date(cp.actualArrivalUtc).toLocaleString() : 'Pendiente arribo'}
                          {cp.notes ? ` • ${cp.notes}` : ''}
                        </div>
                      </div>
                      <div className="text-right">
                        {cp.odometerAtCheckpointKm && (
                          <div className="font-mono text-[var(--vtx-textSecondary)]">
                            {cp.odometerAtCheckpointKm.toLocaleString()} km
                          </div>
                        )}
                        {cp.temperatureAtCheckpointCelsius !== undefined && (
                          <div className="text-[10px] text-[var(--vtx-semanticOkText)]">{cp.temperatureAtCheckpointCelsius}°C</div>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <div>
              <h4 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-textMuted)] mb-2">
                Observaciones y Novedades ({selectedTripDetail.observations.length})
              </h4>
              {selectedTripDetail.observations.length === 0 ? (
                <div className="p-3 text-center text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] rounded-lg">
                  Sin observaciones reportadas.
                </div>
              ) : (
                <div className="space-y-2">
                  {selectedTripDetail.observations.map((obs) => (
                    <div
                      key={obs.id}
                      className="p-2.5 rounded-lg border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] text-xs space-y-1"
                    >
                      <div className="flex items-center justify-between font-semibold">
                        <span className="text-[var(--vtx-semanticWarnText)]">
                          [{obs.observationType}] {obs.urgencyLevel}
                        </span>
                        <span className="text-[10px] text-[var(--vtx-textMuted)]">
                          {new Date(obs.recordedAtUtc).toLocaleString()}
                        </span>
                      </div>
                      <p className="text-[var(--vtx-textPrimary)]">{obs.observationText}</p>
                    </div>
                  ))}
                </div>
              )}
            </div>

            <div>
              <h4 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-textMuted)] mb-2">
                Desvíos de Trayectoria ({selectedTripDetail.deviations.length})
              </h4>
              {selectedTripDetail.deviations.length === 0 ? (
                <div className="p-3 text-center text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] rounded-lg">
                  Sin desvíos reportados en la ruta.
                </div>
              ) : (
                <div className="space-y-2">
                  {selectedTripDetail.deviations.map((dev) => (
                    <div
                      key={dev.id}
                      className="p-2.5 rounded-lg border border-[var(--vtx-borderStrong)] bg-[var(--vtx-bgElevated)] text-xs flex items-center justify-between"
                    >
                      <div>
                        <div className="font-semibold text-[var(--vtx-semanticWarnText)]">{dev.reason}</div>
                        <div className="text-[10px] text-[var(--vtx-textMuted)]">
                          Desvío: {dev.deviationKm} km •{' '}
                          {dev.isAuthorized ? `Autorizado por: ${dev.authorizedBy || 'Tráfico'}` : 'Sin Autorización Previa'}
                        </div>
                      </div>
                      <span className="text-[10px] text-[var(--vtx-textMuted)]">
                        {new Date(dev.detectedAtUtc).toLocaleTimeString()}
                      </span>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        )}
      </VortexModal>
    </>
  );
};
