import React from 'react';
import {
  CompanyBankAccount,
  BankBeneficiaryAccount,
  CreateBankInternalTransferRequest,
  ImportBankStatementRequest,
  AutoReconcileResult,
  CloseBankConciliationRequest,
  RegisterBankBeneficiaryAccountRequest,
  GenerateDisbursementLayoutRequest,
} from '../../types/modular-engine';
import { TransferModal, ImportStatementModal } from './BankingTreasuryTransferModals';
import { AutoReconcileResultModal, CloseConciliationModal } from './BankingTreasuryConciliationModals';
import { RegisterBeneficiaryModal, GenerateLayoutModal } from './BankingTreasuryDisbursementModals';

interface BankingTreasuryModalsProps {
  accounts: CompanyBankAccount[];
  beneficiaries: BankBeneficiaryAccount[];
  loading: boolean;
  showTransferModal: boolean;
  setShowTransferModal: (show: boolean) => void;
  transferForm: CreateBankInternalTransferRequest;
  setTransferForm: React.Dispatch<React.SetStateAction<CreateBankInternalTransferRequest>>;
  handleCreateTransfer: (e: React.FormEvent) => void;
  showImportStatementModal: boolean;
  setShowImportStatementModal: (show: boolean) => void;
  importForm: ImportBankStatementRequest;
  setImportForm: React.Dispatch<React.SetStateAction<ImportBankStatementRequest>>;
  handleImportStatement: (e: React.FormEvent) => void;
  showAutoReconcileModal: boolean;
  setShowAutoReconcileModal: (show: boolean) => void;
  lastAutoReconcileResult: AutoReconcileResult | null;
  showCloseConciliationModal: boolean;
  setShowCloseConciliationModal: (show: boolean) => void;
  closeConciliationForm: CloseBankConciliationRequest;
  setCloseConciliationForm: React.Dispatch<React.SetStateAction<CloseBankConciliationRequest>>;
  handleCloseConciliation: (e: React.FormEvent) => void;
  showBeneficiaryModal: boolean;
  setShowBeneficiaryModal: (show: boolean) => void;
  beneficiaryForm: RegisterBankBeneficiaryAccountRequest;
  setBeneficiaryForm: React.Dispatch<React.SetStateAction<RegisterBankBeneficiaryAccountRequest>>;
  handleRegisterBeneficiary: (e: React.FormEvent) => void;
  showLayoutModal: boolean;
  setShowLayoutModal: (show: boolean) => void;
  layoutForm: GenerateDisbursementLayoutRequest;
  setLayoutForm: React.Dispatch<React.SetStateAction<GenerateDisbursementLayoutRequest>>;
  toggleLayoutBeneficiary: (beneficiaryId: number) => void;
  updateLayoutAmount: (index: number, amount: number) => void;
  updateLayoutConcept: (index: number, concept: string) => void;
  handleGenerateLayout: (e: React.FormEvent) => void;
}

export const BankingTreasuryModals: React.FC<BankingTreasuryModalsProps> = (props) => {
  return (
    <>
      <TransferModal
        isOpen={props.showTransferModal}
        onClose={() => props.setShowTransferModal(false)}
        onSubmit={props.handleCreateTransfer}
        accounts={props.accounts}
        transferForm={props.transferForm}
        setTransferForm={props.setTransferForm}
        loading={props.loading}
      />

      <ImportStatementModal
        isOpen={props.showImportStatementModal}
        onClose={() => props.setShowImportStatementModal(false)}
        onSubmit={props.handleImportStatement}
        accounts={props.accounts}
        importForm={props.importForm}
        setImportForm={props.setImportForm}
        loading={props.loading}
      />

      <AutoReconcileResultModal
        isOpen={props.showAutoReconcileModal}
        onClose={() => props.setShowAutoReconcileModal(false)}
        result={props.lastAutoReconcileResult}
      />

      <CloseConciliationModal
        isOpen={props.showCloseConciliationModal}
        onClose={() => props.setShowCloseConciliationModal(false)}
        onSubmit={props.handleCloseConciliation}
        accounts={props.accounts}
        closeConciliationForm={props.closeConciliationForm}
        setCloseConciliationForm={props.setCloseConciliationForm}
        loading={props.loading}
      />

      <RegisterBeneficiaryModal
        isOpen={props.showBeneficiaryModal}
        onClose={() => props.setShowBeneficiaryModal(false)}
        onSubmit={props.handleRegisterBeneficiary}
        beneficiaryForm={props.beneficiaryForm}
        setBeneficiaryForm={props.setBeneficiaryForm}
        loading={props.loading}
      />

      <GenerateLayoutModal
        isOpen={props.showLayoutModal}
        onClose={() => props.setShowLayoutModal(false)}
        onSubmit={props.handleGenerateLayout}
        accounts={props.accounts}
        beneficiaries={props.beneficiaries}
        layoutForm={props.layoutForm}
        setLayoutForm={props.setLayoutForm}
        toggleLayoutBeneficiary={props.toggleLayoutBeneficiary}
        updateLayoutAmount={props.updateLayoutAmount}
        updateLayoutConcept={props.updateLayoutConcept}
        loading={props.loading}
      />
    </>
  );
};
