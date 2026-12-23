import React from 'react';
import {
  CommercialLitigationCase,
  PrecautionaryEmbargoAsset,
  RestructuredDebtAgreement,
  PromissoryNoteInstallment,
  CreateLitigationCasePayload,
  RegisterPrecautionaryEmbargoPayload,
  ReleasePrecautionaryEmbargoPayload,
  CreateRestructuredDebtAgreementPayload,
  RecordPromissoryNotePaymentPayload,
  SuspendAgreementPayload,
  AuthorizeDebtWriteOffPayload,
} from '../../types/modular-engine';
import { LegalDebtCollectionPrimaryModals } from './LegalDebtCollectionPrimaryModals';
import { LegalDebtCollectionSecondaryModals } from './LegalDebtCollectionSecondaryModals';

interface LegalDebtCollectionModalsProps {
  showCaseModal: boolean;
  setShowCaseModal: (open: boolean) => void;
  newCaseForm: CreateLitigationCasePayload;
  setNewCaseForm: React.Dispatch<React.SetStateAction<CreateLitigationCasePayload>>;
  handleCreateCase: (e: React.FormEvent) => Promise<void>;

  showEmbargoModal: boolean;
  setShowEmbargoModal: (open: boolean) => void;
  selectedCaseForAction: CommercialLitigationCase | null;
  newEmbargoForm: RegisterPrecautionaryEmbargoPayload;
  setNewEmbargoForm: React.Dispatch<React.SetStateAction<RegisterPrecautionaryEmbargoPayload>>;
  handleRegisterEmbargo: (e: React.FormEvent) => Promise<void>;

  showReleaseEmbargoModal: boolean;
  setShowReleaseEmbargoModal: (open: boolean) => void;
  selectedEmbargoForAction: PrecautionaryEmbargoAsset | null;
  releaseEmbargoForm: ReleasePrecautionaryEmbargoPayload;
  setReleaseEmbargoForm: React.Dispatch<React.SetStateAction<ReleasePrecautionaryEmbargoPayload>>;
  handleReleaseEmbargo: (e: React.FormEvent) => Promise<void>;

  showAgreementModal: boolean;
  setShowAgreementModal: (open: boolean) => void;
  newAgreementForm: CreateRestructuredDebtAgreementPayload;
  setNewAgreementForm: React.Dispatch<React.SetStateAction<CreateRestructuredDebtAgreementPayload>>;
  handleCreateAgreement: (e: React.FormEvent) => Promise<void>;

  showSuspendModal: boolean;
  setShowSuspendModal: (open: boolean) => void;
  selectedAgreementForAction: RestructuredDebtAgreement | null;
  suspendForm: SuspendAgreementPayload;
  setSuspendForm: React.Dispatch<React.SetStateAction<SuspendAgreementPayload>>;
  handleSuspendAgreement: (e: React.FormEvent) => Promise<void>;

  showPaymentModal: boolean;
  setShowPaymentModal: (open: boolean) => void;
  selectedInstallmentForAction: PromissoryNoteInstallment | null;
  paymentForm: RecordPromissoryNotePaymentPayload;
  setPaymentForm: React.Dispatch<React.SetStateAction<RecordPromissoryNotePaymentPayload>>;
  handleRecordPayment: (e: React.FormEvent) => Promise<void>;

  showWriteOffModal: boolean;
  setShowWriteOffModal: (open: boolean) => void;
  writeOffForm: AuthorizeDebtWriteOffPayload;
  setWriteOffForm: React.Dispatch<React.SetStateAction<AuthorizeDebtWriteOffPayload>>;
  handleAuthorizeWriteOff: (e: React.FormEvent) => Promise<void>;
}

export const LegalDebtCollectionModals: React.FC<LegalDebtCollectionModalsProps> = (props) => {
  return (
    <>
      <LegalDebtCollectionPrimaryModals
        showCaseModal={props.showCaseModal}
        setShowCaseModal={props.setShowCaseModal}
        newCaseForm={props.newCaseForm}
        setNewCaseForm={props.setNewCaseForm}
        handleCreateCase={props.handleCreateCase}
        showEmbargoModal={props.showEmbargoModal}
        setShowEmbargoModal={props.setShowEmbargoModal}
        selectedCaseForAction={props.selectedCaseForAction}
        newEmbargoForm={props.newEmbargoForm}
        setNewEmbargoForm={props.setNewEmbargoForm}
        handleRegisterEmbargo={props.handleRegisterEmbargo}
        showReleaseEmbargoModal={props.showReleaseEmbargoModal}
        setShowReleaseEmbargoModal={props.setShowReleaseEmbargoModal}
        selectedEmbargoForAction={props.selectedEmbargoForAction}
        releaseEmbargoForm={props.releaseEmbargoForm}
        setReleaseEmbargoForm={props.setReleaseEmbargoForm}
        handleReleaseEmbargo={props.handleReleaseEmbargo}
      />

      <LegalDebtCollectionSecondaryModals
        showAgreementModal={props.showAgreementModal}
        setShowAgreementModal={props.setShowAgreementModal}
        newAgreementForm={props.newAgreementForm}
        setNewAgreementForm={props.setNewAgreementForm}
        handleCreateAgreement={props.handleCreateAgreement}
        showSuspendModal={props.showSuspendModal}
        setShowSuspendModal={props.setShowSuspendModal}
        selectedAgreementForAction={props.selectedAgreementForAction}
        suspendForm={props.suspendForm}
        setSuspendForm={props.setSuspendForm}
        handleSuspendAgreement={props.handleSuspendAgreement}
        showPaymentModal={props.showPaymentModal}
        setShowPaymentModal={props.setShowPaymentModal}
        selectedInstallmentForAction={props.selectedInstallmentForAction}
        paymentForm={props.paymentForm}
        setPaymentForm={props.setPaymentForm}
        handleRecordPayment={props.handleRecordPayment}
        showWriteOffModal={props.showWriteOffModal}
        setShowWriteOffModal={props.setShowWriteOffModal}
        writeOffForm={props.writeOffForm}
        setWriteOffForm={props.setWriteOffForm}
        handleAuthorizeWriteOff={props.handleAuthorizeWriteOff}
      />
    </>
  );
};
