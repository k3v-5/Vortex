import React from 'react';
import { CheckCircle, Download } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import { VendorContraReceiptState } from './useVendorContraReceiptState';
import { VendorContraReceiptOperations } from './useVendorContraReceiptOperations';
import { formatCurrency } from './vendorContraReceiptColumns';
import { computeVatAmount } from '../../utils/fiscalTaxRates';

interface VendorContraReceiptTaxAndBatchModalsProps {
  state: VendorContraReceiptState;
  operations: VendorContraReceiptOperations;
}

export const VendorContraReceiptTaxAndBatchModals: React.FC<VendorContraReceiptTaxAndBatchModalsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {state.showNewTaxInvoiceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowNewTaxInvoiceModal(false)}
          title="Registrar Factura en Bóveda Fiscal CFDI 4.0"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={operations.handleRegisterTaxInvoice} className="space-y-3 text-xs">
            <VortexInput
              label="UUID SAT (Folio Fiscal)"
              type="text"
              value={state.newInvoiceUuid}
              onChange={(val) => state.setNewInvoiceUuid(val)}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Serie')}
                type="text"
                value={state.newInvoiceSeries}
                onChange={(val) => state.setNewInvoiceSeries(val)}
              />
              <VortexInput
                label={t('Folio')}
                type="text"
                value={state.newInvoiceFolio}
                onChange={(val) => state.setNewInvoiceFolio(val)}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="RFC Emisor (Proveedor)"
                type="text"
                value={state.newInvoiceIssuerRfc}
                onChange={(val) => state.setNewInvoiceIssuerRfc(val)}
                required
              />
              <VortexInput
                label="Razón Social Emisor"
                type="text"
                value={state.newInvoiceIssuerName}
                onChange={(val) => state.setNewInvoiceIssuerName(val)}
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('RFC Receptor')}
                type="text"
                value={state.newInvoiceReceiverRfc}
                onChange={(val) => state.setNewInvoiceReceiverRfc(val)}
                required
              />
              <VortexSelect
                label={t('Método de Pago')}
                value={state.newInvoicePaymentMethod}
                onChange={(val) => state.setNewInvoicePaymentMethod(val)}
                options={[
                  { value: 'PPD', label: 'PPD - Pago en parcialidades' },
                  { value: 'PUE', label: 'PUE - Pago en una sola exhibición' },
                ]}
              />
            </div>

            <div className="grid grid-cols-4 gap-2">
              <VortexInput
                label={t('Subtotal')}
                type="number"
                value={String(state.newInvoiceSubtotal)}
                onChange={(val) => {
                  const num = Number(val);
                  state.setNewInvoiceSubtotal(num);
                  state.setNewInvoiceVat16(computeVatAmount(num));
                }}
                required
              />
              <VortexInput
                label="IVA Trasladado"
                type="number"
                value={String(state.newInvoiceVat16)}
                onChange={(val) => state.setNewInvoiceVat16(Number(val))}
                required
              />
              <VortexInput
                label="Retención IVA"
                type="number"
                value={String(state.newInvoiceVatRetained)}
                onChange={(val) => state.setNewInvoiceVatRetained(Number(val))}
              />
              <VortexInput
                label="Retención ISR"
                type="number"
                value={String(state.newInvoiceIsrRetained)}
                onChange={(val) => state.setNewInvoiceIsrRetained(Number(val))}
              />
            </div>

            <VortexSelect
              label="Forma de Pago SAT"
              value={state.newInvoicePaymentForm}
              onChange={(val) => state.setNewInvoicePaymentForm(val)}
              options={[
                { value: '03', label: '03 - Transferencia electrónica de fondos' },
                { value: '01', label: '01 - Efectivo' },
                { value: '02', label: '02 - Cheque nominativo' },
                { value: '99', label: '99 - Por definir' },
              ]}
            />

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowNewTaxInvoiceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                
                {t('Guardar Factura')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showNewBeneficiaryModal && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowNewBeneficiaryModal(false)}
          title="Nuevo Beneficiario de Pago CxP"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={operations.handleCreateBeneficiary} className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Código')}
                type="text"
                value={state.newBenCode}
                onChange={(val) => state.setNewBenCode(val)}
                required
              />
              <VortexInput
                label={t('RFC')}
                type="text"
                value={state.newBenRfc}
                onChange={(val) => state.setNewBenRfc(val)}
                required
              />
            </div>

            <VortexInput
              label="Nombre o Razón Social"
              type="text"
              value={state.newBenName}
              onChange={(val) => state.setNewBenName(val)}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Banco Receptor')}
                type="text"
                value={state.newBenBank}
                onChange={(val) => state.setNewBenBank(val)}
                required
              />
              <VortexInput
                label={t('CLABE Interbancaria (18 dígitos)')}
                type="text"
                maxLength={18}
                value={state.newBenClabe}
                onChange={(val) => state.setNewBenClabe(val)}
                required
              />
            </div>

            <div className="grid grid-cols-3 gap-2">
              <VortexInput
                label={t('Días Crédito')}
                type="number"
                value={String(state.newBenCreditDays)}
                onChange={(val) => state.setNewBenCreditDays(Number(val))}
                required
              />
              <VortexInput
                label="Límite Crédito ($)"
                type="number"
                value={String(state.newBenCreditLimit)}
                onChange={(val) => state.setNewBenCreditLimit(Number(val))}
                required
              />
              <VortexInput
                label={t('Cuenta Contable')}
                type="text"
                value={state.newBenAccountCode}
                onChange={(val) => state.setNewBenAccountCode(val)}
              />
            </div>

            <div className="flex justify-end gap-2 pt-3">
              <VortexButton
                variant="secondary"
                onClick={() => state.setShowNewBeneficiaryModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Guardar Beneficiario
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {state.showDiotBatchModal && state.generatedBatch && (
        <VortexModal
          isOpen={true}
          onClose={() => state.setShowDiotBatchModal(false)}
          title={
            <div className="flex items-center gap-2">
              <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              Archivo Batch DIOT Generado Exitosamente
            </div>
          }
          subtitle={`Lote: ${state.generatedBatch.batchFolio} | Archivo: ${state.generatedBatch.downloadFileName}`}
          maxWidthClass="max-w-2xl"
        >
          <div className="space-y-4">
            <div className="grid grid-cols-3 gap-3 bg-[var(--vtx-bgElevated)] p-3 rounded-lg text-xs">
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">Registros:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{state.generatedBatch.totalRecordsCount}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">Total Pagado:</span>
                <span className="font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(state.generatedBatch.totalDisbursedAmount)}</span>
              </div>
              <div>
                <span className="text-[var(--vtx-textSecondary)] block">IVA Acreditable:</span>
                <span className="font-bold text-[var(--vtx-semanticCryoText)]">{formatCurrency(state.generatedBatch.totalVatPaid16)}</span>
              </div>
            </div>

            <VortexTextarea
              label="Contenido Oficial TXT (Formato SAT Anexo 8)"
              value={state.generatedBatch.officialTxtContent}
              readOnly
              rows={6}
            />

            <div className="flex justify-between items-center pt-2">
              <span className="text-xs text-[var(--vtx-textSecondary)]">
                Listo para carga batch en el aplicativo DIOT 2026 del SAT
              </span>
              <div className="flex gap-2">
                <VortexButton
                  variant="secondary"
                  onClick={() => state.setShowDiotBatchModal(false)}
                >
                  
                  {t('Cerrar')}
                </VortexButton>
                <VortexButton
                  variant="primary"
                  icon={Download}
                  onClick={operations.downloadDiotTxtFile}
                >
                  Descargar Archivo TXT
                </VortexButton>
              </div>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
