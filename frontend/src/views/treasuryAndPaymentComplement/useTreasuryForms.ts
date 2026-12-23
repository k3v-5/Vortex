import { useState } from 'react';
import {
  CreateBankAccountPayload,
  CreateBankMovementPayload,
  ReconcileBankMovementPayload,
  CreatePaymentComplementPayload,
  BankMovementSummary,
} from './types';

export function useTreasuryForms(activeCompanyId: number) {
  // Accounts
  const [showCreateAccountModal, setShowCreateAccountModal] = useState(false);
  const [showAccountDetailModal, setShowAccountDetailModal] = useState(false);
  const [newAccount, setNewAccount] = useState<CreateBankAccountPayload>({
    companyId: activeCompanyId,
    bankName: '',
    accountNumber: '',
    clabe: '',
    alias: '',
    accountType: '',
    currency: 'MXN',
    initialBalance: 0,
    accountingAccountCode: '',
  });

  const resetNewAccount = (companyId: number) => {
    setNewAccount({
      companyId,
      bankName: '',
      accountNumber: '',
      clabe: '',
      alias: '',
      accountType: '',
      currency: 'MXN',
      initialBalance: 0,
      accountingAccountCode: '',
    });
  };

  // Movements
  const [movementTypeFilter, setMovementTypeFilter] = useState<string>('TODOS');
  const [reconciledFilter, setReconciledFilter] = useState<string>('TODOS');
  const [searchMovement, setSearchMovement] = useState<string>('');
  const [showCreateMovementModal, setShowCreateMovementModal] = useState(false);
  const [showReconcileModal, setShowReconcileModal] = useState(false);
  const [movementToReconcile, setMovementToReconcile] = useState<BankMovementSummary | null>(null);
  const [showMovementDetailModal, setShowMovementDetailModal] = useState(false);

  const [newMovement, setNewMovement] = useState<CreateBankMovementPayload>({
    companyId: activeCompanyId,
    bankAccountId: 0,
    movementType: 'INGRESO',
    category: 'COBRO_CLIENTE',
    amount: 0,
    concept: '',
    referenceNumber: '',
    beneficiaryOrClientName: '',
    beneficiaryRfc: '',
  });

  const resetNewMovement = (companyId: number, defaultBankAccountId: number = 0) => {
    setNewMovement({
      companyId,
      bankAccountId: defaultBankAccountId,
      movementType: 'INGRESO',
      category: 'COBRO_CLIENTE',
      amount: 0,
      concept: '',
      referenceNumber: '',
      beneficiaryOrClientName: '',
      beneficiaryRfc: '',
    });
  };

  const [reconcileData, setReconcileData] = useState<ReconcileBankMovementPayload>({
    bankStatementFolio: '',
    bankStatementDateUtc: new Date().toISOString().substring(0, 10),
    notes: '',
  });

  const resetReconcileData = () => {
    setReconcileData({
      bankStatementFolio: '',
      bankStatementDateUtc: new Date().toISOString().substring(0, 10),
      notes: '',
    });
  };

  // Complements
  const [complementStatusFilter, setComplementStatusFilter] = useState<string>('TODOS');
  const [showCreateComplementModal, setShowCreateComplementModal] = useState(false);
  const [showComplementDetailModal, setShowComplementDetailModal] = useState(false);

  const [newComplement, setNewComplement] = useState<CreatePaymentComplementPayload>({
    companyId: activeCompanyId,
    clientId: 0,
    clientRfc: '',
    clientBusinessName: '',
    paymentForm: '03',
    currency: 'MXN',
    relatedDocuments: [
      {
        relatedInvoiceId: 0,
        installmentNumber: 1,
        previousBalanceAmount: 0,
        paidAmount: 0,
      },
    ],
  });

  const resetNewComplement = (companyId: number) => {
    setNewComplement({
      companyId,
      clientId: 0,
      clientRfc: '',
      clientBusinessName: '',
      paymentForm: '03',
      currency: 'MXN',
      relatedDocuments: [
        {
          relatedInvoiceId: 0,
          installmentNumber: 1,
          previousBalanceAmount: 0,
          paidAmount: 0,
        },
      ],
    });
  };

  return {
    // Accounts
    showCreateAccountModal,
    setShowCreateAccountModal,
    showAccountDetailModal,
    setShowAccountDetailModal,
    newAccount,
    setNewAccount,
    resetNewAccount,
    // Movements
    movementTypeFilter,
    setMovementTypeFilter,
    reconciledFilter,
    setReconciledFilter,
    searchMovement,
    setSearchMovement,
    showCreateMovementModal,
    setShowCreateMovementModal,
    showReconcileModal,
    setShowReconcileModal,
    movementToReconcile,
    setMovementToReconcile,
    showMovementDetailModal,
    setShowMovementDetailModal,
    newMovement,
    setNewMovement,
    resetNewMovement,
    reconcileData,
    setReconcileData,
    resetReconcileData,
    // Complements
    complementStatusFilter,
    setComplementStatusFilter,
    showCreateComplementModal,
    setShowCreateComplementModal,
    showComplementDetailModal,
    setShowComplementDetailModal,
    newComplement,
    setNewComplement,
    resetNewComplement,
  };
}
