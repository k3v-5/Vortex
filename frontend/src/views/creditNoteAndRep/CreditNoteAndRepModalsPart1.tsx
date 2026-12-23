import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type { CreditNoteSummary } from '../../types/modular-engine';
import type {
  AuthorizeFormState,
  ApplyFormState,
} from './creditNoteAndRepTypes';

interface AuthorizeCreditNoteModalProps {
  note: CreditNoteSummary | null;
  onClose: () => void;
  onConfirm: () => void;
  form: AuthorizeFormState;
  setForm: (form: AuthorizeFormState) => void;
  loading: boolean;
}

export function AuthorizeCreditNoteModal({
  note,
  onClose,
  onConfirm,
  form,
  setForm,
  loading,
}: AuthorizeCreditNoteModalProps) {
  const { t } = useVortexI18n();
  if (!note) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Autorización Dual de Nota de Crédito')}
      maxWidthClass="max-w-lg"
    >
      <div className="p-6 space-y-4">
        <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-xl text-xs text-[var(--vtx-semanticCritText)]">
          <strong>Regla de Gobernanza Especializada:</strong> Esta nota de crédito tiene un importe de{' '}
          <span className="font-mono font-bold">${note.totalAmount.toLocaleString()} MXN</span>{' '}
          (&gt; $10,000 MXN), por lo que requiere el visto bueno dual de Finanzas y Dirección antes de su timbrado SAT.
        </div>

        <VortexInput
          label="Nombre / Cargo del Aprobador"
          value={form.approvedByUser}
          onChange={(val) => setForm({ ...form, approvedByUser: val })}
        />

        <VortexTextarea
          label="Comentarios / Visto Bueno"
          rows={3}
          value={form.approvalComments}
          onChange={(val) => setForm({ ...form, approvalComments: val })}
        />

        <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="cryo"
            onClick={onConfirm}
            loading={loading} disabled={loading}
          >
            {loading ? 'Autorizando...' : 'Confirmar Autorización Dual'}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
}

interface StampCreditNoteModalProps {
  note: CreditNoteSummary | null;
  onClose: () => void;
  onConfirm: () => void;
  forceFailover: boolean;
  setForceFailover: (val: boolean) => void;
  loading: boolean;
}

export function StampCreditNoteModal({
  note,
  onClose,
  onConfirm,
  forceFailover,
  setForceFailover,
  loading,
}: StampCreditNoteModalProps) {
  const { t } = useVortexI18n();
  if (!note) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Timbrado SAT CFDI 4.0 (Egreso)"
      maxWidthClass="max-w-md"
    >
      <div className="p-6 space-y-4">
        <div className="text-sm text-[var(--vtx-textSecondary)]">
          ¿Desea enviar al PAC la nota de crédito <strong className="text-[var(--vtx-textPrimary)] font-mono">{note.folio}</strong> por un monto total de{' '}
          <strong className="text-[var(--vtx-semanticOkText)] font-mono">${note.totalAmount.toLocaleString()} MXN</strong>?
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] text-xs space-y-1">
          <div><span className="text-[var(--vtx-textMuted)]">{t('Cliente:')}</span> {note.customerName}</div>
          <div><span className="text-[var(--vtx-textMuted)]">{t('RFC:')}</span> <span className="font-mono">{note.customerRfc}</span></div>
          <div><span className="text-[var(--vtx-textMuted)]">PAC Asignado:</span> <span className="font-semibold text-[var(--vtx-semanticCryoText)]">Edicom</span></div>
        </div>

        <div className="pt-2">
          <VortexCheckbox
            label="Forzar conmutación Failover a PAC Secundario (Diverza)"
            checked={forceFailover}
            onChange={setForceFailover}
          />
        </div>

        <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            onClick={onConfirm}
            loading={loading} disabled={loading}
          >
            {loading ? 'Timbrando...' : 'Confirmar Timbrado SAT'}
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
}

interface ApplyCreditNoteModalProps {
  note: CreditNoteSummary | null;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: ApplyFormState;
  setForm: (form: ApplyFormState) => void;
  loading: boolean;
}

export function ApplyCreditNoteModal({
  note,
  onClose,
  onSubmit,
  form,
  setForm,
  loading,
}: ApplyCreditNoteModalProps) {
  const { t } = useVortexI18n();
  if (!note) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Aplicar Saldo a Factura de Flete')}
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="p-6 space-y-4">
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] text-xs flex justify-between items-center">
          <div>
            <div className="text-[var(--vtx-textMuted)]">Nota Origen: <strong className="text-[var(--vtx-textPrimary)] font-mono">{note.folio}</strong></div>
            <div className="text-[var(--vtx-textMuted)]">{t('Cliente:')} <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textPrimary)]">{note.customerName}</span></div>
          </div>
          <div className="text-right">
            <div className="text-[var(--vtx-textMuted)]">{t('Saldo Disponible:')}</div>
            <div className="text-sm font-mono font-bold text-[var(--vtx-semanticOkText)]">
              ${note.availableBalance.toLocaleString()} MXN
            </div>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <VortexInput
            label="ID Factura Destino"
            type="number"
            min="1"
            required
            value={form.freightInvoiceId.toString()}
            onChange={(val) => setForm({ ...form, freightInvoiceId: parseInt(val) || 0 })}
          />
          <VortexInput
            label="Monto a Aplicar ($ MXN)"
            type="number"
            min="0.01"
            max={note.availableBalance}
            step="0.01"
            required
            value={form.amountToApply.toString()}
            onChange={(val) => setForm({ ...form, amountToApply: parseFloat(val) || 0 })}
          />
        </div>

        <VortexTextarea
          label="Notas / Motivo de la Aplicación"
          rows={2}
          required
          value={form.applicationNotes}
          onChange={(val) => setForm({ ...form, applicationNotes: val })}
        />

        <div className="flex items-center justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton
            variant="secondary"
            onClick={onClose}
          >
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            type="submit"
            variant="primary"
            loading={loading} disabled={loading}
          >
            {loading ? 'Aplicando...' : 'Aplicar Saldo Atómico'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
