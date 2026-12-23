import React from 'react';
import {
  BankAccountSummary,
  FinancialFactoringContractDto,
  ClientBankDepositDto,
} from '../../types/modular-engine';
import {
  CreateContractModal,
  AuthorizeContractModal,
} from './FactoringContractModals';
import {
  CreateDepositModal,
  AttachDocumentModal,
} from './ClientDepositModals';
import {
  NewContractFormState,
  NewDepositFormState,
} from './types';

interface FinancialFactoringModalsProps {
  showCreateContractModal: boolean;
  onCloseCreateContract: () => void;
  newContract: NewContractFormState;
  setNewContract: React.Dispatch<React.SetStateAction<NewContractFormState>>;
  onCreateContractSubmit: (e: React.FormEvent) => void;

  showAuthorizeModal: boolean;
  selectedContractToAuth: FinancialFactoringContractDto | null;
  onCloseAuthorize: () => void;
  onConfirmAuthorize: () => void;

  showCreateDepositModal: boolean;
  onCloseCreateDeposit: () => void;
  newDeposit: NewDepositFormState;
  setNewDeposit: React.Dispatch<React.SetStateAction<NewDepositFormState>>;
  bankAccounts: BankAccountSummary[];
  onCreateDepositSubmit: (e: React.FormEvent) => void;

  showAttachDocModal: boolean;
  selectedDepositForDoc: ClientBankDepositDto | null;
  onCloseAttachDoc: () => void;
  docFileName: string;
  onDocFileNameChange: (val: string) => void;
  docType: string;
  onDocTypeChange: (val: string) => void;
  onAttachDocSubmit: (e: React.FormEvent) => void;

  loading: boolean;
}

export const FinancialFactoringModals: React.FC<FinancialFactoringModalsProps> = ({
  showCreateContractModal,
  onCloseCreateContract,
  newContract,
  setNewContract,
  onCreateContractSubmit,
  showAuthorizeModal,
  selectedContractToAuth,
  onCloseAuthorize,
  onConfirmAuthorize,
  showCreateDepositModal,
  onCloseCreateDeposit,
  newDeposit,
  setNewDeposit,
  bankAccounts,
  onCreateDepositSubmit,
  showAttachDocModal,
  selectedDepositForDoc,
  onCloseAttachDoc,
  docFileName,
  onDocFileNameChange,
  docType,
  onDocTypeChange,
  onAttachDocSubmit,
  loading,
}) => {
  return (
    <>
      <CreateContractModal
        isOpen={showCreateContractModal}
        onClose={onCloseCreateContract}
        newContract={newContract}
        setNewContract={setNewContract}
        onSubmit={onCreateContractSubmit}
        loading={loading}
      />

      <AuthorizeContractModal
        contract={showAuthorizeModal ? selectedContractToAuth : null}
        onClose={onCloseAuthorize}
        onConfirm={onConfirmAuthorize}
        loading={loading}
      />

      <CreateDepositModal
        isOpen={showCreateDepositModal}
        onClose={onCloseCreateDeposit}
        newDeposit={newDeposit}
        setNewDeposit={setNewDeposit}
        bankAccounts={bankAccounts}
        onSubmit={onCreateDepositSubmit}
        loading={loading}
      />

      <AttachDocumentModal
        deposit={showAttachDocModal ? selectedDepositForDoc : null}
        onClose={onCloseAttachDoc}
        docFileName={docFileName}
        onDocFileNameChange={onDocFileNameChange}
        docType={docType}
        onDocTypeChange={onDocTypeChange}
        onSubmit={onAttachDocSubmit}
        loading={loading}
      />
    </>
  );
};
