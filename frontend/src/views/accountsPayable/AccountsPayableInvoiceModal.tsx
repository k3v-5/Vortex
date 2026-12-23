import React from 'react';
import { FileCheck2 } from 'lucide-react';
import {
  useVortexTheme,
  useVortexI18n,
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
} from '../../components/vortex';
import { AccountsPayableState } from './useAccountsPayableState';
import { AccountsPayableOperations } from './useAccountsPayableOperations';

export interface AccountsPayableInvoiceModalProps {
  state: AccountsPayableState;
  operations: AccountsPayableOperations;
}

export const AccountsPayableInvoiceModal: React.FC<AccountsPayableInvoiceModalProps> = ({
  state,
  operations,
}) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();

  const {
    showInvoiceModal,
    setShowInvoiceModal,
    newInvoice,
    setNewInvoice,
    calcVat,
    calcVatRet,
    calcIsrRet,
    calcTotal,
    loading,
  } = state;

  if (!showInvoiceModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowInvoiceModal(false)}
      title={t('accountsPayable.modal.invoiceTitle', 'Registro de Factura de Proveedor CFDI 4.0')}
      subtitle={t('accountsPayable.modal.invoiceSubtitle', 'Validación SAT, cálculo de retenciones y cotejo 3-Way match')}
      maxWidthClass="max-w-lg"
      footer={
        <div className="flex justify-end gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => setShowInvoiceModal(false)}
          >
            {t('common.cancel', 'Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={FileCheck2}
            onClick={operations.handleCreateInvoice}
            loading={loading} disabled={loading}
          >
            {t('accountsPayable.validateRegister', 'Validar y Registrar Factura')}
          </VortexButton>
        </div>
      }
    >
      <form onSubmit={operations.handleCreateInvoice} className="space-y-4 text-xs">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              {t('accountsPayable.vendorRfc', 'RFC del Proveedor')}
            </label>
            <VortexInput
              required
              value={newInvoice.vendorRfc}
              onChange={(val) => setNewInvoice({ ...newInvoice, vendorRfc: val.toUpperCase() })}
              placeholder="XAXX010101000"
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              {t('accountsPayable.vendorLegalName', 'Razón Social del Proveedor')}
            </label>
            <VortexInput
              required
              value={newInvoice.vendorLegalName}
              onChange={(val) => setNewInvoice({ ...newInvoice, vendorLegalName: val })}
              placeholder={t('Razón Social del Proveedor')}
            />
          </div>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              {t('accountsPayable.series', 'Serie')}
            </label>
            <VortexInput
              value={newInvoice.series}
              onChange={(val) => setNewInvoice({ ...newInvoice, series: val })}
              placeholder="A"
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              {t('accountsPayable.folio', 'Folio *')}
            </label>
            <VortexInput
              required
              value={newInvoice.folio}
              onChange={(val) => setNewInvoice({ ...newInvoice, folio: val })}
              placeholder="1001"
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              {t('accountsPayable.expenseCategory', 'Categoría de Gasto')}
            </label>
            <VortexSelect
              value={newInvoice.expenseCategory}
              onChange={(val) => setNewInvoice({ ...newInvoice, expenseCategory: val })}
              options={[
                { value: 'REFACCIONES_TALLER', label: 'Refacciones de Taller' },
                { value: 'COMBUSTIBLE_DIESEL', label: 'Combustible Diesel' },
                { value: 'FLETE_SUBARRENDADO', label: 'Fletes Subarrendados / Cruces' },
                { value: 'PEAJES_CASETA', label: 'Peajes y Casetas' },
                { value: 'SEGUROS_FIANZAS', label: 'Seguros y Fianzas' },
              ]}
            />
          </div>
        </div>

        <div>
          <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
            {t('accountsPayable.uuid', 'UUID Fiscal SAT')}
          </label>
          <VortexInput
            value={newInvoice.uuid}
            onChange={(val) => setNewInvoice({ ...newInvoice, uuid: val })}
            placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
          />
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              {t('accountsPayable.subtotalMxn', 'Subtotal (MXN) *')}
            </label>
            <VortexInput
              type="number"
              step="0.01"
              required
              value={newInvoice.subtotal ? newInvoice.subtotal.toString() : ''}
              onChange={(val) => setNewInvoice({ ...newInvoice, subtotal: parseFloat(val) || 0 })}
              placeholder="0.00"
            />
          </div>
          <div>
            <label className="block font-semibold mb-1" style={{ color: tokens.textPrimary }}>
              {t('accountsPayable.creditDays', 'Días de Crédito')}
            </label>
            <VortexInput
              type="number"
              value={newInvoice.creditDays ? newInvoice.creditDays.toString() : '30'}
              onChange={(val) => setNewInvoice({ ...newInvoice, creditDays: parseInt(val, 10) || 30 })}
              placeholder="30"
            />
          </div>
        </div>

        <div
          className="p-3 rounded-[6px] border space-y-2"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <span className="font-semibold block" style={{ color: tokens.textPrimary }}>
            {t('accountsPayable.retentionsHeader', 'Retenciones Fiscales SAT (Fletes y RESICO):')}
          </span>
          <VortexCheckbox
            label={
              <span>
                <strong>4% Retención IVA Fletes:</strong> Retención de autotransporte federal de carga (Art. 1-A LIVA).
              </span>
            }
            checked={newInvoice.isFreightService}
            onChange={(checked) => setNewInvoice({ ...newInvoice, isFreightService: checked })}
          />
          <VortexCheckbox
            label={
              <span>
                <strong>1.25% Retención ISR RESICO:</strong> Retención régimen simplificado de confianza (Art. 113-J LISR).
              </span>
            }
            checked={newInvoice.isResicoVendor}
            onChange={(checked) => setNewInvoice({ ...newInvoice, isResicoVendor: checked })}
          />
        </div>

        <div
          className="p-3 rounded-[6px] border font-mono space-y-1"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
            <span>{t('Subtotal:')}</span>
            <span>${newInvoice.subtotal.toFixed(2)} MXN</span>
          </div>
          <div className="flex justify-between" style={{ color: tokens.textSecondary }}>
            <span>+ IVA (16%):</span>
            <span>${calcVat.toFixed(2)} MXN</span>
          </div>
          {newInvoice.isFreightService && (
            <div className="flex justify-between" style={{ color: tokens.semanticWarnText }}>
              <span>- 4% Ret. IVA:</span>
              <span>-${calcVatRet.toFixed(2)} MXN</span>
            </div>
          )}
          {newInvoice.isResicoVendor && (
            <div className="flex justify-between" style={{ color: tokens.semanticCritText }}>
              <span>- 1.25% Ret. ISR:</span>
              <span>-${calcIsrRet.toFixed(2)} MXN</span>
            </div>
          )}
          <div
            className="flex justify-between font-bold text-sm pt-1 border-t"
            style={{ borderColor: tokens.borderDefault, color: tokens.textPrimary }}
          >
            <span>Total Neto a Pagar:</span>
            <span>${calcTotal.toFixed(2)} MXN</span>
          </div>
        </div>

        <div
          className="p-3 rounded-[6px] border space-y-3"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <span className="font-semibold block" style={{ color: tokens.textPrimary }}>
            {t('accountsPayable.threeWayHeader', 'Cotejo 3-Way Match (Factura vs Orden de Compra vs Almacén):')}
          </span>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label className="block text-[11px] mb-1" style={{ color: tokens.textSecondary }}>
                {t('accountsPayable.poFolio', 'Folio Orden de Compra')}
              </label>
              <VortexInput
                value={newInvoice.purchaseOrderFolio}
                onChange={(val) => setNewInvoice({ ...newInvoice, purchaseOrderFolio: val })}
                placeholder="PO-XXXX"
              />
            </div>
            <div>
              <label className="block text-[11px] mb-1" style={{ color: tokens.textSecondary }}>
                {t('accountsPayable.poAmount', 'Monto Autorizado en OC')}
              </label>
              <VortexInput
                type="number"
                step="0.01"
                value={newInvoice.purchaseOrderTotal ? newInvoice.purchaseOrderTotal.toString() : ''}
                onChange={(val) => setNewInvoice({ ...newInvoice, purchaseOrderTotal: parseFloat(val) || 0 })}
                placeholder="0.00"
              />
            </div>
          </div>
        </div>
      </form>
    </VortexModal>
  );
};
