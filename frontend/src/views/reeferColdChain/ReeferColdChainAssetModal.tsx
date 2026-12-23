import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { CreateReeferUnitAssetDto } from '../../types/modular-engine';

interface ReeferColdChainAssetModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  newAsset: CreateReeferUnitAssetDto;
  setNewAsset: React.Dispatch<React.SetStateAction<CreateReeferUnitAssetDto>>;
}

export const ReeferColdChainAssetModal: React.FC<ReeferColdChainAssetModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  newAsset,
  setNewAsset,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Nuevo Termógrafo Reefer"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="p-4 space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Código Equipo"
            value={newAsset.equipmentCode}
            onChange={(val) => setNewAsset({ ...newAsset, equipmentCode: val })}
            className="font-bold"
            placeholder="ej. TH-505"
            required
          />
          <VortexInput
            label={t('Número de Serie')}
            value={newAsset.serialNumber}
            onChange={(val) => setNewAsset({ ...newAsset, serialNumber: val })}
            placeholder="TK-SN-12345"
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexSelect
            label={t('Marca')}
            value={newAsset.brand}
            onChange={(val) => setNewAsset({ ...newAsset, brand: val })}
            options={[
              { value: 'THERMO_KING', label: 'Thermo King' },
              { value: 'CARRIER_TRANSICOLD', label: 'Carrier Transicold' },
              { value: 'DAIKIN', label: 'Daikin' },
            ]}
          />
          <VortexInput
            label={t('Modelo')}
            value={newAsset.model}
            onChange={(val) => setNewAsset({ ...newAsset, model: val })}
            placeholder="Precedent S-600 / Vector 8500"
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-4">
          <VortexInput
            label="Año Modelo"
            type="number"
            value={newAsset.modelYear}
            onChange={(val) => setNewAsset({ ...newAsset, modelYear: Number(val) })}
            required
          />
          <VortexInput
            label="Tanque Aux (L)"
            type="number"
            value={newAsset.auxiliaryTankCapacityLiters}
            onChange={(val) => setNewAsset({ ...newAsset, auxiliaryTankCapacityLiters: Number(val) })}
            required
          />
          <VortexInput
            label="Horómetro (hrs)"
            type="number"
            value={newAsset.engineHoursAccumulated}
            onChange={(val) => setNewAsset({ ...newAsset, engineHoursAccumulated: Number(val) })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Caja Asignada"
            value={newAsset.assignedTrailerEconomicNumber}
            onChange={(val) => setNewAsset({ ...newAsset, assignedTrailerEconomicNumber: val })}
            className="font-semibold"
            placeholder="ej. R-301"
          />
          <VortexInput
            label="Módem IoT IMEI"
            value={newAsset.telematicsModemImei}
            onChange={(val) => setNewAsset({ ...newAsset, telematicsModemImei: val })}
            className="font-mono text-xs"
            placeholder={t('15 dígitos')}
          />
        </div>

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
            Guardar Activo Reefer
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
