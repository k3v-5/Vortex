import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSpinner,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { FreightCommercialState } from './useFreightCommercialState';
import type { useFreightCommercialOperations } from './useFreightCommercialOperations';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface FreightCommercialCreditNoteModalProps {
  state: FreightCommercialState;
  operations: ReturnType<typeof useFreightCommercialOperations>;
}

export const FreightCommercialCreditNoteModal: React.FC<FreightCommercialCreditNoteModalProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { showCreditNoteModal, setShowCreditNoteModal, creditNoteForm, setCreditNoteForm, actionLoading } = state;
  const { handleSaveCreditNote } = operations;

  return (
    <VortexModal
      isOpen={showCreditNoteModal}
      onClose={() => setShowCreditNoteModal(false)}
      title={t('Emitir Nota de Crédito / Bonificación de Venta')}
    >
      <form onSubmit={handleSaveCreditNote} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Folio Nota de Crédito
            </label>
            <VortexInput
              value={creditNoteForm.creditNoteFolio}
              onChange={val => setCreditNoteForm({ ...creditNoteForm, creditNoteFolio: val.toUpperCase() })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Serie Fiscal
            </label>
            <VortexInput
              value={creditNoteForm.serie}
              onChange={val => setCreditNoteForm({ ...creditNoteForm, serie: val.toUpperCase() })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Cliente / Razón Social')}
            </label>
            <LookupPicker
              lookupKey="pick-cliente"
              value={creditNoteForm.customerId ? creditNoteForm.customerId.toString() : ''}
              onSelect={item => {
                if (item) {
                  setCreditNoteForm({
                    ...creditNoteForm,
                    customerId: parseInt(item.id, 10),
                    customerName: item.description,
                  });
                }
              }}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Motivo / Concepto Normativo
            </label>
            <LookupPicker
              lookupKey="pick-conceptos-nota-credito"
              value={creditNoteForm.reasonId ? creditNoteForm.reasonId.toString() : ''}
              onSelect={item => {
                if (item) {
                  setCreditNoteForm({
                    ...creditNoteForm,
                    reasonId: parseInt(item.id, 10),
                    reasonDescription: item.description,
                  });
                }
              }}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Factura Relacionada (Opcional)
            </label>
            <VortexInput
              value={creditNoteForm.relatedInvoiceFolio || ''}
              onChange={val => setCreditNoteForm({ ...creditNoteForm, relatedInvoiceFolio: val.toUpperCase() })}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Subtotal (MXN)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={creditNoteForm.subtotalMxn ? creditNoteForm.subtotalMxn.toString() : ''}
              onChange={val => {
                const sub = parseFloat(val) || 0;
                const vat = computeVatAmount(sub);
                const ret = computeFreightRetentionAmount(sub);
                const tot = sub + vat - ret;
                setCreditNoteForm({
                  ...creditNoteForm,
                  subtotalMxn: sub,
                  vatAmountMxn: vat,
                  retentionVatAmountMxn: ret,
                  totalAmountMxn: tot,
                });
              }}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              IVA 16% (MXN)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={creditNoteForm.vatAmountMxn ? creditNoteForm.vatAmountMxn.toString() : ''}
              readOnly
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Retención 4% (MXN)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={creditNoteForm.retentionVatAmountMxn ? creditNoteForm.retentionVatAmountMxn.toString() : ''}
              readOnly
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Total Neto (MXN)
            </label>
            <VortexInput
              type="number"
              step="0.01"
              value={creditNoteForm.totalAmountMxn ? creditNoteForm.totalAmountMxn.toString() : ''}
              readOnly
            />
          </div>
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={() => setShowCreditNoteModal(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner size="sm" /> : 'Emitir Nota de Crédito'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
