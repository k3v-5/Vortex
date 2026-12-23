import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import {
  Truck as TruckIcon,
  Clock as ClockIcon,
} from 'lucide-react';
import type {
  TransferCustomsCrossingDto,
  TransferCustomsCrossingCheckpointDto,
} from '../../types/modular-engine';
import { getStatusBadge } from './internationalDispatchColumns';

export interface InternationalDispatchCheckpointsTabProps {
  selectedCrossing: TransferCustomsCrossingDto | null;
  checkpoints: TransferCustomsCrossingCheckpointDto[];
  onOpenStatusModal: (crossing: TransferCustomsCrossingDto) => void;
  onOpenCheckpointModal: (crossing: TransferCustomsCrossingDto) => void;
}

export const InternationalDispatchCheckpointsTab: React.FC<InternationalDispatchCheckpointsTabProps> = ({
  selectedCrossing,
  checkpoints,
  onOpenStatusModal,
  onOpenCheckpointModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
        <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
          <TruckIcon className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          <span>Cruce en Monitoreo</span>
        </h3>

        {selectedCrossing ? (
          <div className="space-y-3 text-xs">
            <div className="p-3 rounded-lg bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] space-y-2">
              <div className="flex justify-between items-center">
                <span className="font-mono font-black text-[var(--vtx-semanticCryoText)] text-sm">{selectedCrossing.folio}</span>
                {getStatusBadge(selectedCrossing.status)}
              </div>
              <div className="text-[var(--vtx-textSecondary)] font-medium">{selectedCrossing.customsBridgeName}</div>
              <div className="text-[var(--vtx-textMuted)] text-[11px]">{selectedCrossing.crossingTypeName}</div>
            </div>

            <div className="grid grid-cols-2 gap-2 text-[11px]">
              <div className="p-2 rounded bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)]">Tracto Transfer</span>
                <p className="font-mono text-[var(--vtx-textPrimary)] font-semibold">{selectedCrossing.tractorUnitCode}</p>
              </div>
              <div className="p-2 rounded bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)]">{t('Remolque')}</span>
                <p className="font-mono text-[var(--vtx-textPrimary)] font-semibold">{selectedCrossing.trailer1Code}</p>
              </div>
              <div className="p-2 rounded bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)]">{t('Operador')}</span>
                <p className="text-[var(--vtx-textPrimary)] truncate">{selectedCrossing.transferDriverFullName}</p>
              </div>
              <div className="p-2 rounded bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)]">
                <span className="text-[var(--vtx-textMuted)]">Pedimento</span>
                <p className="font-mono text-[var(--vtx-textPrimary)] truncate">{selectedCrossing.mexicanCustomsPedimentoNumber || 'N/A'}</p>
              </div>
            </div>

            {selectedCrossing.digitalSignatureHash && (
              <div className="p-2.5 rounded bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] text-[10px] font-mono text-[var(--vtx-textMuted)]">
                <span className="text-[var(--vtx-textMuted)] block mb-0.5">Folio de Control Despacho:</span>
                <span className="truncate block text-[var(--vtx-semanticOkText)]">{selectedCrossing.digitalSignatureHash}</span>
              </div>
            )}

            <div className="pt-2 flex gap-2">
              <VortexButton
                variant="primary"
                className="flex-1"
                onClick={() => onOpenStatusModal(selectedCrossing)}
              >
                Actualizar Estatus
              </VortexButton>
              <VortexButton
                variant="secondary"
                className="flex-1"
                onClick={() => onOpenCheckpointModal(selectedCrossing)}
              >
                + Checkpoint
              </VortexButton>
            </div>
          </div>
        ) : (
          <p className="text-xs text-[var(--vtx-textMuted)] py-6 text-center">Selecciona un cruce transfer para ver su trazabilidad.</p>
        )}
      </div>

      <div className="lg:col-span-2 bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] space-y-4">
        <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center justify-between">
          <div className="flex items-center gap-2">
            <ClockIcon className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
            <span>Bitácora de Checkpoints en Puente & Garitas</span>
          </div>
          <span className="text-xs text-[var(--vtx-textMuted)] font-mono">{checkpoints.length} etapas registradas</span>
        </h3>

        {checkpoints.length === 0 ? (
          <div className="py-12 text-center text-[var(--vtx-textMuted)] text-xs">
            No hay puntos de control registrados para este movimiento transfer.
          </div>
        ) : (
          <div className="space-y-4">
            {checkpoints.map((cp, idx) => (
              <div key={cp.id} className="flex items-start gap-4 p-3.5 rounded-xl bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)]">
                <div className="flex flex-col items-center">
                  <div className="w-7 h-7 rounded-full bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] flex items-center justify-center text-[var(--vtx-semanticCryoText)] font-bold text-xs">
                    {idx + 1}
                  </div>
                  {idx < checkpoints.length - 1 && <div className="w-0.5 h-12 bg-[var(--vtx-bgElevated)] my-1" />}
                </div>

                <div className="flex-1 space-y-1">
                  <div className="flex justify-between items-center">
                    <span className="font-bold text-xs text-[var(--vtx-textPrimary)]">{cp.checkpointStage}</span>
                    <span className="text-[10px] text-[var(--vtx-textMuted)] font-mono">
                      {new Date(cp.timestampUtc).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
                    </span>
                  </div>

                  <p className="text-xs text-[var(--vtx-textMuted)]">{cp.locationName}</p>

                  <div className="flex items-center gap-3 pt-1 text-[11px]">
                    {cp.bridgeWaitTimeMinutes > 0 && (
                      <span className="px-2 py-0.5 rounded bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] font-mono">
                        Espera: {cp.bridgeWaitTimeMinutes} min
                      </span>
                    )}
                    {cp.observations && (
                      <span className="text-[var(--vtx-textMuted)] italic truncate max-w-xs">{cp.observations}</span>
                    )}
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};
