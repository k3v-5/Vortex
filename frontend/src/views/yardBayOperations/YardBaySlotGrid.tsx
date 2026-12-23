import React from 'react';
import { Layers, Clock, AlertCircle } from 'lucide-react';
import { VortexButton, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import type { YardBaySlotDto } from '../../types/modular-engine';

interface YardBaySlotGridProps {
  slots: YardBaySlotDto[];
  onAssign: (slot: YardBaySlotDto) => void;
  onRelease: (slotId: number, slotNumber: string) => void;
}

export const YardBaySlotGrid: React.FC<YardBaySlotGridProps> = ({ slots, onAssign, onRelease }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
      {slots.map((slot) => {
        const isOccupied = slot.occupancyStatus === 'OCUPADO';
        return (
          <div
            key={slot.id}
            className={`bg-[var(--vtx-bgSurface)] rounded-xl border p-4 shadow-xs transition-all flex flex-col justify-between ${
              slot.isDwellTimeExceeded
                ? 'border-[var(--vtx-semanticCritBorder)] ring-2 ring-[var(--vtx-semanticCritBorder)]'
                : isOccupied
                ? 'border-[var(--vtx-semanticCryoBorder)] bg-[var(--vtx-semanticCryoBg)]'
                : 'border-[var(--vtx-borderDefault)]'
            }`}
          >
            <div>
              <div className="flex justify-between items-start mb-2">
                <div className="flex items-center gap-2">
                  <span className="font-bold text-[var(--vtx-textPrimary)] text-lg">{slot.slotNumber}</span>
                  <span className="text-xs px-2 py-0.5 rounded-full font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
                    {slot.blockZone}
                  </span>
                </div>

                <VortexStatusBadge
                  status={
                    slot.occupancyStatus === 'DISPONIBLE'
                      ? 'success'
                      : slot.occupancyStatus === 'OCUPADO'
                      ? 'info'
                      : 'warning'
                  }
                  labelOverride={slot.occupancyStatus}
                />
              </div>

              <div className="text-xs text-[var(--vtx-textMuted)] mb-3 flex items-center gap-1">
                <Layers className="w-3.5 h-3.5" />
                <span>{slot.slotType.replace('_', ' ')}</span>
              </div>

              {isOccupied ? (
                <div className="space-y-1.5 p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs border border-[var(--vtx-borderDefault)]">
                  {slot.currentUnitEconomicNumber && (
                    <div className="flex items-center justify-between text-[var(--vtx-textSecondary)]">
                      <span className="text-[var(--vtx-textMuted)]">Tracto:</span>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">{slot.currentUnitEconomicNumber}</span>
                    </div>
                  )}
                  {slot.currentTrailerEconomicNumber && (
                    <div className="flex items-center justify-between text-[var(--vtx-textSecondary)]">
                      <span className="text-[var(--vtx-textMuted)]">{t('Remolque:')}</span>
                      <span className="font-semibold text-[var(--vtx-textPrimary)]">{slot.currentTrailerEconomicNumber}</span>
                    </div>
                  )}
                  {slot.currentVinOrContainer && (
                    <div className="flex items-center justify-between text-[var(--vtx-textSecondary)]">
                      <span className="text-[var(--vtx-textMuted)]">Contenedor:</span>
                      <span className="font-mono text-[var(--vtx-textPrimary)]">{slot.currentVinOrContainer}</span>
                    </div>
                  )}

                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex items-center justify-between">
                    <span className="text-[var(--vtx-textMuted)] flex items-center gap-1">
                      <Clock className="w-3 h-3" /> Dwell:
                    </span>
                    <span
                      className={`font-semibold ${
                        slot.isDwellTimeExceeded ? 'text-[var(--vtx-semanticCritText)] font-bold' : 'text-[var(--vtx-textSecondary)]'
                      }`}
                    >
                      {slot.dwellTimeMinutes} min
                    </span>
                  </div>

                  {slot.isDwellTimeExceeded && (
                    <div className="flex items-center gap-1 text-[11px] text-[var(--vtx-semanticCritText)] font-semibold mt-1">
                      <AlertCircle className="w-3.5 h-3.5" />
                      <span>Sobre-estadía excedida</span>
                    </div>
                  )}
                </div>
              ) : (
                <div className="py-6 text-center text-xs text-[var(--vtx-textMuted)] bg-[var(--vtx-bgElevated)] rounded-lg border border-dashed border-[var(--vtx-borderDefault)]">
                  Bahía libre lista para asignación
                </div>
              )}
            </div>

            <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] flex items-center justify-end gap-2">
              {isOccupied ? (
                <VortexButton
                  variant="danger"
                  size="xs"
                  onClick={() => onRelease(slot.id, slot.slotNumber)}
                >
                  Liberar Bahía
                </VortexButton>
              ) : (
                <VortexButton
                  variant="primary"
                  size="xs"
                  onClick={() => onAssign(slot)}
                >
                  Asignar Ocupante
                </VortexButton>
              )}
            </div>
          </div>
        );
      })}
    </div>
  );
};
