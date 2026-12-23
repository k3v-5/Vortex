import React from 'react';
import {
  Compass,
  Gauge,
  ShieldAlert,
  Send,
  Sliders,
  Truck,
} from 'lucide-react';
import { VortexButton } from '../../components/vortex';
import { VehiclePositionFixItem } from './types';

interface TelemetryCanBusCardProps {
  selectedUnit: VehiclePositionFixItem | null;
  loading: boolean;
  onSimulatePulse: (deltaSpeed: number, triggerPanic?: boolean) => void;
}

export const TelemetryCanBusCard: React.FC<TelemetryCanBusCardProps> = ({
  selectedUnit,
  loading,
  onSimulatePulse,
}) => {
  if (!selectedUnit) {
    return (
      <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-8 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] text-center text-[var(--vtx-textMuted)]">
        <Truck className="w-12 h-12 mx-auto mb-2 opacity-30" />
        <p>Select a vehicle from the table to inspect real-time engine telemetry.</p>
      </div>
    );
  }

  return (
    <div className="bg-[var(--vtx-bgSurface)] bg-[var(--vtx-bgElevated)] p-6 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] shadow-sm space-y-6">
      <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] pb-4">
        <div>
          <h3 className="font-bold text-lg text-[var(--vtx-textPrimary)]">
            CAN Bus Engine Telemetry: {selectedUnit.unitEconomicNumber}
          </h3>
          <p className="text-xs text-[var(--vtx-textMuted)]">Real-time telemetry streaming via SAE J1939 protocol</p>
        </div>
        <span className={`px-2 py-1 rounded text-xs font-bold ${
          selectedUnit.isMoving ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
        }`}>
          {selectedUnit.isMoving ? 'MOVIMIENTO' : 'DETENIDA'}
        </span>
      </div>

      <div className="text-center bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)]">
        <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider">Digital Speedometer</span>
        <div className="text-4xl font-black font-mono mt-1 text-[var(--vtx-textPrimary)]">
          {selectedUnit.speedKmH.toFixed(1)} <span className="text-sm font-normal text-[var(--vtx-textMuted)]">km/h</span>
        </div>
        <div className="w-full bg-[var(--vtx-bgSubtle)] h-2 rounded-full mt-3 overflow-hidden">
          <div
            className={`h-full transition-all duration-500 ${
              selectedUnit.speedKmH > 95
                ? 'bg-[var(--vtx-semanticCritText)]'
                : selectedUnit.speedKmH > 80
                ? 'bg-[var(--vtx-semanticWarnText)]'
                : 'bg-[var(--vtx-accentPrimary)]'
            }`}
            style={{ width: `${Math.min(100, (selectedUnit.speedKmH / 120) * 100)}%` }}
          />
        </div>
      </div>

      <div className="grid grid-cols-2 gap-3 text-sm">
        <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-lg">
          <span className="text-xs text-[var(--vtx-textMuted)]">Cumulative Odometer</span>
          <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">
            {selectedUnit.engineMetrics ? `${selectedUnit.engineMetrics.odometerKm.toLocaleString()} km` : 'N/A'}
          </p>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-lg">
          <span className="text-xs text-[var(--vtx-textMuted)]">Engine Speed</span>
          <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">
            {selectedUnit.engineMetrics ? `${selectedUnit.engineMetrics.engineRpm} RPM` : 'N/A'}
          </p>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-lg">
          <span className="text-xs text-[var(--vtx-textMuted)]">Diesel Tank</span>
          <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">
            {selectedUnit.engineMetrics ? `${selectedUnit.engineMetrics.fuelLevelPercent.toFixed(1)}%` : 'N/A'}
          </p>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-lg">
          <span className="text-xs text-[var(--vtx-textMuted)]">Battery Voltage</span>
          <p className={`font-mono font-bold ${
            (selectedUnit.engineMetrics?.batteryVoltage ?? 12.5) < 11.5 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textPrimary)]'
          }`}>
            {selectedUnit.engineMetrics ? `${selectedUnit.engineMetrics.batteryVoltage.toFixed(1)} V` : 'N/A'}
          </p>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-lg">
          <span className="text-xs text-[var(--vtx-textMuted)]">Coolant Temp</span>
          <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">
            {selectedUnit.engineMetrics ? `${selectedUnit.engineMetrics.coolantTemperatureCelsius.toFixed(1)} °C` : 'N/A'}
          </p>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSurface)] rounded-lg">
          <span className="text-xs text-[var(--vtx-textMuted)]">Compass Heading</span>
          <p className="font-mono font-bold text-[var(--vtx-textPrimary)]">
            {selectedUnit.headingDegrees}° <Compass className="w-3.5 h-3.5 inline text-[var(--vtx-semanticCryoText)] ml-1" />
          </p>
        </div>
      </div>

      <div className="pt-4 border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)]">
        <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase tracking-wider mb-3 flex items-center gap-1.5">
          <Sliders className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
          IoT Telemetry Control & Diagnostics
        </h4>

        <div className="grid grid-cols-2 gap-2">
          <VortexButton
            variant="secondary"
            size="xs"
            icon={Send}
            onClick={() => onSimulatePulse(10.0, false)}
            loading={loading} disabled={loading}
          >
            Accelerate (+10 km/h)
          </VortexButton>

          <VortexButton
            variant="secondary"
            size="xs"
            onClick={() => onSimulatePulse(-15.0, false)}
            loading={loading} disabled={loading}
          >
            Brake (-15 km/h)
          </VortexButton>

          <VortexButton
            variant="secondary"
            size="xs"
            icon={Gauge}
            onClick={() => onSimulatePulse(40.0, false)}
            loading={loading} disabled={loading}
          >
            Overspeed Alert
          </VortexButton>

          <div className="col-span-2">
            <VortexButton
              variant="danger"
              size="xs"
              icon={ShieldAlert}
              onClick={() => onSimulatePulse(0.0, true)}
              loading={loading} disabled={loading}
              className="w-full justify-center"
            >
              ACTIVETE PANIC SOS ALERT
            </VortexButton>
          </div>
        </div>
      </div>
    </div>
  );
};
