import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  UpsertProductivityBonusRequest,
  UpsertBenefitPackageRequest,
  UpsertFleetGroupDeductionRequest,
} from '../../types/modular-engine';
import { positionCategoryOptions, frequencyOptions } from './types';

interface BonusModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: UpsertProductivityBonusRequest;
  setForm: (val: UpsertProductivityBonusRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const BonusModal: React.FC<BonusModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Regla de Bono de Rendimiento</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código Bono:"
            value={form.bonusCode}
            onChange={(val) => setForm({ ...form, bonusCode: val })}
            required
          />
          <VortexSelect
            label="Categoría Puesto:"
            value={form.positionCategory}
            options={positionCategoryOptions}
            onChange={(val) => setForm({ ...form, positionCategory: String(val) })}
          />
        </div>
        <VortexInput
          label="Nombre Bono:"
          value={form.bonusName}
          onChange={(val) => setForm({ ...form, bonusName: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Métrica:"
            value={form.calculationMetric}
            onChange={(val) => setForm({ ...form, calculationMetric: val })}
            required
          />
          <VortexInput
            label="Umbral Meta:"
            type="number"
            step="0.01"
            value={form.targetThreshold}
            onChange={(val) => setForm({ ...form, targetThreshold: parseFloat(val) || 0 })}
            required
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Monto Base ($):"
            type="number"
            value={form.baseBonusAmount}
            onChange={(val) => setForm({ ...form, baseBonusAmount: parseFloat(val) || 0 })}
            required
          />
          <VortexInput
            label="Sobrecumplimiento ($):"
            type="number"
            value={form.overachievementBonusAmount}
            onChange={(val) => setForm({ ...form, overachievementBonusAmount: parseFloat(val) || 0 })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar Bono
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface BenefitModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: UpsertBenefitPackageRequest;
  setForm: (val: UpsertBenefitPackageRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const BenefitModal: React.FC<BenefitModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Paquete de Prestaciones Corporativas</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Código Paquete:"
            value={form.packageCode}
            onChange={(val) => setForm({ ...form, packageCode: val })}
            required
          />
          <VortexInput
            label={t('Categoría:')}
            value={form.applicableCategory}
            onChange={(val) => setForm({ ...form, applicableCategory: val })}
            required
          />
        </div>
        <VortexInput
          label="Nombre Paquete:"
          value={form.packageName}
          onChange={(val) => setForm({ ...form, packageName: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Vales Despensa ($/mes):"
            type="number"
            value={form.groceryVoucherMonthlyAmount}
            onChange={(val) => setForm({ ...form, groceryVoucherMonthlyAmount: parseFloat(val) || 0 })}
            required
          />
          <VortexInput
            label="Fondo Ahorro (%):"
            type="number"
            step="0.1"
            value={form.savingsFundEmployerMatchPercentage}
            onChange={(val) =>
              setForm({ ...form, savingsFundEmployerMatchPercentage: parseFloat(val) || 0 })
            }
            required
          />
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar Paquete
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface DeductionModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: UpsertFleetGroupDeductionRequest;
  setForm: (val: UpsertFleetGroupDeductionRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const DeductionModal: React.FC<DeductionModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Deducción Masiva de Flotilla</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Clave Deducción:"
            value={form.deductionCode}
            onChange={(val) => setForm({ ...form, deductionCode: val })}
            required
          />
          <VortexInput
            label="Grupo Objetivo:"
            value={form.targetGroup}
            onChange={(val) => setForm({ ...form, targetGroup: val })}
            required
          />
        </div>
        <VortexInput
          label="Nombre Concepto:"
          value={form.deductionName}
          onChange={(val) => setForm({ ...form, deductionName: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Importe ($) o %:"
            type="number"
            step="0.01"
            value={form.amountOrPercentage}
            onChange={(val) => setForm({ ...form, amountOrPercentage: parseFloat(val) || 0 })}
            required
          />
          <VortexSelect
            label="Frecuencia:"
            value={form.frequency}
            options={frequencyOptions}
            onChange={(val) => setForm({ ...form, frequency: String(val) })}
          />
        </div>
        <VortexInput
          label="Token Auditoría de Seguridad (opcional / según política):"
          value={form.soxSecurityToken ?? ''}
          onChange={(val) => setForm({ ...form, soxSecurityToken: val })}
          placeholder="Token de Autorización..."
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Guardar Deducción
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
