import { useState } from 'react';
import {
  PettyCashDashboardSummaryDto,
  PettyCashFundResponseDto,
  PettyCashTransactionResponseDto,
  PettyCashReplenishmentResponseDto,
  PettyCashAuditCountResponseDto,
  PettyCashExpenseCategoryResponseDto,
  PettyCashBankLayoutResultDto,
  PettyCashAccountStatementDto,
  PettyCashEvidenceAttachmentDto,
  CreatePettyCashFundDto,
  RegisterPettyCashTransactionDto,
  ExecutePettyCashAuditCountDto,
  CreatePettyCashExpenseCategoryDto,
  VerifyExpenseProofDto,
  ReviewComprobacionDto,
  UploadPettyCashEvidenceDto,
} from '../../types/modular-engine';

export function usePettyCashState(companyId: number, userFullName: string) {
  const [activeTab, setActiveTab] = useState<'funds' | 'transactions' | 'replenishments' | 'audits' | 'categories'>('funds');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [feedbackMessage, setFeedbackMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<PettyCashDashboardSummaryDto | null>(null);
  const [funds, setFunds] = useState<PettyCashFundResponseDto[]>([]);
  const [transactions, setTransactions] = useState<PettyCashTransactionResponseDto[]>([]);
  const [replenishments, setReplenishments] = useState<PettyCashReplenishmentResponseDto[]>([]);
  const [audits, setAudits] = useState<PettyCashAuditCountResponseDto[]>([]);
  const [categories, setCategories] = useState<PettyCashExpenseCategoryResponseDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');

  const [showFundModal, setShowFundModal] = useState<boolean>(false);
  const [showTransactionModal, setShowTransactionModal] = useState<boolean>(false);
  const [showReplenishModal, setShowReplenishModal] = useState<boolean>(false);
  const [showDisburseModal, setShowDisburseModal] = useState<boolean>(false);
  const [showAuditModal, setShowAuditModal] = useState<boolean>(false);
  const [showCategoryModal, setShowCategoryModal] = useState<boolean>(false);
  const [selectedTxDetail, setSelectedTxDetail] = useState<PettyCashTransactionResponseDto | null>(null);
  const [showStatementModal, setShowStatementModal] = useState<boolean>(false);
  const [statementData, setStatementData] = useState<PettyCashAccountStatementDto | null>(null);

  const [showVerifyProofModal, setShowVerifyProofModal] = useState<boolean>(false);
  const [verifyingTx, setVerifyingTx] = useState<PettyCashTransactionResponseDto | null>(null);

  const [showReviewModal, setShowReviewModal] = useState<boolean>(false);
  const [reviewingTx, setReviewingTx] = useState<PettyCashTransactionResponseDto | null>(null);

  const [showLayoutModal, setShowLayoutModal] = useState<boolean>(false);
  const [layoutReplenishmentId, setLayoutReplenishmentId] = useState<number | null>(null);
  const [layoutBank, setLayoutBank] = useState<'BANORTE' | 'BBVA' | 'SANTANDER'>('BANORTE');
  const [layoutResult, setLayoutResult] = useState<PettyCashBankLayoutResultDto | null>(null);

  const [showEvidencesModal, setShowEvidencesModal] = useState<boolean>(false);
  const [evidenceTxId, setEvidenceTxId] = useState<number | null>(null);
  const [evidencesList, setEvidencesList] = useState<PettyCashEvidenceAttachmentDto[]>([]);

  const [fundForm, setFundForm] = useState<CreatePettyCashFundDto>({
    companyId,
    fundCode: '',
    fundName: '',
    custodianEmployeeId: 0,
    custodianFullName: '',
    assignedLimitAmount: 15000,
    generalLedgerAccount: '1105-01-001',
    bankAccountId: 0,
    operatingYardCode: 'PATIO-CENTRAL',
    notes: ''
  });

  const [txForm, setTxForm] = useState<RegisterPettyCashTransactionDto>({
    companyId,
    pettyCashFundId: 0,
    transactionType: 'GASTO_COMPROBADO',
    expenseCategoryId: 1,
    beneficiaryEmployeeId: undefined,
    beneficiaryName: '',
    supplierRfc: '',
    supplierName: '',
    conceptDescription: '',
    subtotal: 0,
    taxAmount: 0,
    retainedTaxAmount: 0,
    totalAmount: 0,
    proofTicketFolio: '',
    cfdiUuid: '',
    requiresWorkOrder: false,
    workOrderId: undefined,
    unitEconomicNumber: '',
    notes: '',
    items: []
  });

  const [replenishForm, setReplenishForm] = useState<{
    pettyCashFundId: number;
    requestedBy: string;
    selectedTxIds: number[];
    notes: string;
  }>({
    pettyCashFundId: 0,
    requestedBy: userFullName,
    selectedTxIds: [],
    notes: ''
  });

  const [disburseForm, setDisburseForm] = useState<{
    replenishmentId: number;
    authorizedBy: string;
    bankDisbursementReference: string;
    accountingVoucherNumber: string;
    notes: string;
  }>({
    replenishmentId: 0,
    authorizedBy: userFullName,
    bankDisbursementReference: '',
    accountingVoucherNumber: '',
    notes: ''
  });

  const [auditForm, setAuditForm] = useState<ExecutePettyCashAuditCountDto>({
    companyId,
    pettyCashFundId: 0,
    auditorName: '',
    cashCountedAmount: 0,
    pendingVouchersAmount: 0,
    pendingInvoicesAmount: 0,
    custodianSignatureToken: '',
    auditorSignatureToken: '',
    notes: ''
  });

  const [categoryForm, setCategoryForm] = useState<CreatePettyCashExpenseCategoryDto>({
    companyId,
    categoryCode: '',
    categoryName: '',
    generalLedgerAccount: '',
    requiresCfdiProof: true,
    requiresManagerAuthorization: false,
    maximumAmountAllowed: 0
  });

  const [verifyForm, setVerifyForm] = useState<VerifyExpenseProofDto>({
    transactionId: 0,
    companyId,
    verifiedBy: 'Auditor Fiscal',
    cfdiUuid: '',
    supplierRfc: '',
    supplierName: '',
    subtotal: 0,
    vatAmount: 0,
    retainedVatAmount: 0,
    retainedIsrAmount: 0,
    totalAmount: 0,
    returnedCashAmount: 0,
    additionalCashGivenAmount: 0,
    notes: ''
  });

  const [reviewForm, setReviewForm] = useState<ReviewComprobacionDto>({
    transactionId: 0,
    companyId,
    reviewer: 'Contralor General',
    decision: 'ACEPTAR',
    rejectionReason: '',
    notes: ''
  });

  const [uploadEvidenceForm, setUploadEvidenceForm] = useState<UploadPettyCashEvidenceDto>({
    pettyCashTransactionId: 0,
    companyId,
    fileName: '',
    fileType: 'PDF',
    filePath: '',
    fileSizeBytes: 1048576,
    documentFolio: '',
    userComments: ''
  });

  return {
    activeTab, setActiveTab,
    loading, setLoading,
    error, setError,
    actionError, setActionError,
    feedbackMessage, setFeedbackMessage,
    summary, setSummary,
    funds, setFunds,
    transactions, setTransactions,
    replenishments, setReplenishments,
    audits, setAudits,
    categories, setCategories,
    searchTerm, setSearchTerm,
    statusFilter, setStatusFilter,
    showFundModal, setShowFundModal,
    showTransactionModal, setShowTransactionModal,
    showReplenishModal, setShowReplenishModal,
    showDisburseModal, setShowDisburseModal,
    showAuditModal, setShowAuditModal,
    showCategoryModal, setShowCategoryModal,
    selectedTxDetail, setSelectedTxDetail,
    showStatementModal, setShowStatementModal,
    statementData, setStatementData,
    showVerifyProofModal, setShowVerifyProofModal,
    verifyingTx, setVerifyingTx,
    showReviewModal, setShowReviewModal,
    reviewingTx, setReviewingTx,
    showLayoutModal, setShowLayoutModal,
    layoutReplenishmentId, setLayoutReplenishmentId,
    layoutBank, setLayoutBank,
    layoutResult, setLayoutResult,
    showEvidencesModal, setShowEvidencesModal,
    evidenceTxId, setEvidenceTxId,
    evidencesList, setEvidencesList,
    fundForm, setFundForm,
    txForm, setTxForm,
    replenishForm, setReplenishForm,
    disburseForm, setDisburseForm,
    auditForm, setAuditForm,
    categoryForm, setCategoryForm,
    verifyForm, setVerifyForm,
    reviewForm, setReviewForm,
    uploadEvidenceForm, setUploadEvidenceForm,
  };
}
