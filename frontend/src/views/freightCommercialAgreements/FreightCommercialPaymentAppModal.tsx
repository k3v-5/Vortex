import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexSpinner,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { CreateFreightInvoicePaymentApplicationDetailRequest } from '../../types/modular-engine';
import type { FreightCommercialState } from './useFreightCommercialState';
import type { useFreightCommercialOperations } from './useFreightCommercialOperations';

interface FreightCommercialPaymentAppModalProps {
  state: FreightCommercialState;
  operations: ReturnType<typeof useFreightCommercialOperations>;
}

export const FreightCommercialPaymentAppModal: React.FC<FreightCommercialPaymentAppModalProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const {
    showPaymentAppModal,
    setShowPaymentAppModal,
    paymentAppForm,
    setPaymentAppForm,
    detailLine,
    setDetailLine,
    actionLoading,
  } = state;

  const {
    handleSavePaymentApplication,
    handleAddPaymentDetail,
    formatCurrency,
  } = operations;

  return (
    <VortexModal
      isOpen={showPaymentAppModal}
      onClose={() => setShowPaymentAppModal(false)}
      title={t('Mesa de Aplicación de Pagos y Compensaciones a Facturas')}
    >
      <form onSubmit={handleSavePaymentApplication} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Folio Aplicación
            </label>
            <VortexInput
              value={paymentAppForm.applicationFolio}
              onChange={val => setPaymentAppForm({ ...paymentAppForm, applicationFolio: val.toUpperCase() })}
              required
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Tipo Origen del Recurso
            </label>
            <VortexSelect
              value={paymentAppForm.sourceType}
              onChange={val => setPaymentAppForm({ ...paymentAppForm, sourceType: val })}
              options={[
                { value: 'DEPOSITO_BANCARIO', label: 'Depósito en Garantía / Anticipo' },
                { value: 'NOTA_CREDITO', label: 'Nota de Crédito Compensada' },
                { value: 'RETENCION_COMPENSADA', label: 'Retención Compensada' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              
              {t('Cliente / Razón Social')}
            </label>
            <LookupPicker
              lookupKey="pick-cliente"
              value={paymentAppForm.customerId ? paymentAppForm.customerId.toString() : ''}
              onSelect={item => {
                if (item) {
                  setPaymentAppForm({
                    ...paymentAppForm,
                    customerId: parseInt(item.id, 10),
                    customerName: item.description,
                  });
                }
              }}
            />
          </div>
        </div>

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded border border-[var(--vtx-borderDefault)] space-y-3">
          <div className="flex items-center justify-between">
            <span className="text-xs font-bold text-[var(--vtx-textPrimary)]">
              Agregar Factura a Liquidar
            </span>
            <span className="text-xs text-[var(--vtx-textMuted)]">
              Total Acumulado a Aplicar: <strong className="text-[var(--vtx-semanticOkText)]">{formatCurrency(paymentAppForm.totalAppliedAmountMxn)}</strong>
            </span>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-4 gap-2">
            <div>
              <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">{t('Folio Factura')}</label>
              <VortexInput
                value={detailLine.invoiceFolio}
                onChange={val => setDetailLine({ ...detailLine, invoiceFolio: val.toUpperCase() })}
                placeholder="FAC-TR-..."
              />
            </div>
            <div>
              <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">Saldo Anterior (MXN)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={detailLine.previousInvoiceBalanceMxn.toString()}
                onChange={val => {
                  const prev = parseFloat(val) || 0;
                  setDetailLine({
                    ...detailLine,
                    previousInvoiceBalanceMxn: prev,
                    appliedAmountMxn: prev,
                  });
                }}
              />
            </div>
            <div>
              <label className="block text-xs text-[var(--vtx-textMuted)] mb-1">Importe a Aplicar (MXN)</label>
              <VortexInput
                type="number"
                step="0.01"
                value={detailLine.appliedAmountMxn.toString()}
                onChange={val => setDetailLine({ ...detailLine, appliedAmountMxn: parseFloat(val) || 0 })}
              />
            </div>
            <div className="flex items-end">
              <VortexButton
                variant="secondary"
                icon={Plus}
                className="w-full"
                onClick={handleAddPaymentDetail}
              >
                Agregar Línea
              </VortexButton>
            </div>
          </div>

          {paymentAppForm.details.length > 0 && (
            <div className="mt-2 overflow-x-auto max-h-40 border border-[var(--vtx-borderDefault)] rounded">
              <VortexDataTable<CreateFreightInvoicePaymentApplicationDetailRequest>
                data={paymentAppForm.details}
                keyExtractor={(_, idx) => idx.toString()}
                columns={[
                  {
                    id: 'invoiceFolio',
                    header: 'Factura',
                    render: d => <span className="font-mono">{d.invoiceFolio}</span>,
                  },
                  {
                    id: 'previousInvoiceBalanceMxn',
                    header: 'Saldo Anterior',
                    align: 'right',
                    render: d => formatCurrency(d.previousInvoiceBalanceMxn),
                  },
                  {
                    id: 'appliedAmountMxn',
                    header: 'Aplicado',
                    align: 'right',
                    render: d => <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(d.appliedAmountMxn)}</span>,
                  },
                  {
                    id: 'remainingBalance',
                    header: 'Saldo Restante',
                    align: 'right',
                    render: d => formatCurrency(Math.max(0, d.previousInvoiceBalanceMxn - d.appliedAmountMxn)),
                  },
                ]}
              />
            </div>
          )}
        </div>

        <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" onClick={() => setShowPaymentAppModal(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit" disabled={actionLoading}>
            {actionLoading ? <VortexSpinner size="sm" /> : 'Confirmar Aplicación'}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
