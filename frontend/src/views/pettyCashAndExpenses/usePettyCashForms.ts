import { useState, useCallback } from 'react';
import {
  PettyCashFundDto,
  AuthTargetInfo,
  CreateOrUpdatePettyCashFundPayload,
  CreatePettyCashMovementPayload,
  AddVoucherDetailPayload,
  RegisterExtraordinaryExpensePayload,
  InterFundTransferPayload
} from './types';

export function usePettyCashForms(funds: PettyCashFundDto[], onError?: (msg: string) => void) {
  const [showFundModal, setShowFundModal] = useState<boolean>(false);
  const [editingFund, setEditingFund] = useState<PettyCashFundDto | null>(null);
  const [showMovementModal, setShowMovementModal] = useState<boolean>(false);
  const [showVoucherModal, setShowVoucherModal] = useState<boolean>(false);
  const [showExpenseModal, setShowExpenseModal] = useState<boolean>(false);
  const [showTransferModal, setShowTransferModal] = useState<boolean>(false);
  const [showAuthModal, setShowAuthModal] = useState<boolean>(false);
  const [authTarget, setAuthTarget] = useState<AuthTargetInfo | null>(null);
  const [authApproved, setAuthApproved] = useState<boolean>(true);
  const [authNotes, setAuthNotes] = useState<string>('');

  const [fundForm, setFundForm] = useState<CreateOrUpdatePettyCashFundPayload>({
    fundCode: '',
    fundName: '',
    terminalOrHub: '',
    custodianEmployeeId: 0,
    custodianEmployeeName: '',
    assignedAmount: 0,
    currency: 'MXN',
    bankAccountCode: '',
    accountingAccountCode: ''
  });

  const [movementForm, setMovementForm] = useState<CreatePettyCashMovementPayload>({
    fundId: 0,
    movementType: 'EGRESO_GASTO',
    movementDate: new Date().toISOString().substring(0, 10),
    requestingEmployeeId: 0,
    requestingEmployeeName: '',
    subtotalAmount: 0,
    taxesAmount: 0,
    totalAmount: 0,
    beneficiaryOrPayee: '',
    conceptReason: '',
    referenceFolio: '',
    notes: ''
  });

  const [voucherForm, setVoucherForm] = useState<AddVoucherDetailPayload>({
    movementId: 0,
    expenseConceptId: 0,
    expenseConceptCode: '',
    expenseConceptName: '',
    fiscalUuid: '',
    invoiceFolio: '',
    supplierTaxId: '',
    supplierName: '',
    subtotal: 0,
    taxes: 0,
    total: 0,
    isDeductibleSat: true,
    attachmentFileName: '',
    notes: ''
  });

  const [expenseForm, setExpenseForm] = useState<RegisterExtraordinaryExpensePayload>({
    tripAssignmentId: null,
    tripFolio: '',
    driverEmployeeId: 0,
    driverName: '',
    vehicleEconomicNumber: '',
    expenseDate: new Date().toISOString().substring(0, 10),
    expenseCategory: 'MANIOBRA',
    amount: 0,
    currency: 'MXN',
    exchangeRate: 1,
    justification: '',
    highwayLocationOrZone: '',
    isMassiveLoad: false,
    fiscalUuid: '',
    receiptFolio: ''
  });

  const [transferForm, setTransferForm] = useState<InterFundTransferPayload>({
    sourceFundId: 0,
    targetFundId: 0,
    transferAmount: 0,
    reason: ''
  });

  const openFundCreate = useCallback(() => {
    setEditingFund(null);
    setFundForm({
      fundCode: '',
      fundName: '',
      terminalOrHub: '',
      custodianEmployeeId: 0,
      custodianEmployeeName: '',
      assignedAmount: 0,
      currency: 'MXN',
      bankAccountCode: '',
      accountingAccountCode: ''
    });
    setShowFundModal(true);
  }, []);

  const openFundEdit = useCallback((f: PettyCashFundDto) => {
    setEditingFund(f);
    setFundForm({
      fundCode: f.fundCode,
      fundName: f.fundName,
      terminalOrHub: f.terminalOrHub,
      custodianEmployeeId: f.custodianEmployeeId,
      custodianEmployeeName: f.custodianEmployeeName,
      assignedAmount: f.assignedAmount,
      currency: f.currency,
      bankAccountCode: f.bankAccountCode,
      accountingAccountCode: f.accountingAccountCode
    });
    setShowFundModal(true);
  }, []);

  const openMovementCreate = useCallback((defaultFundId?: number) => {
    const targetFund = funds.find(f => f.id === (defaultFundId || funds[0]?.id));
    setMovementForm({
      fundId: targetFund ? targetFund.id : (funds[0]?.id || 1),
      movementType: 'EGRESO_GASTO',
      movementDate: new Date().toISOString().substring(0, 10),
      requestingEmployeeId: 0,
      requestingEmployeeName: '',
      subtotalAmount: 500,
      taxesAmount: 80,
      totalAmount: 580,
      beneficiaryOrPayee: '',
      conceptReason: '',
      referenceFolio: `REC-${Date.now().toString().slice(-5)}`,
      notes: ''
    });
    setShowMovementModal(true);
  }, [funds]);

  const openExpenseCreate = useCallback(() => {
    setExpenseForm({
      tripAssignmentId: null,
      tripFolio: '',
      driverEmployeeId: 0,
      driverName: '',
      vehicleEconomicNumber: '',
      expenseDate: new Date().toISOString().substring(0, 10),
      expenseCategory: 'MANIOBRA',
      amount: 650,
      currency: 'MXN',
      exchangeRate: 1.0,
      justification: '',
      highwayLocationOrZone: '',
      isMassiveLoad: false,
      fiscalUuid: '',
      receiptFolio: `NOT-${Date.now().toString().slice(-4)}`
    });
    setShowExpenseModal(true);
  }, []);

  const openTransferModal = useCallback(() => {
    if (funds.length < 2) {
      onError?.('Se requieren al menos dos fondos activos para realizar transferencias.');
      return;
    }
    setTransferForm({
      sourceFundId: funds[0].id,
      targetFundId: funds[1].id,
      transferAmount: 1000,
      reason: 'Reasignación de liquidez operativa entre terminales'
    });
    setShowTransferModal(true);
  }, [funds, onError]);

  const openAuthModal = useCallback((id: number, type: 'MOVEMENT' | 'EXTRAORDINARY_EXPENSE', description: string, defaultApproved = true) => {
    setAuthTarget({ id, type, description });
    setAuthApproved(defaultApproved);
    setAuthNotes('');
    setShowAuthModal(true);
  }, []);

  return {
    showFundModal,
    setShowFundModal,
    editingFund,
    setEditingFund,
    fundForm,
    setFundForm,
    openFundCreate,
    openFundEdit,
    showMovementModal,
    setShowMovementModal,
    movementForm,
    setMovementForm,
    openMovementCreate,
    showVoucherModal,
    setShowVoucherModal,
    voucherForm,
    setVoucherForm,
    showExpenseModal,
    setShowExpenseModal,
    expenseForm,
    setExpenseForm,
    openExpenseCreate,
    showTransferModal,
    setShowTransferModal,
    transferForm,
    setTransferForm,
    openTransferModal,
    showAuthModal,
    setShowAuthModal,
    authTarget,
    setAuthTarget,
    authApproved,
    setAuthApproved,
    authNotes,
    setAuthNotes,
    openAuthModal
  };
}
