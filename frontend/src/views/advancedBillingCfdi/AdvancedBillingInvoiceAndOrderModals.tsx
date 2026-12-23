import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  CreateBillingInvoiceRequest,
  CancelInvoiceSatRequest,
} from '../../types/modular-engine';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface AdvancedBillingInvoiceAndOrderModalsProps {
  isNewInvoiceModalOpen: boolean;
  setIsNewInvoiceModalOpen: (open: boolean) => void;
  invoiceForm: CreateBillingInvoiceRequest;
  setInvoiceForm: React.Dispatch<React.SetStateAction<CreateBillingInvoiceRequest>>;
  handleCreateInvoice: (e: React.FormEvent) => Promise<void>;
  isCancelModalOpen: boolean;
  setIsCancelModalOpen: (open: boolean) => void;
  cancelForm: CancelInvoiceSatRequest;
  setCancelForm: React.Dispatch<React.SetStateAction<CancelInvoiceSatRequest>>;
  handleCancelInvoice: (e: React.FormEvent) => Promise<void>;
  isAddOrdersModalOpen: boolean;
  setIsAddOrdersModalOpen: (open: boolean) => void;
  orderIdsToAdd: string;
  setOrderIdsToAdd: (val: string) => void;
  handleAddOrders: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedBillingInvoiceAndOrderModals: React.FC<AdvancedBillingInvoiceAndOrderModalsProps> = ({
  isNewInvoiceModalOpen,
  setIsNewInvoiceModalOpen,
  invoiceForm,
  setInvoiceForm,
  handleCreateInvoice,
  isCancelModalOpen,
  setIsCancelModalOpen,
  cancelForm,
  setCancelForm,
  handleCancelInvoice,
  isAddOrdersModalOpen,
  setIsAddOrdersModalOpen,
  orderIdsToAdd,
  setOrderIdsToAdd,
  handleAddOrders,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isNewInvoiceModalOpen}
        onClose={() => setIsNewInvoiceModalOpen(false)}
        title={t('Generar Nueva Prefactura / Comprobante Fiscal')}
      >
        <form onSubmit={handleCreateInvoice} className="space-y-4 text-sm text-[var(--vtx-textPrimary)]">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Serie')}
              value={invoiceForm.series}
              onChange={(val) => setInvoiceForm((prev) => ({ ...prev, series: val }))}
              required
            />
            <VortexInput
              label={t('Folio')}
              value={invoiceForm.folio}
              onChange={(val) => setInvoiceForm((prev) => ({ ...prev, folio: val }))}
              required
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('RFC Cliente')}
              value={invoiceForm.clientRfc}
              onChange={(val) => setInvoiceForm((prev) => ({ ...prev, clientRfc: val }))}
              required
            />
            <VortexInput
              label={t('Razón Social')}
              value={invoiceForm.clientBusinessName}
              onChange={(val) => setInvoiceForm((prev) => ({ ...prev, clientBusinessName: val }))}
              required
            />
          </div>

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label={t('Subtotal ($)')}
              type="number"
              step="0.01"
              value={invoiceForm.subtotalAmount}
              onChange={(val) => {
                const sub = parseFloat(val) || 0;
                const vat = computeVatAmount(sub);
                const ret = computeFreightRetentionAmount(sub);
                const tot = Math.round((sub + vat - ret) * 100) / 100;
                setInvoiceForm((prev) => ({
                  ...prev,
                  subtotalAmount: sub,
                  vatAmount: vat,
                  retentionVatAmount: ret,
                  totalAmount: tot,
                }));
              }}
              required
            />
            <VortexInput
              label="Ret. IVA 4% ($)"
              type="number"
              step="0.01"
              value={invoiceForm.retentionVatAmount}
              onChange={(val) => setInvoiceForm((prev) => ({ ...prev, retentionVatAmount: parseFloat(val) || 0 }))}
              required
            />
            <VortexInput
              label={t('Total ($)')}
              type="number"
              step="0.01"
              value={invoiceForm.totalAmount}
              onChange={(val) => setInvoiceForm((prev) => ({ ...prev, totalAmount: parseFloat(val) || 0 }))}
              required
            />
          </div>

          <VortexTextarea
            label={t('Notas / Observaciones')}
            value={invoiceForm.notes || ''}
            onChange={(val) => setInvoiceForm((prev) => ({ ...prev, notes: val }))}
            rows={2}
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setIsNewInvoiceModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Prefactura
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isCancelModalOpen}
        onClose={() => setIsCancelModalOpen(false)}
        title="Solicitud de Cancelación Fiscal ante el SAT"
      >
        <form onSubmit={handleCancelInvoice} className="space-y-4 text-sm text-[var(--vtx-textPrimary)]">
          <VortexSelect
            label={t('Motivo de Cancelación SAT')}
            value={cancelForm.cancellationMotive}
            onChange={(val) => setCancelForm((prev) => ({ ...prev, cancellationMotive: val }))}
            options={[
              { value: '01', label: '01 - Comprobante emitido con errores con relación' },
              { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
              { value: '03', label: '03 - No se llevó a cabo la operación' },
              { value: '04', label: '04 - Operación nominativa relacionada en una factura global' },
            ]}
          />

          {cancelForm.cancellationMotive === '01' && (
            <VortexInput
              label="UUID Fiscal Sustituto (36 caracteres)"
              placeholder="XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX"
              value={cancelForm.replacementUuid || ''}
              onChange={(val) => setCancelForm((prev) => ({ ...prev, replacementUuid: val }))}
              required
            />
          )}

          <VortexTextarea
            label="Motivo Operativo / Justificación"
            value={cancelForm.notes || ''}
            onChange={(val) => setCancelForm((prev) => ({ ...prev, notes: val }))}
            rows={3}
            required
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setIsCancelModalOpen(false)}>
              
              {t('Volver')}
            </VortexButton>
            <VortexButton variant="danger" type="submit">
              Confirmar Cancelación SAT
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isAddOrdersModalOpen}
        onClose={() => setIsAddOrdersModalOpen(false)}
        title={t('Asociar Pedidos / Cartas Porte a Factura')}
      >
        <form onSubmit={handleAddOrders} className="space-y-4 text-sm text-[var(--vtx-textPrimary)]">
          <VortexInput
            label="IDs de Pedidos Separados por Coma"
            value={orderIdsToAdd}
            onChange={(val) => setOrderIdsToAdd(val)}
            placeholder="ej. 8805, 8806, 8807"
            required
          />

          <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
            <VortexButton variant="secondary" type="button" onClick={() => setIsAddOrdersModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Asociar Pedidos
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
