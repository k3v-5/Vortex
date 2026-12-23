import React from 'react';
import { VendorInvoicingState } from './useVendorInvoicingState';
import { VendorInvoicingOperations } from './useVendorInvoicingOperations';
import { VendorInvoicingFormModals } from './VendorInvoicingFormModals';
import { VendorInvoicingComplianceModals } from './VendorInvoicingComplianceModals';
import { VendorInvoicingBatchAndCarrierModals } from './VendorInvoicingBatchAndCarrierModals';

interface VendorInvoicingModalsProps {
  state: VendorInvoicingState;
  operations: VendorInvoicingOperations;
  companyId: number;
}

export const VendorInvoicingModals: React.FC<VendorInvoicingModalsProps> = ({
  state,
  operations,
  companyId,
}) => {
  return (
    <>
      <VendorInvoicingFormModals
        showNewInvoiceModal={state.showNewInvoiceModal}
        setShowNewInvoiceModal={state.setShowNewInvoiceModal}
        newInvoiceForm={state.newInvoiceForm}
        setNewInvoiceForm={state.setNewInvoiceForm}
        handleRegisterInvoice={operations.handleRegisterInvoice}
        showDetailModal={state.showDetailModal}
        setShowDetailModal={state.setShowDetailModal}
        selectedInvoice={state.selectedInvoice}
        loading={state.loading}
      />

      <VendorInvoicingComplianceModals
        showValidateSatModal={state.showValidateSatModal}
        setShowValidateSatModal={state.setShowValidateSatModal}
        validateSatForm={state.validateSatForm}
        setValidateSatForm={state.setValidateSatForm}
        handleValidateSat={operations.handleValidateSat}
        showApprovalModal={state.showApprovalModal}
        setShowApprovalModal={state.setShowApprovalModal}
        approvalForm={state.approvalForm}
        setApprovalForm={state.setApprovalForm}
        handleAuthorizeInvoice={operations.handleAuthorizeInvoice}
        showCancellationModal={state.showCancellationModal}
        setShowCancellationModal={state.setShowCancellationModal}
        cancellationForm={state.cancellationForm}
        setCancellationForm={state.setCancellationForm}
        handleRecordCancellation={operations.handleRecordCancellation}
        selectedInvoice={state.selectedInvoice}
        loading={state.loading}
      />

      <VendorInvoicingBatchAndCarrierModals
        showBatchPostModal={state.showBatchPostModal}
        setShowBatchPostModal={state.setShowBatchPostModal}
        batchPostForm={state.batchPostForm}
        setBatchPostForm={state.setBatchPostForm}
        handleBatchPost={operations.handleBatchPost}
        selectedInvoiceIds={state.selectedInvoiceIds}
        companyId={companyId}
        showCarrierComplementModal={state.showCarrierComplementModal}
        setShowCarrierComplementModal={state.setShowCarrierComplementModal}
        carrierComplementForm={state.carrierComplementForm}
        setCarrierComplementForm={state.setCarrierComplementForm}
        handleAttachCarrierComplement={operations.handleAttachCarrierComplement}
        selectedInvoice={state.selectedInvoice}
        loading={state.loading}
      />
    </>
  );
};
