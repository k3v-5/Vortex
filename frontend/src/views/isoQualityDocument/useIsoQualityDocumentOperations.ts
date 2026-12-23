import { useState } from 'react';
import { api } from '../../api/client';
import type {
  CreateIsoQualityDocumentRequest,
  CreateRetentionPolicyRequest,
  IssueUncontrolledCopyRequest,
  CreateDigitalAttachmentRequest,
  IsoQualityDocumentDto,
  DispatchAuditEvaluationDto,
} from '../../types/modular-engine';

export function useIsoQualityDocumentOperations(
  selectedCompanyId: number,
  actorName: string,
  loadData: () => Promise<void>,
  setDispatchEvaluation: (evalRes: DispatchAuditEvaluationDto | null) => void
) {
  const [showDocModal, setShowDocModal] = useState<boolean>(false);
  const [showCopyModal, setShowCopyModal] = useState<boolean>(false);
  const [showRetentionModal, setShowRetentionModal] = useState<boolean>(false);
  const [showAttachmentModal, setShowAttachmentModal] = useState<boolean>(false);
  const [showReviseModal, setShowReviseModal] = useState<boolean>(false);
  const [selectedDocForRevise, setSelectedDocForRevise] = useState<IsoQualityDocumentDto | null>(null);
  const [newRevisionNumber, setNewRevisionNumber] = useState<number>(2);
  const [actionError, setActionError] = useState<string | null>(null);

  const [newDocForm, setNewDocForm] = useState<CreateIsoQualityDocumentRequest>({
    documentCode: '',
    title: '',
    hierarchyLevel: 'Nivel 2 - Procedimiento',
    documentTypeId: 0,
    documentTypeName: '',
    responsibleDepartmentId: 0,
    departmentName: '',
    responsibleAuthor: '',
    responsibleReviewer: '',
    responsibleApprover: '',
    releaseDate: new Date().toISOString().split('T')[0],
    locationArea: '',
    retentionPolicyId: 0,
    retentionPolicyName: '',
    fileName: '',
    fileExtension: '.pdf',
  });

  const [newCopyForm, setNewCopyForm] = useState<IssueUncontrolledCopyRequest>({
    isoDocumentId: 0,
    requesterName: '',
    departmentName: '',
    purposeReason: '',
    copiesIssued: 1,
    authorizedBy: '',
  });

  const [newRetentionForm, setNewRetentionForm] = useState<CreateRetentionPolicyRequest>({
    policyCode: '',
    policyName: '',
    description: '',
    activeArchiveYears: 5,
    inactiveArchiveYears: 5,
    finalDispositionMethod: 'DestruccionSegura',
    legalBasis: '',
  });

  const [newAttachmentForm, setNewAttachmentForm] = useState<CreateDigitalAttachmentRequest>({
    entityType: 'UNIDAD',
    entityId: '',
    folio: '',
    documentCategory: 'PolizaSeguro',
    documentTypeName: '',
    fileName: '',
    fileExtension: '.pdf',
    coverageType: 'Amplia',
    policyNumber: '',
    insuranceAmount: 0,
    notes: '',
  });

  const handleCreateDocument = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.qualityDocuments.createDocument(newDocForm, selectedCompanyId);
      setShowDocModal(false);
      setNewDocForm({
        documentCode: '',
        title: '',
        hierarchyLevel: 'Nivel 2 - Procedimiento',
        documentTypeId: 0,
        documentTypeName: '',
        responsibleDepartmentId: 0,
        departmentName: '',
        responsibleAuthor: '',
        responsibleReviewer: '',
        responsibleApprover: '',
        releaseDate: new Date().toISOString().split('T')[0],
        locationArea: '',
        retentionPolicyId: 0,
        retentionPolicyName: '',
        fileName: '',
        fileExtension: '.pdf',
      });
      await loadData();
    } catch (err: any) {
      setActionError(`Error creando documento ISO: ${err.message || err}`);
    }
  };

  const handleReviseDocument = async () => {
    if (!selectedDocForRevise) return;
    try {
      await api.qualityDocuments.reviseDocument(
        selectedDocForRevise.id,
        newRevisionNumber
      );
      setShowReviseModal(false);
      setSelectedDocForRevise(null);
      await loadData();
    } catch (err: any) {
      setActionError(`Error revisando documento: ${err.message || err}`);
    }
  };

  const handleIssueCopy = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.qualityDocuments.issueUncontrolledCopy(newCopyForm, selectedCompanyId);
      setShowCopyModal(false);
      setNewCopyForm({
        isoDocumentId: 0,
        requesterName: '',
        departmentName: '',
        purposeReason: '',
        copiesIssued: 1,
        authorizedBy: '',
      });
      await loadData();
    } catch (err: any) {
      setActionError(`Error emitiendo copia no controlada: ${err.message || err}`);
    }
  };

  const handleCreateRetention = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.qualityDocuments.createRetentionPolicy(newRetentionForm, selectedCompanyId);
      setShowRetentionModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error creando política de retención: ${err.message || err}`);
    }
  };

  const handleCreateAttachment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.qualityDocuments.createAttachment(newAttachmentForm, selectedCompanyId);
      setShowAttachmentModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error adjuntando documento: ${err.message || err}`);
    }
  };

  const handleValidateTripDocument = async (tripDocId: number, isValid: boolean) => {
    try {
      await api.qualityDocuments.validateTripDocument(
        {
          tripDocumentId: tripDocId,
          isValidated: isValid,
          validatedBy: actorName,
          notes: '',
        },
        selectedCompanyId
      );
      await loadData();
    } catch (err: any) {
      setActionError(`Error validando documento: ${err.message || err}`);
    }
  };

  const handleEvaluateDispatch = async (tripId: number, isInternational: boolean) => {
    try {
      const evalRes = await api.qualityDocuments.evaluateDispatchCompliance(
        tripId,
        isInternational,
        selectedCompanyId
      );
      setDispatchEvaluation(evalRes);
    } catch (err: any) {
      setActionError(`Error evaluando despacho: ${err.message || err}`);
    }
  };

  const openReviseModal = (doc: IsoQualityDocumentDto) => {
    setSelectedDocForRevise(doc);
    setNewRevisionNumber(doc.revisionNumber + 1);
    setShowReviseModal(true);
  };

  return {
    actionError,
    setActionError,
    showDocModal,
    setShowDocModal,
    showCopyModal,
    setShowCopyModal,
    showRetentionModal,
    setShowRetentionModal,
    showAttachmentModal,
    setShowAttachmentModal,
    showReviseModal,
    setShowReviseModal,
    selectedDocForRevise,
    newRevisionNumber,
    setNewRevisionNumber,
    newDocForm,
    setNewDocForm,
    newCopyForm,
    setNewCopyForm,
    newRetentionForm,
    setNewRetentionForm,
    newAttachmentForm,
    setNewAttachmentForm,
    handleCreateDocument,
    handleReviseDocument,
    handleIssueCopy,
    handleCreateRetention,
    handleCreateAttachment,
    handleValidateTripDocument,
    handleEvaluateDispatch,
    openReviseModal,
  };
}
