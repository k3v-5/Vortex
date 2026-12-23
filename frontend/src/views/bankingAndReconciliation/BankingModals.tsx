import React from 'react';
import { BankingAccountAndMovementModals } from './BankingAccountAndMovementModals';
import { BankingReconciliationModals } from './BankingReconciliationModals';
import { BankingBeneficiaryModals } from './BankingBeneficiaryModals';
import {
  BankingInstitutionDto,
  CorporateBankAccountDto,
  UpsertCorporateBankAccountDto,
  UpsertBankingInstitutionDto,
  RegisterTreasuryMovementDto,
  ExecuteInterbankTransferDto,
  OpenBankReconciliationPeriodDto,
  CloseBankReconciliationPeriodDto,
  UpsertBeneficiaryBankAccountDto,
} from '../../types/modular-engine';

interface BankingModalsProps {
  showAccountModal: boolean;
  setShowAccountModal: (v: boolean) => void;
  showBankModal: boolean;
  setShowBankModal: (v: boolean) => void;
  showMovementModal: boolean;
  setShowMovementModal: (v: boolean) => void;
  showTransferModal: boolean;
  setShowTransferModal: (v: boolean) => void;
  showOpenPeriodModal: boolean;
  setShowOpenPeriodModal: (v: boolean) => void;
  showClosePeriodModal: boolean;
  setShowClosePeriodModal: (v: boolean) => void;
  showImportModal: boolean;
  setShowImportModal: (v: boolean) => void;
  showBeneficiaryModal: boolean;
  setShowBeneficiaryModal: (v: boolean) => void;
  accountForm: UpsertCorporateBankAccountDto;
  setAccountForm: React.Dispatch<React.SetStateAction<UpsertCorporateBankAccountDto>>;
  bankForm: UpsertBankingInstitutionDto;
  setBankForm: React.Dispatch<React.SetStateAction<UpsertBankingInstitutionDto>>;
  movementForm: RegisterTreasuryMovementDto;
  setMovementForm: React.Dispatch<React.SetStateAction<RegisterTreasuryMovementDto>>;
  transferForm: ExecuteInterbankTransferDto;
  setTransferForm: React.Dispatch<React.SetStateAction<ExecuteInterbankTransferDto>>;
  openPeriodForm: OpenBankReconciliationPeriodDto;
  setOpenPeriodForm: React.Dispatch<React.SetStateAction<OpenBankReconciliationPeriodDto>>;
  closePeriodForm: CloseBankReconciliationPeriodDto;
  setClosePeriodForm: React.Dispatch<React.SetStateAction<CloseBankReconciliationPeriodDto>>;
  beneficiaryForm: UpsertBeneficiaryBankAccountDto;
  setBeneficiaryForm: React.Dispatch<React.SetStateAction<UpsertBeneficiaryBankAccountDto>>;
  importRowsText: string;
  setImportRowsText: (v: string) => void;
  institutions: BankingInstitutionDto[];
  accounts: CorporateBankAccountDto[];
  onSaveAccount: (e: React.FormEvent) => Promise<void>;
  onSaveBank: (e: React.FormEvent) => Promise<void>;
  onSaveMovement: (e: React.FormEvent) => Promise<void>;
  onSaveTransfer: (e: React.FormEvent) => Promise<void>;
  onOpenPeriod: (e: React.FormEvent) => Promise<void>;
  onClosePeriod: (e: React.FormEvent) => Promise<void>;
  onImportStatement: (e: React.FormEvent) => Promise<void>;
  onSaveBeneficiary: (e: React.FormEvent) => Promise<void>;
}

export const BankingModals: React.FC<BankingModalsProps> = (props) => {
  return (
    <>
      <BankingAccountAndMovementModals
        showAccountModal={props.showAccountModal}
        setShowAccountModal={props.setShowAccountModal}
        showBankModal={props.showBankModal}
        setShowBankModal={props.setShowBankModal}
        showMovementModal={props.showMovementModal}
        setShowMovementModal={props.setShowMovementModal}
        showTransferModal={props.showTransferModal}
        setShowTransferModal={props.setShowTransferModal}
        accountForm={props.accountForm}
        setAccountForm={props.setAccountForm}
        bankForm={props.bankForm}
        setBankForm={props.setBankForm}
        movementForm={props.movementForm}
        setMovementForm={props.setMovementForm}
        transferForm={props.transferForm}
        setTransferForm={props.setTransferForm}
        institutions={props.institutions}
        accounts={props.accounts}
        onSaveAccount={props.onSaveAccount}
        onSaveBank={props.onSaveBank}
        onSaveMovement={props.onSaveMovement}
        onSaveTransfer={props.onSaveTransfer}
      />
      <BankingReconciliationModals
        showOpenPeriodModal={props.showOpenPeriodModal}
        setShowOpenPeriodModal={props.setShowOpenPeriodModal}
        showClosePeriodModal={props.showClosePeriodModal}
        setShowClosePeriodModal={props.setShowClosePeriodModal}
        showImportModal={props.showImportModal}
        setShowImportModal={props.setShowImportModal}
        accounts={props.accounts}
        openPeriodForm={props.openPeriodForm}
        setOpenPeriodForm={props.setOpenPeriodForm}
        closePeriodForm={props.closePeriodForm}
        setClosePeriodForm={props.setClosePeriodForm}
        importRowsText={props.importRowsText}
        setImportRowsText={props.setImportRowsText}
        onOpenPeriod={props.onOpenPeriod}
        onClosePeriod={props.onClosePeriod}
        onImportStatement={props.onImportStatement}
      />
      <BankingBeneficiaryModals
        showBeneficiaryModal={props.showBeneficiaryModal}
        setShowBeneficiaryModal={props.setShowBeneficiaryModal}
        beneficiaryForm={props.beneficiaryForm}
        setBeneficiaryForm={props.setBeneficiaryForm}
        institutions={props.institutions}
        onSaveBeneficiary={props.onSaveBeneficiary}
      />
    </>
  );
};
