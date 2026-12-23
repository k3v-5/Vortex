import React from 'react';
import type { BankAccountSummary } from '../../types/modular-engine';
import { ProcurementOrderAndApprovalModals } from './ProcurementOrderAndApprovalModals';
import { ProcurementInvoiceAndPaymentModals } from './ProcurementInvoiceAndPaymentModals';
import { ProcurementPriceListAndWarrantyModals } from './ProcurementPriceListAndWarrantyModals';
import type { useProcurementWorkflowOperations } from './useProcurementWorkflowOperations';

interface ProcurementModalsProps {
  ops: ReturnType<typeof useProcurementWorkflowOperations>;
  bankAccounts: BankAccountSummary[];
}

export const ProcurementModals: React.FC<ProcurementModalsProps> = ({ ops, bankAccounts }) => {
  return (
    <>
      <ProcurementOrderAndApprovalModals
        isOrderModalOpen={ops.isOrderModalOpen}
        setIsOrderModalOpen={ops.setIsOrderModalOpen}
        newOrder={ops.newOrder}
        setNewOrder={ops.setNewOrder}
        handleCreateOrder={ops.handleCreateOrder}
        isApprovalModalOpen={ops.isApprovalModalOpen}
        setIsApprovalModalOpen={ops.setIsApprovalModalOpen}
        selectedOrder={ops.selectedOrder}
        approvalDecision={ops.approvalDecision}
        setApprovalDecision={ops.setApprovalDecision}
        approvalComments={ops.approvalComments}
        setApprovalComments={ops.setApprovalComments}
        approverRole={ops.approverRole}
        setApproverRole={ops.setApproverRole}
        handleAuthorizeOrReject={ops.handleAuthorizeOrReject}
      />

      <ProcurementInvoiceAndPaymentModals
        isInvoiceModalOpen={ops.isInvoiceModalOpen}
        setIsInvoiceModalOpen={ops.setIsInvoiceModalOpen}
        newInvoice={ops.newInvoice}
        setNewInvoice={ops.setNewInvoice}
        handleRegisterInvoice={ops.handleRegisterInvoice}
        isPaymentModalOpen={ops.isPaymentModalOpen}
        setIsPaymentModalOpen={ops.setIsPaymentModalOpen}
        newPayment={ops.newPayment}
        setNewPayment={ops.setNewPayment}
        handleRegisterPayment={ops.handleRegisterPayment}
        bankAccounts={bankAccounts}
      />

      <ProcurementPriceListAndWarrantyModals
        isPriceListModalOpen={ops.isPriceListModalOpen}
        setIsPriceListModalOpen={ops.setIsPriceListModalOpen}
        newPriceList={ops.newPriceList}
        setNewPriceList={ops.setNewPriceList}
        handleCreatePriceList={ops.handleCreatePriceList}
        isWarrantyModalOpen={ops.isWarrantyModalOpen}
        setIsWarrantyModalOpen={ops.setIsWarrantyModalOpen}
        newWarranty={ops.newWarranty}
        setNewWarranty={ops.setNewWarranty}
        handleRegisterWarranty={ops.handleRegisterWarranty}
      />
    </>
  );
};
