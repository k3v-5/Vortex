import React from 'react';
import {
  DollarSign,
  Link as LinkIcon,
  CheckCircle2,
  ArrowRightLeft,
  FileCheck,
} from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { VortexThemeTokens } from '../../components/vortex';
import type { VendorAccountsPayableState } from './useVendorAccountsPayableState';
import type { VendorAccountsPayableOperations } from './useVendorAccountsPayableOperations';

interface VendorAccountsPayableFormModalsProps {
  state: VendorAccountsPayableState;
  operations: VendorAccountsPayableOperations;
  tokens: VortexThemeTokens;
}

export const VendorAccountsPayableFormModals: React.FC<VendorAccountsPayableFormModalsProps> = ({
  state,
  operations,
  tokens,
}) => {
  const { t } = useVortexI18n();
  const {
    isNewInvoiceOpen,
    setIsNewInvoiceOpen,
    newInvoiceForm,
    setNewInvoiceForm,
    selectedInvoice,
    isDetailOpen,
    setIsDetailOpen,
    isValidateModalOpen,
    setIsValidateModalOpen,
    validateNotes,
    setValidateNotes,
    setPaymentForm,
    setIsApplyPaymentOpen,
    setNettingForm,
    setIsNettingOpen,
    setLinkTripForm,
    setIsLinkTripOpen,
    setMatchPoForm,
    setIsMatchPoOpen,
  } = state;

  const {
    handleCreateInvoice,
    handleValidateInvoice,
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={isNewInvoiceOpen}
        onClose={() => setIsNewInvoiceOpen(false)}
        title="Registrar Factura de Proveedor (CXP)"
        subtitle={t('Alta de comprobante fiscal o comercial para gestión de cuentas por pagar')}
        maxWidthClass="max-w-2xl"
      >
        <form onSubmit={handleCreateInvoice} className="space-y-4">
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('RFC Proveedor')}</label>
              <VortexInput
                required
                className="uppercase font-mono"
                value={newInvoiceForm.vendorRfc}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, vendorRfc: val.toUpperCase() }))}
                placeholder="XAXX010101000"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('Razón Social')}</label>
              <VortexInput
                required
                value={newInvoiceForm.vendorName}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, vendorName: val }))}
                placeholder={t('Razón Social del Proveedor')}
              />
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('Serie')}</label>
              <VortexInput
                value={newInvoiceForm.invoiceSeries}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, invoiceSeries: val }))}
                placeholder="A"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('Folio')}</label>
              <VortexInput
                required
                className="font-mono"
                value={newInvoiceForm.invoiceFolio}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, invoiceFolio: val }))}
                placeholder="1001"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('Moneda')}</label>
              <VortexSelect
                value={newInvoiceForm.currency}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, currency: val }))}
                options={[
                  { value: 'MXN', label: 'MXN - Pesos' },
                  { value: 'USD', label: 'USD - Dólares' },
                ]}
              />
            </div>
          </div>

          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Folio Fiscal SAT (UUID 36 caracteres)</label>
            <VortexInput
              className="font-mono uppercase"
              placeholder={t('Ej. 4A5B6C7D-8E9F-0A1B-2C3D-4E5F6A7B8C9D')}
              value={newInvoiceForm.uuidFiscal || ''}
              onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, uuidFiscal: val }))}
            />
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-4 gap-4">
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('Subtotal')}</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                className="font-mono"
                value={newInvoiceForm.subtotal ? newInvoiceForm.subtotal.toString() : ''}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, subtotal: parseFloat(val) || 0 }))}
                placeholder="0.00"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('IVA')}</label>
              <VortexInput
                type="number"
                step="0.01"
                className="font-mono"
                value={newInvoiceForm.taxIva ? newInvoiceForm.taxIva.toString() : ''}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, taxIva: parseFloat(val) || 0 }))}
                placeholder="0.00"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Retención IVA</label>
              <VortexInput
                type="number"
                step="0.01"
                className="font-mono"
                value={newInvoiceForm.taxRetIva ? newInvoiceForm.taxRetIva.toString() : ''}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, taxRetIva: parseFloat(val) || 0 }))}
                placeholder="0.00"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('Total Factura')}</label>
              <VortexInput
                type="number"
                step="0.01"
                required
                className="font-mono font-bold"
                value={newInvoiceForm.totalAmount ? newInvoiceForm.totalAmount.toString() : ''}
                onChange={(val) => setNewInvoiceForm((prev) => ({ ...prev, totalAmount: parseFloat(val) || 0 }))}
                placeholder="0.00"
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" size="md" onClick={() => setIsNewInvoiceOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="md" type="submit">
              
              {t('Guardar Factura')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {selectedInvoice && (
        <VortexModal
          isOpen={isDetailOpen}
          onClose={() => setIsDetailOpen(false)}
          title={`Factura: ${selectedInvoice.invoiceSeries}-${selectedInvoice.invoiceFolio}`}
          subtitle={`${selectedInvoice.vendorName} · Saldo Insoluto: $${selectedInvoice.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
          maxWidthClass="max-w-3xl"
        >
          <div className="space-y-6">
            <div className="grid grid-cols-2 sm:grid-cols-4 gap-4 p-4 rounded-lg" style={{ background: tokens.bgElevated }}>
              <div>
                <span className="text-xs" style={{ color: tokens.textMuted }}>RFC Emisor:</span>
                <div className="font-mono text-sm font-semibold">{selectedInvoice.vendorRfc}</div>
              </div>
              <div>
                <span className="text-xs" style={{ color: tokens.textMuted }}>Folio Fiscal SAT:</span>
                <div className="font-mono text-xs truncate" title={selectedInvoice.uuidFiscal || 'N/A'}>
                  {selectedInvoice.uuidFiscal || 'Sin Folio Fiscal'}
                </div>
              </div>
              <div>
                <span className="text-xs" style={{ color: tokens.textMuted }}>Total Comprobante:</span>
                <div className="font-mono text-sm font-bold">${selectedInvoice.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</div>
              </div>
              <div>
                <span className="text-xs" style={{ color: tokens.textMuted }}>Estatus Actual:</span>
                <div><VortexStatusBadge status={selectedInvoice.status} labelOverride={selectedInvoice.status} /></div>
              </div>
            </div>

            <div className="flex flex-wrap gap-2">
              <VortexButton
                size="sm"
                variant="primary"
                onClick={() => {
                  setPaymentForm((prev) => ({ ...prev, invoiceId: selectedInvoice.id, appliedAmount: selectedInvoice.currentBalance }));
                  setIsApplyPaymentOpen(true);
                }}
              >
                <DollarSign className="w-3.5 h-3.5 mr-1.5" />
                Aplicar Pago
              </VortexButton>
              <VortexButton
                size="sm"
                variant="secondary"
                onClick={() => {
                  setNettingForm((prev) => ({
                    ...prev,
                    vendorPayableInvoiceId: selectedInvoice.id,
                    nettingAmount: selectedInvoice.currentBalance,
                    customerRfc: selectedInvoice.vendorRfc,
                    customerName: selectedInvoice.vendorName,
                  }));
                  setIsNettingOpen(true);
                }}
              >
                <ArrowRightLeft className="w-3.5 h-3.5 mr-1.5" />
                Compensar (Neteo)
              </VortexButton>
              <VortexButton
                size="sm"
                variant="secondary"
                onClick={() => {
                  setLinkTripForm((prev) => ({ ...prev, invoiceId: selectedInvoice.id, allocatedAmount: selectedInvoice.currentBalance }));
                  setIsLinkTripOpen(true);
                }}
              >
                <LinkIcon className="w-3.5 h-3.5 mr-1.5" />
                Asociar a Viaje
              </VortexButton>
              <VortexButton
                size="sm"
                variant="secondary"
                onClick={() => {
                  setMatchPoForm((prev) => ({ ...prev, invoiceId: selectedInvoice.id, matchedAmount: selectedInvoice.totalAmount }));
                  setIsMatchPoOpen(true);
                }}
              >
                <CheckCircle2 className="w-3.5 h-3.5 mr-1.5" />
                Conciliar con OC
              </VortexButton>
              {selectedInvoice.status === 'REGISTERED' && (
                <VortexButton
                  size="sm"
                  variant="secondary"
                  onClick={() => setIsValidateModalOpen(true)}
                >
                  <FileCheck className="w-3.5 h-3.5 mr-1.5" />
                  Autorizar / Validar
                </VortexButton>
              )}
            </div>
          </div>
        </VortexModal>
      )}

      <VortexModal
        isOpen={isValidateModalOpen}
        onClose={() => setIsValidateModalOpen(false)}
        title="Validación y Autorización de Factura"
        subtitle={t('Dictamen de auditoría y liberación de comprobante fiscal')}
        maxWidthClass="max-w-md"
      >
        <div className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Observaciones de Auditoría</label>
            <VortexTextarea
              rows={3}
              value={validateNotes}
              onChange={(val) => setValidateNotes(val)}
              placeholder={t('Detalles sobre validación SAT, cotejo de evidencias y directivas...')}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="md" onClick={() => handleValidateInvoice(false)}>
              Rechazar Factura
            </VortexButton>
            <VortexButton variant="primary" size="md" onClick={() => handleValidateInvoice(true)}>
              Aprobar y Autorizar
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
