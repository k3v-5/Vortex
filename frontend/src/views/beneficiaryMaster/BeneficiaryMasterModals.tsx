import React from 'react';
import { BeneficiaryCreateModal } from './BeneficiaryCreateModal';
import { BeneficiaryDetailModal } from './BeneficiaryDetailModal';
import { BeneficiaryAddBankModal, BeneficiaryVerifyBankModal } from './BeneficiaryBankModals';
import { BeneficiaryAddContactModal, BeneficiaryAddDocModal } from './BeneficiaryContactAndDocModals';
import type { useBeneficiaryMasterOperations } from './useBeneficiaryMasterOperations';

interface BeneficiaryMasterModalsProps {
  tokens: any;
  ops: ReturnType<typeof useBeneficiaryMasterOperations>;
}

export const BeneficiaryMasterModals: React.FC<BeneficiaryMasterModalsProps> = ({
  tokens,
  ops,
}) => {
  return (
    <>
      <BeneficiaryCreateModal
        tokens={tokens}
        isOpen={ops.isNewBeneficiaryModalOpen}
        onClose={() => ops.setIsNewBeneficiaryModalOpen(false)}
        newBeneficiary={ops.newBeneficiary}
        setNewBeneficiary={ops.setNewBeneficiary}
        onSubmit={ops.handleCreateBeneficiary}
        actionLoading={ops.actionLoading}
      />

      <BeneficiaryDetailModal
        tokens={tokens}
        isOpen={ops.isDetailModalOpen}
        onClose={() => ops.setIsDetailModalOpen(false)}
        beneficiary={ops.selectedBeneficiary}
        onOpenAddBank={() => {
          if (ops.selectedBeneficiary) {
            ops.setNewBankAccount((prev) => ({
              ...prev,
              beneficiaryId: ops.selectedBeneficiary!.id,
              accountHolderName: ops.selectedBeneficiary!.legalName,
            }));
            ops.setIsAddBankModalOpen(true);
          }
        }}
        onOpenAddContact={() => {
          if (ops.selectedBeneficiary) {
            ops.setNewContact((prev) => ({
              ...prev,
              beneficiaryId: ops.selectedBeneficiary!.id,
            }));
            ops.setIsAddContactModalOpen(true);
          }
        }}
        onOpenAddDoc={() => {
          if (ops.selectedBeneficiary) {
            ops.setNewDocument((prev) => ({
              ...prev,
              beneficiaryId: ops.selectedBeneficiary!.id,
            }));
            ops.setIsAddDocModalOpen(true);
          }
        }}
      />

      <BeneficiaryAddBankModal
        tokens={tokens}
        isOpen={ops.isAddBankModalOpen}
        onClose={() => ops.setIsAddBankModalOpen(false)}
        newBankAccount={ops.newBankAccount}
        setNewBankAccount={ops.setNewBankAccount}
        onSubmit={ops.handleAddBankAccount}
        actionLoading={ops.actionLoading}
      />

      <BeneficiaryVerifyBankModal
        tokens={tokens}
        isOpen={ops.isVerifyBankModalOpen}
        onClose={() => ops.setIsVerifyBankModalOpen(false)}
        selectedAccount={ops.selectedAccount}
        verifyDecision={ops.verifyDecision}
        setVerifyDecision={ops.setVerifyDecision}
        verifyReason={ops.verifyReason}
        setVerifyReason={ops.setVerifyReason}
        onConfirm={ops.handleVerifyBankAccount}
        actionLoading={ops.actionLoading}
      />

      <BeneficiaryAddContactModal
        tokens={tokens}
        isOpen={ops.isAddContactModalOpen}
        onClose={() => ops.setIsAddContactModalOpen(false)}
        newContact={ops.newContact}
        setNewContact={ops.setNewContact}
        onSubmit={ops.handleAddContact}
        actionLoading={ops.actionLoading}
      />

      <BeneficiaryAddDocModal
        tokens={tokens}
        isOpen={ops.isAddDocModalOpen}
        onClose={() => ops.setIsAddDocModalOpen(false)}
        newDocument={ops.newDocument}
        setNewDocument={ops.setNewDocument}
        onSubmit={ops.handleAddDocument}
        actionLoading={ops.actionLoading}
      />
    </>
  );
};
