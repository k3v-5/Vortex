import React from 'react';
import { api } from '../../api/client';
import { usePredictiveMaintenanceState } from './usePredictiveMaintenanceState';
import { WorkshopMaintenanceIncidentDto } from '../../types/modular-engine';

export function usePredictiveMaintenanceOperations(
  state: ReturnType<typeof usePredictiveMaintenanceState>
) {
  const {
    setLoading,
    setError,
    setSummary,
    setWorkshops,
    setDtcs,
    setTelematics,
    setIncidents,
    setPlans,
    setProjections,
    systemFilter,
    incidentStatusFilter,
    onlyBlockedFilter,
    workshopForm,
    setShowWorkshopModal,
    dtcForm,
    setShowDtcModal,
    telematicsForm,
    setShowTelematicsModal,
    incidentForm,
    setShowIncidentModal,
    resolveForm,
    setShowResolveModal,
    selectedIncident,
    setSelectedIncident,
    planForm,
    setShowPlanModal,
  } = state;

  const loadAllData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, wsRes, dtcRes, telemRes, incRes, planRes, projRes] = await Promise.all([
        api.getPredictiveMaintenanceSummary(),
        api.getMaintenanceWorkshops(),
        api.getDiagnosticTroubleCodes(systemFilter === 'TODOS' ? undefined : systemFilter),
        api.getLatestEcmTelematics(),
        api.getWorkshopIncidents(incidentStatusFilter === 'TODOS' ? undefined : incidentStatusFilter, onlyBlockedFilter),
        api.getPredictiveMaintenancePlans(),
        api.getUnitServiceProjections(),
      ]);

      setSummary(sumRes);
      setWorkshops(wsRes);
      setDtcs(dtcRes);
      setTelematics(telemRes);
      setIncidents(incRes);
      setPlans(planRes);
      setProjections(projRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de mantenimiento predictivo.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateWorkshop = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createMaintenanceWorkshop(workshopForm);
      setShowWorkshopModal(false);
      await loadAllData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando taller.');
    }
  };

  const handleCreateDtc = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createDiagnosticTroubleCode(dtcForm);
      setShowDtcModal(false);
      await loadAllData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando código DTC.');
    }
  };

  const handleRecordTelematics = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.recordEcmTelematics(telematicsForm);
      setShowTelematicsModal(false);
      await loadAllData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error registrando telemetría ECM.');
    }
  };

  const handleReportIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.reportWorkshopIncident(incidentForm);
      setShowIncidentModal(false);
      await loadAllData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error reportando incidencia.');
    }
  };

  const handleResolveIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedIncident) return;
    try {
      await api.resolveWorkshopIncident(selectedIncident.id, resolveForm);
      setShowResolveModal(false);
      setSelectedIncident(null);
      await loadAllData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error resolviendo incidencia.');
    }
  };

  const handleCreatePlan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createPredictiveMaintenancePlan(planForm);
      setShowPlanModal(false);
      await loadAllData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando plan de mantenimiento preventivo.');
    }
  };

  const openResolveModal = (incident: WorkshopMaintenanceIncidentDto) => {
    setSelectedIncident(incident);
    setShowResolveModal(true);
  };

  return {
    loadAllData,
    handleCreateWorkshop,
    handleCreateDtc,
    handleRecordTelematics,
    handleReportIncident,
    handleResolveIncident,
    handleCreatePlan,
    openResolveModal,
  };
}
