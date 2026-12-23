import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import type { useProcurementPaymentForms } from './useProcurementPaymentForms';

interface ProcurementPaymentLinkModalsProps {
  forms: ReturnType<typeof useProcurementPaymentForms>;
  handleLinkInvoice: (e: React.FormEvent) => Promise<void>;
  handleCreateInvoicePart: (e: React.FormEvent) => Promise<void>;
}

export const ProcurementPaymentLinkModals: React.FC<ProcurementPaymentLinkModalsProps> = ({
  forms,
  handleLinkInvoice,
  handleCreateInvoicePart,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.isInvoiceLinkModalOpen}
        onClose={() => forms.setIsInvoiceLinkModalOpen(false)}
        title="Vincular Factura Fiscal con Orden de Compra"
      >
        <form onSubmit={handleLinkInvoice} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Factura"
              type="number"
              value={forms.linkInvoiceId}
              onChange={(val) => forms.setLinkInvoiceId(Number(val))}
              required
            />
            <VortexInput
              label={t('Folio Factura')}
              value={forms.linkInvoiceFolio}
              onChange={(val) => forms.setLinkInvoiceFolio(val)}
              required
            />
          </div>
          <VortexInput
            label={t('UUID Fiscal SAT')}
            value={forms.linkFiscalUuid}
            onChange={(val) => forms.setLinkFiscalUuid(val)}
            required
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Orden de Compra"
              type="number"
              value={forms.linkPoId}
              onChange={(val) => forms.setLinkPoId(Number(val))}
              required
            />
            <VortexInput
              label="Folio OC"
              value={forms.linkPoFolio}
              onChange={(val) => forms.setLinkPoFolio(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Total Factura MXN"
              type="number"
              step="0.01"
              value={forms.linkInvoiceTotal}
              onChange={(val) => forms.setLinkInvoiceTotal(Number(val))}
              required
            />
            <VortexInput
              label="Monto Vinculado MXN"
              type="number"
              step="0.01"
              value={forms.linkAmount}
              onChange={(val) => forms.setLinkAmount(Number(val))}
              required
            />
          </div>
          <VortexInput
            label={t('Notas / Observaciones')}
            value={forms.linkNotes}
            onChange={(val) => forms.setLinkNotes(val)}
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsInvoiceLinkModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Vinculación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isInvoicePartModalOpen}
        onClose={() => forms.setIsInvoicePartModalOpen(false)}
        title="Vincular Refacción a Factura de Proveedor"
      >
        <form onSubmit={handleCreateInvoicePart} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Factura"
              type="number"
              value={forms.partInvoiceId}
              onChange={(val) => forms.setPartInvoiceId(Number(val))}
              required
            />
            <VortexInput
              label={t('Folio Factura')}
              value={forms.partInvoiceFolio}
              onChange={(val) => forms.setPartInvoiceFolio(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Refacción"
              value={forms.partCode}
              onChange={(val) => forms.setPartCode(val)}
              required
            />
            <VortexInput
              label="Nombre Refacción"
              value={forms.partName}
              onChange={(val) => forms.setPartName(val)}
              required
            />
          </div>
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Orden Servicio (Opcional)"
              type="number"
              value={forms.partWoId ?? ''}
              onChange={(val) => forms.setPartWoId(val ? Number(val) : undefined)}
            />
            <VortexInput
              label={t('Cantidad')}
              type="number"
              value={forms.partQty}
              onChange={(val) => forms.setPartQty(Number(val))}
              required
            />
            <VortexInput
              label="Costo Unitario"
              type="number"
              step="0.01"
              value={forms.partUnitCost}
              onChange={(val) => forms.setPartUnitCost(Number(val))}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Almacén Destino')}
              value={forms.partWarehouse}
              onChange={(val) => forms.setPartWarehouse(val)}
              required
            />
            <div className="flex items-center pt-5">
              <VortexCheckbox
                label="Es pieza inventariable"
                checked={forms.partIsInventory}
                onChange={(checked) => forms.setPartIsInventory(checked)}
              />
            </div>
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsInvoicePartModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Refacción
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
