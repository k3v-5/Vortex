import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import { CreateColdChainTripOrderDto } from '../../types/modular-engine';

interface ReeferColdChainTripModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  newTrip: CreateColdChainTripOrderDto;
  setNewTrip: React.Dispatch<React.SetStateAction<CreateColdChainTripOrderDto>>;
}

export const ReeferColdChainTripModal: React.FC<ReeferColdChainTripModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  newTrip,
  setNewTrip,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Orden de Cadena de Frío"
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="p-4 space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Folio Asignación"
            value={newTrip.assignmentOrderFolio}
            onChange={(val) => setNewTrip({ ...newTrip, assignmentOrderFolio: val })}
            required
          />
          <VortexInput
            label={t('Operador')}
            value={newTrip.operatorName}
            onChange={(val) => setNewTrip({ ...newTrip, operatorName: val })}
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label={t('Tractor')}
            value={newTrip.unitEconomicNumber}
            onChange={(val) => setNewTrip({ ...newTrip, unitEconomicNumber: val })}
            required
          />
          <VortexInput
            label={t('Caja / Remolque')}
            value={newTrip.trailerEconomicNumber}
            onChange={(val) => setNewTrip({ ...newTrip, trailerEconomicNumber: val })}
            required
          />
          <VortexInput
            label="ID Termógrafo"
            type="number"
            value={newTrip.reeferUnitAssetId}
            onChange={(val) => setNewTrip({ ...newTrip, reeferUnitAssetId: Number(val) })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label="Tipo de Mercancía Perecedera"
            value={newTrip.cargoType}
            onChange={(val) => setNewTrip({ ...newTrip, cargoType: val })}
            options={[
              { value: 'CARNE_CONGELADA', label: 'Carne Congelada (-18°C)' },
              { value: 'HELADOS', label: 'Helados y Congelados Extremos (-25°C)' },
              { value: 'LACTEOS', label: 'Lácteos y Derivados (2°C a 4°C)' },
              { value: 'FRUTAS_VERDURAS', label: 'Frutas y Verduras Frescas (8°C a 12°C)' },
              { value: 'FARMACEUTICO_VACUNAS', label: 'Farmacéutico / Vacunas (2°C a 8°C - GDP)' },
            ]}
          />
          <VortexSelect
            label="Modo de Operación"
            value={newTrip.requiredReeferMode}
            onChange={(val) => setNewTrip({ ...newTrip, requiredReeferMode: val })}
            options={[
              { value: 'CONTINUO', label: 'CONTINUO (Mandatorio Pharma/Carnes)' },
              { value: 'CYCLE_SENTRY_START_STOP', label: 'CYCLE-SENTRY (Ahorro Diésel)' },
            ]}
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="SetPoint (°C)"
            type="number"
            step="0.1"
            value={newTrip.targetSetPointCelsius}
            onChange={(val) => setNewTrip({ ...newTrip, targetSetPointCelsius: Number(val) })}
            required
          />
          <VortexInput
            label="Temp Mín (°C)"
            type="number"
            step="0.1"
            value={newTrip.minAllowedTemperatureCelsius}
            onChange={(val) => setNewTrip({ ...newTrip, minAllowedTemperatureCelsius: Number(val) })}
            required
          />
          <VortexInput
            label="Temp Máx (°C)"
            type="number"
            step="0.1"
            value={newTrip.maxAllowedTemperatureCelsius}
            onChange={(val) => setNewTrip({ ...newTrip, maxAllowedTemperatureCelsius: Number(val) })}
            required
          />
        </div>

        <VortexTextarea
          label="Observaciones de Calidad"
          value={newTrip.qualityObservationNotes || ''}
          onChange={(val) => setNewTrip({ ...newTrip, qualityObservationNotes: val })}
          rows={2}
        />

        <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            type="button"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
          >
            Iniciar Viaje Refrigerado
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
