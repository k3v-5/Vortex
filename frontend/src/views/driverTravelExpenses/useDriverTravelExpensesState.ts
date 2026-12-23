import { useState } from 'react';
import {
  DriverTravelAdvanceDto,
  DriverTravelAdvanceDetailDto,
  TravelExpenseProofDto,
  DriverTravelExpenseSummaryDto,
  CreateDriverAdvancePayload,
  AuthorizeDriverAdvancePayload,
  DisburseDriverAdvancePayload,
  RegisterExpenseProofPayload,
  AuditExpenseProofPayload,
  LiquidateAdvancePayload,
  ConsolidateAdvancesPayload,
  CreatePartnerDeductionPayload,
} from '../../types/modular-engine';

export type DriverTravelExpensesTab =
  | 'advances'
  | 'proofs'
  | 'partner-deductions'
  | 'allowance-rates'
  | 'browsers-lookups';

export function useDriverTravelExpensesState() {
  const [activeTab, setActiveTab] = useState<DriverTravelExpensesTab>('advances');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');
  const [loading, setLoading] = useState<boolean>(true);
  const [advances, setAdvances] = useState<DriverTravelAdvanceDto[]>([]);
  const [summary, setSummary] = useState<DriverTravelExpenseSummaryDto | null>(null);
  const [pendingProofs, setPendingProofs] = useState<TravelExpenseProofDto[]>([]);
  const [selectedDetail, setSelectedDetail] = useState<DriverTravelAdvanceDetailDto | null>(null);
  const [loadingDetail, setLoadingDetail] = useState<boolean>(false);

  const [selectedBrowserKey, setSelectedBrowserKey] = useState<string>('brw-viaticos-pendientes-comprobar');
  const [selectedLookupKey, setSelectedLookupKey] = useState<string>('');
  const [lookupResult, setLookupResult] = useState<string>('');

  const [isCreateModalOpen, setIsCreateModalOpen] = useState<boolean>(false);
  const [isAuthorizeModalOpen, setIsAuthorizeModalOpen] = useState<boolean>(false);
  const [isDisburseModalOpen, setIsDisburseModalOpen] = useState<boolean>(false);
  const [isAddProofModalOpen, setIsAddProofModalOpen] = useState<boolean>(false);
  const [isAuditProofModalOpen, setIsAuditProofModalOpen] = useState<boolean>(false);
  const [isLiquidateModalOpen, setIsLiquidateModalOpen] = useState<boolean>(false);
  const [isConsolidateModalOpen, setIsConsolidateModalOpen] = useState<boolean>(false);
  const [isDetailModalOpen, setIsDetailModalOpen] = useState<boolean>(false);

  const [targetAdvanceId, setTargetAdvanceId] = useState<number | null>(null);
  const [targetProofId, setTargetProofId] = useState<number | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  const [createForm, setCreateForm] = useState<CreateDriverAdvancePayload>({
    operatorEmployeeId: 0,
    operatorName: '',
    unitId: 0,
    unitEconomicNumber: '',
    assignmentOrderId: undefined,
    routeName: '',
    originCity: '',
    destinationCity: '',
    departureDateUtc: new Date().toISOString().substring(0, 10),
    estimatedReturnDateUtc: new Date(Date.now() + 86400000 * 2).toISOString().substring(0, 10),
    requestedAmount: 0,
    comments: ''
  });

  const [authForm, setAuthForm] = useState<AuthorizeDriverAdvancePayload>({
    authorizedAmount: 0,
    user: ''
  });

  const [disburseForm, setDisburseForm] = useState<DisburseDriverAdvancePayload>({
    disbursedAmount: 0,
    bankDepositReference: '',
    disbursementBankLayoutId: '',
    user: ''
  });

  const [proofForm, setProofForm] = useState<RegisterExpenseProofPayload>({
    category: 'COMBUSTIBLE_DIESEL',
    documentType: 'CFDI_FACTURA',
    documentFolio: '',
    documentDateUtc: new Date().toISOString().substring(0, 10),
    supplierRfc: '',
    supplierName: '',
    subtotal: 0,
    ivaAmount: 0,
    ivaRetentionAmount: 0,
    otherTaxesAmount: 0,
    totalAmount: 0,
    fiscalUuid: '',
    observations: '',
    user: ''
  });

  const [auditForm, setAuditForm] = useState<AuditExpenseProofPayload>({
    authorizedAmount: 0,
    approveAccounting: true,
    rejectionReason: '',
    user: ''
  });

  const [liquidateForm, setLiquidateForm] = useState<LiquidateAdvancePayload>({
    user: '',
    settlementNotes: ''
  });

  const [consolidateForm, setConsolidateForm] = useState<ConsolidateAdvancesPayload>({
    advanceIdsToConsolidate: [],
    user: ''
  });

  const [deductionForm, setDeductionForm] = useState<CreatePartnerDeductionPayload>({
    partnerOwnerId: 0,
    partnerName: '',
    travelExpenseProofId: undefined,
    deductionAmount: 0,
    deductionReason: '',
    user: ''
  });

  return {
    activeTab,
    setActiveTab,
    statusFilter,
    setStatusFilter,
    loading,
    setLoading,
    advances,
    setAdvances,
    summary,
    setSummary,
    pendingProofs,
    setPendingProofs,
    selectedDetail,
    setSelectedDetail,
    loadingDetail,
    setLoadingDetail,
    selectedBrowserKey,
    setSelectedBrowserKey,
    selectedLookupKey,
    setSelectedLookupKey,
    lookupResult,
    setLookupResult,
    isCreateModalOpen,
    setIsCreateModalOpen,
    isAuthorizeModalOpen,
    setIsAuthorizeModalOpen,
    isDisburseModalOpen,
    setIsDisburseModalOpen,
    isAddProofModalOpen,
    setIsAddProofModalOpen,
    isAuditProofModalOpen,
    setIsAuditProofModalOpen,
    isLiquidateModalOpen,
    setIsLiquidateModalOpen,
    isConsolidateModalOpen,
    setIsConsolidateModalOpen,
    isDetailModalOpen,
    setIsDetailModalOpen,
    targetAdvanceId,
    setTargetAdvanceId,
    targetProofId,
    setTargetProofId,
    successMessage,
    setSuccessMessage,
    errorMessage,
    setErrorMessage,
    createForm,
    setCreateForm,
    authForm,
    setAuthForm,
    disburseForm,
    setDisburseForm,
    proofForm,
    setProofForm,
    auditForm,
    setAuditForm,
    liquidateForm,
    setLiquidateForm,
    consolidateForm,
    setConsolidateForm,
    deductionForm,
    setDeductionForm,
  };
}
