import { useState } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import {
  EdiTransactionErrorDto,
  FreightOrderPlanHeaderDto,
  FreightOrderAdditionalChargeRequestDto,
  FreightOrderDispatchAuditItemDto,
  UploadEdiBatchRequest,
  ResolveEdiErrorRequest,
  CreateFreightOrderPlanRequest,
  CreateAdditionalChargeRequest,
  EvaluateAdditionalChargeDecisionRequest,
  RegisterDispatchAuditItemRequest,
  RegularizeDispatchAuditItemRequest
} from '../../types/modular-engine';

export function useAdvancedFreightOrderOperations(
  loadData: () => Promise<void>,
  selectedBatchId: number | null,
  handleSelectBatch: (batchId: number) => Promise<void>,
  setError?: (err: string | null) => void
) {
  const { user } = useAuth();

  const [showUploadEdiModal, setShowUploadEdiModal] = useState(false);
  const [showResolveErrorModal, setShowResolveErrorModal] = useState(false);
  const [selectedErrorToResolve, setSelectedErrorToResolve] = useState<EdiTransactionErrorDto | null>(null);

  const [showCreatePlanModal, setShowCreatePlanModal] = useState(false);
  const [showPlanItemsModal, setShowPlanItemsModal] = useState(false);
  const [selectedPlanForDetails, setSelectedPlanForDetails] = useState<FreightOrderPlanHeaderDto | null>(null);

  const [showCreateChargeModal, setShowCreateChargeModal] = useState(false);
  const [showEvaluateChargeModal, setShowEvaluateChargeModal] = useState(false);
  const [selectedChargeToEvaluate, setSelectedChargeToEvaluate] = useState<FreightOrderAdditionalChargeRequestDto | null>(null);

  const [showRegisterAuditModal, setShowRegisterAuditModal] = useState(false);
  const [showRegularizeAuditModal, setShowRegularizeAuditModal] = useState(false);
  const [selectedAuditToRegularize, setSelectedAuditToRegularize] = useState<FreightOrderDispatchAuditItemDto | null>(null);

  const [uploadEdiForm, setUploadEdiForm] = useState<UploadEdiBatchRequest>({
    tradingPartnerCode: '',
    tradingPartnerName: '',
    transactionType: 204,
    originalFileName: '',
    storageUrl: '',
    fileSha256Checksum: '',
    totalRecordsCount: 0,
    successfulOrdersGeneratedCount: 0,
    errorRecordsCount: 0,
    processingSummary: '',
    errorRecords: []
  });

  const [resolveErrorForm, setResolveErrorForm] = useState<ResolveEdiErrorRequest>({
    resolutionNotes: '',
    resolvedBy: ''
  });

  const [createPlanForm, setCreatePlanForm] = useState<CreateFreightOrderPlanRequest>({
    planName: '',
    commercialAccountId: 0,
    commercialAccountName: '',
    originHubName: '',
    destinationHubName: '',
    programmedStartDateUtc: new Date().toISOString().substring(0, 10),
    programmedEndDateUtc: new Date(Date.now() + 7 * 86400000).toISOString().substring(0, 10),
    specialOperatingInstructions: '',
    items: [
      {
        sequenceOrder: 1,
        productDescription: '',
        productSkuCode: '',
        cargoWeightKg: 0,
        packageCount: 0,
        packagingType: 'TARIMA',
        requiredDeliveryAppointmentUtc: new Date(Date.now() + 2 * 86400000).toISOString().substring(0, 10),
        customerPurchaseOrderNumber: ''
      }
    ]
  });

  const [createChargeForm, setCreateChargeForm] = useState<CreateAdditionalChargeRequest>({
    freightOrderFolio: '',
    commercialAccountId: 0,
    commercialAccountName: '',
    chargeConceptCode: '',
    chargeConceptName: '',
    requestedAmount: 0,
    currency: 'MXN',
    justificationReason: '',
    requestedBy: ''
  });

  const [evaluateChargeForm, setEvaluateChargeForm] = useState<EvaluateAdditionalChargeDecisionRequest>({
    approved: true,
    decisionBy: '',
    comments: '',
    generatedInvoiceFolio: ''
  });

  const [registerAuditForm, setRegisterAuditForm] = useState<RegisterDispatchAuditItemRequest>({
    freightOrderFolio: '',
    auditCategory: '',
    commercialAccountId: 0,
    commercialAccountName: '',
    dispatchTractorUnitNumber: '',
    operatorFullName: '',
    freightTotalAmount: 0,
    currency: 'MXN',
    dispatchTimestampUtc: new Date().toISOString(),
    riskLevel: 'ALTO',
    detectionFindings: ''
  });

  const [regularizeAuditForm, setRegularizeAuditForm] = useState<RegularizeDispatchAuditItemRequest>({
    regularizationNotes: '',
    regularizedBy: ''
  });

  const handleUploadEdi = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedFreightOrders.uploadEdiBatch(uploadEdiForm);
      setShowUploadEdiModal(false);
      setUploadEdiForm({
        tradingPartnerCode: '',
        tradingPartnerName: '',
        transactionType: 204,
        originalFileName: '',
        storageUrl: '',
        fileSha256Checksum: '',
        totalRecordsCount: 1,
        successfulOrdersGeneratedCount: 1,
        errorRecordsCount: 0,
        processingSummary: '',
        errorRecords: []
      });
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar lote EDI.';
      setError?.(msg);
    }
  };

  const handleResolveError = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedErrorToResolve) return;
    try {
      await api.advancedFreightOrders.resolveEdiError(selectedErrorToResolve.id, resolveErrorForm);
      setShowResolveErrorModal(false);
      if (selectedBatchId) {
        handleSelectBatch(selectedBatchId);
      }
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error solventando error EDI';
      setError?.(msg);
    }
  };

  const handleCreatePlan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedFreightOrders.createPlan(createPlanForm);
      setShowCreatePlanModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear plan de carga';
      setError?.(msg);
    }
  };

  const handleExecutePlan = async (planId: number) => {
    if (!(await vortexConfirm('¿Confirma la ejecución del plan de carga y la generación automática de pedidos de flete?'))) return;
    try {
      await api.advancedFreightOrders.executePlan(planId, user?.fullName || user?.username || '');
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al ejecutar plan';
      setError?.(msg);
    }
  };

  const handleCreateCharge = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedFreightOrders.createAdditionalCharge(createChargeForm);
      setShowCreateChargeModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al solicitar cargo adicional';
      setError?.(msg);
    }
  };

  const handleEvaluateCharge = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedChargeToEvaluate) return;
    try {
      await api.advancedFreightOrders.evaluateAdditionalCharge(selectedChargeToEvaluate.id, evaluateChargeForm);
      setShowEvaluateChargeModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al evaluar cargo adicional';
      setError?.(msg);
    }
  };

  const handleRegisterAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.advancedFreightOrders.registerDispatchAudit(registerAuditForm);
      setShowRegisterAuditModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar hallazgo de auditoría';
      setError?.(msg);
    }
  };

  const handleRegularizeAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAuditToRegularize) return;
    try {
      await api.advancedFreightOrders.regularizeDispatchAudit(selectedAuditToRegularize.id, regularizeAuditForm);
      setShowRegularizeAuditModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al regularizar despacho';
      setError?.(msg);
    }
  };

  return {
    showUploadEdiModal,
    setShowUploadEdiModal,
    showResolveErrorModal,
    setShowResolveErrorModal,
    selectedErrorToResolve,
    setSelectedErrorToResolve,
    showCreatePlanModal,
    setShowCreatePlanModal,
    showPlanItemsModal,
    setShowPlanItemsModal,
    selectedPlanForDetails,
    setSelectedPlanForDetails,
    showCreateChargeModal,
    setShowCreateChargeModal,
    showEvaluateChargeModal,
    setShowEvaluateChargeModal,
    selectedChargeToEvaluate,
    setSelectedChargeToEvaluate,
    showRegisterAuditModal,
    setShowRegisterAuditModal,
    showRegularizeAuditModal,
    setShowRegularizeAuditModal,
    selectedAuditToRegularize,
    setSelectedAuditToRegularize,
    uploadEdiForm,
    setUploadEdiForm,
    resolveErrorForm,
    setResolveErrorForm,
    createPlanForm,
    setCreatePlanForm,
    createChargeForm,
    setCreateChargeForm,
    evaluateChargeForm,
    setEvaluateChargeForm,
    registerAuditForm,
    setRegisterAuditForm,
    regularizeAuditForm,
    setRegularizeAuditForm,
    handleUploadEdi,
    handleResolveError,
    handleCreatePlan,
    handleExecutePlan,
    handleCreateCharge,
    handleEvaluateCharge,
    handleRegisterAudit,
    handleRegularizeAudit
  };
}
