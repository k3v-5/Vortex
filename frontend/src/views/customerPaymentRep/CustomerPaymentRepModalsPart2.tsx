import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { PendingInvoiceForPaymentDto } from '../../types/modular-engine';
import { CustomerPaymentRepState, CustomerPaymentRepOperations } from './customerPaymentRepTypes';
import { getPendingInvoicePaymentColumns } from './pendingInvoicePaymentColumns';
import { splitGrossByFreightNet } from '../../utils/fiscalTaxRates';

interface CustomerPaymentRepModalsPart2Props {
  state: CustomerPaymentRepState;
  operations: CustomerPaymentRepOperations;
}

export const CustomerPaymentRepModalsPart2: React.FC<CustomerPaymentRepModalsPart2Props> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { pendingInvoices } = state;
  const {
    showNewAppModal,
    setShowNewAppModal,
    showStampModal,
    setShowStampModal,
    showCancelCompModal,
    setShowCancelCompModal,
    appDepositId,
    appClientName,
    appliedAmounts,
    totalToApply,
    handleAmountChange,
    stampSerie,
    setStampSerie,
    stampFormaPago,
    setStampFormaPago,
    cancelMotivo,
    setCancelMotivo,
    cancelUuidSustitucion,
    setCancelUuidSustitucion,
    handleCreateApplication,
    handleGenerateStamp,
    handleCancelComplement,
  } = operations;

  const pendingInvoiceColumns = getPendingInvoicePaymentColumns(appliedAmounts, handleAmountChange);

  return (
    <>
      {showNewAppModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewAppModal(false)}
          title={t('Aplicación Contable de Pago Multi-Factura')}
          subtitle={<>{t('Cliente:')} {appClientName} • Depósito #{appDepositId}</>}
        >
          <form onSubmit={handleCreateApplication} className="space-y-4 text-sm">
            <VortexDataTable<PendingInvoiceForPaymentDto>
              columns={pendingInvoiceColumns}
              data={pendingInvoices}
              emptyMessage="No hay facturas pendientes."
            />

            <div className="bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] flex justify-between items-center text-xs">
              <div>
                <span className="text-[var(--vtx-textMuted)] font-medium">Total a Aplicar: </span>
                <span className="text-base font-bold text-[var(--vtx-semanticCryoText)]">
                  ${totalToApply.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                </span>
              </div>
              <div className="text-[var(--vtx-textMuted)]">
                Desglose SAT estimado: <span className="font-semibold text-[var(--vtx-semanticOkText)]">Base ${splitGrossByFreightNet(totalToApply).subtotal.toFixed(2)}</span> | <span className="font-semibold text-[var(--vtx-semanticCryoText)]">IVA ${splitGrossByFreightNet(totalToApply).vat.toFixed(2)}</span>
              </div>
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowNewAppModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
                disabled={totalToApply <= 0}
              >
                Aplicar Pagos a Facturas
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showStampModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowStampModal(false)}
          title="Timbrar Complemento REP 2.0 (CFDI 4.0)"
        >
          <form onSubmit={handleGenerateStamp} className="space-y-3 text-sm">
            <VortexInput
              label="Serie del Complemento"
              value={stampSerie}
              onChange={(val) => setStampSerie(val.toUpperCase())}
              required
              className="font-mono uppercase"
            />

            <VortexSelect
              label="Forma de Pago SAT"
              value={stampFormaPago}
              onChange={(val) => setStampFormaPago(val)}
              options={[
                { value: '03', label: '03 - Transferencia electrónica de fondos' },
                { value: '01', label: '01 - Efectivo' },
                { value: '02', label: '02 - Cheque nominativo' },
                { value: '17', label: '17 - Compensación' },
              ]}
            />

            <p className="text-xs text-[var(--vtx-textMuted)]">
              Al timbrar, se emitirá el XML CFDI 4.0 con el complemento para recepción de pagos REP 2.0, sellado digitalmente y con folio UUID ante el SAT.
            </p>

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowStampModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="cryo"
              >
                Emitir y Timbrar REP
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCancelCompModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCancelCompModal(false)}
          title={t('Cancelar Complemento Fiscal SAT')}
        >
          <form onSubmit={handleCancelComplement} className="space-y-3 text-sm">
            <VortexSelect
              label={t('Motivo de Cancelación SAT')}
              value={cancelMotivo}
              onChange={(val) => setCancelMotivo(val)}
              options={[
                { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
                { value: '01', label: '01 - Comprobante emitido con errores con relación (Requiere UUID)' },
                { value: '03', label: '03 - No se llevó a cabo la operación' },
                { value: '04', label: '04 - Operación nominativa relacionada en una factura global' },
              ]}
            />

            {cancelMotivo === '01' && (
              <VortexInput
                label="UUID de Sustitución SAT"
                value={cancelUuidSustitucion}
                onChange={(val) => setCancelUuidSustitucion(val.toUpperCase())}
                required
                placeholder="E4B219C0-8B91-45AA-..."
                className="font-mono text-xs uppercase"
              />
            )}

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCancelCompModal(false)}
              >
                
                {t('Cerrar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="danger"
              >
                Confirmar Cancelación SAT
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
