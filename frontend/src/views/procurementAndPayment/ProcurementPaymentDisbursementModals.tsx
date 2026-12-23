import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { useProcurementPaymentForms } from './useProcurementPaymentForms';

interface ProcurementPaymentDisbursementModalsProps {
  forms: ReturnType<typeof useProcurementPaymentForms>;
  handleCreateBatch: (e: React.FormEvent) => Promise<void>;
  handleAddBatchItem: (e: React.FormEvent) => Promise<void>;
  handleExecuteDisbursement: (e: React.FormEvent) => Promise<void>;
}

export const ProcurementPaymentDisbursementModals: React.FC<ProcurementPaymentDisbursementModalsProps> = ({
  forms,
  handleCreateBatch,
  handleAddBatchItem,
  handleExecuteDisbursement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.isBatchModalOpen}
        onClose={() => forms.setIsBatchModalOpen(false)}
        title={t('Crear Lote de Programación de Pagos')}
      >
        <form onSubmit={handleCreateBatch} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Folio Lote')}
              value={forms.batchFolio}
              onChange={(val) => forms.setBatchFolio(val)}
              required
            />
            <VortexInput
              label={t('Fecha Programada')}
              type="date"
              value={forms.batchDate}
              onChange={(val) => forms.setBatchDate(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Cuenta Bancaria"
              type="number"
              value={forms.batchBankId}
              onChange={(val) => forms.setBatchBankId(Number(val))}
              required
            />
            <VortexInput
              label="No. Cuenta / Banco"
              value={forms.batchAccountNum}
              onChange={(val) => forms.setBatchAccountNum(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Moneda')}
              value={forms.batchCurrency}
              onChange={(val) => forms.setBatchCurrency(val)}
              required
            />
            <VortexInput
              label="Aprobado Por"
              value={forms.batchApprover}
              onChange={(val) => forms.setBatchApprover(val)}
              required
            />
          </div>
          <VortexInput
            label={t('Observaciones')}
            value={forms.batchRemarks}
            onChange={(val) => forms.setBatchRemarks(val)}
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsBatchModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Lote
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isBatchItemModalOpen}
        onClose={() => forms.setIsBatchItemModalOpen(false)}
        title={t('Agregar Factura a Lote de Pago')}
      >
        <form onSubmit={handleAddBatchItem} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Lote"
              type="number"
              value={forms.itemBatchId}
              onChange={(val) => forms.setItemBatchId(Number(val))}
              required
            />
            <VortexSelect
              label={t('Método de Pago')}
              value={forms.itemPayMethod}
              onChange={(val) => forms.setItemPayMethod(val)}
              options={[
                { value: 'SPEI', label: 'SPEI / Transferencia' },
                { value: 'CHEQUE', label: 'Cheque Nominativo' },
                { value: 'TARJETA', label: 'Tarjeta Corporativa' },
              ]}
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Factura Proveedor"
              type="number"
              value={forms.itemInvId}
              onChange={(val) => forms.setItemInvId(Number(val))}
              required
            />
            <VortexInput
              label={t('Folio Factura')}
              value={forms.itemInvFolio}
              onChange={(val) => forms.setItemInvFolio(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('ID Proveedor')}
              type="number"
              value={forms.itemSupplierId}
              onChange={(val) => forms.setItemSupplierId(Number(val))}
              required
            />
            <VortexInput
              label="Nombre Proveedor"
              value={forms.itemSupplierName}
              onChange={(val) => forms.setItemSupplierName(val)}
              required
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Monto a Pagar"
              type="number"
              step="0.01"
              value={forms.itemSchedAmount}
              onChange={(val) => forms.setItemSchedAmount(Number(val))}
              required
            />
            <VortexInput
              label="Saldo Factura"
              type="number"
              step="0.01"
              value={forms.itemRemBalance}
              onChange={(val) => forms.setItemRemBalance(Number(val))}
              required
            />
            <VortexInput
              label="% Comisión"
              type="number"
              step="0.01"
              value={forms.itemCommissionPct}
              onChange={(val) => forms.setItemCommissionPct(Number(val))}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsBatchItemModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Agregar al Lote
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isDisbursementModalOpen}
        onClose={() => forms.setIsDisbursementModalOpen(false)}
        title={t('Ejecutar Dispersión Masiva Bancaria')}
      >
        <form onSubmit={handleExecuteDisbursement} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Lote a Dispersar"
              type="number"
              value={forms.disbBatchId}
              onChange={(val) => forms.setDisbBatchId(Number(val))}
              required
            />
            <VortexInput
              label="Folio Dispersión"
              value={forms.disbFolio}
              onChange={(val) => forms.setDisbFolio(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Póliza Contable (Opcional)"
              type="number"
              value={forms.disbVoucherId ?? ''}
              onChange={(val) => forms.setDisbVoucherId(val ? Number(val) : undefined)}
            />
            <VortexInput
              label="Referencia Bancaria SPEI"
              value={forms.disbBankRef}
              onChange={(val) => forms.setDisbBankRef(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Monto Total Dispersado"
              type="number"
              step="0.01"
              value={forms.disbTotal}
              onChange={(val) => forms.setDisbTotal(Number(val))}
              required
            />
            <VortexInput
              label="Operador / Ejecutor"
              value={forms.disbExecutor}
              onChange={(val) => forms.setDisbExecutor(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Comprobante Bancario (Archivo/Ref)"
              value={forms.disbSlip}
              onChange={(val) => forms.setDisbSlip(val)}
              required
            />
            <VortexInput
              label="Notas de Ejecución"
              value={forms.disbNotes}
              onChange={(val) => forms.setDisbNotes(val)}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsDisbursementModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Confirmar Dispersión')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
