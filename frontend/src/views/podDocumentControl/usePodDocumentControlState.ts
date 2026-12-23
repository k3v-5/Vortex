import { useState } from 'react';
import {
  TripDocumentPackageDto,
  ClientDocumentRequirementDto,
  DocumentAttachmentGroupDto,
  PodDocumentSummaryDto,
  TripDocumentPackageDetailDto,
  DeliveryProofDocumentDto,
  CreateOrUpdatePackagePayload,
  UploadProofDocumentPayload,
  ValidateProofDocumentPayload,
  ReleasePackageForBillingPayload,
  ConfigureClientRequirementPayload,
  ManageAttachmentGroupPayload,
} from '../../types/modular-engine';

export function usePodDocumentControlState() {
  const [activeTab, setActiveTab] = useState('active-packages');
  const [loading, setLoading] = useState(false);
  const [summary, setSummary] = useState<PodDocumentSummaryDto | null>(null);
  const [packages, setPackages] = useState<TripDocumentPackageDto[]>([]);
  const [clientRequirements, setClientRequirements] = useState<ClientDocumentRequirementDto[]>([]);
  const [attachmentGroups, setAttachmentGroups] = useState<DocumentAttachmentGroupDto[]>([]);

  const [selectedPackageId, setSelectedPackageId] = useState<number | null>(null);
  const [packageDetail, setPackageDetail] = useState<TripDocumentPackageDetailDto | null>(null);
  const [loadingDetail, setLoadingDetail] = useState(false);

  const [showPackageModal, setShowPackageModal] = useState(false);
  const [showUploadModal, setShowUploadModal] = useState(false);
  const [showValidateModal, setShowValidateModal] = useState(false);
  const [showReleaseModal, setShowReleaseModal] = useState(false);
  const [showRequirementModal, setShowRequirementModal] = useState(false);
  const [showGroupModal, setShowGroupModal] = useState(false);
  const [showDetailModal, setShowDetailModal] = useState(false);

  const [selectedProof, setSelectedProof] = useState<DeliveryProofDocumentDto | null>(null);
  const [statusMessage, setStatusMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [packageForm, setPackageForm] = useState<CreateOrUpdatePackagePayload>({
    tripFolio: '',
    assignmentOrderFolio: '',
    clientId: 0,
    clientName: '',
    origin: '',
    destination: '',
    driverName: '',
    tractorNumber: '',
    deliveryDateUtc: new Date().toISOString().substring(0, 10),
    notes: '',
  });

  const [uploadForm, setUploadForm] = useState<UploadProofDocumentPayload>({
    documentType: 0,
    customDocumentTypeName: '',
    fileName: '',
    fileExtension: '',
    fileSizeBytes: 0,
    storageUri: '',
    sha256Checksum: '',
    hasCustomerStamp: true,
    hasCustomerSignature: true,
    hasPhysicalDocumentReceived: true,
  });

  const [validateForm, setValidateForm] = useState<ValidateProofDocumentPayload>({
    status: 1,
    hasCustomerStamp: true,
    hasCustomerSignature: true,
    hasPhysicalDocumentReceived: true,
    discrepancyNotes: '',
    validatedBy: '',
  });

  const [releaseForm, setReleaseForm] = useState<ReleasePackageForBillingPayload>({
    releasedBy: '',
    billingFolio: '',
    notes: '',
  });

  const [reqForm, setReqForm] = useState<ConfigureClientRequirementPayload>({
    clientId: 0,
    clientName: '',
    agreementFolio: '',
    documentType: 0,
    requirementName: '',
    isMandatoryForBilling: true,
    requiresOriginalPhysicalCopy: false,
    physicalCopiesCount: 0,
    maxDeliveryWindowHours: 0,
    requiresCustomerSeal: true,
    requiresSignature: true,
    isActive: true,
  });

  const [groupForm, setGroupForm] = useState<ManageAttachmentGroupPayload>({
    groupCode: '',
    groupName: '',
    description: '',
    appliesTo: 'VIAJES',
    isActive: true,
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    summary,
    setSummary,
    packages,
    setPackages,
    clientRequirements,
    setClientRequirements,
    attachmentGroups,
    setAttachmentGroups,
    selectedPackageId,
    setSelectedPackageId,
    packageDetail,
    setPackageDetail,
    loadingDetail,
    setLoadingDetail,
    showPackageModal,
    setShowPackageModal,
    showUploadModal,
    setShowUploadModal,
    showValidateModal,
    setShowValidateModal,
    showReleaseModal,
    setShowReleaseModal,
    showRequirementModal,
    setShowRequirementModal,
    showGroupModal,
    setShowGroupModal,
    showDetailModal,
    setShowDetailModal,
    selectedProof,
    setSelectedProof,
    statusMessage,
    setStatusMessage,
    packageForm,
    setPackageForm,
    uploadForm,
    setUploadForm,
    validateForm,
    setValidateForm,
    releaseForm,
    setReleaseForm,
    reqForm,
    setReqForm,
    groupForm,
    setGroupForm,
  };
}
