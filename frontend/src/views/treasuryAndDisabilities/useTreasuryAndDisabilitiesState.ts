import { useState } from 'react';
import {
  CorporateBankAccountDto,
  CreateCorporateBankAccountPayload,
  BankMovementTransactionDto,
  RegisterBankMovementPayload,
  TransferBetweenAccountsPayload,
  ManualBankReconciliationBatchDto,
  CreateReconciliationBatchPayload,
  ApproveReconciliationBatchPayload,
  CashFlowCategoryBudgetDto,
  UpsertCashFlowBudgetPayload,
  TreasuryLayOutBatchDto,
  GenerateTreasuryDispersalLayoutPayload,
  DisperseTreasuryLayoutPayload,
  WorkerMedicalDisabilityDto,
  RegisterWorkerDisabilityPayload,
  RegisterSuaDisabilityIncidentPayload,
  TreasurySummaryKpiDto,
} from '../../types/modular-engine';

export type TreasuryTab = 'accounts' | 'reconciliation' | 'cashFlow' | 'layouts' | 'disabilities';

export function useTreasuryAndDisabilitiesState() {
  const [activeTab, setActiveTab] = useState<TreasuryTab>('accounts');
  const [loading, setLoading] = useState<boolean>(true);
  const [kpis, setKpis] = useState<TreasurySummaryKpiDto | null>(null);

  const [accounts, setAccounts] = useState<CorporateBankAccountDto[]>([]);
  const [selectedAccountId, setSelectedAccountId] = useState<number | null>(null);
  const [movements, setMovements] = useState<BankMovementTransactionDto[]>([]);
  const [loadingMovements, setLoadingMovements] = useState<boolean>(false);

  const [reconciliationBatches, setReconciliationBatches] = useState<ManualBankReconciliationBatchDto[]>([]);
  const [cashFlowBudgets, setCashFlowBudgets] = useState<CashFlowCategoryBudgetDto[]>([]);
  const [layouts, setLayouts] = useState<TreasuryLayOutBatchDto[]>([]);
  const [disabilities, setDisabilities] = useState<WorkerMedicalDisabilityDto[]>([]);

  const [showCreateAccountModal, setShowCreateAccountModal] = useState<boolean>(false);
  const [showTransferModal, setShowTransferModal] = useState<boolean>(false);
  const [showNewMovementModal, setShowNewMovementModal] = useState<boolean>(false);
  const [showCreateBatchModal, setShowCreateBatchModal] = useState<boolean>(false);
  const [showApproveBatchModal, setShowApproveBatchModal] = useState<boolean>(false);
  const [selectedBatchId, setSelectedBatchId] = useState<number>(0);
  const [showCashFlowModal, setShowCashFlowModal] = useState<boolean>(false);
  const [showGenerateLayoutModal, setShowGenerateLayoutModal] = useState<boolean>(false);
  const [showDisperseLayoutModal, setShowDisperseLayoutModal] = useState<boolean>(false);
  const [selectedLayoutId, setSelectedLayoutId] = useState<number>(0);
  const [showRegisterDisabilityModal, setShowRegisterDisabilityModal] = useState<boolean>(false);
  const [showSuaModal, setShowSuaModal] = useState<boolean>(false);
  const [selectedDisabilityId, setSelectedDisabilityId] = useState<number>(0);

  const [createAccountForm, setCreateAccountForm] = useState<CreateCorporateBankAccountPayload>({
    accountNumber: '',
    clabeNumber: '',
    bankKey: 'BBVA',
    bankName: '',
    branchName: '',
    currency: 'MXN',
    accountType: 0,
    initialBalance: 0,
    accountingLedgerCode: '',
    satBankCode: '',
    requiresDualAuthorization: true,
  });

  const [transferForm, setTransferForm] = useState<TransferBetweenAccountsPayload>({
    sourceAccountId: 0,
    destinationAccountId: 0,
    amount: 0,
    currency: 'MXN',
    concept: '',
    referenceNumber: '',
    authorizerSignature1: '',
    authorizerSignature2: '',
  });

  const [movementForm, setMovementForm] = useState<RegisterBankMovementPayload>({
    corporateBankAccountId: 0,
    valueDate: new Date().toISOString().split('T')[0],
    movementType: 1,
    amount: 0,
    currency: 'MXN',
    exchangeRate: 1,
    referenceNumber: '',
    beneficiaryOrPayerName: '',
    beneficiaryRfc: '',
    description: '',
  });

  const [batchForm, setBatchForm] = useState<CreateReconciliationBatchPayload>({
    corporateBankAccountId: 0,
    fiscalYear: new Date().getFullYear(),
    monthNumber: new Date().getMonth() + 1,
    cutoffDate: new Date().toISOString().split('T')[0],
    bankStatementClosingBalance: 0,
    bookLedgerClosingBalance: 0,
    inTransitDepositsTotal: 0,
    outstandingChecksAndChargesTotal: 0,
    reconciliationNotes: '',
  });

  const [approveBatchForm, setApproveBatchForm] = useState<ApproveReconciliationBatchPayload>({
    batchId: 0,
    approvedBy: '',
    approverNotes: '',
  });

  const [cashFlowForm, setCashFlowForm] = useState<UpsertCashFlowBudgetPayload>({
    conceptCode: '',
    conceptName: '',
    isIncome: true,
    classification: 1,
    projectedMonthlyBudget: 0,
    realAccruedAmount: 0,
    accountingLedgerGroup: '',
    satGroupCode: '',
  });

  const [layoutForm, setLayoutForm] = useState<GenerateTreasuryDispersalLayoutPayload>({
    corporateBankAccountId: 0,
    bankDestinationProtocol: '',
    executionDate: new Date().toISOString().split('T')[0],
    movementIds: [],
  });

  const [disperseLayoutForm, setDisperseLayoutForm] = useState<DisperseTreasuryLayoutPayload>({
    layoutBatchId: 0,
    dispersedBy: '',
    bankTrackingCode: '',
  });

  const [disabilityForm, setDisabilityForm] = useState<RegisterWorkerDisabilityPayload>({
    certificateFolioImss: '',
    employeeId: 0,
    employeeNumber: '',
    employeeName: '',
    nss: '',
    riskBranch: 1,
    certificateStatus: 1,
    startDate: new Date().toISOString().split('T')[0],
    endDate: new Date(Date.now() + 5 * 86400000).toISOString().split('T')[0],
    daysAuthorized: 0,
    subsidyPercentage: 0,
    baseDailySalary: 0,
    diagnosisCodeCie10: '',
    diagnosisDescription: '',
    medicalUnitClinicNumber: '',
    attendingPhysicianName: '',
    evidenceDocumentUrl: '',
    evidenceSha256: '',
    isSubsidizedByCompanyDirectly: false,
  });

  const [suaForm, setSuaForm] = useState<RegisterSuaDisabilityIncidentPayload>({
    disabilityId: 0,
    suaIncidentRegistrationFolio: '',
  });

  const [actionMessage, setActionMessage] = useState<{ text: string; isError: boolean } | null>(null);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    kpis,
    setKpis,
    accounts,
    setAccounts,
    selectedAccountId,
    setSelectedAccountId,
    movements,
    setMovements,
    loadingMovements,
    setLoadingMovements,
    reconciliationBatches,
    setReconciliationBatches,
    cashFlowBudgets,
    setCashFlowBudgets,
    layouts,
    setLayouts,
    disabilities,
    setDisabilities,
    showCreateAccountModal,
    setShowCreateAccountModal,
    showTransferModal,
    setShowTransferModal,
    showNewMovementModal,
    setShowNewMovementModal,
    showCreateBatchModal,
    setShowCreateBatchModal,
    showApproveBatchModal,
    setShowApproveBatchModal,
    selectedBatchId,
    setSelectedBatchId,
    showCashFlowModal,
    setShowCashFlowModal,
    showGenerateLayoutModal,
    setShowGenerateLayoutModal,
    showDisperseLayoutModal,
    setShowDisperseLayoutModal,
    selectedLayoutId,
    setSelectedLayoutId,
    showRegisterDisabilityModal,
    setShowRegisterDisabilityModal,
    showSuaModal,
    setShowSuaModal,
    selectedDisabilityId,
    setSelectedDisabilityId,
    createAccountForm,
    setCreateAccountForm,
    transferForm,
    setTransferForm,
    movementForm,
    setMovementForm,
    batchForm,
    setBatchForm,
    approveBatchForm,
    setApproveBatchForm,
    cashFlowForm,
    setCashFlowForm,
    layoutForm,
    setLayoutForm,
    disperseLayoutForm,
    setDisperseLayoutForm,
    disabilityForm,
    setDisabilityForm,
    suaForm,
    setSuaForm,
    actionMessage,
    setActionMessage,
  };
}
