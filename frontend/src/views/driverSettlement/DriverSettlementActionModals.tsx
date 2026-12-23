import React from 'react';
import { VortexModal, VortexButton, VortexInput, useVortexI18n } from '../../components/vortex';
import { CalculateFuelEconomyDto } from '../../types/modular-engine';

interface FuelModalProps {
  isOpen: boolean;
  onClose: () => void;
  fuelEval: CalculateFuelEconomyDto;
  setFuelEval: React.Dispatch<React.SetStateAction<CalculateFuelEconomyDto>>;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const FuelModal: React.FC<FuelModalProps> = ({
  isOpen,
  onClose,
  fuelEval,
  setFuelEval,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Evaluar Rendimiento Diésel')}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <VortexInput
          label="Litros Reales Consumidos: *"
          type="number"
          step="0.1"
          className="font-mono"
          required
          value={String(fuelEval.totalDieselLitersReal)}
          onChange={(val) => setFuelEval({ ...fuelEval, totalDieselLitersReal: Number(val) })}
        />

        <VortexInput
          label="Precio por Litro Diésel ($): *"
          type="number"
          step="0.01"
          className="font-mono"
          required
          value={String(fuelEval.fuelPricePerLiter)}
          onChange={(val) => setFuelEval({ ...fuelEval, fuelPricePerLiter: Number(val) })}
        />

        <div className="p-3 bg-[var(--vtx-semanticWarnBg)] rounded-lg text-[var(--vtx-semanticWarnText)] text-xs">
          Se contrastará con la meta de rendimiento de combustible configurada en las políticas operativas de la empresa. Se calculará automáticamente el bono o la deducción.
        </div>

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Evaluar y Aplicar
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface DisburseModalProps {
  isOpen: boolean;
  onClose: () => void;
  bankReference: string;
  setBankReference: (val: string) => void;
  onSubmit: (e: React.FormEvent) => Promise<void>;
}

export const DisburseModal: React.FC<DisburseModalProps> = ({
  isOpen,
  onClose,
  bankReference,
  setBankReference,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Dispersión de Pago Bancario')}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <VortexInput
          label="Referencia Bancaria / Folio SPEI: *"
          className="font-mono"
          required
          value={bankReference}
          onChange={setBankReference}
        />

        <div className="p-3 bg-[var(--vtx-semanticOkBg)] rounded-lg text-[var(--vtx-semanticOkText)] text-xs">
          Se registrará la liquidación en estatus PAGADO con la póliza contable correspondiente.
        </div>

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="success" type="submit">
            
            {t('Confirmar Dispersión')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
