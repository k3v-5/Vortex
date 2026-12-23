import React from 'react';
import type { ProfitSharingForms } from './useProfitSharingForms';
import type { ProfitSharingOperations } from './useProfitSharingOperations';
import { ReceiptDetailModal } from './ReceiptDetailModal';
import { NewReceiptModal } from './NewReceiptModal';
import { MarbeteAndDisperseModals } from './MarbeteAndDisperseModals';

export interface ProfitSharingModalsProps {
  forms: ProfitSharingForms;
  operations: ProfitSharingOperations;
}

export const ProfitSharingModals: React.FC<ProfitSharingModalsProps> = ({
  forms,
  operations,
}) => {
  return (
    <>
      <ReceiptDetailModal
        forms={forms}
        onAddAdjustment={operations.handleAddAdjustmentConcept}
      />

      <NewReceiptModal
        forms={forms}
        onCreateReceipt={operations.handleCreateReceipt}
      />

      <MarbeteAndDisperseModals
        forms={forms}
        fiscalYear={operations.selectedFiscalYear}
        onRegisterMarbete={operations.handleRegisterMarbete}
        onDisperseLayout={operations.handleDisperseLayout}
      />
    </>
  );
};
