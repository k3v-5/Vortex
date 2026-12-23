import { api as apiClient } from '../../api/client';
import { usePodDocumentControlState } from './usePodDocumentControlState';

export function usePodDocumentControlOperations(
  state: ReturnType<typeof usePodDocumentControlState>,
  _companyId: number
) {
  const {
    setLoading,
    setSummary,
    setPackages,
    setClientRequirements,
    setAttachmentGroups,
    setStatusMessage,
    selectedPackageId,
    setPackageDetail,
    setLoadingDetail,
    packageForm,
    setShowPackageModal,
    uploadForm,
    setShowUploadModal,
    selectedProof,
    validateForm,
    setShowValidateModal,
    releaseForm,
    setShowReleaseModal,
    reqForm,
    setShowRequirementModal,
    groupForm,
    setShowGroupModal,
  } = state;

  const loadAllData = async () => {
    try {
      setLoading(true);
      const [sumRes, packRes, reqRes, groupRes] = await Promise.all([
        apiClient.podDocuments.getSummary(),
        apiClient.podDocuments.getPackages(),
        apiClient.podDocuments.getClientRequirements(),
        apiClient.podDocuments.getAttachmentGroups(),
      ]);

      if (sumRes) setSummary(sumRes);
      if (packRes) setPackages(packRes);
      if (reqRes) setClientRequirements(reqRes);
      if (groupRes) setAttachmentGroups(groupRes);
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al cargar datos de control documental.' });
    } finally {
      setLoading(false);
    }
  };

  const loadPackageDetail = async (id: number) => {
    try {
      setLoadingDetail(true);
      const detail = await apiClient.podDocuments.getPackageDetail(id);
      if (detail) {
        setPackageDetail(detail);
      }
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al obtener detalle del expediente.' });
    } finally {
      setLoadingDetail(false);
    }
  };

  const handleCreateOrUpdatePackage = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await apiClient.podDocuments.createOrUpdatePackage(packageForm);
      setStatusMessage({ type: 'success', text: 'Expediente digital guardado exitosamente.' });
      setShowPackageModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al registrar expediente.' });
    } finally {
      setLoading(false);
    }
  };

  const handleUploadProof = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPackageId) return;
    try {
      setLoading(true);
      await apiClient.podDocuments.uploadProofDocument(selectedPackageId, uploadForm);
      setStatusMessage({ type: 'success', text: 'Documento soporte adjuntado al expediente.' });
      setShowUploadModal(false);
      await loadPackageDetail(selectedPackageId);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al subir documento.' });
    } finally {
      setLoading(false);
    }
  };

  const handleValidateProof = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedProof) return;
    try {
      setLoading(true);
      await apiClient.podDocuments.validateProofDocument(selectedProof.id, validateForm);
      setStatusMessage({ type: 'success', text: 'Dictamen de calidad asentado correctamente.' });
      setShowValidateModal(false);
      if (selectedPackageId) {
        await loadPackageDetail(selectedPackageId);
      }
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al validar documento.' });
    } finally {
      setLoading(false);
    }
  };

  const handleReleasePackage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPackageId) return;
    try {
      setLoading(true);
      await apiClient.podDocuments.releasePackageForBilling(selectedPackageId, releaseForm);
      setStatusMessage({ type: 'success', text: 'Expediente liberado formalmente para facturación y cuentas por cobrar.' });
      setShowReleaseModal(false);
      await loadPackageDetail(selectedPackageId);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al liberar expediente.' });
    } finally {
      setLoading(false);
    }
  };

  const handleConfigureRequirement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await apiClient.podDocuments.configureClientRequirement(reqForm);
      setStatusMessage({ type: 'success', text: 'Requisito documental de cliente guardado.' });
      setShowRequirementModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al configurar requisito.' });
    } finally {
      setLoading(false);
    }
  };

  const handleManageGroup = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      await apiClient.podDocuments.manageAttachmentGroup(groupForm);
      setStatusMessage({ type: 'success', text: 'Grupo de tipos de documento guardado exitosamente.' });
      setShowGroupModal(false);
      await loadAllData();
    } catch (err: any) {
      setStatusMessage({ type: 'error', text: err?.message || 'Error al gestionar grupo.' });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadAllData,
    loadPackageDetail,
    handleCreateOrUpdatePackage,
    handleUploadProof,
    handleValidateProof,
    handleReleasePackage,
    handleConfigureRequirement,
    handleManageGroup,
  };
}
