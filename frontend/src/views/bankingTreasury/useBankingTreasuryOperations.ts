import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import {
  CompanyBankAccount,
  CreateBankInternalTransferRequest,
  ImportBankStatementRequest,
  AutoReconcileStatementRequest,
  AutoReconcileResult,
  RegisterBankBeneficiaryAccountRequest,
  GenerateDisbursementLayoutRequest,
  CloseBankConciliationRequest,
} from '../../types/modular-engine';

interface UseBankingTreasuryOperationsProps {
  selectedCompanyId: number;
  selectedAccountId: number | undefined;
  accounts: CompanyBankAccount[];
  loadData: () => Promise<void>;
  setLoading: (loading: boolean) => void;
  setFeedbackMessage: (msg: { type: 'success' | 'error'; text: string } | null) => void;
}

export function useBankingTreasuryOperations({
  selectedCompanyId,
  selectedAccountId,
  accounts,
  loadData,
  setLoading,
  setFeedbackMessage,
}: UseBankingTreasuryOperationsProps) {
  const [showTransferModal, setShowTransferModal] = useState<boolean>(false);
  const [showImportStatementModal, setShowImportStatementModal] = useState<boolean>(false);
  const [showAutoReconcileModal, setShowAutoReconcileModal] = useState<boolean>(false);
  const [showCloseConciliationModal, setShowCloseConciliationModal] = useState<boolean>(false);
  const [showBeneficiaryModal, setShowBeneficiaryModal] = useState<boolean>(false);
  const [showLayoutModal, setShowLayoutModal] = useState<boolean>(false);
  const [lastAutoReconcileResult, setLastAutoReconcileResult] = useState<AutoReconcileResult | null>(null);

  const [transferForm, setTransferForm] = useState<CreateBankInternalTransferRequest>({
    companyId: selectedCompanyId,
    sourceBankAccountId: 0,
    destinationBankAccountId: 0,
    transferAmount: 0,
    exchangeRate: 1.0,
    concept: '',
    purposeCategory: 'FONDEO_CUENTAS',
    speiTrackingKey: '',
    dualApprovalGranted: false,
    authorizedByUsername: '',
    notes: '',
  });

  const [importForm, setImportForm] = useState<ImportBankStatementRequest>({
    companyId: selectedCompanyId,
    bankAccountId: 0,
    periodYear: 2026,
    periodMonth: 10,
    cutoffDateUtc: new Date().toISOString(),
    sourceFileName: '',
    fileFormat: 'TXT_BBVA',
    statementOpeningBalance: 0,
    statementClosingBalance: 0,
    items: [
      {
        operationDateUtc: new Date().toISOString(),
        valueDateUtc: new Date().toISOString(),
        bankReference: '',
        speiTrackingKey: '',
        movementType: 'ABONO',
        concept: '',
        counterpartyName: '',
        counterpartyRfc: '',
        amount: 0,
        runningBalance: 0,
      },
      {
        operationDateUtc: new Date().toISOString(),
        valueDateUtc: new Date().toISOString(),
        bankReference: '',
        speiTrackingKey: '',
        movementType: 'CARGO',
        concept: '',
        counterpartyName: '',
        counterpartyRfc: '',
        amount: 0,
        runningBalance: 0,
      },
    ],
  });

  const [closeConciliationForm, setCloseConciliationForm] = useState<CloseBankConciliationRequest>({
    companyId: selectedCompanyId,
    bankAccountId: 0,
    periodCode: '',
    statementClosingBalance: 0,
    bookClosingBalance: 0,
    depositsInTransit: 0,
    outstandingChecksInTransit: 0,
    closedByUsername: '',
    auditComments: '',
  });

  const [beneficiaryForm, setBeneficiaryForm] = useState<RegisterBankBeneficiaryAccountRequest>({
    companyId: selectedCompanyId,
    beneficiaryId: 0,
    beneficiaryType: '',
    beneficiaryName: '',
    beneficiaryRfc: '',
    institutionCodeSat: '',
    institutionName: '',
    accountNumber: '',
    clabe18Digits: '',
    currency: 'MXN',
    branchOffice: '',
    accountAlias: '',
    contactEmail: '',
    contactPhone: '',
    notes: '',
  });

  const [layoutForm, setLayoutForm] = useState<GenerateDisbursementLayoutRequest>({
    companyId: selectedCompanyId,
    sourceBankAccountId: 0,
    bankFormatCode: '',
    targetPurpose: '',
    executionDateUtc: new Date().toISOString(),
    beneficiaryAccountIds: [],
    operationAmounts: [],
    conceptReferences: [],
  });

  useEffect(() => {
    setTransferForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setImportForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setCloseConciliationForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setBeneficiaryForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setLayoutForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  useEffect(() => {
    if (accounts.length > 0 && closeConciliationForm.bankAccountId === 0) {
      setCloseConciliationForm((prev) => ({
        ...prev,
        bankAccountId: accounts[0].id,
        bookClosingBalance: accounts[0].currentBalance,
        statementClosingBalance: accounts[0].currentBalance,
      }));
    }
  }, [accounts]);

  const handleCreateTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const res = await api.bankingTreasury.createTransfer(transferForm);
      setFeedbackMessage({
        type: 'success',
        text: `Traspaso ${res.transferFolio} aplicado exitosamente por $${res.transferAmount.toLocaleString('es-MX')} MXN. Póliza contable: ${res.accountingJournalEntryFolio}`,
      });
      setShowTransferModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al procesar el traspaso entre cuentas';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  };

  const handleImportStatement = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const res = await api.bankingTreasury.importStatement(importForm);
      setFeedbackMessage({
        type: 'success',
        text: `Extracto ${res.batchFolio} importado exitosamente con ${res.totalItemsCount} partidas (${res.status}). Código de Control verificado.`,
      });
      setShowImportStatementModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al importar extracto bancario';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  };

  const handleAutoReconcile = async () => {
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const req: AutoReconcileStatementRequest = {
        companyId: selectedCompanyId,
        bankAccountId: selectedAccountId || (accounts.length > 0 ? accounts[0].id : 1),
        statementBatchId: 1,
      };
      const res = await api.bankingTreasury.autoReconcile(req);
      setLastAutoReconcileResult(res);
      setFeedbackMessage({
        type: 'success',
        text: `Motor de conciliación IA ejecutado: ${res.successfullyMatchedCount} partidas conciliadas automáticamente ($${res.reconciledTotalAmount.toLocaleString('es-MX')} MXN). Partidas pendientes: ${res.remainingUnmatchedCount}`,
      });
      setShowAutoReconcileModal(true);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error durante el proceso de conciliación automática';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  };

  const handleCloseConciliation = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const res = await api.bankingTreasury.closeConciliation(closeConciliationForm);
      setFeedbackMessage({
        type: 'success',
        text: `Conciliación ${res.conciliationFolio} cerrada exitosamente. Descuadre: $${res.varianceAmount.toFixed(2)} MXN. Folio de Control generado: ${res.digitalSealSha256.substring(0, 16)}...`,
      });
      setShowCloseConciliationModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cerrar la conciliación bancaria';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterBeneficiary = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const res = await api.bankingTreasury.registerBeneficiary(beneficiaryForm);
      setFeedbackMessage({
        type: 'success',
        text: `Cuenta de beneficiario ${res.beneficiaryName} registrada con CLABE ${res.clabe18Digits} (Validación Banxico CEP: ${res.isValidatedWithBanxicoCep ? 'Aprobada' : 'No requerida'}).`,
      });
      setShowBeneficiaryModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar beneficiario';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  };

  const toggleLayoutBeneficiary = (beneficiaryId: number) => {
    setLayoutForm((prev) => {
      const index = prev.beneficiaryAccountIds.indexOf(beneficiaryId);
      if (index >= 0) {
        return {
          ...prev,
          beneficiaryAccountIds: prev.beneficiaryAccountIds.filter((id) => id !== beneficiaryId),
          operationAmounts: prev.operationAmounts.filter((_, i) => i !== index),
          conceptReferences: prev.conceptReferences.filter((_, i) => i !== index),
        };
      }
      return {
        ...prev,
        beneficiaryAccountIds: [...prev.beneficiaryAccountIds, beneficiaryId],
        operationAmounts: [...prev.operationAmounts, 0],
        conceptReferences: [...prev.conceptReferences, ''],
      };
    });
  };

  const updateLayoutAmount = (index: number, amount: number) => {
    setLayoutForm((prev) => {
      const operationAmounts = [...prev.operationAmounts];
      operationAmounts[index] = amount;
      return { ...prev, operationAmounts };
    });
  };

  const updateLayoutConcept = (index: number, concept: string) => {
    setLayoutForm((prev) => {
      const conceptReferences = [...prev.conceptReferences];
      conceptReferences[index] = concept;
      return { ...prev, conceptReferences };
    });
  };

  const handleGenerateLayout = async (e: React.FormEvent) => {
    e.preventDefault();
    if (layoutForm.beneficiaryAccountIds.length === 0) {
      setFeedbackMessage({ type: 'error', text: 'Seleccione al menos un beneficiario para la dispersión.' });
      return;
    }
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const res = await api.bankingTreasury.generateDisbursementLayout(layoutForm);
      setFeedbackMessage({
        type: 'success',
        text: `Layout masivo ${res.layoutFolio} generado exitosamente (${res.bankFormatCode}) por $${res.totalAmount.toLocaleString('es-MX')} MXN para ${res.totalOperationsCount} operaciones.`,
      });
      setLayoutForm((prev) => ({
        ...prev,
        beneficiaryAccountIds: [],
        operationAmounts: [],
        conceptReferences: [],
      }));
      setShowLayoutModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al generar layout bancario';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  };

  return {
    showTransferModal,
    setShowTransferModal,
    showImportStatementModal,
    setShowImportStatementModal,
    showAutoReconcileModal,
    setShowAutoReconcileModal,
    showCloseConciliationModal,
    setShowCloseConciliationModal,
    showBeneficiaryModal,
    setShowBeneficiaryModal,
    showLayoutModal,
    setShowLayoutModal,
    lastAutoReconcileResult,
    transferForm,
    setTransferForm,
    importForm,
    setImportForm,
    closeConciliationForm,
    setCloseConciliationForm,
    beneficiaryForm,
    setBeneficiaryForm,
    layoutForm,
    setLayoutForm,
    handleCreateTransfer,
    handleImportStatement,
    handleAutoReconcile,
    handleCloseConciliation,
    handleRegisterBeneficiary,
    handleGenerateLayout,
    toggleLayoutBeneficiary,
    updateLayoutAmount,
    updateLayoutConcept,
  };
}
