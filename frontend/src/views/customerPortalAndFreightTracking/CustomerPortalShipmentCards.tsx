import React from 'react';
import { VortexButton, VortexStatusBadge, useVortexI18n } from '../../components/vortex';
import { FreightShipmentTrackingDto } from '../../types/modular-engine';

interface CustomerPortalShipmentCardsProps {
  shipments: FreightShipmentTrackingDto[];
  isDark: boolean;
  onAttachPod: (shipmentId: number, customerId: number) => void;
}

export const CustomerPortalShipmentCards: React.FC<CustomerPortalShipmentCardsProps> = ({
  shipments,
  isDark,
  onAttachPod,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
      {shipments.map((s) => (
        <div
          key={s.id}
          className={`p-4 rounded-xl border transition-shadow hover:shadow-md ${
            isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
          }`}
        >
          <div className="flex items-center justify-between mb-3">
            <span className="font-semibold text-sm">{s.shipmentFolio}</span>
            <VortexStatusBadge status={s.currentStatus} />
          </div>
          <div className="space-y-1.5 text-xs">
            <div className="flex justify-between">
              <span className={isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}>{t('Cliente:')}</span>
              <span className="font-medium text-right">{s.customerName}</span>
            </div>
            <div className="flex justify-between">
              <span className={isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}>{t('Ruta:')}</span>
              <span className="font-medium">{s.originCity} → {s.destinationCity}</span>
            </div>
            <div className="flex justify-between">
              <span className={isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}>Tracto / Remolque:</span>
              <span className="font-mono">{s.vehicleUnitEconomic} / {s.trailerEconomic}</span>
            </div>
            <div className="flex justify-between">
              <span className={isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}>{t('Operador:')}</span>
              <span className="font-medium">{s.operatorName}</span>
            </div>
            {s.currentTemperatureCelsius !== null && (
              <div className="flex justify-between text-[var(--vtx-semanticCryoText)] font-semibold">
                <span>Termógrafo:</span>
                <span>{s.currentTemperatureCelsius}°C</span>
              </div>
            )}
            <div className="mt-3 pt-2 border-t border-[var(--vtx-borderDefault)] flex justify-between items-center">
              <span className="text-[10px] text-[var(--vtx-textMuted)]">Avance: {s.progressPercent}%</span>
              <VortexButton
                variant="secondary"
                onClick={() => onAttachPod(s.id, s.customerId)}
              >
                Adjuntar POD
              </VortexButton>
            </div>
          </div>
        </div>
      ))}
    </div>
  );
};
