import React, { useState, useMemo } from 'react';
import { api } from '../../api/client';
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

interface UseLegalDebtCollectionOperationsProps {
  companyId: number;
  litigationCases: CommercialLitigationCase[];
  selectedAgreement: RestructuredDebtAgreement | null;
  loadData: () => Promise<void>;
  selectAgreement: (agr: RestructuredDebtAgreement) => Promise<void>;
  setFeedbackMsg: React.Dispatch<React.SetStateAction<{ type: 'success' | 'error'; text: string } | null>>;
}

export function useLegalDebtCollectionOperations({
  companyId,
  litigationCases,
  selectedAgreement,
  loadData,
  selectAgreement,
  setFeedbackMsg,
}: UseLegalDebtCollectionOperationsProps) {
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [stageFilter, setStageFilter] = useState<string>('');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('browser-demandas-mercantiles');

  const [showCaseModal, setShowCaseModal] = useState<boolean>(false);
  const [showEmbargoModal, setShowEmbargoModal] = useState<boolean>(false);
  const [showReleaseEmbargoModal, setShowReleaseEmbargoModal] = useState<boolean>(false);
  const [showAgreementModal, setShowAgreementModal] = useState<boolean>(false);
  const [showSuspendModal, setShowSuspendModal] = useState<boolean>(false);
  const [showPaymentModal, setShowPaymentModal] = useState<boolean>(false);
  const [showWriteOffModal, setShowWriteOffModal] = useState<boolean>(false);

  const [selectedCaseForAction, setSelectedCaseForAction] = useState<CommercialLitigationCase | null>(null);
  const [selectedEmbargoForAction, setSelectedEmbargoForAction] = useState<PrecautionaryEmbargoAsset | null>(null);
  const [selectedAgreementForAction, setSelectedAgreementForAction] = useState<RestructuredDebtAgreement | null>(null);
  const [selectedInstallmentForAction, setSelectedInstallmentForAction] = useState<PromissoryNoteInstallment | null>(null);

  const [newCaseForm, setNewCaseForm] = useState<CreateLitigationCasePayload>({
    customerId: 0,
    customerName: '',
    customerRfc: '',
    lawFirmOrAttorneyName: '',
    courtJurisdiction: '',
    docketNumber: '',
    totalDebtClaimedMxn: 0,
    interestRateMoratoriaMonthlyPercentage: 3.0,
    filingDateUtc: new Date().toISOString().split('T')[0],
    legalStrategyNotes: '',
  });

  const [newEmbargoForm, setNewEmbargoForm] = useState<RegisterPrecautionaryEmbargoPayload>({
    assetType: 'BANK_ACCOUNT',
    assetDescription: '',
    estimatedAssetValueMxn: 0,
    embargoDateUtc: new Date().toISOString().split('T')[0],
    officialActuatorName: '',
    depositaryTrusteeName: '',
    courtOrderFolio: '',
  });

  const [releaseEmbargoForm, setReleaseEmbargoForm] = useState<ReleasePrecautionaryEmbargoPayload>({
    releaseCourtOrderFolio: '',
    justificationReason: '',
    releaseDateUtc: new Date().toISOString().split('T')[0],
  });

  const [newAgreementForm, setNewAgreementForm] = useState<CreateRestructuredDebtAgreementPayload>({
    litigationCaseId: undefined,
    customerId: 0,
    customerName: '',
    agreementType: 'Judicial',
    originalTotalDebtMxn: 0,
    agreedDiscountQuitaMxn: 0,
    installmentsCount: 0,
    paymentFrequency: 'Monthly',
    firstDueDateUtc: new Date(Date.now() + 15 * 86400000).toISOString().split('T')[0],
    isPromissoryNoteBacked: true,
    courtAgreementFolio: '',
  });

  const [suspendForm, setSuspendForm] = useState<SuspendAgreementPayload>({
    suspensionReason: '',
    suspensionDateUtc: new Date().toISOString().split('T')[0],
  });

  const [paymentForm, setPaymentForm] = useState<RecordPromissoryNotePaymentPayload>({
    installmentId: 0,
    paidAmountMxn: 0,
    paymentDateUtc: new Date().toISOString().split('T')[0],
    bankDepositReference: '',
  });

  const [writeOffForm, setWriteOffForm] = useState<AuthorizeDebtWriteOffPayload>({
    customerId: 0,
    customerName: '',
    invoiceId: 0,
    invoiceFolio: '',
    outstandingAmountMxn: 0,
    uncollectibleReason: '',
    taxDeductionApproved: true,
    accountingJournalEntryFolio: '',
    authorizedByUser: '',
    notes: '',
  });

  const handleCreateCase = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.legalDebtCollection.createLitigationCase(newCaseForm, companyId);
      setFeedbackMsg({ type: 'success', text: `Demanda mercantil ${res.caseFolio} radicada exitosamente ante juzgado.` });
      setShowCaseModal(false);
      loadData();
    } catch (err: any) {
      setFeedbackMsg({ type: 'error', text: err.message || 'Error radicando demanda mercantil.' });
    }
  };

  const handleRegisterEmbargo = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCaseForAction) return;
    try {
      const res = await api.legalDebtCollection.registerEmbargo(selectedCaseForAction.id, newEmbargoForm);
      setFeedbackMsg({ type: 'success', text: `Embargo precautorio ${res.embargoFolio} asegurado bajo mandamiento judicial.` });
      setShowEmbargoModal(false);
      loadData();
    } catch (err: any) {
      setFeedbackMsg({ type: 'error', text: err.message || 'Error registrando embargo.' });
    }
  };

  const handleReleaseEmbargo = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedEmbargoForAction) return;
    try {
      const res = await api.legalDebtCollection.releaseEmbargo(selectedEmbargoForAction.id, releaseEmbargoForm);
      setFeedbackMsg({ type: 'success', text: `Embargo ${res.embargoFolio} levantado formalmente.` });
      setShowReleaseEmbargoModal(false);
      loadData();
    } catch (err: any) {
      setFeedbackMsg({ type: 'error', text: err.message || 'Error levantando embargo.' });
    }
  };

  const handleCreateAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.legalDebtCollection.createDebtAgreement(newAgreementForm, companyId);
      setFeedbackMsg({ type: 'success', text: `Convenio de reestructuración ${res.agreementFolio} pactado con ${res.installmentsCount} pagarés.` });
      setShowAgreementModal(false);
      loadData();
    } catch (err: any) {
      setFeedbackMsg({ type: 'error', text: err.message || 'Error pactando convenio.' });
    }
  };

  const handleSuspendAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAgreementForAction) return;
    try {
      const res = await api.legalDebtCollection.suspendDebtAgreement(selectedAgreementForAction.id, suspendForm);
      setFeedbackMsg({ type: 'success', text: `Convenio ${res.agreementFolio} suspendido por incumplimiento. Se reactiva acción judicial.` });
      setShowSuspendModal(false);
      loadData();
    } catch (err: any) {
      setFeedbackMsg({ type: 'error', text: err.message || 'Error suspendiendo convenio.' });
    }
  };

  const handleRecordPayment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedInstallmentForAction) return;
    try {
      const payload: RecordPromissoryNotePaymentPayload = {
        installmentId: selectedInstallmentForAction.id,
        paidAmountMxn: paymentForm.paidAmountMxn,
        paymentDateUtc: paymentForm.paymentDateUtc,
        bankDepositReference: paymentForm.bankDepositReference,
      };
      const res = await api.legalDebtCollection.recordInstallmentPayment(payload);
      setFeedbackMsg({ type: 'success', text: `Pagaré ${res.promissoryNoteFolio} amortizado por $${res.paidAmountMxn.toLocaleString('es-MX')} MXN.` });
      setShowPaymentModal(false);
      if (selectedAgreement) selectAgreement(selectedAgreement);
      loadData();
    } catch (err: any) {
      setFeedbackMsg({ type: 'error', text: err.message || 'Error registrando abono a pagaré.' });
    }
  };

  const handleAuthorizeWriteOff = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.legalDebtCollection.authorizeDebtWriteOff(writeOffForm, companyId);
      setFeedbackMsg({ type: 'success', text: `Quebranto fiscal ${res.writeOffFolio} autorizado con deducción Art. 27 LISR.` });
      setShowWriteOffModal(false);
      loadData();
    } catch (err: any) {
      setFeedbackMsg({ type: 'error', text: err.message || 'Error autorizando quebranto fiscal.' });
    }
  };

  const filteredCases = useMemo(() => {
    return litigationCases.filter((c) => {
      const matchesSearch =
        !searchTerm ||
        c.customerName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        c.caseFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        c.docketNumber.toLowerCase().includes(searchTerm.toLowerCase()) ||
        c.customerRfc.toLowerCase().includes(searchTerm.toLowerCase());
      const matchesStage = !stageFilter || c.litigationStage === stageFilter;
      return matchesSearch && matchesStage;
    });
  }, [litigationCases, searchTerm, stageFilter]);

  return {
    searchTerm,
    setSearchTerm,
    stageFilter,
    setStageFilter,
    activeBrowserKey,
    setActiveBrowserKey,
    showCaseModal,
    setShowCaseModal,
    showEmbargoModal,
    setShowEmbargoModal,
    showReleaseEmbargoModal,
    setShowReleaseEmbargoModal,
    showAgreementModal,
    setShowAgreementModal,
    showSuspendModal,
    setShowSuspendModal,
    showPaymentModal,
    setShowPaymentModal,
    showWriteOffModal,
    setShowWriteOffModal,
    selectedCaseForAction,
    setSelectedCaseForAction,
    selectedEmbargoForAction,
    setSelectedEmbargoForAction,
    selectedAgreementForAction,
    setSelectedAgreementForAction,
    selectedInstallmentForAction,
    setSelectedInstallmentForAction,
    newCaseForm,
    setNewCaseForm,
    newEmbargoForm,
    setNewEmbargoForm,
    releaseEmbargoForm,
    setReleaseEmbargoForm,
    newAgreementForm,
    setNewAgreementForm,
    suspendForm,
    setSuspendForm,
    paymentForm,
    setPaymentForm,
    writeOffForm,
    setWriteOffForm,
    handleCreateCase,
    handleRegisterEmbargo,
    handleReleaseEmbargo,
    handleCreateAgreement,
    handleSuspendAgreement,
    handleRecordPayment,
    handleAuthorizeWriteOff,
    filteredCases,
  };
}
