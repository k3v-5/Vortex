import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import type { useProcurementPaymentForms } from './useProcurementPaymentForms';

interface ProcurementPaymentWarehouseModalsProps {
  forms: ReturnType<typeof useProcurementPaymentForms>;
  handleCreateRequisition: (e: React.FormEvent) => Promise<void>;
  handleCreateReceipt: (e: React.FormEvent) => Promise<void>;
}

export const ProcurementPaymentWarehouseModals: React.FC<ProcurementPaymentWarehouseModalsProps> = ({
  forms,
  handleCreateRequisition,
  handleCreateReceipt,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.isRequisitionModalOpen}
        onClose={() => forms.setIsRequisitionModalOpen(false)}
        title="Registrar Requisición de Compra de Almacén"
      >
        <form onSubmit={handleCreateRequisition} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Requisición"
              value={forms.reqFolio}
              onChange={(val) => forms.setReqFolio(val)}
              required
            />
            <VortexInput
              label={t('Departamento')}
              value={forms.reqDept}
              onChange={(val) => forms.setReqDept(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Solicitante')}
              value={forms.reqBy}
              onChange={(val) => forms.setReqBy(val)}
              required
            />
            <VortexInput
              label="Fecha Requerida"
              type="date"
              value={forms.reqDate}
              onChange={(val) => forms.setReqDate(val)}
              required
            />
          </div>
          <VortexInput
            label="Costo Estimado MXN"
            type="number"
            step="0.01"
            value={forms.reqCost}
            onChange={(val) => forms.setReqCost(Number(val))}
            required
          />
          <VortexTextarea
            label="Justificación Operativa"
            value={forms.reqJust}
            onChange={(val) => forms.setReqJust(val)}
            rows={3}
            required
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsRequisitionModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Guardar Requisición')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isReceiptModalOpen}
        onClose={() => forms.setIsReceiptModalOpen(false)}
        title={t('Confirmar Recepción de Mercancía en Almacén')}
      >
        <form onSubmit={handleCreateReceipt} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Folio Recepción"
              value={forms.rcpFolio}
              onChange={(val) => forms.setRcpFolio(val)}
              required
            />
            <VortexInput
              label="Folio OC"
              value={forms.rcpPoFolio}
              onChange={(val) => forms.setRcpPoFolio(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Orden de Compra"
              type="number"
              value={forms.rcpPoId}
              onChange={(val) => forms.setRcpPoId(Number(val))}
              required
            />
            <VortexInput
              label="ID Almacén"
              type="number"
              value={forms.rcpWhId}
              onChange={(val) => forms.setRcpWhId(Number(val))}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Nombre Almacén"
              value={forms.rcpWhName}
              onChange={(val) => forms.setRcpWhName(val)}
              required
            />
            <VortexInput
              label="Recibido Por (Almacenista)"
              value={forms.rcpReceiver}
              onChange={(val) => forms.setRcpReceiver(val)}
              required
            />
          </div>
          <div className="space-y-2">
            <VortexCheckbox
              label="¿Existe discrepancia con la orden de compra?"
              checked={forms.rcpHasDiscrepancy}
              onChange={(checked) => forms.setRcpHasDiscrepancy(checked)}
            />
            {forms.rcpHasDiscrepancy && (
              <VortexTextarea
                label="Detalle de la Discrepancia"
                value={forms.rcpDiscrepancyNotes}
                onChange={(val) => forms.setRcpDiscrepancyNotes(val)}
                rows={2}
              />
            )}
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsReceiptModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Confirmar Recepción')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
