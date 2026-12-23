import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import { CreatePreCoolingInspectionCertificateDto } from '../../types/modular-engine';

interface ReeferColdChainPreCoolModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  newPreCooling: CreatePreCoolingInspectionCertificateDto;
  setNewPreCooling: React.Dispatch<React.SetStateAction<CreatePreCoolingInspectionCertificateDto>>;
}

export const ReeferColdChainPreCoolModal: React.FC<ReeferColdChainPreCoolModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  newPreCooling,
  setNewPreCooling,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Emitir Certificado de Pre-Enfriado en Patio')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="p-4 space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label={t('Caja / Remolque')}
            value={newPreCooling.trailerEconomicNumber}
            onChange={(val) => setNewPreCooling({ ...newPreCooling, trailerEconomicNumber: val })}
            className="font-bold"
            required
          />
          <VortexInput
            label="Termógrafo"
            value={newPreCooling.reeferEquipmentCode}
            onChange={(val) => setNewPreCooling({ ...newPreCooling, reeferEquipmentCode: val })}
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Temp Inicial (°C)"
            type="number"
            step="0.1"
            value={newPreCooling.initialBoxTemperatureCelsius}
            onChange={(val) => setNewPreCooling({ ...newPreCooling, initialBoxTemperatureCelsius: Number(val) })}
            className="font-mono"
            required
          />
          <VortexInput
            label="Temp Lograda (°C)"
            type="number"
            step="0.1"
            value={newPreCooling.finalPreCoolTemperatureCelsius}
            onChange={(val) => setNewPreCooling({ ...newPreCooling, finalPreCoolTemperatureCelsius: Number(val) })}
            className="font-mono font-bold text-[var(--vtx-accentPrimary)]"
            required
          />
          <VortexInput
            label="Duración (min)"
            type="number"
            value={newPreCooling.preCoolingDurationMinutes}
            onChange={(val) => setNewPreCooling({ ...newPreCooling, preCoolingDurationMinutes: Number(val) })}
            className="font-mono"
            required
          />
        </div>

        <div className="space-y-2 py-2 bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
          <span className="text-xs font-bold text-[var(--vtx-textPrimary)] block">Checklist de Hermeticidad Física:</span>
          <VortexCheckbox
            label="Empaques y sellos herméticos de puertas intactos"
            checked={newPreCooling.areDoorSealsIntact}
            onChange={(checked) => setNewPreCooling({ ...newPreCooling, areDoorSealsIntact: checked })}
          />
          <VortexCheckbox
            label="Ductos de aire / cortinas hawaianas instaladas"
            checked={newPreCooling.areAirChutesInstalledAndFunctional}
            onChange={(checked) => setNewPreCooling({ ...newPreCooling, areAirChutesInstalledAndFunctional: checked })}
          />
          <VortexCheckbox
            label="Piso acanalado limpio para retorno de aire"
            checked={newPreCooling.isFloorGroovedForAirflow}
            onChange={(checked) => setNewPreCooling({ ...newPreCooling, isFloorGroovedForAirflow: checked })}
          />
        </div>

        <VortexInput
          label="Nombre Completo del Inspector"
          value={newPreCooling.inspectorFullName}
          onChange={(val) => setNewPreCooling({ ...newPreCooling, inspectorFullName: val })}
          required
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
            Emitir y Certificar Caja
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
