import React from 'react';
import type {
  CreateExtraordinaryExpenseDto,
  CreateManeuverVoucherDto,
  CreateManeuverReconciliationDto,
  ExtraordinaryExpenseDto,
  ExpenseConceptCatalogDto,
  ManeuverVoucherDto,
} from './types';
import {
  NewExpenseModal,
  AuthorizeExpenseModal,
} from './NewExpenseAndAuthorizeModals';
import {
  NewVoucherModal,
  GenerateReceiptModal,
} from './VoucherAndReceiptModals';
import {
  NewReconciliationModal,
  ExpenseDetailModal,
} from './ReconciliationAndDetailModals';

interface ExtraordinaryExpensesModalsProps {
  showNewExpenseModal: boolean;
  setShowNewExpenseModal: (show: boolean) => void;
  newExpenseForm: CreateExtraordinaryExpenseDto;
  setNewExpenseForm: React.Dispatch<React.SetStateAction<CreateExtraordinaryExpenseDto>>;
  concepts: ExpenseConceptCatalogDto[];
  handleCreateExpense: (e: React.FormEvent) => void;

  showAuthorizeModal: boolean;
  setShowAuthorizeModal: (show: boolean) => void;
  expenseToAuthorize: ExtraordinaryExpenseDto | null;
  authApproved: boolean;
  authNotes: string;
  setAuthNotes: (notes: string) => void;
  handleAuthorizeSingleExpense: () => void;

  showNewVoucherModal: boolean;
  setShowNewVoucherModal: (show: boolean) => void;
  newVoucherForm: CreateManeuverVoucherDto;
  setNewVoucherForm: React.Dispatch<React.SetStateAction<CreateManeuverVoucherDto>>;
  handleCreateVoucher: (e: React.FormEvent) => void;

  showGenerateReceiptModal: boolean;
  setShowGenerateReceiptModal: (show: boolean) => void;
  expenses: ExtraordinaryExpenseDto[];
  selectedDriverForReceipt: string;
  setSelectedDriverForReceipt: (driver: string) => void;
  receiptNotes: string;
  setReceiptNotes: (notes: string) => void;
  handleGenerateReceipt: (e: React.FormEvent) => void;

  showNewReconciliationModal: boolean;
  setShowNewReconciliationModal: (show: boolean) => void;
  newReconciliationForm: CreateManeuverReconciliationDto;
  setNewReconciliationForm: React.Dispatch<React.SetStateAction<CreateManeuverReconciliationDto>>;
  vouchers: ManeuverVoucherDto[];
  handleCreateReconciliation: (e: React.FormEvent) => void;

  showExpenseDetailModal: boolean;
  setShowExpenseDetailModal: (show: boolean) => void;
  selectedExpenseDetail: ExtraordinaryExpenseDto | null;
}

export const ExtraordinaryExpensesModals: React.FC<ExtraordinaryExpensesModalsProps> = ({
  showNewExpenseModal,
  setShowNewExpenseModal,
  newExpenseForm,
  setNewExpenseForm,
  concepts,
  handleCreateExpense,
  showAuthorizeModal,
  setShowAuthorizeModal,
  expenseToAuthorize,
  authApproved,
  authNotes,
  setAuthNotes,
  handleAuthorizeSingleExpense,
  showNewVoucherModal,
  setShowNewVoucherModal,
  newVoucherForm,
  setNewVoucherForm,
  handleCreateVoucher,
  showGenerateReceiptModal,
  setShowGenerateReceiptModal,
  expenses,
  selectedDriverForReceipt,
  setSelectedDriverForReceipt,
  receiptNotes,
  setReceiptNotes,
  handleGenerateReceipt,
  showNewReconciliationModal,
  setShowNewReconciliationModal,
  newReconciliationForm,
  setNewReconciliationForm,
  vouchers,
  handleCreateReconciliation,
  showExpenseDetailModal,
  setShowExpenseDetailModal,
  selectedExpenseDetail,
}) => {
  return (
    <>
      <NewExpenseModal
        isOpen={showNewExpenseModal}
        onClose={() => setShowNewExpenseModal(false)}
        form={newExpenseForm}
        setForm={setNewExpenseForm}
        concepts={concepts}
        onSubmit={handleCreateExpense}
      />

      <AuthorizeExpenseModal
        isOpen={showAuthorizeModal}
        onClose={() => setShowAuthorizeModal(false)}
        expense={expenseToAuthorize}
        authApproved={authApproved}
        authNotes={authNotes}
        setAuthNotes={setAuthNotes}
        onConfirm={handleAuthorizeSingleExpense}
      />

      <NewVoucherModal
        isOpen={showNewVoucherModal}
        onClose={() => setShowNewVoucherModal(false)}
        form={newVoucherForm}
        setForm={setNewVoucherForm}
        onSubmit={handleCreateVoucher}
      />

      <GenerateReceiptModal
        isOpen={showGenerateReceiptModal}
        onClose={() => setShowGenerateReceiptModal(false)}
        expenses={expenses}
        selectedDriver={selectedDriverForReceipt}
        setSelectedDriver={setSelectedDriverForReceipt}
        receiptNotes={receiptNotes}
        setReceiptNotes={setReceiptNotes}
        onSubmit={handleGenerateReceipt}
      />

      <NewReconciliationModal
        isOpen={showNewReconciliationModal}
        onClose={() => setShowNewReconciliationModal(false)}
        form={newReconciliationForm}
        setForm={setNewReconciliationForm}
        vouchers={vouchers}
        onSubmit={handleCreateReconciliation}
      />

      <ExpenseDetailModal
        isOpen={showExpenseDetailModal}
        onClose={() => setShowExpenseDetailModal(false)}
        expense={selectedExpenseDetail}
      />
    </>
  );
};
