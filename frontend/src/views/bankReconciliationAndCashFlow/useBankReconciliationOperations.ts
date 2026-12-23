import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateBankStatementItemPayload,
  BankReconciliationRecordItem,
  CreateBankReconciliationRecordPayload,
  AutoMatchResult,
  ManualMatchPayload,
  CloseReconciliationPayload,
  CreateCashFlowForecastItemPayload,
} from '../../types/modular-engine';

interface UseBankReconciliationOperationsProps {
  activeCompanyId: number;
  setLoading: (l: boolean) => void;
  setErrorMsg: (msg: string | null) => void;
  setSuccessMsg: (msg: string | null) => void;
  loadData: () => Promise<void>;
}

export function useBankReconciliationOperations({
  activeCompanyId,
  setLoading,
  setErrorMsg,
  setSuccessMsg,
  loadData,
}: UseBankReconciliationOperationsProps) {
  const [selectedRecord, setSelectedRecord] = useState<BankReconciliationRecordItem | null>(null);
  const [showCreateRecordModal, setShowCreateRecordModal] = useState(false);
  const [showDetailRecordModal, setShowDetailRecordModal] = useState(false);
  const [showCloseRecordModal, setShowCloseRecordModal] = useState(false);
  const [autoMatchResult, setAutoMatchResult] = useState<AutoMatchResult | null>(null);
  const [showAutoMatchResultModal, setShowAutoMatchResultModal] = useState(false);

  const [newRecord, setNewRecord] = useState<CreateBankReconciliationRecordPayload>({
    bankAccountId: 0,
    bankAccountAlias: '',
    periodYear: new Date().getFullYear(),
    periodMonth: new Date().getMonth() + 1,
    initialBookBalance: 0,
    finalBookBalance: 0,
    initialStatementBalance: 0,
    finalStatementBalance: 0,
    auditNotes: '',
  });

  const [closePayload, setClosePayload] = useState<CloseReconciliationPayload>({
    closedBy: '',
    auditNotes: '',
  });

  const [showCreateStatementModal, setShowCreateStatementModal] = useState(false);
  const [newStatement, setNewStatement] = useState<CreateBankStatementItemPayload>({
    bankAccountId: 0,
    bankAccountAlias: '',
    operationDateUtc: new Date().toISOString().substring(0, 10),
    valueDateUtc: new Date().toISOString().substring(0, 10),
    bankReference: '',
    speiTrackingKey: '',
    checkNumber: '',
    transactionCode: '',
    movementType: 'ABONO',
    concept: '',
    detailedDescription: '',
    counterpartyName: '',
    counterpartyRfc: '',
    amount: 0,
    runningBalance: 0,
    currency: 'MXN',
    notes: '',
  });

  const [showCreateForecastModal, setShowCreateForecastModal] = useState(false);
  const [newForecast, setNewForecast] = useState<CreateCashFlowForecastItemPayload>({
    bankAccountId: 0,
    bankAccountAlias: '',
    forecastDateUtc: new Date().toISOString().substring(0, 10),
    flowType: 'INGRESO',
    category: 'COBRANZA_CLIENTES_FLETES',
    concept: '',
    projectedAmountMxn: 0,
    certaintyLevel: 'ALTO',
    notes: '',
  });

  const [showManualMatchModal, setShowManualMatchModal] = useState(false);
  const [manualMatchTargetStmtId, setManualMatchTargetStmtId] = useState<number | null>(null);
  const [manualMatchPayload, setManualMatchPayload] = useState<ManualMatchPayload>({
    bankStatementItemId: 0,
    bankMovementId: 0,
    matchReason: '',
    authorizedBy: '',
  });

  const handleAutoMatch = async (recordId: number) => {
    setLoading(true);
    setErrorMsg(null);
    setSuccessMsg(null);
    try {
      const res = await api.executeAutoMatch(recordId, activeCompanyId);
      setAutoMatchResult(res);
      setShowAutoMatchResultModal(true);
      setSuccessMsg(`Auto-Match executed: ${res.matchedCount} line(s) reconciled via ${res.policyApplied}.`);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error executing algorithmic auto-matching.');
    } finally {
      setLoading(false);
    }
  };

  const handleCloseRecord = async () => {
    if (!selectedRecord) return;
    setLoading(true);
    setErrorMsg(null);
    setSuccessMsg(null);
    try {
      await api.closeBankReconciliation(selectedRecord.id, closePayload, activeCompanyId);
      setSuccessMsg(`Reconciliation record ${selectedRecord.folio} closed and certified.`);
      setShowCloseRecordModal(false);
      setSelectedRecord(null);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Unable to close reconciliation dossier under active policy.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateRecord = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    setSuccessMsg(null);
    try {
      await api.createBankReconciliationRecord(newRecord, activeCompanyId);
      setSuccessMsg('Monthly reconciliation record created successfully.');
      setShowCreateRecordModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error creating monthly reconciliation dossier.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateStatement = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    setSuccessMsg(null);
    try {
      await api.createBankStatementItem(newStatement, activeCompanyId);
      setSuccessMsg('Electronic bank statement movement recorded successfully.');
      setShowCreateStatementModal(false);
      setNewStatement({
        ...newStatement,
        bankReference: '',
        speiTrackingKey: '',
        concept: '',
        amount: 0,
      });
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error recording bank statement line item.');
    } finally {
      setLoading(false);
    }
  };

  const handleManualMatchSubmit = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    if (!selectedRecord || !manualMatchTargetStmtId) return;
    setLoading(true);
    setErrorMsg(null);
    setSuccessMsg(null);
    try {
      await api.executeManualMatch(
        selectedRecord.id,
        {
          ...manualMatchPayload,
          bankStatementItemId: manualMatchTargetStmtId,
        },
        activeCompanyId
      );
      setSuccessMsg('Statement item matched and reconciled successfully.');
      setShowManualMatchModal(false);
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error executing manual match.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateForecast = async (e?: React.FormEvent | React.MouseEvent) => {
    e?.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    setSuccessMsg(null);
    try {
      await api.createCashFlowForecastItem(newForecast, activeCompanyId);
      setSuccessMsg('Projected item posted to rolling cash flow.');
      setShowCreateForecastModal(false);
      setNewForecast({
        ...newForecast,
        concept: '',
        projectedAmountMxn: 0,
      });
      await loadData();
    } catch (err: any) {
      setErrorMsg(err.message || 'Error adding item to cash flow forecast.');
    } finally {
      setLoading(false);
    }
  };

  return {
    selectedRecord,
    setSelectedRecord,
    showCreateRecordModal,
    setShowCreateRecordModal,
    showDetailRecordModal,
    setShowDetailRecordModal,
    showCloseRecordModal,
    setShowCloseRecordModal,
    autoMatchResult,
    setAutoMatchResult,
    showAutoMatchResultModal,
    setShowAutoMatchResultModal,
    newRecord,
    setNewRecord,
    closePayload,
    setClosePayload,
    showCreateStatementModal,
    setShowCreateStatementModal,
    newStatement,
    setNewStatement,
    showCreateForecastModal,
    setShowCreateForecastModal,
    newForecast,
    setNewForecast,
    showManualMatchModal,
    setShowManualMatchModal,
    manualMatchTargetStmtId,
    setManualMatchTargetStmtId,
    manualMatchPayload,
    setManualMatchPayload,
    handleAutoMatch,
    handleCloseRecord,
    handleCreateRecord,
    handleCreateStatement,
    handleManualMatchSubmit,
    handleCreateForecast,
  };
}
