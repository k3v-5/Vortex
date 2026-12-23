import React from 'react';
import { VortexButton, useVortexI18n } from '../../components/vortex';
import { Plus } from 'lucide-react';
import type { PickupZoneTariffAgreementDto } from '../../types/modular-engine';

export interface FirstMilePickupTariffsTabProps {
  tariffs: PickupZoneTariffAgreementDto[];
  onOpenNewTariffModal: () => void;
}

export const FirstMilePickupTariffsTab: React.FC<FirstMilePickupTariffsTabProps> = ({
  tariffs,
  onOpenNewTariffModal,
}) => {
  const { t: vt } = useVortexI18n();
  return (
    <div className="space-y-4">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <p className="text-sm text-[var(--vtx-textSecondary)]">
          Convenios tarifarios para cálculo de costos de recolección metropolitana, excedente por kg y cuotas por demora.
        </p>
        <VortexButton
          variant="primary"
          icon={Plus}
          onClick={onOpenNewTariffModal}
        >
          Nuevo Convenio Tarifario
        </VortexButton>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        {tariffs.map((t) => (
          <div key={t.id} className="border border-[var(--vtx-borderDefault)] rounded-xl p-5 bg-[var(--vtx-bgSurface)] shadow-sm">
            <div className="flex items-center justify-between pb-3 border-b border-[var(--vtx-borderDefault)]">
              <div>
                <span className="text-xs font-bold text-[var(--vtx-semanticCryoText)] font-mono">{t.agreementCode}</span>
                <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)] mt-0.5">{t.zoneName}</h4>
              </div>
              <span className="text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">{vt('Activo')}</span>
            </div>

            <div className="py-3 text-xs space-y-2 text-[var(--vtx-textSecondary)]">
              <div className="flex justify-between">
                <span>Tarifa Base:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">${t.basePickupFee.toFixed(2)} MXN</span>
              </div>
              <div className="flex justify-between">
                <span>Peso Base Incluido:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.includedWeightBaseKg} kg</span>
              </div>
              <div className="flex justify-between">
                <span>Precio por kg Excedente:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">${t.pricePerExcessKg.toFixed(2)} / kg</span>
              </div>
              <div className="flex justify-between">
                <span>Tiempo Libre en Sitio:</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{t.freeWaitTimeMinutes} minutos</span>
              </div>
              <div className="flex justify-between">
                <span>Cuota por Demora:</span>
                <span className="font-bold text-[var(--vtx-semanticWarnText)]">${t.detentionFeePerHour.toFixed(2)} / hr</span>
              </div>
            </div>

            {t.notes && (
              <div className="pt-2 border-t border-[var(--vtx-borderDefault)] text-xs text-[var(--vtx-textMuted)] italic">
                {t.notes}
              </div>
            )}
          </div>
        ))}
      </div>
    </div>
  );
};
