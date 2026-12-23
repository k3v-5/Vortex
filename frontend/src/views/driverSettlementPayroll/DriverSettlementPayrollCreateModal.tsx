import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CreateDriverPayrollSettlementDto } from '../../types/modular-engine';

interface DriverSettlementPayrollCreateModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: CreateDriverPayrollSettlementDto;
  onChange: React.Dispatch<React.SetStateAction<CreateDriverPayrollSettlementDto>>;
  loading: boolean;
}

export const DriverSettlementPayrollCreateModal: React.FC<DriverSettlementPayrollCreateModalProps> = ({
  isOpen,
  onClose,
  onSubmit,
  form,
  onChange,
  loading,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={t('Crear Nueva Liquidación de Operador')}
      maxWidthClass="max-w-2xl"
    >
      <p className="text-xs text-[var(--vtx-textMuted)] mb-4">Captura de parámetros de viaje, kilometraje, consumo de diésel y retenciones.</p>

      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3 text-xs">
          <VortexInput
            label="Nombre Operador *"
            value={form.driverFullName}
            onChange={(val) => onChange({ ...form, driverFullName: val })}
            required
          />
          <VortexInput
            label="RFC Operador *"
            className="font-mono uppercase"
            value={form.driverRfc}
            onChange={(val) => onChange({ ...form, driverRfc: val })}
            required
          />
          <VortexInput
            label="Tractor Económico *"
            value={form.tractorUnitCode}
            onChange={(val) => onChange({ ...form, tractorUnitCode: val })}
            required
          />
          <VortexInput
            label="Número de Viajes *"
            type="number"
            value={String(form.tripsCount)}
            onChange={(val) => onChange({ ...form, tripsCount: Number(val) })}
            required
          />
          <VortexInput
            label="Km Cargados"
            type="number"
            value={String(form.totalLoadedKm)}
            onChange={(val) => onChange({ ...form, totalLoadedKm: Number(val) })}
          />
          <VortexInput
            label="Km Vacíos"
            type="number"
            value={String(form.totalEmptyKm)}
            onChange={(val) => onChange({ ...form, totalEmptyKm: Number(val) })}
          />
          <VortexInput
            label="Litros Diésel Consumidos"
            type="number"
            value={String(form.actualDieselLiters)}
            onChange={(val) => onChange({ ...form, actualDieselLiters: Number(val) })}
          />
          <VortexInput
            label="Meta Rendimiento (km/L)"
            type="number"
            step="0.01"
            value={String(form.targetYieldKmPerLiter)}
            onChange={(val) => onChange({ ...form, targetYieldKmPerLiter: Number(val) })}
          />
          <VortexInput
            label="Sueldo Base Viaje"
            type="number"
            value={String(form.tripBaseSalary)}
            onChange={(val) => onChange({ ...form, tripBaseSalary: Number(val) })}
          />
          <VortexInput
            label="Comisión por Kms"
            type="number"
            value={String(form.mileageCommissions)}
            onChange={(val) => onChange({ ...form, mileageCommissions: Number(val) })}
          />
          <VortexInput
            label="Amortización Anticipos"
            type="number"
            value={String(form.advanceAmortizations)}
            onChange={(val) => onChange({ ...form, advanceAmortizations: Number(val) })}
          />
          <VortexInput
            label="Retenciones Fiscales (ISR)"
            type="number"
            value={String(form.taxWithholdings)}
            onChange={(val) => onChange({ ...form, taxWithholdings: Number(val) })}
          />
        </div>

        <VortexTextarea
          label={t('Observaciones')}
          value={form.notes || ''}
          onChange={(val) => onChange({ ...form, notes: val })}
          rows={2}
        />

        <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            type="submit"
            loading={loading} disabled={loading}
          >
            Guardar & Calcular
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
