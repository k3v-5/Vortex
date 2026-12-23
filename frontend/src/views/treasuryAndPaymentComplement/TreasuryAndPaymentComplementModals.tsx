import React from 'react';
import {
  CreateBankAccountModal,
  BankAccountDetailModal,
} from './TreasuryAccountModals';
import {
  CreateBankMovementModal,
  ReconcileBankMovementModal,
  BankMovementDetailModal,
} from './TreasuryMovementModals';
import {
  CreatePaymentComplementModal,
  PaymentComplementDetailModal,
} from './TreasuryComplementModals';
import {
  CreateBankAccountPayload,
  BankAccountDetails,
  BankAccountSummary,
  CreateBankMovementPayload,
  ReconcileBankMovementPayload,
  BankMovementDetails,
  BankMovementSummary,
  CreatePaymentComplementPayload,
  PaymentComplementDetails,
} from './types';

interface TreasuryAndPaymentComplementModalsProps {
  tokens: any;
  loading: boolean;
  // Account Modals
  showCreateAccountModal: boolean;
  onCloseCreateAccountModal: () => void;
  newAccount: CreateBankAccountPayload;
  setNewAccount: React.Dispatch<React.SetStateAction<CreateBankAccountPayload>>;
  onCreateAccount: (e?: React.FormEvent | React.MouseEvent) => void;
  showAccountDetailModal: boolean;
  onCloseAccountDetailModal: () => void;
  selectedAccount: BankAccountDetails | null;
  // Movement Modals
  accounts: BankAccountSummary[];
  showCreateMovementModal: boolean;
  onCloseCreateMovementModal: () => void;
  newMovement: CreateBankMovementPayload;
  setNewMovement: React.Dispatch<React.SetStateAction<CreateBankMovementPayload>>;
  onCreateMovement: (e?: React.FormEvent | React.MouseEvent) => void;
  showReconcileModal: boolean;
  onCloseReconcileModal: () => void;
  movementToReconcile: BankMovementSummary | null;
  reconcileData: ReconcileBankMovementPayload;
  setReconcileData: React.Dispatch<React.SetStateAction<ReconcileBankMovementPayload>>;
  onReconcileSubmit: (e?: React.FormEvent | React.MouseEvent) => void;
  showMovementDetailModal: boolean;
  onCloseMovementDetailModal: () => void;
  selectedMovement: BankMovementDetails | null;
  // Complement Modals
  showCreateComplementModal: boolean;
  onCloseCreateComplementModal: () => void;
  newComplement: CreatePaymentComplementPayload;
  setNewComplement: React.Dispatch<React.SetStateAction<CreatePaymentComplementPayload>>;
  onCreateComplement: (e?: React.FormEvent | React.MouseEvent) => void;
  showComplementDetailModal: boolean;
  onCloseComplementDetailModal: () => void;
  selectedComplement: PaymentComplementDetails | null;
  onStampComplement: (id: number) => void;
}

export const TreasuryAndPaymentComplementModals: React.FC<TreasuryAndPaymentComplementModalsProps> = (
  props
) => {
  const { tokens, loading } = props;

  return (
    <>
      <CreateBankAccountModal
        isOpen={props.showCreateAccountModal}
        onClose={props.onCloseCreateAccountModal}
        newAccount={props.newAccount}
        setNewAccount={props.setNewAccount}
        onSubmit={props.onCreateAccount}
        loading={loading}
      />

      <BankAccountDetailModal
        isOpen={props.showAccountDetailModal}
        onClose={props.onCloseAccountDetailModal}
        account={props.selectedAccount}
        tokens={tokens}
      />

      <CreateBankMovementModal
        isOpen={props.showCreateMovementModal}
        onClose={props.onCloseCreateMovementModal}
        newMovement={props.newMovement}
        setNewMovement={props.setNewMovement}
        accounts={props.accounts}
        onSubmit={props.onCreateMovement}
        loading={loading}
      />

      <ReconcileBankMovementModal
        isOpen={props.showReconcileModal}
        onClose={props.onCloseReconcileModal}
        movement={props.movementToReconcile}
        reconcileData={props.reconcileData}
        setReconcileData={props.setReconcileData}
        onSubmit={props.onReconcileSubmit}
        loading={loading}
        tokens={tokens}
      />

      <BankMovementDetailModal
        isOpen={props.showMovementDetailModal}
        onClose={props.onCloseMovementDetailModal}
        movement={props.selectedMovement}
        tokens={tokens}
      />

      <CreatePaymentComplementModal
        isOpen={props.showCreateComplementModal}
        onClose={props.onCloseCreateComplementModal}
        newComplement={props.newComplement}
        setNewComplement={props.setNewComplement}
        onSubmit={props.onCreateComplement}
        loading={loading}
        tokens={tokens}
      />

      <PaymentComplementDetailModal
        isOpen={props.showComplementDetailModal}
        onClose={props.onCloseComplementDetailModal}
        complement={props.selectedComplement}
        onStamp={props.onStampComplement}
        tokens={tokens}
      />
    </>
  );
};
