import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  FuelStorageTankDto,
  CreateFuelStorageTankRequest,
  UpdateTankTelemetryRequest,
} from '../../types/modular-engine';

interface FuelManagementTankModalsProps {
  showTankModal: boolean;
  onCloseTankModal: () => void;
  tankForm: CreateFuelStorageTankRequest;
  onTankFormChange: (form: CreateFuelStorageTankRequest) => void;
  onCreateTank: (e: React.FormEvent) => void;

  showTelemetryModal: boolean;
  onCloseTelemetryModal: () => void;
  selectedTank: FuelStorageTankDto | null;
  telemetryForm: UpdateTankTelemetryRequest;
  onTelemetryFormChange: (form: UpdateTankTelemetryRequest) => void;
  onUpdateTelemetry: (e: React.FormEvent) => void;
}

export const FuelManagementTankModals: React.FC<FuelManagementTankModalsProps> = ({
  showTankModal,
  onCloseTankModal,
  tankForm,
  onTankFormChange,
  onCreateTank,
  showTelemetryModal,
  onCloseTelemetryModal,
  selectedTank,
  telemetryForm,
  onTelemetryFormChange,
  onUpdateTelemetry,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showTankModal && (
        <VortexModal
          isOpen={true}
          onClose={onCloseTankModal}
          title="Registrar Tanque de Autoconsumo"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={onCreateTank} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Código de Tanque</label>
                <VortexInput
                  required
                  value={tankForm.tankCode}
                  onChange={(val) => onTankFormChange({ ...tankForm, tankCode: val })}
                  placeholder="ej. TNK-GDL-01"
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Tipo Combustible</label>
                <VortexSelect
                  value={tankForm.fuelType}
                  onChange={(val) => onTankFormChange({ ...tankForm, fuelType: val })}
                  options={[
                    { value: 'DIESEL_AUTOMOTRIZ_UBA', label: 'Diésel UBA' },
                    { value: 'UREA_DEF', label: 'Urea Líquida DEF' },
                    { value: 'DIESEL_INDUSTRIAL', label: 'Diésel Industrial' },
                  ]}
                />
              </div>
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">{t('Nombre Descriptivo')}</label>
              <VortexInput
                required
                value={tankForm.tankName}
                onChange={(val) => onTankFormChange({ ...tankForm, tankName: val })}
                placeholder="ej. Tanque Principal Patio Guadalajara"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Capacidad Total (L)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(tankForm.totalCapacityLiters)}
                  onChange={(val) => onTankFormChange({ ...tankForm, totalCapacityLiters: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Mínimo Seguridad (L)</label>
                <VortexInput
                  type="number"
                  required
                  value={String(tankForm.safetyMinimumLiters)}
                  onChange={(val) => onTankFormChange({ ...tankForm, safetyMinimumLiters: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseTankModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Guardar Tanque
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTelemetryModal && selectedTank && (
        <VortexModal
          isOpen={true}
          onClose={onCloseTelemetryModal}
          title={<>Lectura Sonda Telemetría: {selectedTank.tankCode}</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onUpdateTelemetry} className="space-y-4">
            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Volumen Actual Medido (Litros)</label>
              <VortexInput
                type="number"
                required
                value={String(telemetryForm.currentVolumeLiters)}
                onChange={(val) => onTelemetryFormChange({ ...telemetryForm, currentVolumeLiters: parseFloat(val) || 0 })}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">Temperatura (°C)</label>
              <VortexInput
                type="number"
                step="0.1"
                required
                value={String(telemetryForm.currentTemperatureCelsius)}
                onChange={(val) => onTelemetryFormChange({ ...telemetryForm, currentTemperatureCelsius: parseFloat(val) || 0 })}
              />
            </div>

            <div>
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)] block mb-1">
                Nivel de Agua en Fondo (mm)
              </label>
              <VortexInput
                type="number"
                step="0.1"
                required
                value={String(telemetryForm.waterHeightMm)}
                onChange={(val) => onTelemetryFormChange({ ...telemetryForm, waterHeightMm: parseFloat(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseTelemetryModal}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Actualizar Sonda
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
