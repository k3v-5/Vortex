import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { CreditNoteConceptType } from '../../types/modular-engine';
import type { NewNoteFormState } from './creditNoteAndRepTypes';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface NewCreditNoteModalProps {
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (e: React.FormEvent) => void;
  form: NewNoteFormState;
  setForm: (form: NewNoteFormState) => void;
  loading: boolean;
}

export function NewCreditNoteModal({
  isOpen,
  onClose,
  onSubmit,
  form,
  setForm,
  loading,
}: NewCreditNoteModalProps) {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  const totalAmount = form.itemUnitPrice * 1.12;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Registrar Nueva Nota de Crédito CFDI 4.0 (Egreso \'E\')')}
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
          <VortexSelect
            label="Concepto SAT"
            value={form.conceptType}
            onChange={(val) => setForm({ ...form, conceptType: val as CreditNoteConceptType })}
            options={[
              { value: 'CommercialDiscount', label: 'Descuento Comercial' },
              { value: 'RateOrFuelAdjustment', label: 'Ajuste Tarifa Acordada' },
              { value: 'FreightDamageClaim', label: 'Compensación Mermas/Daño' },
              { value: 'VolumeRebate', label: 'Bonificación Volumen' },
              { value: 'AdministrativeCorrection', label: 'Corrección Error Factura' },
            ]}
          />
          <VortexInput
            label="Importe Unitario / Subtotal"
            type="number"
            min="1"
            step="0.01"
            required
            value={form.itemUnitPrice.toString()}
            onChange={(val) => setForm({ ...form, itemUnitPrice: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Factura Flete Relacionada"
            placeholder="Ej. F-2026-0001"
            value={form.relatedInvoiceFolio}
            onChange={(val) => setForm({ ...form, relatedInvoiceFolio: val })}
          />
        </div>

        <VortexInput
          label="ID Factura Flete Relacionada (Opcional)"
          type="number"
          min="1"
          value={form.relatedFreightInvoiceId ? form.relatedFreightInvoiceId.toString() : ''}
          onChange={(val) => setForm({ ...form, relatedFreightInvoiceId: parseInt(val) || 0 })}
        />

        <VortexInput
          label="Descripción de la Partida"
          required
          value={form.itemDescription}
          onChange={(val) => setForm({ ...form, itemDescription: val })}
        />

        <VortexTextarea
          label="Motivo Comercial de la Bonificación"
          rows={2}
          required
          value={form.reasonNotes}
          onChange={(val) => setForm({ ...form, reasonNotes: val })}
        />

        <div className="p-3.5 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] flex items-center justify-between text-xs">
          <div>
            <span className="text-[var(--vtx-textMuted)]">{t('Subtotal:')}</span>{' '}
            <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">${form.itemUnitPrice.toLocaleString()}</span>
            <span className="text-[var(--vtx-textMuted)] mx-2">|</span>
            <span className="text-[var(--vtx-textMuted)]">IVA 16%:</span>{' '}
            <span className="font-mono font-bold text-[var(--vtx-textSecondary)]">${computeVatAmount(form.itemUnitPrice).toLocaleString()}</span>
            <span className="text-[var(--vtx-textMuted)] mx-2">|</span>
            <span className="text-[var(--vtx-textMuted)]">{t('Retención 4%:')}</span>{' '}
            <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">-${computeFreightRetentionAmount(form.itemUnitPrice).toLocaleString()}</span>
          </div>
          <div className="text-right">
            <span className="text-[var(--vtx-textMuted)] font-semibold mr-1">Total Egreso:</span>
            <span className="font-mono font-bold text-[var(--vtx-semanticOkText)] text-sm">
              ${totalAmount.toLocaleString()} MXN
            </span>
          </div>
        </div>

        {totalAmount > 10000 && (
          <div className="p-2.5 rounded-lg bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] text-[var(--vtx-semanticWarnText)] text-xs flex items-center gap-2">
            <span>⚠️</span>
            <span>
              El total supera $10,000 MXN: Requiere <strong>{t('Autorización Dual previa')}</strong> de Finanzas y Dirección antes de timbrar.
            </span>
          </div>
        )}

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
            {loading ? 'Guardando...' : 'Crear Nota de Crédito'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
}
