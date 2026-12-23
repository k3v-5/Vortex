import { useEffect } from 'react';
import { api } from '../../api/client';
import { YardDockGateControlState } from './useYardDockGateControlState';

export function useYardDockGateControlOperations(state: YardDockGateControlState) {
  const {
    activeTab,
    selectedLocationId,
    setSelectedLocationId,
    setLoading,
    setError,
    setSummary,
    setLocations,
    setGateLogs,
    setDockBays,
    setDemurrages,
    setSeals,
    setManeuvers,
    setToolInspections,
    setShowLocationModal,
    setShowBayModal,
    setShowGateModal,
    setShowSealModal,
    setShowAuditSealModal,
    setShowManeuverModal,
    setShowDemurrageModal,
    setShowToolModal,
    locationForm,
    bayForm,
    gateForm,
    gateMovementType,
    sealForm,
    selectedSealForAudit,
    auditorName,
    auditNotes,
    maneuverForm,
    demurrageForm,
    toolForm
  } = state;

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, locsRes] = await Promise.all([
        api.yardControl.getSummary(selectedLocationId),
        api.yardControl.getLocations()
      ]);

      setSummary(sumRes);
      setLocations(locsRes);

      if (locsRes.length > 0 && !selectedLocationId) {
        setSelectedLocationId(locsRes[0].id);
      }

      await loadTabSpecificData(selectedLocationId ?? (locsRes.length > 0 ? locsRes[0].id : undefined));
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de control de patio');
    } finally {
      setLoading(false);
    }
  };

  const loadTabSpecificData = async (locId?: number) => {
    try {
      setError(null);
      if (activeTab === 'gate-access') {
        const logs = await api.yardControl.getGateAccessLogs(locId, 50);
        setGateLogs(logs);
      } else if (activeTab === 'docks-bays') {
        if (locId) {
          const bays = await api.yardControl.getDockBays(locId);
          setDockBays(bays);
        }
        const dem = await api.yardControl.getDockDemurrage();
        setDemurrages(dem);
      } else if (activeTab === 'security-seals') {
        const sealsList = await api.yardControl.getSecuritySeals();
        setSeals(sealsList);
      } else if (activeTab === 'maneuvers') {
        const mans = await api.yardControl.getYardManeuvers(locId);
        setManeuvers(mans);
      } else if (activeTab === 'tool-inspections') {
        const tools = await api.yardControl.getToolInspections();
        setToolInspections(tools);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de la pestaña activa');
    }
  };

  useEffect(() => {
    loadData();
  }, [selectedLocationId]);

  useEffect(() => {
    loadTabSpecificData(selectedLocationId);
  }, [activeTab]);

  const handleCreateLocation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.createLocation(locationForm);
      setShowLocationModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar patio');
    } finally {
      setLoading(false);
    }
  };

  const handleConfigureBay = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedLocationId) return;
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.configureDockBay({ ...bayForm, yardLocationId: selectedLocationId });
      setShowBayModal(false);
      await loadTabSpecificData(selectedLocationId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al configurar andén');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterGateAccess = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedLocationId) return;
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.registerGateAccess({
        ...gateForm,
        yardLocationId: selectedLocationId,
        movementType: gateMovementType
      });
      setShowGateModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error en registro de caseta');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterSeal = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.registerSecuritySeal(sealForm);
      setShowSealModal(false);
      await loadTabSpecificData(selectedLocationId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar sello fiscal');
    } finally {
      setLoading(false);
    }
  };

  const handleAuditSeal = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSealForAudit) return;
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.auditSecuritySeal(selectedSealForAudit.id, {
        auditorName,
        notes: auditNotes
      });
      setShowAuditSealModal(false);
      await loadTabSpecificData(selectedLocationId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al auditar sello');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateManeuver = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedLocationId) return;
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.createYardManeuver({ ...maneuverForm, yardLocationId: selectedLocationId });
      setShowManeuverModal(false);
      await loadTabSpecificData(selectedLocationId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al programar maniobra');
    } finally {
      setLoading(false);
    }
  };

  const handleRecordDemurrage = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.recordDockDemurrage(demurrageForm);
      setShowDemurrageModal(false);
      await loadTabSpecificData(selectedLocationId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar demora');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterTool = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      setError(null);
      await api.yardControl.registerToolInspection(toolForm);
      setShowToolModal(false);
      await loadTabSpecificData(selectedLocationId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar checklist de caseta');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    loadTabSpecificData,
    handleCreateLocation,
    handleConfigureBay,
    handleRegisterGateAccess,
    handleRegisterSeal,
    handleAuditSeal,
    handleCreateManeuver,
    handleRecordDemurrage,
    handleRegisterTool
  };
}
