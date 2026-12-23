import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import { IngestReeferTelemetryDto } from '../../types/modular-engine';

interface ReeferColdChainTelemetryModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  newTelemetry: IngestReeferTelemetryDto;
  setNewTelemetry: React.Dispatch<React.SetStateAction<IngestReeferTelemetryDto>>;
}

export const ReeferColdChainTelemetryModal: React.FC<ReeferColdChainTelemetryModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  newTelemetry,
  setNewTelemetry,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Simular Ingesta de Telemetría IoT"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="p-4 space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Sonda Aire Retorno (°C)"
            type="number"
            step="0.1"
            value={newTelemetry.returnAirTempCelsius}
            onChange={(val) => setNewTelemetry({ ...newTelemetry, returnAirTempCelsius: Number(val) })}
            className="font-bold font-mono"
            required
          />
          <VortexInput
            label="Sonda Aire Descarga (°C)"
            type="number"
            step="0.1"
            value={newTelemetry.dischargeAirTempCelsius}
            onChange={(val) => setNewTelemetry({ ...newTelemetry, dischargeAirTempCelsius: Number(val) })}
            className="font-mono"
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Nivel Diésel Thermo (%)"
            type="number"
            value={newTelemetry.fuelLevelPercent}
            onChange={(val) => setNewTelemetry({ ...newTelemetry, fuelLevelPercent: Number(val) })}
            className="font-mono"
            required
          />
          <VortexSelect
            label="Modo de Operación"
            value={newTelemetry.operatingMode}
            onChange={(val) => setNewTelemetry({ ...newTelemetry, operatingMode: val })}
            options={[
              { value: 'COOL', label: 'COOL (Enfriando)' },
              { value: 'DEFROST', label: 'DEFROST (Descongelamiento)' },
              { value: 'HEAT', label: 'HEAT (Calefacción)' },
              { value: 'STANDBY', label: 'STANDBY' },
            ]}
          />
        </div>

        <div className="flex items-center gap-6 py-2">
          <VortexCheckbox
            label="Sensor Puerta Abierta"
            checked={newTelemetry.isDoorOpen}
            onChange={(checked) => setNewTelemetry({ ...newTelemetry, isDoorOpen: checked })}
          />

          <VortexCheckbox
            label="Activar Alarma Controlador"
            checked={newTelemetry.isAlarmActive}
            onChange={(checked) => setNewTelemetry({ ...newTelemetry, isAlarmActive: checked })}
          />
        </div>

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            type="button"
            onClick={onClose}
          >
            
            {t('Cerrar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Enviar Paquete AVL
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
