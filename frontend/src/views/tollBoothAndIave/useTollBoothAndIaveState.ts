import { useState } from 'react';
import {
  TollBoothMasterDto,
  CreateTollBoothMasterRequest,
  IaveTagTransactionDto,
  AuthorizeTollTransactionRequest,
  TollConcessionCfdiReconciliationDto,
  ReconcileTollWithCfdiRequest,
  TollClearanceDisputeDto,
  RegisterTollDisputeRequest,
  ResolveTollDisputeRequest,
  TollTripLiquidationAssignmentDto,
  AssignTollToTripLiquidationRequest,
  TollBoothDashboardMetricsDto,
  TollBoothAuditLogDto
} from '../../types/modular-engine';

export type TollBoothTab = 'booths' | 'transactions' | 'reconciliations' | 'disputes' | 'liquidation' | 'browsers';

export const useTollBoothAndIaveState = () => {
  const [activeTab, setActiveTab] = useState<TollBoothTab>('booths');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('brw-casetas');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [metrics, setMetrics] = useState<TollBoothDashboardMetricsDto | null>(null);
  const [booths, setBooths] = useState<TollBoothMasterDto[]>([]);
  const [transactions, setTransactions] = useState<IaveTagTransactionDto[]>([]);
  const [reconciliations, setReconciliations] = useState<TollConcessionCfdiReconciliationDto[]>([]);
  const [disputes, setDisputes] = useState<TollClearanceDisputeDto[]>([]);
  const [tripAssignments, setTripAssignments] = useState<TollTripLiquidationAssignmentDto[]>([]);
  const [auditLogs, setAuditLogs] = useState<TollBoothAuditLogDto[]>([]);

  const [boothSearch, setBoothSearch] = useState<string>('');
  const [concessionaireFilter, setConcessionaireFilter] = useState<string>('');
  const [transactionStatusFilter, setTransactionStatusFilter] = useState<string>('');
  const [selectedTripFilter, setSelectedTripFilter] = useState<number>(101);

  const [showCreateBoothModal, setShowCreateBoothModal] = useState<boolean>(false);
  const [showImportBatchModal, setShowImportBatchModal] = useState<boolean>(false);
  const [batchImportFile, setBatchImportFile] = useState<File | null>(null);
  const [batchImportError, setBatchImportError] = useState<string>('');
  const [showAuthorizeModal, setShowAuthorizeModal] = useState<boolean>(false);
  const [selectedTransactionForAuth, setSelectedTransactionForAuth] = useState<IaveTagTransactionDto | null>(null);
  const [showReconcileCfdiModal, setShowReconcileCfdiModal] = useState<boolean>(false);
  const [selectedTransactionForCfdi, setSelectedTransactionForCfdi] = useState<IaveTagTransactionDto | null>(null);
  const [showDisputeModal, setShowDisputeModal] = useState<boolean>(false);
  const [selectedTransactionForDispute, setSelectedTransactionForDispute] = useState<IaveTagTransactionDto | null>(null);
  const [showResolveDisputeModal, setShowResolveDisputeModal] = useState<boolean>(false);
  const [selectedDisputeForResolve, setSelectedDisputeForResolve] = useState<TollClearanceDisputeDto | null>(null);
  const [showAssignLiquidationModal, setShowAssignLiquidationModal] = useState<boolean>(false);
  const [selectedTransactionForLiquidation, setSelectedTransactionForLiquidation] = useState<IaveTagTransactionDto | null>(null);

  const [newBooth, setNewBooth] = useState<CreateTollBoothMasterRequest>({
    boothCode: '',
    name: '',
    concessionaire: 'CAPUFE',
    highwaySection: '',
    state: '',
    municipality: '',
    rate2Axles: 0,
    rate3Axles: 0,
    rate4Axles: 0,
    rate5Axles: 0,
    rate6Axles: 0,
    rate7Axles: 0,
    rate8Axles: 0,
    rate9Axles: 0,
    iaveCode: '',
    requiresCfdi: true
  });

  const [authPayload, setAuthPayload] = useState<AuthorizeTollTransactionRequest>({
    isAuthorized: true,
    authorizationNotes: ''
  });

  const [cfdiPayload, setCfdiPayload] = useState<ReconcileTollWithCfdiRequest>({
    iaveTagTransactionId: 0,
    concessionaireRfc: '',
    concessionaireName: '',
    cfdiUuid: '',
    invoiceSeriesFolio: '',
    invoiceDate: new Date().toISOString(),
    invoicedAmount: 0,
    taxAmount: 0,
    notes: ''
  });

  const [disputePayload, setDisputePayload] = useState<RegisterTollDisputeRequest>({
    iaveTagTransactionId: 0,
    disputeType: 'DuplicateCharge',
    claimedAmount: 0,
    concessionaireTicketNumber: '',
    notes: ''
  });

  const [resolveDisputePayload, setResolveDisputePayload] = useState<ResolveTollDisputeRequest>({
    status: 'ApprovedRefund',
    refundedAmount: 0,
    resolutionNotes: ''
  });

  const [assignLiquidationPayload, setAssignLiquidationPayload] = useState<AssignTollToTripLiquidationRequest>({
    tripAssignmentId: 0,
    iaveTagTransactionId: 0,
    assignmentType: 'ElectronicTag',
    amountApplied: 0,
    isDeductibleInLiquidation: true,
    settlementNotes: ''
  });

  return {
    activeTab,
    setActiveTab,
    activeBrowserKey,
    setActiveBrowserKey,
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    metrics,
    setMetrics,
    booths,
    setBooths,
    transactions,
    setTransactions,
    reconciliations,
    setReconciliations,
    disputes,
    setDisputes,
    tripAssignments,
    setTripAssignments,
    auditLogs,
    setAuditLogs,
    boothSearch,
    setBoothSearch,
    concessionaireFilter,
    setConcessionaireFilter,
    transactionStatusFilter,
    setTransactionStatusFilter,
    selectedTripFilter,
    setSelectedTripFilter,
    showCreateBoothModal,
    setShowCreateBoothModal,
    showImportBatchModal,
    setShowImportBatchModal,
    batchImportFile,
    setBatchImportFile,
    batchImportError,
    setBatchImportError,
    showAuthorizeModal,
    setShowAuthorizeModal,
    selectedTransactionForAuth,
    setSelectedTransactionForAuth,
    showReconcileCfdiModal,
    setShowReconcileCfdiModal,
    selectedTransactionForCfdi,
    setSelectedTransactionForCfdi,
    showDisputeModal,
    setShowDisputeModal,
    selectedTransactionForDispute,
    setSelectedTransactionForDispute,
    showResolveDisputeModal,
    setShowResolveDisputeModal,
    selectedDisputeForResolve,
    setSelectedDisputeForResolve,
    showAssignLiquidationModal,
    setShowAssignLiquidationModal,
    selectedTransactionForLiquidation,
    setSelectedTransactionForLiquidation,
    newBooth,
    setNewBooth,
    authPayload,
    setAuthPayload,
    cfdiPayload,
    setCfdiPayload,
    disputePayload,
    setDisputePayload,
    resolveDisputePayload,
    setResolveDisputePayload,
    assignLiquidationPayload,
    setAssignLiquidationPayload,
  };
};
