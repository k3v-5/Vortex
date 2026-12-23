import React from 'react';
import { Plus, ShieldAlert } from 'lucide-react';
import { VortexButton, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import { SegmentMovementClassificationDto } from '../../types/modular-engine';

export interface RouteHighwayMovementsTabProps {
  movements: SegmentMovementClassificationDto[];
  onNewMovement: () => void;
}

export const RouteHighwayMovementsTab: React.FC<RouteHighwayMovementsTabProps> = ({
  movements,
  onNewMovement,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="text-base font-semibold text-[var(--vtx-textPrimary)]">
            Clasificación Operativa de Movimientos de Ruta
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Matriz de factores tarifarios para nómina de operadores, rendimientos de diesel y requisitos de seguridad por tipo de recorrido
          </p>
        </div>
        <VortexButton variant="primary" onClick={onNewMovement}>
          <Plus className="w-4 h-4 mr-2" />
          Nueva Clasificación
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {movements.map((mov) => (
          <div
            key={mov.id}
            className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] shadow-sm hover:border-[var(--vtx-borderDefault)] transition-colors"
          >
            <div className="flex items-start justify-between">
              <div>
                <span className="text-xs font-mono font-bold text-[var(--vtx-semanticCryoText)] bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticCryoBorder)]">
                  {mov.classificationCode}
                </span>
                <h4 className="font-semibold text-[var(--vtx-textPrimary)] mt-2">{mov.description}</h4>
                <div className="text-xs text-[var(--vtx-textMuted)] mt-1 font-mono">{t('Tipo:')} {mov.movementType}</div>
              </div>
              <VortexStatusBadge status={mov.isActive ? 'ACTIVE' : 'INACTIVE'} size="sm" />
            </div>

            <div className="mt-4 pt-3 border-t border-[var(--vtx-borderDefault)] grid grid-cols-2 gap-2 text-xs">
              <div className="bg-[var(--vtx-bgElevated)] p-2 rounded">
                <span className="text-[var(--vtx-textMuted)] block">Factor Nómina</span>
                <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">{mov.driverPayRateMultiplier}x</span>
              </div>
              <div className="bg-[var(--vtx-bgElevated)] p-2 rounded">
                <span className="text-[var(--vtx-textMuted)] block">Factor Diesel</span>
                <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{mov.fuelAllowanceFactor}x</span>
              </div>
            </div>

            <div className="mt-3 flex items-center justify-between text-xs">
              <span className="text-[var(--vtx-textMuted)]">Escolta Requerida:</span>
              {mov.requiresAuthorizedSecurityEscort ? (
                <span className="text-[var(--vtx-semanticWarnText)] font-semibold flex items-center gap-1 bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticWarnBorder)]">
                  <ShieldAlert className="w-3.5 h-3.5 text-[var(--vtx-semanticWarnText)]" /> Obligatoria
                </span>
              ) : (
                <span className="text-[var(--vtx-textMuted)]">No Requerida</span>
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
