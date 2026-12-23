import { FormEvent } from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type { ReturnFormState } from './employeeUniformTypes';

interface EmployeeUniformReturnModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: FormEvent) => void;
  form: ReturnFormState;
  setForm: React.Dispatch<React.SetStateAction<ReturnFormState>>;
}

export function EmployeeUniformReturnModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
}: EmployeeUniformReturnModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Acta de Devolución & Finiquito</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="ID Colaborador"
            type="number"
            required
            value={form.employeeId}
            onChange={(val) => setForm({ ...form, employeeId: Number(val) })}
          />
          <VortexInput
            label="Número de Nómina"
            required
            value={form.employeeNumber}
            onChange={(val) => setForm({ ...form, employeeNumber: val })}
          />
        </div>

        <VortexInput
          label={t('Nombre Colaborador')}
          required
          value={form.employeeName}
          onChange={(val) => setForm({ ...form, employeeName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Motivo de Devolución"
            value={form.reason}
            onChange={(val) => setForm({ ...form, reason: val })}
            options={[
              { value: 'BajaLaboralFiniquito', label: 'Baja Laboral (Finiquito)' },
              { value: 'RenovacionCiclo', label: 'Renovación Periódica' },
              { value: 'CambioTalla', label: 'Cambio de Talla' },
              { value: 'BajaPorIncapacidad', label: 'Incapacidad Prolongada' },
            ]}
          />
          <VortexSelect
            label="Disposición de Seguridad"
            value={form.securityDisposition}
            onChange={(val) => setForm({ ...form, securityDisposition: val })}
            options={[
              { value: 'DestruccionInsignias', label: 'Destrucción Insignias Seguridad' },
              { value: 'LavadoYReutilizacion', label: 'Lavado y Reutilización' },
              { value: 'BajaTotalDesecho', label: 'Desecho Total' },
            ]}
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Prendas Esperadas"
            type="number"
            min="0"
            required
            value={form.totalItemsExpected}
            onChange={(val) => setForm({ ...form, totalItemsExpected: Number(val) })}
          />
          <VortexInput
            label="Prendas Devueltas"
            type="number"
            min="0"
            required
            value={form.totalItemsReturned}
            onChange={(val) => setForm({ ...form, totalItemsReturned: Number(val) })}
          />
          <VortexInput
            label="Faltantes / Daño"
            type="number"
            min="0"
            required
            value={form.totalItemsMissingOrDamaged}
            onChange={(val) => setForm({ ...form, totalItemsMissingOrDamaged: Number(val) })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Costo Faltante ($MXN)"
            type="number"
            step="0.01"
            required
            value={form.missingItemsCost}
            onChange={(val) => setForm({ ...form, missingItemsCost: Number(val) })}
          />
          <VortexInput
            label="Inspector Patrimonial"
            required
            value={form.inspectorUserId}
            onChange={(val) => setForm({ ...form, inspectorUserId: val })}
          />
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="Autorizar retención / descuento en nómina o finiquito laboral"
            checked={form.isPayrollDeductionAuthorized}
            onChange={(checked) => setForm({ ...form, isPayrollDeductionAuthorized: checked })}
          />
        </div>

        <VortexTextarea
          label={t('Observaciones')}
          value={form.remarks || ''}
          onChange={(val) => setForm({ ...form, remarks: val })}
          rows={2}
        />

        <div className="flex justify-end gap-2 pt-4 border-t">
          <VortexButton
            variant="secondary"
            type="button"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="danger"
            type="submit"
          >
            Registrar Devolución & Aplicar Regla Tenant
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
