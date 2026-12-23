import React from 'react';
import { Calculator, TrendingUp, Plus } from 'lucide-react';
import { VortexButton, VortexValidatedInput } from '../../components/vortex';
import { useVortexTheme } from '../../components/vortex/VortexThemeContext';
import { FreightPricingSimulationDto } from '../../types/modular-engine';
import { SimulationFormState, QuoteFormState } from './types';

interface CommercialPricingSimulatorTabProps {
  simulationForm: SimulationFormState;
  setSimulationForm: React.Dispatch<React.SetStateAction<SimulationFormState>>;
  handleRunSimulation: (e: React.FormEvent) => Promise<void>;
  simulationResult: FreightPricingSimulationDto | null;
  setQuoteForm: React.Dispatch<React.SetStateAction<QuoteFormState>>;
  setIsQuoteModalOpen: (open: boolean) => void;
}

export const CommercialPricingSimulatorTab: React.FC<CommercialPricingSimulatorTabProps> = ({
  simulationForm,
  setSimulationForm,
  handleRunSimulation,
  simulationResult,
  setQuoteForm,
  setIsQuoteModalOpen,
}) => {
  const { colorMode } = useVortexTheme();
  const isDark = colorMode === 'dark';

  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className={`p-5 rounded-2xl border ${isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'} space-y-4`}>
          <h3 className="text-base font-semibold flex items-center gap-2">
            <Calculator className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Simulador de Costeo Operativo
          </h3>
          <p className={`text-xs ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textMuted)]'}`}>
            Calcule la tarifa mínima viable y la tarifa sugerida en función de diésel, casetas, sueldos y margen meta.
          </p>
          <form onSubmit={handleRunSimulation} className="space-y-3 text-xs">
            <VortexValidatedInput
              label="Km Totales (Ida y Vuelta)"
              value={simulationForm.totalKmRoundTrip.toString()}
              onChange={(val: string) => setSimulationForm({ ...simulationForm, totalKmRoundTrip: parseFloat(val) || 0 })}
            />
            <div className="grid grid-cols-2 gap-2">
              <VortexValidatedInput
                label="Precio Diésel ($/L)"
                value={simulationForm.dieselCostPerLiter.toString()}
                onChange={(val: string) => setSimulationForm({ ...simulationForm, dieselCostPerLiter: parseFloat(val) || 0 })}
              />
              <VortexValidatedInput
                label="Rendimiento (km/L)"
                value={simulationForm.fuelEfficiencyKmPerLiter.toString()}
                onChange={(val: string) => setSimulationForm({ ...simulationForm, fuelEfficiencyKmPerLiter: parseFloat(val) || 0 })}
              />
            </div>
            <div className="grid grid-cols-2 gap-2">
              <VortexValidatedInput
                label="Casetas Peaje ($)"
                value={simulationForm.estimatedTollsCost.toString()}
                onChange={(val: string) => setSimulationForm({ ...simulationForm, estimatedTollsCost: parseFloat(val) || 0 })}
              />
              <VortexValidatedInput
                label="Sueldo Operador ($)"
                value={simulationForm.driverWagesEstimated.toString()}
                onChange={(val: string) => setSimulationForm({ ...simulationForm, driverWagesEstimated: parseFloat(val) || 0 })}
              />
            </div>
            <VortexValidatedInput
              label="Margen de Utilidad Meta (%)"
              value={simulationForm.targetProfitMarginPercentage.toString()}
              onChange={(val: string) => setSimulationForm({ ...simulationForm, targetProfitMarginPercentage: parseFloat(val) || 0 })}
            />
            <VortexButton variant="primary" type="submit" icon={TrendingUp} className="w-full">
              Calcular Margen Operativo
            </VortexButton>
          </form>
        </div>

        <div className={`p-5 rounded-2xl border ${isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'} lg:col-span-2 space-y-4`}>
          <h3 className="text-base font-semibold flex items-center justify-between">
            <span>Resultado del Análisis Financiero de Ruta</span>
            {simulationResult && (
              <span className="font-mono text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
                {simulationResult.simulationFolio}
              </span>
            )}
          </h3>

          {simulationResult ? (
            <div className="space-y-4">
              <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
                <div className={`p-3 rounded-xl border ${isDark ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]' : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)]'}`}>
                  <span className="text-[11px] text-[var(--vtx-textMuted)] block">Combustible Estimado</span>
                  <span className="text-base font-bold text-[var(--vtx-semanticWarnText)]">${simulationResult.estimatedFuelExpense.toLocaleString()}</span>
                </div>
                <div className={`p-3 rounded-xl border ${isDark ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]' : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)]'}`}>
                  <span className="text-[11px] text-[var(--vtx-textMuted)] block">Peajes / Casetas</span>
                  <span className="text-base font-bold">${simulationResult.estimatedTollsCost.toLocaleString()}</span>
                </div>
                <div className={`p-3 rounded-xl border ${isDark ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]' : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)]'}`}>
                  <span className="text-[11px] text-[var(--vtx-textMuted)] block">Tarifa Mínima Viable</span>
                  <span className="text-base font-bold text-[var(--vtx-semanticCritText)]">${simulationResult.minimumViableRate.toLocaleString()}</span>
                </div>
                <div className={`p-3 rounded-xl border ${isDark ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]' : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)]'}`}>
                  <span className="text-[11px] text-[var(--vtx-textMuted)] block">Tarifa Sugerida Venta</span>
                  <span className="text-lg font-bold text-[var(--vtx-semanticOkText)]">${simulationResult.recommendedCommercialRate.toLocaleString()}</span>
                </div>
              </div>

              <div className={`p-4 rounded-xl border ${isDark ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]' : 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)]'} space-y-2 text-xs`}>
                <div className="flex justify-between items-center">
                  <span className="font-semibold text-[var(--vtx-semanticOkText)]">Utilidad Bruta Proyectada:</span>
                  <span className="font-bold text-sm text-[var(--vtx-semanticOkText)]">+${simulationResult.projectedMarginAmount.toLocaleString()} MXN</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textMuted)]">
                  <span>Margen de Utilidad Pactado:</span>
                  <span className="font-medium">{simulationResult.targetProfitMarginPercentage}%</span>
                </div>
                <div className="flex justify-between text-[var(--vtx-textMuted)]">
                  <span>Reserva Neumáticos & Mantenimiento:</span>
                  <span className="font-medium">${(simulationResult.tiresDepreciationPerKm + simulationResult.maintenanceReservePerKm).toFixed(2)} / km</span>
                </div>
              </div>

              <div className="flex justify-end gap-2 pt-2">
                <VortexButton
                  variant="primary"
                  icon={Plus}
                  onClick={() => {
                    setQuoteForm((prev) => ({
                      ...prev,
                      estimatedDistanceKm: simulationResult.totalKmRoundTrip / 2,
                      baseRateAmount: simulationResult.recommendedCommercialRate,
                      tollsAmount: simulationResult.estimatedTollsCost,
                    }));
                    setIsQuoteModalOpen(true);
                  }}
                >
                  Convertir en Cotización Formal
                </VortexButton>
              </div>
            </div>
          ) : (
            <div className="p-8 text-center text-[var(--vtx-textMuted)] space-y-3">
              <Calculator className="w-10 h-10 mx-auto text-[var(--vtx-textMuted)]" />
              <p className="text-xs">
                Ingrese los parámetros del viaje en el panel izquierdo y presione "Calcular Margen Operativo" para obtener la simulación financiera.
              </p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
