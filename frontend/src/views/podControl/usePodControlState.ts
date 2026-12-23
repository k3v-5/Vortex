import { useState } from 'react';
import {
  PodTripMasterDto,
  PodDocumentFileDto,
  PodDeliveryDiscrepancyDto,
  PodDashboardSummaryDto,
  CreatePodTripMasterRequest,
  UploadPodDocumentFileRequest,
  AuditPodDocumentFileRequest,
  RegisterPodDiscrepancyRequest,
  ResolvePodDiscrepancyRequest,
  LiberatePodForBillingRequest,
  PodDocumentType,
  DeliveryDiscrepancyType,
} from '../../types/modular-engine';

export function usePodControlState(companyId: number) {
  const [activeTab, setActiveTab] = useState<'dossiers' | 'documents' | 'discrepancies' | 'liberation'>('dossiers');
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<PodDashboardSummaryDto>({
    totalPendingReception: 0,
    totalInAudit: 0,
    totalApprovedForBilling: 0,
    totalWithDiscrepancies: 0,
    totalRejectedLegibility: 0,
    onTimePodUploadSlaPercentage: 0,
    billingLiberationRatePercentage: 88.0,
  });

  const [dossiers, setDossiers] = useState<PodTripMasterDto[]>([]);
  const [selectedDossier, setSelectedDossier] = useState<PodTripMasterDto | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');

  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showUploadModal, setShowUploadModal] = useState<boolean>(false);
  const [showAuditModal, setShowAuditModal] = useState<boolean>(false);
  const [showDiscrepancyModal, setShowDiscrepancyModal] = useState<boolean>(false);
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [showLiberateModal, setShowLiberateModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);

  const [selectedFile, setSelectedFile] = useState<PodDocumentFileDto | null>(null);
  const [selectedDiscrepancy, setSelectedDiscrepancy] = useState<PodDeliveryDiscrepancyDto | null>(null);

  const [createForm, setCreateForm] = useState<CreatePodTripMasterRequest>({
    companyId,
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    tripTrackingFolio: '',
    customerId: 0,
    customerCode: '',
    customerName: '',
    deliveryDestinationCity: '',
    deliveryAddress: '',
    plannedDeliveryUtc: new Date(Date.now() - 4 * 3600 * 1000).toISOString(),
    actualDeliveryUtc: new Date(Date.now() - 2 * 3600 * 1000).toISOString(),
    notes: '',
  });

  const [uploadForm, setUploadForm] = useState<UploadPodDocumentFileRequest>({
    podTripMasterId: 0,
    documentType: PodDocumentType.RemisionSelladaCliente,
    fileName: '',
    fileExtension: '',
    fileStorageUri: '',
    fileSizeBytes: 2450800,
    fileHashSha256: '',
    recipientFullName: '',
    recipientIdNumber: '',
    uploadedByUsername: '',
  });

  const [auditForm, setAuditForm] = useState<AuditPodDocumentFileRequest>({
    documentFileId: 0,
    isApproved: true,
    isLegible: true,
    hasOfficialStamp: true,
    hasRecipientSignature: true,
    auditNotes: '',
    auditedByUsername: '',
  });

  const [discrepancyForm, setDiscrepancyForm] = useState<RegisterPodDiscrepancyRequest>({
    podTripMasterId: 0,
    discrepancyType: DeliveryDiscrepancyType.DanoOMercanciaRota,
    productSku: '',
    productDescription: '',
    expectedQuantity: 0,
    deliveredQuantity: 0,
    estimatedLossAmount: 0,
    unitOfMeasure: 'Cajas',
    discrepancyNotes: '',
    reportedByUsername: '',
  });

  const [resolveForm, setResolveForm] = useState<ResolvePodDiscrepancyRequest>({
    discrepancyId: 0,
    resolutionNotes: '',
    resolvedByUsername: '',
  });

  const [liberateForm, setLiberateForm] = useState<LiberatePodForBillingRequest>({
    podTripMasterId: 0,
    auditorUsername: '',
    supervisorUsername: '',
    approvalNotes: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    summary,
    setSummary,
    dossiers,
    setDossiers,
    selectedDossier,
    setSelectedDossier,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    showCreateModal,
    setShowCreateModal,
    showUploadModal,
    setShowUploadModal,
    showAuditModal,
    setShowAuditModal,
    showDiscrepancyModal,
    setShowDiscrepancyModal,
    showResolveModal,
    setShowResolveModal,
    showLiberateModal,
    setShowLiberateModal,
    showDetailModal,
    setShowDetailModal,
    selectedFile,
    setSelectedFile,
    selectedDiscrepancy,
    setSelectedDiscrepancy,
    createForm,
    setCreateForm,
    uploadForm,
    setUploadForm,
    auditForm,
    setAuditForm,
    discrepancyForm,
    setDiscrepancyForm,
    resolveForm,
    setResolveForm,
    liberateForm,
    setLiberateForm,
  };
}
