import React from 'react';
import { PettyCashTransactionModals } from './PettyCashTransactionModals';
import { PettyCashApprovalAndTransferModals } from './PettyCashApprovalAndTransferModals';
import {
  PettyCashFundDto,
  CreateOrUpdatePettyCashFundPayload,
  CreatePettyCashMovementPayload,
  AddVoucherDetailPayload,
  RegisterExtraordinaryExpensePayload,
  InterFundTransferPayload,
  AuthTargetInfo
} from './types';

interface PettyCashAndExpensesModalsProps {
  showFundModal: boolean;
  setShowFundModal: (show: boolean) => void;
  editingFund: PettyCashFundDto | null;
  fundForm: CreateOrUpdatePettyCashFundPayload;
  setFundForm: (form: CreateOrUpdatePettyCashFundPayload) => void;
  handleSaveFund: (e: React.FormEvent) => void;

  showMovementModal: boolean;
  setShowMovementModal: (show: boolean) => void;
  movementForm: CreatePettyCashMovementPayload;
  setMovementForm: (form: CreatePettyCashMovementPayload) => void;
  handleSaveMovement: (e: React.FormEvent) => void;
  funds: PettyCashFundDto[];

  showVoucherModal: boolean;
  setShowVoucherModal: (show: boolean) => void;
  voucherForm: AddVoucherDetailPayload;
  setVoucherForm: (form: AddVoucherDetailPayload) => void;
  handleSaveVoucher: (e: React.FormEvent) => void;

  showExpenseModal: boolean;
  setShowExpenseModal: (show: boolean) => void;
  expenseForm: RegisterExtraordinaryExpensePayload;
  setExpenseForm: (form: RegisterExtraordinaryExpensePayload) => void;
  handleSaveExpense: (e: React.FormEvent) => void;

  showTransferModal: boolean;
  setShowTransferModal: (show: boolean) => void;
  transferForm: InterFundTransferPayload;
  setTransferForm: (form: InterFundTransferPayload) => void;
  handleSaveTransfer: (e: React.FormEvent) => void;

  showAuthModal: boolean;
  setShowAuthModal: (show: boolean) => void;
  authTarget: AuthTargetInfo | null;
  authApproved: boolean;
  authNotes: string;
  setAuthNotes: (notes: string) => void;
  handleExecuteAuthorization: (e: React.FormEvent) => void;
}

export const PettyCashAndExpensesModals: React.FC<PettyCashAndExpensesModalsProps> = (props) => {
  return (
    <>
      <PettyCashTransactionModals
        showFundModal={props.showFundModal}
        setShowFundModal={props.setShowFundModal}
        editingFund={props.editingFund}
        fundForm={props.fundForm}
        setFundForm={props.setFundForm}
        handleSaveFund={props.handleSaveFund}
        showMovementModal={props.showMovementModal}
        setShowMovementModal={props.setShowMovementModal}
        movementForm={props.movementForm}
        setMovementForm={props.setMovementForm}
        handleSaveMovement={props.handleSaveMovement}
        funds={props.funds}
        showVoucherModal={props.showVoucherModal}
        setShowVoucherModal={props.setShowVoucherModal}
        voucherForm={props.voucherForm}
        setVoucherForm={props.setVoucherForm}
        handleSaveVoucher={props.handleSaveVoucher}
      />
      <PettyCashApprovalAndTransferModals
        showExpenseModal={props.showExpenseModal}
        setShowExpenseModal={props.setShowExpenseModal}
        expenseForm={props.expenseForm}
        setExpenseForm={props.setExpenseForm}
        handleSaveExpense={props.handleSaveExpense}
        showTransferModal={props.showTransferModal}
        setShowTransferModal={props.setShowTransferModal}
        transferForm={props.transferForm}
        setTransferForm={props.setTransferForm}
        handleSaveTransfer={props.handleSaveTransfer}
        funds={props.funds}
        showAuthModal={props.showAuthModal}
        setShowAuthModal={props.setShowAuthModal}
        authTarget={props.authTarget}
        authApproved={props.authApproved}
        authNotes={props.authNotes}
        setAuthNotes={props.setAuthNotes}
        handleExecuteAuthorization={props.handleExecuteAuthorization}
      />
    </>
  );
};
