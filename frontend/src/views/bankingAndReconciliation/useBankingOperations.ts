import { useState } from 'react';
import { api } from '../../api/client';
import {
  BankReconciliationPeriodDto,
  AutoReconciliationExecutionResultDto,
  BankStatementImportItemDto,
  UpsertCorporateBankAccountDto,
  UpsertBankingInstitutionDto,
  RegisterTreasuryMovementDto,
  ExecuteInterbankTransferDto,
  OpenBankReconciliationPeriodDto,
  CloseBankReconciliationPeriodDto,
  UpsertBeneficiaryBankAccountDto,
} from '../../types/modular-engine';

export const useBankingOperations = (
  selectedCompanyId: number,
  selectedPeriod: BankReconciliationPeriodDto | null,
  loadData: () => Promise<void>,
  setStatementItems: (items: BankStatementImportItemDto[]) => void
) => {
  const [showAccountModal, setShowAccountModal] = useState<boolean>(false);
  const [showBankModal, setShowBankModal] = useState<boolean>(false);
  const [showMovementModal, setShowMovementModal] = useState<boolean>(false);
  const [showTransferModal, setShowTransferModal] = useState<boolean>(false);
  const [showOpenPeriodModal, setShowOpenPeriodModal] = useState<boolean>(false);
  const [showClosePeriodModal, setShowClosePeriodModal] = useState<boolean>(false);
  const [showImportModal, setShowImportModal] = useState<boolean>(false);
  const [showBeneficiaryModal, setShowBeneficiaryModal] = useState<boolean>(false);
  const [autoRecResult, setAutoRecResult] = useState<AutoReconciliationExecutionResultDto | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const [accountForm, setAccountForm] = useState<UpsertCorporateBankAccountDto>({
    bankId: 0,
    accountNumber: '',
    clabe: '',
    currency: 'MXN',
    alias: '',
    accountType: '',
    accountingAccount: '',
    initialBalance: 0,
    visibleInMobile: true,
    visibleInPayrollFiscal: true,
    visibleInPayables: true,
  });

  const [bankForm, setBankForm] = useState<UpsertBankingInstitutionDto>({
    bankCode: '',
    name: '',
    businessName: '',
    rfc: '',
  });

  const [movementForm, setMovementForm] = useState<RegisterTreasuryMovementDto>({
    bankAccountId: 0,
    operationDate: new Date().toISOString().substring(0, 10),
    movementType: 'INGRESO',
    amount: 0,
    currency: 'MXN',
    exchangeRate: 1.0,
    concept: '',
  });

  const [transferForm, setTransferForm] = useState<ExecuteInterbankTransferDto>({
    sourceBankAccountId: 0,
    targetBankAccountId: 0,
    amount: 0,
    currency: 'MXN',
    exchangeRate: 1.0,
    bankFee: 0,
    concept: '',
  });

  const [openPeriodForm, setOpenPeriodForm] = useState<OpenBankReconciliationPeriodDto>({
    bankAccountId: 0,
    year: new Date().getFullYear(),
    month: new Date().getMonth() + 1,
    statementOpeningBalance: 0,
    statementClosingBalance: 0,
    ledgerOpeningBalance: 0,
    ledgerClosingBalance: 0,
  });

  const [closePeriodForm, setClosePeriodForm] = useState<CloseBankReconciliationPeriodDto>({
    periodId: 0,
    supervisorToken: '',
  });

  const [beneficiaryForm, setBeneficiaryForm] = useState<UpsertBeneficiaryBankAccountDto>({
    beneficiaryType: '',
    beneficiaryId: 0,
    beneficiaryName: '',
    bankId: 0,
    accountNumber: '',
    clabe: '',
    currency: 'MXN',
  });

  const [importRowsText, setImportRowsText] = useState<string>(
    '2026-10-10,DEP-88401,03,COBRO FLETE MERCANCIA GENERAL,0,125000,125000\n2026-10-12,CHQ-1045,01,CHEQUE COBRADO EN VENTANILLA,12400,0,112600'
  );

  const handleSaveAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.bankingAndReconciliation.createCompanyAccount(selectedCompanyId, accountForm);
      setShowAccountModal(false);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al registrar cuenta corporativa: ${ex.message || err}`);
    }
  };

  const handleSaveBank = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.bankingAndReconciliation.createInstitution(selectedCompanyId, bankForm);
      setShowBankModal(false);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al registrar institución bancaria: ${ex.message || err}`);
    }
  };

  const handleSaveMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.bankingAndReconciliation.registerTreasuryMovement(selectedCompanyId, movementForm);
      setShowMovementModal(false);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al registrar movimiento: ${ex.message || err}`);
    }
  };

  const handleSaveTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.bankingAndReconciliation.executeTransfer(selectedCompanyId, transferForm);
      setShowTransferModal(false);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al ejecutar traspaso: ${ex.message || err}`);
    }
  };

  const handleOpenPeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.bankingAndReconciliation.openReconciliationPeriod(selectedCompanyId, openPeriodForm);
      setShowOpenPeriodModal(false);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al abrir periodo de conciliación: ${ex.message || err}`);
    }
  };

  const handleClosePeriod = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.bankingAndReconciliation.closeReconciliationPeriod(selectedCompanyId, closePeriodForm);
      setShowClosePeriodModal(false);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al cerrar periodo: ${ex.message || err}`);
    }
  };

  const handleAutoReconcile = async () => {
    if (!selectedPeriod) return;
    setActionError(null);
    try {
      const res = await api.bankingAndReconciliation.executeAutoReconciliation(selectedPeriod.id, selectedCompanyId);
      setAutoRecResult(res);
      await loadData();
      const stmt = await api.bankingAndReconciliation.getStatementItems(selectedPeriod.id, selectedCompanyId);
      setStatementItems(stmt);
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error en conciliación automática: ${ex.message || err}`);
    }
  };

  const handleImportStatement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPeriod) return;
    setActionError(null);
    try {
      const lines = importRowsText.split('\n').filter((l) => l.trim().length > 0);
      const rows = lines.map((line) => {
        const parts = line.split(',');
        return {
          operationDate: parts[0]?.trim() || new Date().toISOString().substring(0, 10),
          reference: parts[1]?.trim() || '',
          transactionCode: parts[2]?.trim() || '01',
          description: parts[3]?.trim() || 'MOVIMIENTO BANCARIO',
          debitAmount: parseFloat(parts[4]?.trim() || '0'),
          creditAmount: parseFloat(parts[5]?.trim() || '0'),
          balance: parseFloat(parts[6]?.trim() || '0'),
        };
      });

      await api.bankingAndReconciliation.importBankStatement(selectedCompanyId, {
        periodId: selectedPeriod.id,
        bankAccountId: selectedPeriod.bankAccountId,
        rows,
      });

      setShowImportModal(false);
      const items = await api.bankingAndReconciliation.getStatementItems(selectedPeriod.id, selectedCompanyId);
      setStatementItems(items);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al importar extracto bancario: ${ex.message || err}`);
    }
  };

  const handleSaveBeneficiary = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.bankingAndReconciliation.createBeneficiaryAccount(selectedCompanyId, beneficiaryForm);
      setShowBeneficiaryModal(false);
      await loadData();
    } catch (err: unknown) {
      const ex = err as Error;
      setActionError(`Error al registrar cuenta de beneficiario: ${ex.message || err}`);
    }
  };

  return {
    showAccountModal,
    setShowAccountModal,
    showBankModal,
    setShowBankModal,
    showMovementModal,
    setShowMovementModal,
    showTransferModal,
    setShowTransferModal,
    showOpenPeriodModal,
    setShowOpenPeriodModal,
    showClosePeriodModal,
    setShowClosePeriodModal,
    showImportModal,
    setShowImportModal,
    showBeneficiaryModal,
    setShowBeneficiaryModal,
    autoRecResult,
    actionError,
    setActionError,
    accountForm,
    setAccountForm,
    bankForm,
    setBankForm,
    movementForm,
    setMovementForm,
    transferForm,
    setTransferForm,
    openPeriodForm,
    setOpenPeriodForm,
    closePeriodForm,
    setClosePeriodForm,
    beneficiaryForm,
    setBeneficiaryForm,
    importRowsText,
    setImportRowsText,
    handleSaveAccount,
    handleSaveBank,
    handleSaveMovement,
    handleSaveTransfer,
    handleOpenPeriod,
    handleClosePeriod,
    handleAutoReconcile,
    handleImportStatement,
    handleSaveBeneficiary,
  };
};
