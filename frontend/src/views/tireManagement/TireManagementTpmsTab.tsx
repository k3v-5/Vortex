import { ShieldAlert, Activity, Sliders } from 'lucide-react';
import {
  VortexInput,
  VortexCheckbox,
  VortexButton,
} from '../../components/vortex';
import { TireManagementState } from './useTireManagementState';
import { useTireManagementOperations } from './useTireManagementOperations';

export interface TireManagementTpmsTabProps {
  state: TireManagementState;
  operations: ReturnType<typeof useTireManagementOperations>;
}

export const TireManagementTpmsTab = ({
  state,
  operations,
}: TireManagementTpmsTabProps) => {
  const { summary, tpmsTelemetry, tpmsSimForm, setTpmsSimForm } = state;

  return (
    <div className="space-y-6">
      {summary && summary.unitsLockedByTpmsCount > 0 && (
        <div className="p-4 bg-[var(--vtx-semanticCritBg)] border-2 border-[var(--vtx-semanticCritBorder)] rounded-xl flex items-center justify-between text-[var(--vtx-semanticCritText)] shadow-md">
          <div className="flex items-center gap-3">
            <ShieldAlert className="w-8 h-8 text-[var(--vtx-semanticCritText)] animate-bounce" />
            <div>
              <h4 className="font-extrabold text-base">BLOQUEO DE DESPACHO ACTIVO POR TELEMETRÍA TPMS</h4>
              <p className="text-xs text-[var(--vtx-semanticCritText)] mt-0.5">
                {summary.unitsLockedByTpmsCount} unidad(es) bloqueada(s) por detección de fuga rápida, baja presión extrema (&lt;80 PSI) o sobrecalentamiento (&gt;98 °C). Se suspende liberación de carta porte.
              </p>
            </div>
          </div>
          <span className="px-3 py-1 bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] font-bold text-xs rounded-lg uppercase tracking-wider">
            Despacho Bloqueado
          </span>
        </div>
      )}

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-sm">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] mb-3 flex items-center gap-2">
              <Activity className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Lecturas Telemáticas de Sensores TPMS en Tiempo Real
            </h3>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              {tpmsTelemetry.map((sensor) => (
                <div
                  key={sensor.id}
                  className={`p-4 rounded-xl border-2 transition ${
                    sensor.requiresDispatchLockout
                      ? 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)]'
                      : sensor.alertStatus !== 'NORMAL'
                      ? 'bg-[var(--vtx-semanticWarnBg)] border-[var(--vtx-semanticWarnBorder)]'
                      : 'bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]'
                  }`}
                >
                  <div className="flex items-center justify-between border-b pb-2 mb-3">
                    <div>
                      <span className="font-extrabold text-[var(--vtx-textPrimary)] text-sm">{sensor.unitEconomicNumber}</span>
                      <span className="ml-2 text-xs font-mono text-[var(--vtx-textMuted)]">[{sensor.positionCode}]</span>
                    </div>
                    <span
                      className={`px-2 py-0.5 text-xs font-bold rounded-full ${
                        sensor.requiresDispatchLockout
                          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] animate-pulse'
                          : sensor.alertStatus !== 'NORMAL'
                          ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
                          : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      }`}
                    >
                      {sensor.alertStatus}
                    </span>
                  </div>

                  <div className="grid grid-cols-3 gap-2 text-center">
                    <div className="bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-2 rounded-lg">
                      <div className="text-[10px] text-[var(--vtx-textMuted)] uppercase font-semibold">Presión</div>
                      <div
                        className={`text-lg font-extrabold font-mono ${
                          sensor.currentPressurePsi < 85 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textPrimary)]'
                        }`}
                      >
                        {sensor.currentPressurePsi} <span className="text-[10px] font-normal">PSI</span>
                      </div>
                    </div>

                    <div className="bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-2 rounded-lg">
                      <div className="text-[10px] text-[var(--vtx-textMuted)] uppercase font-semibold">Temperatura</div>
                      <div
                        className={`text-lg font-extrabold font-mono ${
                          sensor.currentTemperatureCelsius > 80 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textPrimary)]'
                        }`}
                      >
                        {sensor.currentTemperatureCelsius}°C
                      </div>
                    </div>

                    <div className="bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-2 rounded-lg">
                      <div className="text-[10px] text-[var(--vtx-textMuted)] uppercase font-semibold">Batería</div>
                      <div className="text-lg font-extrabold font-mono text-[var(--vtx-textPrimary)]">
                        {sensor.batteryPercentage}%
                      </div>
                    </div>
                  </div>

                  <div className="mt-3 flex items-center justify-between text-[11px] text-[var(--vtx-textMuted)] border-t pt-2">
                    <span className="font-mono">MAC: {sensor.sensorMacAddress}</span>
                    <span>{new Date(sensor.telemetryTimestampUtc).toLocaleTimeString()}</span>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>

        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-sm">
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <Sliders className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
              Simulador de Telemetría IoT TPMS
            </h3>
            <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
              Transmisión de lecturas en frío y en marcha para prueba de detección de fuga rápida y bloqueo automático.
            </p>

            <form onSubmit={operations.handleSimulateTpms} className="space-y-3">
              <div>
                <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">MAC Sensor</label>
                <VortexInput
                  value={tpmsSimForm.sensorMacAddress}
                  onChange={(val) => setTpmsSimForm({ ...tpmsSimForm, sensorMacAddress: val })}
                  required
                />
              </div>

              <div className="grid grid-cols-2 gap-2">
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Presión (PSI)</label>
                  <VortexInput
                    type="number"
                    step="0.5"
                    value={tpmsSimForm.currentPressurePsi}
                    onChange={(val) => setTpmsSimForm({ ...tpmsSimForm, currentPressurePsi: parseFloat(val) })}
                    required
                  />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">Temperatura (°C)</label>
                  <VortexInput
                    type="number"
                    step="0.5"
                    value={tpmsSimForm.currentTemperatureCelsius}
                    onChange={(val) => setTpmsSimForm({ ...tpmsSimForm, currentTemperatureCelsius: parseFloat(val) })}
                    required
                  />
                </div>
              </div>

              <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg">
                <VortexCheckbox
                  checked={tpmsSimForm.isRapidLeakDetected}
                  onChange={(checked) => setTpmsSimForm({ ...tpmsSimForm, isRapidLeakDetected: checked })}
                  label="Simular Fuga Rápida (Pérdida Inminente)"
                />
              </div>

              <VortexButton
                variant="primary"
                type="submit"
                className="w-full mt-2"
              >
                Transmitir Telemetría TPMS
              </VortexButton>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
};
