import React from 'react';
import type {
  ExtraordinaryExpenseDto,
  CreateExtraordinaryExpenseDto,
  ExpenseConceptCatalogDto,
} from './types';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';

interface NewExpenseModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateExtraordinaryExpenseDto;
  setForm: React.Dispatch<React.SetStateAction<CreateExtraordinaryExpenseDto>>;
  concepts: ExpenseConceptCatalogDto[];
  onSubmit: (e: React.FormEvent) => void;
}

export const NewExpenseModal: React.FC<NewExpenseModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  concepts,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Registrar Gasto Extraordinario de Ruta</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <VortexSelect
            label="Concepto de Gasto"
            value={String(form.conceptId)}
            onChange={(val) => {
              const cid = Number(val);
              const c = concepts.find((x) => x.id === cid);
              setForm({
                ...form,
                conceptId: cid,
                conceptName: c ? c.name : 'Báscula Federal',
              });
            }}
            options={concepts.map((c) => ({ value: String(c.id), label: c.name }))}
          />

          <VortexInput
            label="Monto ($ MXN)"
            type="number"
            step="0.01"
            required
            value={String(form.amount)}
            onChange={(val) => setForm({ ...form, amount: Number(val) || 0 })}
          />
        </div>

        <VortexInput
          label={t('Operador')}
          required
          value={form.driverFullName}
          onChange={(val) => setForm({ ...form, driverFullName: val })}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Tractocamión / Unidad"
            value={form.tractorUnitCode}
            onChange={(val) => setForm({ ...form, tractorUnitCode: val })}
          />
          <VortexInput
            label={t('Folio de Viaje')}
            value={form.tripFolio}
            onChange={(val) => setForm({ ...form, tripFolio: val })}
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Fecha del Gasto"
            type="date"
            required
            value={form.expenseDateUtc}
            onChange={(val) => setForm({ ...form, expenseDateUtc: val })}
          />
          <VortexSelect
            label={t('Tipo de Movimiento')}
            value={String(form.expenseType)}
            onChange={(val) => setForm({ ...form, expenseType: Number(val) })}
            options={[
              { value: '1', label: 'Gasto / Percepción (+)' },
              { value: '-1', label: 'Deducción / Descuento (-)' },
            ]}
          />
        </div>

        <VortexInput
          label="Referencia Ticket / Comprobante"
          placeholder={t('Ej. TKT-9912 / Ticket báscula')}
          value={form.proofTicketReference}
          onChange={(val) => setForm({ ...form, proofTicketReference: val })}
        />

        <VortexTextarea
          label={t('Notas / Justificación')}
          rows={2}
          required
          value={form.notes}
          onChange={(val) => setForm({ ...form, notes: val })}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Gasto
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface AuthorizeExpenseModalProps {
  isOpen: boolean;
  onClose: () => void;
  expense: ExtraordinaryExpenseDto | null;
  authApproved: boolean;
  authNotes: string;
  setAuthNotes: (notes: string) => void;
  onConfirm: () => void;
}

export const AuthorizeExpenseModal: React.FC<AuthorizeExpenseModalProps> = ({
  isOpen,
  onClose,
  expense,
  authApproved,
  authNotes,
  setAuthNotes,
  onConfirm,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !expense) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>{authApproved ? 'Autorizar Gasto' : 'Rechazar Gasto'}: {expense.folio}</>}
      maxWidthClass="max-w-md"
    >
      <div className="space-y-3 text-sm">
        <div className="p-3 bg-[var(--vtx-bgSubtle)] rounded-lg border border-[var(--vtx-borderDefault)] space-y-1">
          <div className="text-[var(--vtx-textSecondary)]">
            
            {t('Operador:')} <span className="font-semibold text-[var(--vtx-textPrimary)]">{expense.driverFullName}</span>
          </div>
          <div className="text-[var(--vtx-textSecondary)]">
            
            {t('Concepto:')} <span className="font-semibold text-[var(--vtx-textPrimary)]">{expense.conceptName}</span>
          </div>
          <div className="text-[var(--vtx-textSecondary)]">
            Monto: <span className="font-bold text-[var(--vtx-textPrimary)]">${expense.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
          </div>
        </div>

        <VortexTextarea
          label={authApproved ? 'Notas de Autorización' : 'Motivo Obligatorio de Rechazo'}
          rows={3}
          required={!authApproved}
          placeholder={authApproved ? 'Autorizado conforme a bitácora de ruta' : 'Especifique el motivo de rechazo...'}
          value={authNotes}
          onChange={(val) => setAuthNotes(val)}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant={authApproved ? 'success' : 'danger'}
            onClick={onConfirm}
          >
            {authApproved ? 'Confirmar Autorización' : 'Confirmar Rechazo'}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
