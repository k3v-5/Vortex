import { useState } from 'react';
import {
  ExpenseVoucherAuditHeaderDto,
  ExpenseVoucherAuditDetailDto,
  ExpenseDigitalAttachmentDto,
  ExpenseConsolidatedBatchDto,
  ExtraordinaryExpenseAuthorizationDto,
  ExpenseVoucherSummaryKpisDto,
  CreateExpenseVoucherRequest,
  AddExpenseVoucherDetailRequest,
  AuditExpenseVoucherDetailRequest,
  UploadDigitalAttachmentRequest,
  ConsolidateExpenseRequestsPayload,
  CreateExtraordinaryExpenseRequest,
  AuthorizeExtraordinaryExpenseRequest,
} from '../../types/modular-engine';

export type TravelExpenseAuditTabType = 'vouchers' | 'auditQueue' | 'attachments' | 'consolidation' | 'extraordinary';

export function useTravelExpenseVoucherAuditState() {
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [kpis, setKpis] = useState<ExpenseVoucherSummaryKpisDto | null>(null);
  const [headers, setHeaders] = useState<ExpenseVoucherAuditHeaderDto[]>([]);
  const [details, setDetails] = useState<ExpenseVoucherAuditDetailDto[]>([]);
  const [selectedHeader, setSelectedHeader] = useState<ExpenseVoucherAuditHeaderDto | null>(null);
  const [selectedHeaderAttachments, setSelectedHeaderAttachments] = useState<ExpenseDigitalAttachmentDto[]>([]);
  const [batches, setBatches] = useState<ExpenseConsolidatedBatchDto[]>([]);
  const [extraordinaryExpenses, setExtraordinaryExpenses] = useState<ExtraordinaryExpenseAuthorizationDto[]>([]);

  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [activeTab, setActiveTab] = useState<TravelExpenseAuditTabType>('vouchers');
  const [searchFilter, setSearchFilter] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');

  const [isNewVoucherModalOpen, setIsNewVoucherModalOpen] = useState<boolean>(false);
  const [isAddDetailModalOpen, setIsAddDetailModalOpen] = useState<boolean>(false);
  const [isAuditDetailModalOpen, setIsAuditDetailModalOpen] = useState<boolean>(false);
  const [isUploadAttachmentModalOpen, setIsUploadAttachmentModalOpen] = useState<boolean>(false);
  const [isConsolidateModalOpen, setIsConsolidateModalOpen] = useState<boolean>(false);
  const [isExtraordinaryModalOpen, setIsExtraordinaryModalOpen] = useState<boolean>(false);
  const [isAuthorizeExtraModalOpen, setIsAuthorizeExtraModalOpen] = useState<boolean>(false);

  const [selectedDetailForAudit, setSelectedDetailForAudit] = useState<ExpenseVoucherAuditDetailDto | null>(null);
  const [selectedExtraordinaryForAuth, setSelectedExtraordinaryForAuth] = useState<ExtraordinaryExpenseAuthorizationDto | null>(null);

  const [newVoucherForm, setNewVoucherForm] = useState<CreateExpenseVoucherRequest>({
    employeeId: 0,
    employeeCode: '',
    employeeFullName: '',
    purpose: '',
    destination: '',
    vehicleCode: '',
    tripFolio: '',
    requestedAmount: 0,
    returnDate: new Date(Date.now() + 5 * 86400000).toISOString().split('T')[0],
    comments: '',
  });

  const [newDetailForm, setNewDetailForm] = useState<AddExpenseVoucherDetailRequest>({
    expenseHeaderId: 0,
    documentType: 'FACTURA_SAT',
    documentFolio: '',
    documentSeries: 'A',
    fiscalUuid: '',
    supplierRfc: '',
    supplierName: '',
    documentDate: new Date().toISOString().split('T')[0],
    expenseCategory: 'COMBUSTIBLE',
    isTaxDeductible: true,
    subtotalAmount: 0,
    vatPercentage: 0,
    vatAmount: 0,
    vatRetainedAmount: 0.0,
    otherTaxesAmount: 0.0,
    netTotalAmount: 0,
    notes: '',
  });

  const [auditDetailForm, setAuditDetailForm] = useState<AuditExpenseVoucherDetailRequest>({
    isApprovedByImmediateBoss: true,
    isApprovedByAccounting: true,
    authorizedAmount: 0,
    auditorName: '',
    notes: '',
  });

  const [attachmentForm, setAttachmentForm] = useState<UploadDigitalAttachmentRequest>({
    expenseHeaderId: 0,
    fileName: '',
    fileExtension: '',
    contentType: '',
    fileSizeBytes: 0,
    attachmentCategory: 'CFDI_XML',
    base64Content: '',
  });

  const [consolidationForm, setConsolidationForm] = useState<ConsolidateExpenseRequestsPayload>({
    employeeId: 0,
    expenseHeaderIds: [],
    consolidationReason: '',
    processedBy: '',
  });

  const [extraordinaryForm, setExtraordinaryForm] = useState<CreateExtraordinaryExpenseRequest>({
    incidentFolio: '',
    tripFolio: '',
    employeeId: 0,
    employeeFullName: '',
    expenseConcept: '',
    amountRequested: 0,
    justification: '',
    locationHighway: '',
  });

  const [authExtraForm, setAuthExtraForm] = useState<AuthorizeExtraordinaryExpenseRequest>({
    isApproved: true,
    approvedAmount: 0,
    authorizedBy: '',
    notes: '',
  });

  return {
    errorMessage,
    setErrorMessage,
    kpis,
    setKpis,
    headers,
    setHeaders,
    details,
    setDetails,
    selectedHeader,
    setSelectedHeader,
    selectedHeaderAttachments,
    setSelectedHeaderAttachments,
    batches,
    setBatches,
    extraordinaryExpenses,
    setExtraordinaryExpenses,
    isLoading,
    setIsLoading,
    activeTab,
    setActiveTab,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    isNewVoucherModalOpen,
    setIsNewVoucherModalOpen,
    isAddDetailModalOpen,
    setIsAddDetailModalOpen,
    isAuditDetailModalOpen,
    setIsAuditDetailModalOpen,
    isUploadAttachmentModalOpen,
    setIsUploadAttachmentModalOpen,
    isConsolidateModalOpen,
    setIsConsolidateModalOpen,
    isExtraordinaryModalOpen,
    setIsExtraordinaryModalOpen,
    isAuthorizeExtraModalOpen,
    setIsAuthorizeExtraModalOpen,
    selectedDetailForAudit,
    setSelectedDetailForAudit,
    selectedExtraordinaryForAuth,
    setSelectedExtraordinaryForAuth,
    newVoucherForm,
    setNewVoucherForm,
    newDetailForm,
    setNewDetailForm,
    auditDetailForm,
    setAuditDetailForm,
    attachmentForm,
    setAttachmentForm,
    consolidationForm,
    setConsolidationForm,
    extraordinaryForm,
    setExtraordinaryForm,
    authExtraForm,
    setAuthExtraForm,
  };
}

export type TravelExpenseVoucherAuditState = ReturnType<typeof useTravelExpenseVoucherAuditState>;
