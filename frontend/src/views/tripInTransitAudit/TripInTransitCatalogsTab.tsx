import React from 'react';
import {
  TripRequiredSupplyDto,
  TripMovementTypeDto,
  TripEmptyConceptDto,
} from '../../types/modular-engine';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { Plus } from 'lucide-react';

export interface TripInTransitCatalogsTabProps {
  supplies: TripRequiredSupplyDto[];
  movementTypes: TripMovementTypeDto[];
  emptyConcepts: TripEmptyConceptDto[];
  onOpenSupplyModal: () => void;
  onOpenMovementModal: () => void;
  onOpenEmptyConceptModal: () => void;
}

export const TripInTransitCatalogsTab: React.FC<TripInTransitCatalogsTabProps> = ({
  supplies,
  movementTypes,
  emptyConcepts,
  onOpenSupplyModal,
  onOpenMovementModal,
  onOpenEmptyConceptModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-4 space-y-3">
        <div className="flex justify-between items-center">
          <div>
            <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Insumos Requeridos por Viaje</h4>
            <p className="text-[10px] text-[var(--vtx-textMuted)]">Equipamiento e insumos obligatorios</p>
          </div>
          <VortexButton
            variant="primary"
            size="xs"
            icon={Plus}
            onClick={onOpenSupplyModal}
          >
            
            {t('Nuevo')}
          </VortexButton>
        </div>
        <div className="space-y-2 max-h-96 overflow-y-auto">
          {supplies.map((s) => (
            <div key={s.id} className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-lg border border-[var(--vtx-borderStrong)]">
              <div className="flex justify-between items-start">
                <span className="font-semibold text-xs text-[var(--vtx-textPrimary)]">{s.itemName}</span>
                <span className="text-[10px] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-semanticCryoText)] px-1.5 py-0.5 rounded font-mono">
                  {s.itemCode}
                </span>
              </div>
              <div className="flex justify-between items-center mt-2 text-[10px] text-[var(--vtx-textMuted)]">
                <span>{t('Categoría:')} {s.itemCategory}</span>
                <span className="font-bold text-[var(--vtx-semanticOkText)]">
                  Cant: {s.defaultRequiredQuantity} {s.unitOfMeasure}
                </span>
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-4 space-y-3">
        <div className="flex justify-between items-center">
          <div>
            <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Tipos de Movimiento de Viaje</h4>
            <p className="text-[10px] text-[var(--vtx-textMuted)]">Clasificación y tabuladores de ruta</p>
          </div>
          <VortexButton
            variant="primary"
            size="xs"
            icon={Plus}
            onClick={onOpenMovementModal}
          >
            
            {t('Nuevo')}
          </VortexButton>
        </div>
        <div className="space-y-2 max-h-96 overflow-y-auto">
          {movementTypes.map((m) => (
            <div key={m.id} className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-lg border border-[var(--vtx-borderStrong)]">
              <div className="flex justify-between items-start">
                <span className="font-semibold text-xs text-[var(--vtx-textPrimary)]">{m.description}</span>
                <span className="text-[10px] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-semanticOkText)] px-1.5 py-0.5 rounded font-mono">
                  {m.movementCode}
                </span>
              </div>
              <div className="flex justify-between items-center mt-2 text-[10px] text-[var(--vtx-textMuted)]">
                <span>{m.isLoaded ? 'Con Carga' : 'Vacío / Reposición'}</span>
                <span className="font-bold text-[var(--vtx-semanticWarnText)]">
                  Tarifa: ${m.operatorRateAmount.toFixed(2)} MXN
                </span>
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-4 space-y-3">
        <div className="flex justify-between items-center">
          <div>
            <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Conceptos de Viajes Vacíos & Desvíos</h4>
            <p className="text-[10px] text-[var(--vtx-textMuted)]">Conceptos y cuotas de compensación</p>
          </div>
          <VortexButton
            variant="primary"
            size="xs"
            icon={Plus}
            onClick={onOpenEmptyConceptModal}
          >
            
            {t('Nuevo')}
          </VortexButton>
        </div>
        <div className="space-y-2 max-h-96 overflow-y-auto">
          {emptyConcepts.map((c) => (
            <div key={c.id} className="bg-[var(--vtx-bgElevated)] p-2.5 rounded-lg border border-[var(--vtx-borderStrong)]">
              <div className="flex justify-between items-start">
                <span className="font-semibold text-xs text-[var(--vtx-textPrimary)]">{c.description}</span>
                <span className="text-[10px] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-semanticCritText)] px-1.5 py-0.5 rounded font-mono">
                  {c.conceptCode}
                </span>
              </div>
              <div className="flex justify-between items-center mt-2 text-[10px] text-[var(--vtx-textMuted)]">
                <span>{c.isPayableToDriver ? 'Pagable a Chofer' : 'Sin Pago'}</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">Cuota: ${c.defaultRate.toFixed(2)}</span>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};
