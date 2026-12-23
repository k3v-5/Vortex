import { useEffect } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import { useEcmTelematicsState } from './useEcmTelematicsState';

export function useEcmTelematicsOperations(state: ReturnType<typeof useEcmTelematicsState>) {
  const {
    selectedCompanyId,
    setLoading,
    setFeedback,
    setDashboard,
    setDownloads,
    setEvents,
    setHardwares,
    setReplacements,
    setLatestPositions,
    setSelectedUnitTrail,
    selectedUnitIdForTrail,
    setSelectedUnitIdForTrail,
    setShowDownloadModal,
    setShowReviewModal,
    setShowCostAuthModal,
    setShowEventModal,
    setShowResolveEventModal,
    setShowHardwareModal,
    setShowReplacementModal,
    setShowAuthReplacementModal,
    setShowInstallModal,
    downloadForm,
    reviewForm,
    costAuthForm,
    eventForm,
    resolveEventForm,
    hardwareForm,
    replacementForm,
    authReplacementForm,
    installForm,
  } = state;

  const loadData = async () => {
    try {
      setLoading(true);
      const [dashRes, downRes, evRes, hwRes, repRes, posRes, trailRes] = await Promise.all([
        api.ecmTelematics.getDashboard(),
        api.ecmTelematics.getDownloads(undefined, undefined, 1, 50),
        api.ecmTelematics.getEvents(undefined, undefined, 1, 50),
        api.ecmTelematics.getHardwareList(),
        api.ecmTelematics.getReplacements(),
        api.ecmTelematics.getLatestPositions(),
        api.ecmTelematics.getAssetTrail(selectedUnitIdForTrail),
      ]);

      setDashboard(dashRes);
      setDownloads(downRes.items || []);
      setEvents(evRes.items || []);
      setHardwares(hwRes || []);
      setReplacements(repRes || []);
      setLatestPositions(posRes || []);
      setSelectedUnitTrail(trailRes || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setFeedback({ message: 'Error al sincronizar datos telemáticos: ' + msg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId]);

  const handleSelectUnitForTrail = async (unitId: number) => {
    setSelectedUnitIdForTrail(unitId);
    try {
      const trail = await api.ecmTelematics.getAssetTrail(unitId);
      setSelectedUnitTrail(trail);
    } catch (err: unknown) {
      setFeedback({ message: 'Error al cargar historial de rastreo de la unidad: ' + (err instanceof Error ? err.message : String(err)), type: 'error' });
    }
  };

  const handleCreateDownload = async () => {
    try {
      await api.ecmTelematics.registerDownload(downloadForm);
      setFeedback({ message: 'Extracción ECM registrada y auditada exitosamente.', type: 'success' });
      setShowDownloadModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleReviewAudit = async () => {
    try {
      await api.ecmTelematics.reviewAudit(reviewForm);
      setFeedback({ message: 'Dictamen de auditoría guardado exitosamente.', type: 'success' });
      setShowReviewModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al guardar dictamen';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleAuthorizeCost = async () => {
    try {
      await api.ecmTelematics.authorizeExtractionCost(costAuthForm);
      setFeedback({ message: 'Dictamen de viático registrado.', type: 'success' });
      setShowCostAuthModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar viático';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleLogEvent = async () => {
    try {
      await api.ecmTelematics.logEvent(eventForm);
      setFeedback({ message: 'Evento telemático registrado exitosamente.', type: 'success' });
      setShowEventModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar evento';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleResolveEvent = async () => {
    try {
      await api.ecmTelematics.resolveEvent(resolveEventForm);
      setFeedback({ message: 'Evento telemático resuelto.', type: 'success' });
      setShowResolveEventModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al resolver evento';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleCreateHardware = async () => {
    try {
      await api.ecmTelematics.registerHardware(hardwareForm);
      setFeedback({ message: 'Hardware satelital registrado exitosamente.', type: 'success' });
      setShowHardwareModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar hardware';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleUpdateHardwareStatus = async (hardwareId: number, newStatus: string) => {
    try {
      await api.ecmTelematics.updateHardwareStatus({
        hardwareId,
        newStatus,
        notes: 'Actualización rápida desde monitor',
      });
      setFeedback({ message: 'Estatus de hardware actualizado.', type: 'success' });
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al actualizar estatus';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleRequestReplacement = async () => {
    try {
      await api.ecmTelematics.requestReplacement(replacementForm);
      setFeedback({ message: 'Solicitud de reposición enviada a bandeja de autorización.', type: 'success' });
      setShowReplacementModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al solicitar reposición';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleAuthorizeReplacement = async () => {
    try {
      await api.ecmTelematics.authorizeReplacement(authReplacementForm);
      setFeedback({ message: 'Reposición autorizada con token criptográfico.', type: 'success' });
      setShowAuthReplacementModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar reposición';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  const handleConfirmInstallation = async () => {
    try {
      await api.ecmTelematics.confirmInstallation(installForm);
      setFeedback({ message: 'Instalación confirmada y nuevo hardware enlazado.', type: 'success' });
      setShowInstallModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al confirmar instalación';
      setFeedback({ message: 'Error: ' + msg, type: 'error' });
    }
  };

  return {
    loadData,
    handleSelectUnitForTrail,
    handleCreateDownload,
    handleReviewAudit,
    handleAuthorizeCost,
    handleLogEvent,
    handleResolveEvent,
    handleCreateHardware,
    handleUpdateHardwareStatus,
    handleRequestReplacement,
    handleAuthorizeReplacement,
    handleConfirmInstallation,
  };
}
