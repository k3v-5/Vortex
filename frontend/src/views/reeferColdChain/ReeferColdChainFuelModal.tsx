import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import { RegisterReeferFuelVoucherDto } from '../../types/modular-engine';

interface ReeferColdChainFuelModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  newFuelVoucher: RegisterReeferFuelVoucherDto;
  setNewFuelVoucher: React.Dispatch<React.SetStateAction<RegisterReeferFuelVoucherDto>>;
}

export const ReeferColdChainFuelModal: React.FC<ReeferColdChainFuelModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  newFuelVoucher,
  setNewFuelVoucher,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Liquidar Carga de Diésel Thermo')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="p-4 space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Termógrafo"
            value={newFuelVoucher.reeferEquipmentCode}
            onChange={(val) => setNewFuelVoucher({ ...newFuelVoucher, reeferEquipmentCode: val })}
            className="font-bold"
            required
          />
          <VortexInput
            label={t('Remolque')}
            value={newFuelVoucher.trailerEconomicNumber}
            onChange={(val) => setNewFuelVoucher({ ...newFuelVoucher, trailerEconomicNumber: val })}
            required
          />
        </div>

        <VortexInput
          label={t('Operador')}
          value={newFuelVoucher.operatorName}
          onChange={(val) => setNewFuelVoucher({ ...newFuelVoucher, operatorName: val })}
          required
        />

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Horómetro Inicial"
            type="number"
            step="0.1"
            value={newFuelVoucher.initialEngineHours}
            onChange={(val) => setNewFuelVoucher({ ...newFuelVoucher, initialEngineHours: Number(val) })}
            className="font-mono"
            required
          />
          <VortexInput
            label="Horómetro Final"
            type="number"
            step="0.1"
            value={newFuelVoucher.finalEngineHours}
            onChange={(val) => setNewFuelVoucher({ ...newFuelVoucher, finalEngineHours: Number(val) })}
            className="font-mono"
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-4">
          <VortexInput
            label="Litros Cargados"
            type="number"
            step="0.1"
            value={newFuelVoucher.loadedLiters}
            onChange={(val) => setNewFuelVoucher({ ...newFuelVoucher, loadedLiters: Number(val) })}
            className="font-mono font-bold text-[var(--vtx-semanticWarnText)]"
            required
          />
          <VortexInput
            label="Precio Unitario ($)"
            type="number"
            step="0.1"
            value={newFuelVoucher.fuelUnitPrice}
            onChange={(val) => setNewFuelVoucher({ ...newFuelVoucher, fuelUnitPrice: Number(val) })}
            className="font-mono"
            required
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
            Calcular y Liquidar Vale
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
