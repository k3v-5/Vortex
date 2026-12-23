import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import { CreateExtraordinaryReceiptRequest } from '../../types/modular-engine';

interface ExtraordinaryReceiptModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateExtraordinaryReceiptRequest;
  setForm: (val: CreateExtraordinaryReceiptRequest) => void;
  onSubmit: (e: React.FormEvent) => void;
}

export const ExtraordinaryReceiptModal: React.FC<ExtraordinaryReceiptModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  const netAmount = form.totalPerceptions - form.totalDeductions;
  const requiresSecurityToken = netAmount >= 10000;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Crear Recibo Extraordinario</>}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="No. Empleado:"
            value={form.employeeNumber}
            onChange={(val) => setForm({ ...form, employeeNumber: val })}
            required
          />
          <VortexInput
            label="ID Empleado:"
            type="number"
            value={form.employeeId}
            onChange={(val) => setForm({ ...form, employeeId: parseInt(val) || 0 })}
            required
          />
        </div>
        <VortexInput
          label="Nombre Trabajador:"
          value={form.employeeName}
          onChange={(val) => setForm({ ...form, employeeName: val })}
          required
        />
        <VortexTextarea
          label="Motivo / Justificación:"
          rows={2}
          value={form.reasonDescription}
          onChange={(val) => setForm({ ...form, reasonDescription: val })}
          required
        />
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Percepciones ($):"
            type="number"
            step="0.01"
            value={form.totalPerceptions}
            onChange={(val) =>
              setForm({ ...form, totalPerceptions: parseFloat(val) || 0 })
            }
            required
          />
          <VortexInput
            label="Deducciones ($):"
            type="number"
            step="0.01"
            value={form.totalDeductions}
            onChange={(val) =>
              setForm({ ...form, totalDeductions: parseFloat(val) || 0 })
            }
          />
        </div>
        {requiresSecurityToken && (
          <VortexInput
            label="Token Auditoría Requerido (Neto ≥ $10,000):"
            value={form.soxSecurityToken ?? ''}
            onChange={(val) => setForm({ ...form, soxSecurityToken: val })}
            placeholder="Token de Autorización..."
            required
          />
        )}
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton type="button" variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton type="submit" variant="primary">
            Emitir Recibo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
