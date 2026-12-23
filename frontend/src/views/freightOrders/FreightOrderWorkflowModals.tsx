import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import type {
  CustomerFreightOrderDto,
  AssignFreightOrderToDispatchDto,
  MarkFreightOrderDeliveredDto,
  InvoiceFreightOrderDto,
} from '../../types/modular-engine';

interface FreightOrderWorkflowModalsProps {
  // Confirm
  showConfirmModal: boolean;
  onCloseConfirm: () => void;
  selectedOrder: CustomerFreightOrderDto | null;
  confirmUserName: string;
  setConfirmUserName: (val: string) => void;
  onConfirmOrder: () => Promise<void>;

  // Assign
  showAssignModal: boolean;
  onCloseAssign: () => void;
  assignForm: AssignFreightOrderToDispatchDto;
  setAssignForm: React.Dispatch<React.SetStateAction<AssignFreightOrderToDispatchDto>>;
  onAssignDispatch: () => Promise<void>;

  // Deliver
  showDeliverModal: boolean;
  onCloseDeliver: () => void;
  deliverForm: MarkFreightOrderDeliveredDto;
  setDeliverForm: React.Dispatch<React.SetStateAction<MarkFreightOrderDeliveredDto>>;
  onDeliver: () => Promise<void>;

  // Invoice
  showInvoiceModal: boolean;
  onCloseInvoice: () => void;
  invoiceForm: InvoiceFreightOrderDto;
  setInvoiceForm: React.Dispatch<React.SetStateAction<InvoiceFreightOrderDto>>;
  onInvoice: () => Promise<void>;

  loading: boolean;
}

export const FreightOrderWorkflowModals: React.FC<FreightOrderWorkflowModalsProps> = ({
  showConfirmModal,
  onCloseConfirm,
  selectedOrder,
  confirmUserName,
  setConfirmUserName,
  onConfirmOrder,

  showAssignModal,
  onCloseAssign,
  assignForm,
  setAssignForm,
  onAssignDispatch,

  showDeliverModal,
  onCloseDeliver,
  deliverForm,
  setDeliverForm,
  onDeliver,

  showInvoiceModal,
  onCloseInvoice,
  invoiceForm,
  setInvoiceForm,
  onInvoice,

  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showConfirmModal && selectedOrder && (
        <VortexModal
          isOpen={showConfirmModal}
          onClose={onCloseConfirm}
          title={<>Confirmación Comercial de Pedido</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4 text-xs">
            <p className="text-[color:var(--vtx-textSecondary)]">
              ¿Desea confirmar el pedido <span className="font-bold text-[color:var(--vtx-semanticCryoText)]">{selectedOrder.folio}</span> del cliente{' '}
              <span className="font-semibold text-[color:var(--vtx-textPrimary)]">{selectedOrder.customerName}</span>?
            </p>

            <div className="p-3 bg-[color:var(--vtx-semanticCryoBg)] border border-[color:var(--vtx-semanticCryoBorder)] rounded-lg text-[color:var(--vtx-semanticCryoText)] space-y-1">
              <div><strong>Tarifa Pactada:</strong> ${selectedOrder.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN</div>
              <div><strong>{t('Ruta:')}</strong> {selectedOrder.originLocationName} &rarr; {selectedOrder.destinationLocationName}</div>
              <div><strong>Efecto:</strong> Se generará un sello criptográfico Control y pasará a la Mesa de Asignación.</div>
            </div>

            <VortexInput
              label="Usuario Supervisor que Confirma:"
              required
              value={confirmUserName}
              onChange={(val) => setConfirmUserName(val)}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseConfirm}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                onClick={onConfirmOrder}
                loading={loading} disabled={loading}
              >
                Confirmar y Emitir Sello
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showAssignModal && (
        <VortexModal
          isOpen={showAssignModal}
          onClose={onCloseAssign}
          title={<>Asignar Pedido a Orden de Asignación Operativa</>}
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-3 text-xs">
            <VortexInput
              label="Folio de Orden de Asignación (OA):"
              required
              value={assignForm.assignmentOrderFolio}
              onChange={(val) => setAssignForm({ ...assignForm, assignmentOrderFolio: val })}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Tractor Económico:"
                required
                value={assignForm.assignedTractorCode}
                onChange={(val) => setAssignForm({ ...assignForm, assignedTractorCode: val })}
              />
              <VortexInput
                label={t('Remolque:')}
                value={assignForm.assignedTrailerCode || ''}
                onChange={(val) => setAssignForm({ ...assignForm, assignedTrailerCode: val })}
              />
            </div>

            <VortexInput
              label="Nombre Completo del Chofer / Operador:"
              required
              value={assignForm.assignedDriverFullName}
              onChange={(val) => setAssignForm({ ...assignForm, assignedDriverFullName: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseAssign}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onAssignDispatch}
                loading={loading} disabled={loading}
              >
                
                {t('Confirmar Asignación')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showDeliverModal && (
        <VortexModal
          isOpen={showDeliverModal}
          onClose={onCloseDeliver}
          title={<>Registrar Entrega de Carga en Destino</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-xs">
            <VortexInput
              label="Recibido por (Nombre y Cargo):"
              required
              value={deliverForm.receivedByPerson}
              onChange={(val) => setDeliverForm({ ...deliverForm, receivedByPerson: val })}
            />

            <VortexInput
              label="Fecha y Hora de Recepción:"
              type="datetime-local"
              required
              value={deliverForm.deliveryDateUtc ? deliverForm.deliveryDateUtc.substring(0, 16) : new Date().toISOString().substring(0, 16)}
              onChange={(val) => setDeliverForm({ ...deliverForm, deliveryDateUtc: new Date(val).toISOString() })}
            />

            <VortexTextarea
              label="Observaciones de Entrega:"
              rows={2}
              value={deliverForm.notes || ''}
              onChange={(val) => setDeliverForm({ ...deliverForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseDeliver}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="cryo"
                onClick={onDeliver}
                loading={loading} disabled={loading}
              >
                Confirmar Entrega
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showInvoiceModal && (
        <VortexModal
          isOpen={showInvoiceModal}
          onClose={onCloseInvoice}
          title={<>Timbrado y Facturación CFDI 4.0</>}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-xs">
            <VortexInput
              label="Folio Interno Factura:"
              required
              value={invoiceForm.invoiceFolio}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, invoiceFolio: val })}
            />

            <VortexInput
              label="UUID Fiscal SAT:"
              required
              value={invoiceForm.invoiceUuid}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, invoiceUuid: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={onCloseInvoice}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                onClick={onInvoice}
                loading={loading} disabled={loading}
              >
                Emitir Factura SAT
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
