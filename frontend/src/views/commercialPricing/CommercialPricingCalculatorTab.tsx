import React from 'react';
import { Calculator, Compass, FileCheck2 } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
} from '../../components/vortex';
import {
  CalculateRoutePricingQuoteDto,
  RoutePricingCalculationResultDto,
  PricingVehicleConfig,
} from '../../types/modular-engine';

interface CommercialPricingCalculatorTabProps {
  tokens: any;
  calcForm: CalculateRoutePricingQuoteDto;
  setCalcForm: React.Dispatch<React.SetStateAction<CalculateRoutePricingQuoteDto>>;
  calcResult: RoutePricingCalculationResultDto | null;
  isCalculating: boolean;
  onCalculate: () => void;
  onTransferToQuote: () => void;
}

export const CommercialPricingCalculatorTab: React.FC<CommercialPricingCalculatorTabProps> = ({
  tokens,
  calcForm,
  setCalcForm,
  calcResult,
  isCalculating,
  onCalculate,
  onTransferToQuote,
}) => {
  return (
    <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
      <div
        className="lg:col-span-7 p-6 rounded-xl border space-y-4"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <h2 className="text-lg font-bold flex items-center space-x-2" style={{ color: tokens.textPrimary }}>
          <Calculator className="h-5 w-5" style={{ color: tokens.accentPrimary }} />
          <span>Simulador de Tarifas y Recargos de Combustible</span>
        </h2>
        <p className="text-xs" style={{ color: tokens.textMuted }}>
          Aplica políticas corporativas de rentabilidad y umbrales mínimos de margen contractual.
        </p>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Estado Origen
            </label>
            <VortexInput
              value={calcForm.originState}
              onChange={(val) => setCalcForm({ ...calcForm, originState: val })}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Estado Destino
            </label>
            <VortexInput
              value={calcForm.destinationState}
              onChange={(val) => setCalcForm({ ...calcForm, destinationState: val })}
            />
          </div>
        </div>

        <div className="grid grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Distancia (KM)
            </label>
            <VortexInput
              type="number"
              value={calcForm.distanceKm}
              onChange={(val) => setCalcForm({ ...calcForm, distanceKm: parseFloat(val) || 0 })}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Configuración Unidad
            </label>
            <VortexSelect
              value={calcForm.vehicleConfig}
              onChange={(val) => setCalcForm({ ...calcForm, vehicleConfig: val as PricingVehicleConfig })}
              options={[
                { value: 'TractorSingleTrailer', label: 'Sencillo 53ft' },
                { value: 'TractorDoubleTrailerFull', label: 'Full Doble Articulado' },
                { value: 'StraightTruckTorton', label: 'Torton' },
                { value: 'Rabon', label: 'Rabón' },
                { value: 'ReeferRefrigerated', label: 'Reefer Refrigerado (+Sobretasa)' },
                { value: 'HazmatIsoTank', label: 'HazMat Isotanque (+Sobretasa)' },
                { value: 'PlatformFlatbed', label: 'Plataforma' },
              ]}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Diésel Vigente ($/L)
            </label>
            <VortexInput
              type="number"
              step="0.1"
              value={calcForm.currentFuelPricePerLiter}
              onChange={(val) => setCalcForm({ ...calcForm, currentFuelPricePerLiter: parseFloat(val) || 0 })}
            />
          </div>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Tipo de Carga
            </label>
            <VortexInput
              value={calcForm.cargoType}
              onChange={(val) => setCalcForm({ ...calcForm, cargoType: val })}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Maniobras Adicionales
            </label>
            <VortexInput
              type="number"
              value={calcForm.additionalManeuversCount}
              onChange={(val) => setCalcForm({ ...calcForm, additionalManeuversCount: parseInt(val) || 0 })}
            />
          </div>
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="Incluir 30% de retorno vacío en costeo operativo"
            checked={calcForm.includeReturnEmptyKm}
            onChange={(checked) => setCalcForm({ ...calcForm, includeReturnEmptyKm: checked })}
          />
        </div>

        <div className="pt-2">
          <VortexButton
            variant="primary"
            className="w-full"
            onClick={onCalculate}
            disabled={isCalculating}
          >
            <Calculator className={`h-4 w-4 mr-1.5 ${isCalculating ? 'animate-spin' : ''}`} />
            {isCalculating ? 'Calculando Matriz...' : 'Calcular Tarifa Sugerida & Margen'}
          </VortexButton>
        </div>
      </div>

      <div
        className="lg:col-span-5 p-6 rounded-xl border flex flex-col justify-between"
        style={{
          backgroundColor: tokens.bgElevated,
          borderColor: tokens.borderDefault,
        }}
      >
        <div>
          <div
            className="flex items-center justify-between pb-3 border-b"
            style={{ borderColor: tokens.borderDefault }}
          >
            <span className="text-xs uppercase font-bold tracking-wider" style={{ color: tokens.accentPrimary }}>
              Análisis Financiero de Cotización
            </span>
            <span
              className="text-xs px-2 py-0.5 rounded border"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
                color: tokens.textMuted,
              }}
            >
              Matriz Operativa
            </span>
          </div>

          {calcResult ? (
            <div className="mt-4 space-y-3 font-mono text-sm">
              <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                <span>Distancia Total:</span>
                <span className="font-semibold" style={{ color: tokens.textPrimary }}>
                  {calcResult.distanceKm} km
                </span>
              </div>
              <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                <span>Flete Base por KM:</span>
                <span style={{ color: tokens.textPrimary }}>${calcResult.baseRatePerKm.toFixed(2)}/km</span>
              </div>
              <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                <span>Subtotal Flete Base:</span>
                <span style={{ color: tokens.textPrimary }}>
                  ${calcResult.calculatedBaseFreight.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>
              <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                <span>FSC (Recargo Diésel):</span>
                <span style={{ color: tokens.textPrimary }}>
                  +${calcResult.fuelSurcharge.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>
              <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                <span>Casetas Estimadas:</span>
                <span style={{ color: tokens.textPrimary }}>
                  +${calcResult.estimatedTolls.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>
              <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
                <span>Maniobras Locales:</span>
                <span style={{ color: tokens.textPrimary }}>
                  +${calcResult.additionalManeuversCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>

              <div
                className="pt-2 border-t flex justify-between text-xs"
                style={{ borderColor: tokens.borderDefault, color: tokens.textMuted }}
              >
                <span>Costo Directo Estimado:</span>
                <span>${calcResult.totalEstimatedCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
              </div>

              <div
                className="pt-3 border-t flex justify-between items-baseline text-lg font-bold"
                style={{ borderColor: tokens.borderDefault }}
              >
                <span style={{ color: tokens.textPrimary }}>Precio Sugerido:</span>
                <span className="font-mono" style={{ color: tokens.semanticOkText }}>
                  ${calcResult.suggestedPrice.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>

              <div className="flex justify-between items-center text-sm pt-2">
                <span style={{ color: tokens.textMuted }}>Margen Proyectado:</span>
                <span
                  className="text-base font-bold"
                  style={{
                    color: calcResult.requiresSpecialMarginApproval
                      ? tokens.semanticWarnText
                      : tokens.semanticOkText,
                  }}
                >
                  {calcResult.projectedMargin.toFixed(2)}%
                </span>
              </div>

              {calcResult.requiresSpecialMarginApproval && (
                <div
                  className="p-2.5 rounded text-xs border"
                  style={{
                    backgroundColor: tokens.semanticWarnBg,
                    borderColor: tokens.semanticWarnBorder,
                    color: tokens.semanticWarnText,
                  }}
                >
                  ⚠️ Margen inferior al umbral contractual objetivo. Al emitir, pasará a la Mesa de Autorización de Pricing.
                </div>
              )}
            </div>
          ) : (
            <div className="py-16 text-center" style={{ color: tokens.textMuted }}>
              <Compass className="h-12 w-12 mx-auto mb-2 opacity-50" />
              <p className="text-sm">Configura los parámetros de ruta a la izquierda y presiona calcular para ver el análisis de rentabilidad.</p>
            </div>
          )}
        </div>

        {calcResult && (
          <div className="mt-6">
            <VortexButton
              variant="primary"
              className="w-full"
              onClick={onTransferToQuote}
            >
              <FileCheck2 className="h-4 w-4 mr-1.5" />
              Trasladar a Nueva Cotización
            </VortexButton>
          </div>
        )}
      </div>
    </div>
  );
};
