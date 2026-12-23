import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  useVortexTheme, useVortexI18n,
} from '../../components/vortex';
import { CreateOrUpdateCommercialPricingRateMatrixPayload } from '../../types/modular-engine';

interface RateMatrixModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateOrUpdateCommercialPricingRateMatrixPayload;
  setForm: React.Dispatch<
    React.SetStateAction<CreateOrUpdateCommercialPricingRateMatrixPayload>
  >;
  onSubmit: (e: React.FormEvent) => void;
}

export const CommercialRateMatrixModal: React.FC<RateMatrixModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <VortexModal isOpen={isOpen} onClose={onClose} title="Nueva Matriz Tarifaria y Salarios">
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Tipo de Viaje
            </label>
            <VortexSelect
              value={form.travelType}
              onChange={(val) => setForm({ ...form, travelType: val })}
              options={[
                { value: 'LOCAL', label: 'Local' },
                { value: 'FORANEO', label: 'Foráneo' },
                { value: 'CIRCUITO', label: 'Circuito Dedicado' },
                { value: 'TRANSFRONTERIZO', label: 'Transfronterizo' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Tipo de Carga
            </label>
            <VortexSelect
              value={form.cargoType}
              onChange={(val) => setForm({ ...form, cargoType: val })}
              options={[
                { value: 'GENERAL', label: 'General' },
                { value: 'REFRIGERADA', label: 'Refrigerada' },
                { value: 'PELIGROSA_HAZMAT', label: 'Peligrosa / Hazmat' },
                { value: 'A GRANEL', label: 'A Granel' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Modalidad de Unidad
            </label>
            <VortexSelect
              value={form.tripModality}
              onChange={(val) => setForm({ ...form, tripModality: val })}
              options={[
                { value: 'SENCILLO', label: 'Sencillo' },
                { value: 'FULL_DOBLE', label: 'Full Doble' },
                { value: 'TORTON', label: 'Torton' },
                { value: 'RABON', label: 'Rabón' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Precio por Km ($)
            </label>
            <VortexInput
              type="number"
              step="0.1"
              value={form.pricePerKm}
              onChange={(val) => setForm({ ...form, pricePerKm: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Salario Operador / Km ($)
            </label>
            <VortexInput
              type="number"
              step="0.1"
              value={form.driverSalaryPerKm}
              onChange={(val) => setForm({ ...form, driverSalaryPerKm: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Cuota Fija Base ($)
            </label>
            <VortexInput
              type="number"
              value={form.fixedBaseRate}
              onChange={(val) => setForm({ ...form, fixedBaseRate: parseFloat(val) || 0 })}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              Margen Meta (%)
            </label>
            <VortexInput
              type="number"
              step="0.5"
              value={form.targetProfitMarginPercentage}
              onChange={(val) =>
                setForm({ ...form, targetProfitMarginPercentage: parseFloat(val) || 0 })
              }
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textSecondary }}>
              
              {t('Moneda')}
            </label>
            <VortexInput
              value={form.currency}
              onChange={(val) => setForm({ ...form, currency: val })}
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-2">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Matriz
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
