import React from 'react';
import { BillingAndCfdiNewCfdiModal } from './BillingAndCfdiNewCfdiModal';
import { BillingAndCfdiCancelModal } from './BillingAndCfdiCancelModal';
import { BillingAndCfdiCartaPorteModal } from './BillingAndCfdiCartaPorteModal';
import { BillingAndCfdiRetentionModal } from './BillingAndCfdiRetentionModal';
import type { useBillingAndCfdiOperations } from './useBillingAndCfdiOperations';

interface BillingAndCfdiModalsProps {
  ops: ReturnType<typeof useBillingAndCfdiOperations>;
}

export const BillingAndCfdiModals: React.FC<BillingAndCfdiModalsProps> = ({ ops }) => {
  return (
    <>
      {ops.showNewCfdiModal && (
        <BillingAndCfdiNewCfdiModal
          isOpen={ops.showNewCfdiModal}
          onClose={() => ops.setShowNewCfdiModal(false)}
          newCfdi={ops.newCfdi}
          setNewCfdi={ops.setNewCfdi}
          onSubmit={ops.handleCreateCfdi}
        />
      )}

      {ops.showCancelModal && ops.selectedCfdiForCancel && (
        <BillingAndCfdiCancelModal
          isOpen={ops.showCancelModal}
          onClose={() => ops.setShowCancelModal(false)}
          selectedCfdi={ops.selectedCfdiForCancel}
          cancelData={ops.cancelData}
          setCancelData={ops.setCancelData}
          onSubmit={ops.handleSendCancellation}
        />
      )}

      {ops.showNewCartaPorteModal && (
        <BillingAndCfdiCartaPorteModal
          isOpen={ops.showNewCartaPorteModal}
          onClose={() => ops.setShowNewCartaPorteModal(false)}
          newCartaPorte={ops.newCartaPorte}
          setNewCartaPorte={ops.setNewCartaPorte}
          onSubmit={ops.handleCreateCartaPorte}
        />
      )}

      {ops.showNewRetentionModal && (
        <BillingAndCfdiRetentionModal
          isOpen={ops.showNewRetentionModal}
          onClose={() => ops.setShowNewRetentionModal(false)}
          newRetention={ops.newRetention}
          setNewRetention={ops.setNewRetention}
          onSubmit={ops.handleCreateRetention}
        />
      )}
    </>
  );
};
