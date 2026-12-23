import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type { PaymentReceiptSummary } from '../../types/modular-engine';
import type { NewReceiptFormState } from './creditNoteAndRepTypes';

interface NewPaymentReceiptModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: NewReceiptFormState;
  setForm: (form: NewReceiptFormState) => void;
  loading: boolean;
}

export function NewPaymentReceiptModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
  loading,
}: NewPaymentReceiptModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Registrar Recibo Electrónico de Pago SAT (REP 2.0)')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="p-6 space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <VortexInput
            label={t('Razón Social Cliente')}
            required
            value={form.customerName}
            onChange={(val) => setForm({ ...form, customerName: val })}
          />
          <VortexInput
            label={t('RFC Receptor')}
            required
            value={form.customerRfc}
            onChange={(val) => setForm({ ...form, customerRfc: val.toUpperCase() })}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <VortexInput
            label={t('ID Cliente')}
            type="number"
            min="1"
            required
            value={form.customerId.toString()}
            onChange={(val) => setForm({ ...form, customerId: parseInt(val) || 0 })}
          />
          <VortexInput
            label="Régimen Fiscal"
            required
            value={form.customerTaxRegime}
            onChange={(val) => setForm({ ...form, customerTaxRegime: val })}
          />
          <VortexInput
            label={t('Código Postal')}
            required
            value={form.customerZipCode}
            onChange={(val) => setForm({ ...form, customerZipCode: val })}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <VortexInput
            label="Fecha de Pago"
            type="date"
            required
            value={form.paymentDateUtc}
            onChange={(val) => setForm({ ...form, paymentDateUtc: val })}
          />
          <VortexSelect
            label="Forma de Pago SAT"
            value={form.paymentFormSat}
            onChange={(val) => setForm({ ...form, paymentFormSat: val })}
            options={[
              { value: '03', label: '03 - Transferencia electrónica SPEI' },
              { value: '02', label: '02 - Cheque nominativo' },
              { value: '04', label: '04 - Tarjeta de crédito' },
              { value: '99', label: '99 - Por definir' },
            ]}
          />
          <VortexInput
            label="Monto Pagado ($ MXN)"
            type="number"
            min="1"
            step="0.01"
            required
            value={form.totalAmountPaid.toString()}
            onChange={(val) => {
              const num = parseFloat(val) || 0;
              setForm({
                ...form,
                totalAmountPaid: num,
                paidAmount: num,
              });
            }}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <VortexInput
            label="Referencia SPEI / Operación"
            value={form.operationReference}
            onChange={(val) => setForm({ ...form, operationReference: val })}
          />
          <VortexInput
            label="Banco Emisor"
            value={form.senderBankName}
            onChange={(val) => setForm({ ...form, senderBankName: val })}
          />
          <VortexInput
            label="Cuenta / CLABE Emisora"
            value={form.senderAccountOrClabe}
            onChange={(val) => setForm({ ...form, senderAccountOrClabe: val })}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <VortexInput
            label="Banco Receptor Empresa"
            value={form.receiverBankName || ''}
            onChange={(val) => setForm({ ...form, receiverBankName: val })}
          />
          <VortexInput
            label="Cuenta / CLABE Receptora"
            value={form.receiverAccountOrClabe || ''}
            onChange={(val) => setForm({ ...form, receiverAccountOrClabe: val })}
            placeholder={t('Opcional según banco receptor')}
          />
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <VortexInput
            label="ID Factura Amparada"
            type="number"
            min="1"
            required
            value={form.freightInvoiceId.toString()}
            onChange={(val) => setForm({ ...form, freightInvoiceId: parseInt(val) || 0 })}
          />
          <VortexInput
            label="UUID Fiscal Factura"
            required
            value={form.invoiceFiscalUuid}
            onChange={(val) => setForm({ ...form, invoiceFiscalUuid: val })}
          />
          <VortexInput
            label="Serie Factura"
            value={form.invoiceSerie}
            onChange={(val) => setForm({ ...form, invoiceSerie: val })}
          />
        </div>

        <div className="p-3.5 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] space-y-2">
          <div className="text-xs font-bold text-[var(--vtx-semanticCryoText)] flex items-center gap-1.5">
            <span>📄</span> Factura Amparada (DoctoRelacionado SAT)
          </div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-3 text-xs">
            <div>
              <VortexInput
                label="Folio Factura:"
                required
                value={form.invoiceFolio}
                onChange={(val) => setForm({ ...form, invoiceFolio: val })}
              />
            </div>
            <div>
              <VortexInput
                label="Saldo Anterior:"
                type="number"
                step="0.01"
                required
                value={form.previousBalanceAmount.toString()}
                onChange={(val) =>
                  setForm({ ...form, previousBalanceAmount: parseFloat(val) || 0 })
                }
              />
            </div>
            <div>
              <span className="text-[var(--vtx-textMuted)] block mb-1">Saldo Insoluto Resultante:</span>
              <div className="pt-2 font-mono font-bold text-[var(--vtx-semanticWarnText)]">
                ${Math.max(0, form.previousBalanceAmount - form.paidAmount).toLocaleString()} MXN
              </div>
            </div>
          </div>
        </div>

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
            {loading ? 'Guardando...' : 'Crear Comprobante REP 2.0'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}

interface StampPaymentReceiptModalProps {
  receipt: PaymentReceiptSummary | null;
  onClose: () => void;
  onConfirm: () => void;
  forceFailover: boolean;
  setForceFailover: (val: boolean) => void;
  loading: boolean;
}

export function StampPaymentReceiptModal({
  receipt,
  onClose,
  onConfirm,
  forceFailover,
  setForceFailover,
  loading,
}: StampPaymentReceiptModalProps) {
  const { t } = useVortexI18n();
  if (!receipt) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Timbrado REP 2.0 (Tipo Pago 'P')"
      maxWidthClass="max-w-md"
    >
      <div className="p-6 space-y-4">
        <div className="text-sm text-[var(--vtx-textSecondary)]">
          ¿Desea timbrar ante el SAT el complemento de pago{' '}
          <strong className="text-[var(--vtx-textPrimary)] font-mono">{receipt.folio}</strong> por un importe de{' '}
          <strong className="text-[var(--vtx-semanticOkText)] font-mono">
            ${receipt.totalAmountPaid.toLocaleString()} MXN
          </strong>?
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] text-xs space-y-1">
          <div><span className="text-[var(--vtx-textMuted)]">{t('Cliente:')}</span> {receipt.customerName}</div>
          <div><span className="text-[var(--vtx-textMuted)]">{t('RFC:')}</span> <span className="font-mono">{receipt.customerRfc}</span></div>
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
            type="submit"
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
