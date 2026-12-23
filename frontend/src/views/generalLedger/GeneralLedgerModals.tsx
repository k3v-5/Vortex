import React from 'react';
import type {
  JournalEntryDetailDto,
  AccountingPeriodDto,
  DiotLayoutResultDto,
} from '../../types/modular-engine';
import type { NewEntryFormState, NewAccountFormState } from './types';
import { GeneralLedgerEntryAndDetailModals } from './GeneralLedgerEntryAndDetailModals';
import { GeneralLedgerAccountAndPeriodModals } from './GeneralLedgerAccountAndPeriodModals';

interface GeneralLedgerModalsProps {
  newEntryModalOpen: boolean;
  setNewEntryModalOpen: (open: boolean) => void;
  newEntryForm: NewEntryFormState;
  setNewEntryForm: React.Dispatch<React.SetStateAction<NewEntryFormState>>;
  handleCreateEntry: (e: React.FormEvent) => Promise<void>;
  detailEntryModal: JournalEntryDetailDto | null;
  setDetailEntryModal: (detail: JournalEntryDetailDto | null) => void;
  newAccountModalOpen: boolean;
  setNewAccountModalOpen: (open: boolean) => void;
  newAccountForm: NewAccountFormState;
  setNewAccountForm: React.Dispatch<React.SetStateAction<NewAccountFormState>>;
  handleCreateAccount: (e: React.FormEvent) => Promise<void>;
  periodLocksModal: AccountingPeriodDto | null;
  setPeriodLocksModal: React.Dispatch<React.SetStateAction<AccountingPeriodDto | null>>;
  handleUpdatePeriodLocks: (e: React.FormEvent) => Promise<void>;
  diotResultModal: DiotLayoutResultDto | null;
  setDiotResultModal: (res: DiotLayoutResultDto | null) => void;
  showToast: (text: string, type?: 'success' | 'error' | 'info') => void;
}

export const GeneralLedgerModals: React.FC<GeneralLedgerModalsProps> = ({
  newEntryModalOpen,
  setNewEntryModalOpen,
  newEntryForm,
  setNewEntryForm,
  handleCreateEntry,
  detailEntryModal,
  setDetailEntryModal,
  newAccountModalOpen,
  setNewAccountModalOpen,
  newAccountForm,
  setNewAccountForm,
  handleCreateAccount,
  periodLocksModal,
  setPeriodLocksModal,
  handleUpdatePeriodLocks,
  diotResultModal,
  setDiotResultModal,
  showToast,
}) => {
  return (
    <>
      <GeneralLedgerEntryAndDetailModals
        newEntryModalOpen={newEntryModalOpen}
        setNewEntryModalOpen={setNewEntryModalOpen}
        newEntryForm={newEntryForm}
        setNewEntryForm={setNewEntryForm}
        handleCreateEntry={handleCreateEntry}
        detailEntryModal={detailEntryModal}
        setDetailEntryModal={setDetailEntryModal}
      />
      <GeneralLedgerAccountAndPeriodModals
        newAccountModalOpen={newAccountModalOpen}
        setNewAccountModalOpen={setNewAccountModalOpen}
        newAccountForm={newAccountForm}
        setNewAccountForm={setNewAccountForm}
        handleCreateAccount={handleCreateAccount}
        periodLocksModal={periodLocksModal}
        setPeriodLocksModal={setPeriodLocksModal}
        handleUpdatePeriodLocks={handleUpdatePeriodLocks}
        diotResultModal={diotResultModal}
        setDiotResultModal={setDiotResultModal}
        showToast={showToast}
      />
    </>
  );
};
