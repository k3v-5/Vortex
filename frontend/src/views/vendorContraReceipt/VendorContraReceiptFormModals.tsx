import React from 'react';
import { FileText } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { VendorContraReceiptState } from './useVendorContraReceiptState';
import { VendorContraReceiptOperations } from './useVendorContraReceiptOperations';
import { formatCurrency, getInvoicesDetailColumns } from './vendorContraReceiptColumns';
import { computeVatAmount } from '../../utils/fiscalTaxRates';

interface VendorContraReceiptFormModalsProps {
  state: VendorContraReceiptState;
  operations: VendorContraReceiptOperations;
}

export const VendorContraReceiptFormModals: React.FC<VendorContraReceiptFormModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const invoicesDetailColumns = getInvoicesDetailColumns();

  return (
    <>
      {state.showDetailModal && state.selectedContraReceipt && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDetailModal(false)}
          title={
            <div className="flex items-center gap-2">
              <FileText className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
              Contra-Recibo de Pago: {state.selectedContraReceipt.contraReceiptFolio}
            </div>
          }
          subtitle={`Recepción: ${new Date(state.selectedContraReceipt.receptionDateUtc).toLocaleDateString('es-MX')} | Prog. Pago: ${new Date(state.selectedContraReceipt.scheduledPaymentDateUtc).toLocaleDateString('es-MX')}`}
          maxWidthClass="max-w-3xl"
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 md:grid-cols-4 gap-3 bg-[var(--vtx-bgElevated)] p-3 rounded-lg text-xs">
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">{t('Proveedor:')}</span>
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{state.selectedContraReceipt.vendorBusinessName}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">{t('RFC:')}</span>
                <span className="font-mono text-[var(--vtx-semanticCryoText)]">{state.selectedContraReceipt.vendorRfc}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">Recibido Por:</span>
                <span className="text-[var(--vtx-textPrimary)]">{state.selectedContraReceipt.receivedByEmployeeName}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">{t('Estatus:')}</span>
                <span className="font-bold text-[var(--vtx-semanticWarnText)]">{state.selectedContraReceipt.status}</span>
              </div>
            </div>

            <div className="space-y-2">
              <h4 className="text-xs font-semibold uppercase text-[var(--vtx-textSecondary)]">
                Facturas Amparadas ({state.selectedContraReceipt.invoices?.length || 0})
              </h4>
              <VortexDataTable
                columns={invoicesDetailColumns}
                data={state.selectedContraReceipt.invoices || []}
                emptyMessage="No hay facturas vinculadas a este contra-recibo."
              />
            </div>

            <div className="flex justify-between items-center bg-[var(--vtx-bgElevated)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
              <div className="text-xs text-[var(--vtx-textSecondary)]">
                Condiciones: {state.selectedContraReceipt.paymentTermsNotes}
              </div>
              <div className="text-right">
                <span className="text-xs text-[var(--vtx-textSecondary)] block">Total a Pagar:</span>
                <span className="text-lg font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(state.selectedContraReceipt.totalAmount)}</span>
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowDetailModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {state.showNewContraReceiptModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowNewContraReceiptModal(false)}
          title={t('Emitir Nuevo Contra-Recibo de Proveedor')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={operations.handleCreateContraReceipt} className="space-y-4 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Folio de Contra-Recibo"
                type="text"
                value={state.newCrFolio}
                onChange={(val) => state.setNewCrFolio(val)}
                required
              />
              <VortexInput
                label="Fecha Programada de Pago"
                type="date"
                value={state.newCrScheduledDate}
                onChange={(val) => state.setNewCrScheduledDate(val)}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('ID Proveedor')}
                type="number"
                value={String(state.newCrVendorId)}
                onChange={(val) => state.setNewCrVendorId(Number(val))}
                required
              />
              <VortexInput
                label={t('RFC Proveedor')}
                type="text"
                value={state.newCrVendorRfc}
                onChange={(val) => state.setNewCrVendorRfc(val)}
                required
              />
              <VortexSelect
                label={t('Moneda')}
                value={state.newCrCurrency}
                onChange={(val) => state.setNewCrCurrency(val)}
                options={[
                  { value: 'MXN', label: 'MXN' },
                  { value: 'USD', label: 'USD' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Razón Social')}
                type="text"
                value={state.newCrVendorName}
                onChange={(val) => state.setNewCrVendorName(val)}
                required
              />
              <VortexSelect
                label="Método de Pago Preferido"
                value={state.newCrPaymentMethod}
                onChange={(val) => state.setNewCrPaymentMethod(val)}
                options={[
                  { value: 'PPD', label: 'PPD - Pago en parcialidades o diferido' },
                  { value: 'PUE', label: 'PUE - Pago en una sola exhibición' },
                ]}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Condiciones de Crédito"
                type="text"
                value={state.newCrPaymentTerms}
                onChange={(val) => state.setNewCrPaymentTerms(val)}
              />
              <VortexInput
                label="Recibido Por (Empleado)"
                type="text"
                value={state.newCrReceivedBy}
                onChange={(val) => state.setNewCrReceivedBy(val)}
                required
              />
            </div>

            <VortexTextarea
              label="Notas de Recepción"
              value={state.newCrReceptionNotes}
              onChange={(val) => state.setNewCrReceptionNotes(val)}
              rows={2}
            />

            <div className="border border-[var(--vtx-borderDefault)] rounded-lg p-3 bg-[var(--vtx-bgElevated)] space-y-2">
              <div className="flex justify-between items-center">
                <span className="font-semibold text-[var(--vtx-semanticCryoText)]">Partida Factura Amparada</span>
              </div>
              <div className="grid grid-cols-3 gap-2">
                <VortexInput
                  label={t('Folio Factura')}
                  type="text"
                  value={state.newCrInvoices[0]?.invoiceFolio || ''}
                  onChange={(val) => {
                    const copy = [...state.newCrInvoices];
                    copy[0].invoiceFolio = val;
                    state.setNewCrInvoices(copy);
                  }}
                />
                <VortexInput
                  label={t('Subtotal')}
                  type="number"
                  value={String(state.newCrInvoices[0]?.subtotal || 0)}
                  onChange={(val) => {
                    const copy = [...state.newCrInvoices];
                    copy[0].subtotal = Number(val);
                    copy[0].vatAmount = computeVatAmount(Number(val));
                    state.setNewCrInvoices(copy);
                  }}
                />
                <VortexInput
                  label="IVA 16%"
                  type="number"
                  value={String(state.newCrInvoices[0]?.vatAmount || 0)}
                  disabled
                />
              </div>
              <VortexInput
                label={t('UUID SAT')}
                type="text"
                value={state.newCrInvoices[0]?.satUuid || ''}
                onChange={(val) => {
                  const copy = [...state.newCrInvoices];
                  copy[0].satUuid = val;
                  state.setNewCrInvoices(copy);
                }}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowNewContraReceiptModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Generar Contra-Recibo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
