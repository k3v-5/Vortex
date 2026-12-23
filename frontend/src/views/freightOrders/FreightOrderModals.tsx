import React from 'react';
import type { FreightOrderState } from './useFreightOrderState';
import type { useFreightOrderOperations } from './useFreightOrderOperations';
import { FreightOrderCreateModal } from './FreightOrderCreateModal';
import { FreightOrderWorkflowModals } from './FreightOrderWorkflowModals';
import { FreightOrderCloneModal } from './FreightOrderCloneModal';
import { FreightOrderDetailModals } from './FreightOrderDetailModals';

interface FreightOrderModalsProps {
  state: FreightOrderState;
  operations: ReturnType<typeof useFreightOrderOperations>;
}

export const FreightOrderModals: React.FC<FreightOrderModalsProps> = ({ state, operations }) => {
  return (
    <>
      <FreightOrderCreateModal
        isOpen={state.showCreateModal}
        onClose={() => state.setShowCreateModal(false)}
        form={state.createOrderForm}
        setForm={state.setCreateOrderForm}
        onSubmit={operations.handleCreateOrder}
        loading={state.loading}
      />

      <FreightOrderWorkflowModals
        showConfirmModal={state.showConfirmModal}
        onCloseConfirm={() => state.setShowConfirmModal(false)}
        selectedOrder={state.selectedOrder}
        confirmUserName={state.confirmUserName}
        setConfirmUserName={state.setConfirmUserName}
        onConfirmOrder={operations.handleConfirmOrder}

        showAssignModal={state.showAssignModal}
        onCloseAssign={() => state.setShowAssignModal(false)}
        assignForm={state.assignForm}
        setAssignForm={state.setAssignForm}
        onAssignDispatch={operations.handleAssignDispatch}

        showDeliverModal={state.showDeliverModal}
        onCloseDeliver={() => state.setShowDeliverModal(false)}
        deliverForm={state.deliverForm}
        setDeliverForm={state.setDeliverForm}
        onDeliver={operations.handleDeliver}

        showInvoiceModal={state.showInvoiceModal}
        onCloseInvoice={() => state.setShowInvoiceModal(false)}
        invoiceForm={state.invoiceForm}
        setInvoiceForm={state.setInvoiceForm}
        onInvoice={operations.handleInvoice}

        loading={state.loading}
      />

      <FreightOrderCloneModal
        isOpen={state.showCloneModal}
        onClose={() => state.setShowCloneModal(false)}
        cloneForm={state.cloneForm}
        setCloneForm={state.setCloneForm}
        onCloneOrder={operations.handleCloneOrder}
        loading={state.loading}
      />

      <FreightOrderDetailModals
        selectedOrder={state.selectedOrder}
        showAddProductModal={state.showAddProductModal}
        onCloseAddProduct={() => state.setShowAddProductModal(false)}
        productForm={state.productForm}
        setProductForm={state.setProductForm}
        onAddProduct={operations.handleAddProduct}

        showAddChargeModal={state.showAddChargeModal}
        onCloseAddCharge={() => state.setShowAddChargeModal(false)}
        chargeForm={state.chargeForm}
        setChargeForm={state.setChargeForm}
        onAddCharge={operations.handleAddCharge}

        showAddAttachmentModal={state.showAddAttachmentModal}
        onCloseAddAttachment={() => state.setShowAddAttachmentModal(false)}
        attachmentForm={state.attachmentForm}
        setAttachmentForm={state.setAttachmentForm}
        onAddAttachment={operations.handleAddAttachment}

        loading={state.loading}
      />
    </>
  );
};
