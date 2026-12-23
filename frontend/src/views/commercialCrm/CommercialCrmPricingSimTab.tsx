import React from 'react';
import { Calculator, AlertTriangle } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { SimulatedPricingResult } from '../../types/modular-engine';

interface CommercialCrmPricingSimTabProps {
  simDistanceKm: number;
  setSimDistanceKm: (val: number) => void;
  simVehicleConfig: string;
  setSimVehicleConfig: (val: string) => void;
  simTargetMargin: number;
  setSimTargetMargin: (val: number) => void;
  simIsHazMat: boolean;
  setSimIsHazMat: (val: boolean) => void;
  simIsRefrigerated: boolean;
  setSimIsRefrigerated: (val: boolean) => void;
  simRequiresCofepris: boolean;
  setSimRequiresCofepris: (val: boolean) => void;
  simResult: SimulatedPricingResult | null;
  isSubmitting: boolean;
  onSimulatePricing: () => void;
}

export const CommercialCrmPricingSimTab: React.FC<CommercialCrmPricingSimTabProps> = ({
  simDistanceKm,
  setSimDistanceKm,
  simVehicleConfig,
  setSimVehicleConfig,
  simTargetMargin,
  setSimTargetMargin,
  simIsHazMat,
  setSimIsHazMat,
  simIsRefrigerated,
  setSimIsRefrigerated,
  simRequiresCofepris,
  setSimRequiresCofepris,
  simResult,
  isSubmitting,
  onSimulatePricing,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
      <div className="lg:col-span-5">
        <VortexBlockShell title={t('Parámetros de Simulación de Flete')}>
          <div className="space-y-4">
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Distancia de Ruta (Kilómetros)
              </label>
              <VortexInput
                type="number"
                value={String(simDistanceKm)}
                onChange={(val) => setSimDistanceKm(Number(val) || 0)}
                placeholder="ej. 850"
                size="sm"
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                
                {t('Configuración Vehicular')}
              </label>
              <VortexSelect
                value={simVehicleConfig}
                onChange={(val) => setSimVehicleConfig(val)}
                size="sm"
                options={[
                  { value: 'TRACTOCAMION_SENCILLO_53', label: "Tractocamión Sencillo (Caja Seca 53')" },
                  { value: 'FULL_DOBLE_REMOLQUE', label: 'Full / Doble Remolque (Doble Articulado)' },
                  { value: 'TORTHON', label: 'Camión Torthon (3 Ejes)' },
                  { value: 'RABON', label: 'Camión Rabón (2 Ejes)' },
                ]}
              />
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">
                Margen Operativo Objetivo (%)
              </label>
              <VortexInput
                type="number"
                value={String(simTargetMargin)}
                onChange={(val) => setSimTargetMargin(Number(val) || 0)}
                placeholder="ej. 25.0"
                size="sm"
              />
            </div>

            <div className="space-y-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexCheckbox
                label="Transporte de Material Peligroso (HazMat)"
                checked={simIsHazMat}
                onChange={(checked) => setSimIsHazMat(checked)}
              />

              <VortexCheckbox
                label="Cadena de Frío / Caja Refrigerada (Thermo King)"
                checked={simIsRefrigerated}
                onChange={(checked) => setSimIsRefrigerated(checked)}
              />

              <VortexCheckbox
                label="Regulación Sanitaria COFEPRIS (Fármacos / Insumos Médicos)"
                checked={simRequiresCofepris}
                onChange={(checked) => setSimRequiresCofepris(checked)}
              />
            </div>

            <VortexButton
              variant="primary"
              className="w-full mt-2"
              onClick={onSimulatePricing}
              loading={isSubmitting}
            >
              <Calculator className="w-4 h-4 mr-1.5" />
              Calcular Tarifa Óptima
            </VortexButton>
          </div>
        </VortexBlockShell>
      </div>

      <div className="lg:col-span-7">
        <VortexBlockShell title={t('Desglose Financiero & Fiscal SAT del Viaje')}>
          {!simResult ? (
            <div className="text-center py-16 text-xs text-[var(--vtx-textMuted)]">
              Configure los parámetros de ruta y presione 'Calcular Tarifa Óptima' para generar la proyección de costos y márgenes.
            </div>
          ) : (
            <div className="space-y-4">
              <div className="grid grid-cols-2 gap-3">
                <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                  <div className="text-[11px] text-[var(--vtx-textMuted)]">{t('Costo Diésel Estimado')}</div>
                  <div className="text-base font-bold font-mono text-[var(--vtx-textPrimary)]">
                    ${simResult.estimatedDieselCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
                <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
                  <div className="text-[11px] text-[var(--vtx-textMuted)]">Peajes y Casetas SCT</div>
                  <div className="text-base font-bold font-mono text-[var(--vtx-textPrimary)]">
                    ${simResult.estimatedTollsCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                </div>
              </div>

              <div className="p-4 bg-[var(--vtx-semanticCryoBg)] rounded-lg border border-[var(--vtx-semanticCryoBorder)] space-y-2">
                <div className="flex justify-between items-center text-xs">
                  <span className="text-[var(--vtx-textSecondary)]">Flete Base Recomendado:</span>
                  <span className="font-bold font-mono text-[var(--vtx-textPrimary)]">
                    ${simResult.recommendedFreightCharge.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div className="flex justify-between items-center text-xs">
                  <span className="text-[var(--vtx-textSecondary)]">Margen Operativo Bruto:</span>
                  <span className="font-bold font-mono text-[var(--vtx-semanticOkText)]">
                    ${simResult.projectedMarginAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div className="flex justify-between items-center text-xs">
                  <span className="text-[var(--vtx-textSecondary)]">IVA Trasladado (16%):</span>
                  <span className="font-mono text-[var(--vtx-textSecondary)]">
                    +${simResult.vatTax.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div className="flex justify-between items-center text-xs">
                  <span className="text-[var(--vtx-textSecondary)]">{t('Retención SAT Flete (4%):')}</span>
                  <span className="font-mono text-[var(--vtx-semanticCritText)]">
                    -${simResult.vatRetention.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </span>
                </div>
                <div className="pt-2 border-t border-[var(--vtx-semanticCryoBorder)] flex justify-between items-center text-sm font-bold">
                  <span className="text-[var(--vtx-textPrimary)]">{t('Total Liquidación Cliente:')}</span>
                  <span className="font-mono text-[var(--vtx-semanticCryoText)]">
                    ${simResult.totalMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                  </span>
                </div>
              </div>

              {simResult.requiresExecutiveApproval && (
                <div className="p-3 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg text-xs text-[var(--vtx-semanticWarnText)] flex items-center gap-2">
                  <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
                  <span>
                    El margen proyectado es inferior al umbral mínimo de la empresa ({simResult.minimumAcceptableMarginPercentage}%).
                    Se requerirá autorización formal de Dirección Comercial.
                  </span>
                </div>
              )}
            </div>
          )}
        </VortexBlockShell>
      </div>
    </div>
  );
};
