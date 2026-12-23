import React from 'react';
import type { useProcurementForms } from './useProcurementForms';
import type { useProcurementOperations } from './useProcurementOperations';
import {
  NewRequisitionModal,
  ConvertRequisitionModal,
  FulfillRequisitionModal,
} from './RequisitionAndConvertModals';
import {
  NewOrderModal,
  ApproveOrderModal,
} from './OrderAndApproveModals';

interface ProcurementModalsProps {
  forms: ReturnType<typeof useProcurementForms>;
  operations: ReturnType<typeof useProcurementOperations>;
}

export const ProcurementModals: React.FC<ProcurementModalsProps> = ({
  forms,
  operations,
}) => {
  return (
    <>
      <NewRequisitionModal
        isOpen={forms.showNewRequisitionModal}
        onClose={() => forms.setShowNewRequisitionModal(false)}
        forms={forms}
        onSubmit={operations.handleCreateRequisition}
      />

      <ConvertRequisitionModal
        isOpen={forms.showConvertModal}
        onClose={() => forms.setShowConvertModal(false)}
        requisition={forms.selectedRequisition}
        forms={forms}
        onSubmit={operations.handleConvertRequisition}
      />

      <FulfillRequisitionModal
        isOpen={forms.showFulfillModal}
        onClose={() => forms.setShowFulfillModal(false)}
        forms={forms}
        onSubmit={operations.handleFulfillRequisition}
      />

      <NewOrderModal
        isOpen={forms.showNewOrderModal}
        onClose={() => forms.setShowNewOrderModal(false)}
        forms={forms}
        onSubmit={operations.handleCreateOrder}
      />

      <ApproveOrderModal
        isOpen={forms.showApproveOrderModal}
        onClose={() => forms.setShowApproveOrderModal(false)}
        order={forms.selectedOrder}
        forms={forms}
        onSubmit={operations.handleApproveOrder}
      />
    </>
  );
};
