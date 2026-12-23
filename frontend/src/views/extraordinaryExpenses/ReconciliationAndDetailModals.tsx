import React from 'react';
import type {
  CreateManeuverReconciliationDto,
  ExtraordinaryExpenseDto,
  ManeuverVoucherDto,
} from './types';
import { getStatusBadge } from './extraordinaryExpensesColumns';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';

interface NewReconciliationModalProps {
  isOpen: boolean;
  onClose: () => void;
  form: CreateManeuverReconciliationDto;
  setForm: React.Dispatch<React.SetStateAction<CreateManeuverReconciliationDto>>;
  vouchers: ManeuverVoucherDto[];
  onSubmit: (e: React.FormEvent) => void;
}

export const NewReconciliationModal: React.FC<NewReconciliationModalProps> = ({
  isOpen,
  onClose,
  form,
  setForm,
  vouchers,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Conciliar Factura CFDI vs Vale de Maniobra</>}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-4 text-sm">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Folio Factura CFDI"
            required
            value={form.invoiceFolio}
            onChange={(val) => setForm({ ...form, invoiceFolio: val })}
          />
          <VortexInput
            label={t('UUID Fiscal')}
            value={form.invoiceFiscalUuid || ''}
            onChange={(val) => setForm({ ...form, invoiceFiscalUuid: val })}
          />
        </div>

        <VortexInput
          label="Proveedor de Maniobras"
          required
          value={form.vendorName}
          onChange={(val) => setForm({ ...form, vendorName: val })}
        />

        <VortexSelect
          label="Vale de Maniobra Emitido"
          value={String(form.maneuverVoucherId)}
          onChange={(val) => {
            const vid = Number(val);
            const v = vouchers.find((x) => x.id === vid);
            if (v) {
              setForm({
                ...form,
                maneuverVoucherId: v.id,
                maneuverVoucherFolio: v.folio,
                voucherAmount: v.amount,
                reconciledAmount: v.amount,
              });
            }
          }}
          options={vouchers.map((v) => ({
            value: String(v.id),
            label: `${v.folio} - ${v.vendorName} ($${v.amount})`,
          }))}
        />

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Total Factura CFDI ($)"
            type="number"
            step="0.01"
            required
            value={String(form.invoiceTotalAmount)}
            onChange={(val) => setForm({ ...form, invoiceTotalAmount: Number(val) || 0 })}
          />
          <VortexInput
            label="Monto Conciliado ($)"
            type="number"
            step="0.01"
            required
            value={String(form.reconciledAmount)}
            onChange={(val) => setForm({ ...form, reconciledAmount: Number(val) || 0 })}
          />
        </div>

        <VortexTextarea
          label="Notas de Conciliación"
          rows={2}
          value={form.notes || ''}
          onChange={(val) => setForm({ ...form, notes: val })}
        />

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Guardar Conciliación
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ExpenseDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  expense: ExtraordinaryExpenseDto | null;
}

export const ExpenseDetailModal: React.FC<ExpenseDetailModalProps> = ({
  isOpen,
  onClose,
  expense,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !expense) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={<>Detalle de Gasto: {expense.folio}</>}
      maxWidthClass="max-w-lg"
    >
      <div className="space-y-3 text-sm">
        <div className="grid grid-cols-2 gap-3 bg-[var(--vtx-bgSubtle)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">{t('Concepto')}</div>
            <div className="font-semibold text-[var(--vtx-textPrimary)]">{expense.conceptName}</div>
          </div>
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">{t('Monto')}</div>
            <div className="font-bold text-[var(--vtx-textPrimary)]">
              ${expense.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
            </div>
          </div>
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">{t('Operador')}</div>
            <div className="font-semibold text-[var(--vtx-textPrimary)]">{expense.driverFullName}</div>
          </div>
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">{t('Estatus')}</div>
            <div>{getStatusBadge(expense.status)}</div>
          </div>
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">Unidad Tractora</div>
            <div className="text-[var(--vtx-textSecondary)]">{expense.tractorUnitCode || 'N/A'}</div>
          </div>
          <div>
            <div className="text-xs text-[var(--vtx-textMuted)]">{t('Folio de Viaje')}</div>
            <div className="text-[var(--vtx-textSecondary)]">{expense.tripFolio || 'Sin viaje'}</div>
          </div>
        </div>

        <div>
          <div className="text-xs font-semibold text-[var(--vtx-textMuted)]">{t('Notas / Justificación')}</div>
          <div className="p-2 bg-[var(--vtx-bgSubtle)] rounded border border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)] mt-1">
            {expense.notes}
          </div>
        </div>

        {expense.digitalSignatureSha256 && (
          <div>
            <div className="text-xs font-semibold text-[var(--vtx-textMuted)]">Firma Digital Control</div>
            <div className="p-2 bg-[var(--vtx-bgSubtle)] rounded border border-[var(--vtx-borderDefault)] text-[var(--vtx-semanticOkText)] font-mono text-xs break-all mt-1">
              {expense.digitalSignatureSha256}
            </div>
          </div>
        )}

        {expense.rejectionReason && (
          <div className="p-3 bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] rounded-lg border border-[var(--vtx-semanticCritBorder)] text-xs">
            <span className="font-bold">Motivo de Rechazo: </span>
            {expense.rejectionReason}
          </div>
        )}

        <div className="flex justify-end pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={onClose}>
            
            {t('Cerrar')}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
