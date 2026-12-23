import { useMemo } from 'react';
import { api } from '../../api/client';
import {
  UploadPodDocumentFileRequest,
  RegisterPodDiscrepancyRequest,
  LiberatePodForBillingRequest,
  PodAuditStatus,
} from '../../types/modular-engine';
import { usePodControlState } from './usePodControlState';

export function usePodControlOperations(
  state: ReturnType<typeof usePodControlState>,
  _companyId: number
) {
  const {
    setLoading,
    setError,
    setSuccessMsg,
    setSummary,
    setDossiers,
    setSelectedDossier,
    selectedDossier,
    createForm,
    setShowCreateModal,
    uploadForm,
    setShowUploadModal,
    selectedFile,
    auditForm,
    setShowAuditModal,
    discrepancyForm,
    setShowDiscrepancyModal,
    selectedDiscrepancy,
    resolveForm,
    setShowResolveModal,
    liberateForm,
    setShowLiberateModal,
    dossiers,
    searchTerm,
    statusFilter,
  } = state;

  const loadDossiers = async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpis, paged] = await Promise.all([
        api.pod.getDashboardSummary(),
        api.pod.getDossiers({ pageSize: 50 }),
      ]);
      if (kpis) setSummary(kpis);
      const items = paged?.items || [];
      setDossiers(items);
      if (items.length > 0) {
        setSelectedDossier(items[0]);
      } else {
        setSelectedDossier(null);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al cargar expedientes POD.');
      setDossiers([]);
      setSelectedDossier(null);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateDossier = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const res = await api.pod.createDossier(createForm);
      setSuccessMsg(`Expediente POD ${res.folio} creado exitosamente.`);
      setShowCreateModal(false);
      loadDossiers();
    } catch (err: any) {
      setError(err?.message || 'Error al crear expediente POD.');
    } finally {
      setLoading(false);
    }
  };

  const handleUploadDocument = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDossier) return;
    setLoading(true);
    setError(null);
    try {
      const payload: UploadPodDocumentFileRequest = {
        ...uploadForm,
        podTripMasterId: selectedDossier.id,
      };
      const res = await api.pod.uploadDocument(payload);
      setSuccessMsg(`Documento ${res.fileName} adjuntado al expediente.`);
      setShowUploadModal(false);
      loadDossiers();
    } catch (err: any) {
      setError(err?.message || 'Error al subir documento digital POD.');
    } finally {
      setLoading(false);
    }
  };

  const handleAuditDocument = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedFile || !selectedDossier) return;
    setLoading(true);
    setError(null);
    try {
      const res = await api.pod.auditDocument(auditForm);
      setSuccessMsg(`Auditoría de documento completada: ${res.auditStatus}`);
      setShowAuditModal(false);
      loadDossiers();
    } catch (err: any) {
      setError(err?.message || 'Error al auditar documento POD.');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterDiscrepancy = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDossier) return;
    setLoading(true);
    setError(null);
    try {
      const payload: RegisterPodDiscrepancyRequest = {
        ...discrepancyForm,
        podTripMasterId: selectedDossier.id,
      };
      const res = await api.pod.registerDiscrepancy(payload);
      setSuccessMsg(`Discrepancia registrada para ${res.productSku}.`);
      setShowDiscrepancyModal(false);
      loadDossiers();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar discrepancia de entrega.');
    } finally {
      setLoading(false);
    }
  };

  const handleResolveDiscrepancy = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDiscrepancy || !selectedDossier) return;
    setLoading(true);
    setError(null);
    try {
      await api.pod.resolveDiscrepancy(resolveForm);
      setSuccessMsg('Discrepancia resuelta exitosamente.');
      setShowResolveModal(false);
      loadDossiers();
    } catch (err: any) {
      setError(err?.message || 'Error al resolver discrepancia POD.');
    } finally {
      setLoading(false);
    }
  };

  const handleLiberateForBilling = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedDossier) return;
    setLoading(true);
    setError(null);
    try {
      const payload: LiberatePodForBillingRequest = {
        ...liberateForm,
        podTripMasterId: selectedDossier.id,
      };
      const res = await api.pod.liberateForBilling(payload);
      setSuccessMsg(`Expediente POD ${res.folio} liberado para facturación con sello criptográfico ${res.digitalSealSha256?.substring(0, 16)}...`);
      setShowLiberateModal(false);
      loadDossiers();
    } catch (err: any) {
      setError(err?.message || 'Error al liberar expediente para facturación.');
    } finally {
      setLoading(false);
    }
  };

  const filteredDossiers = useMemo(() => {
    return dossiers.filter(d => {
      const matchesSearch =
        d.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        d.assignmentOrderFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        d.customerName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        d.deliveryDestinationCity.toLowerCase().includes(searchTerm.toLowerCase());

      if (statusFilter === 'TODOS') return matchesSearch;
      if (statusFilter === 'PENDIENTE') return matchesSearch && d.status === PodAuditStatus.PendienteRecepcion;
      if (statusFilter === 'AUDITORIA') return matchesSearch && d.status === PodAuditStatus.EnAuditoriaCalidad;
      if (statusFilter === 'APROBADO') return matchesSearch && d.isLiberatedForBilling;
      if (statusFilter === 'DISCREPANCIA') return matchesSearch && d.hasDiscrepancy;
      if (statusFilter === 'RECHAZADO') return matchesSearch && d.status === PodAuditStatus.RechazadoPorIlegible;
      return matchesSearch;
    });
  }, [dossiers, searchTerm, statusFilter]);

  return {
    loadDossiers,
    handleCreateDossier,
    handleUploadDocument,
    handleAuditDocument,
    handleRegisterDiscrepancy,
    handleResolveDiscrepancy,
    handleLiberateForBilling,
    filteredDossiers,
  };
}
