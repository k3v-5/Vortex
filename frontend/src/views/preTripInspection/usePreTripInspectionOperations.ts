import { useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import { usePreTripInspectionState } from './usePreTripInspectionState';

interface UsePreTripInspectionOperationsParams {
  selectedCompanyId: number;
  state: ReturnType<typeof usePreTripInspectionState>;
}

export function usePreTripInspectionOperations({
  selectedCompanyId,
  state,
}: UsePreTripInspectionOperationsParams) {
  const {
    setLoading,
    setSummary,
    setInspections,
    setSecurityInspections,
    setChecklists,
    setTemplates,
    setEquipmentList,
    setShowInspectionModal,
    setShowCtpatModal,
    setShowChecklistModal,
    setShowTemplateModal,
    setShowEquipmentModal,
    setInspForm,
    setCtpatForm,
    setChkForm,
    setTmplForm,
    setEqForm,
    inspForm,
    ctpatForm,
    chkForm,
    tmplForm,
    eqForm,
    setError,
    setActionError,
  } = state;

  const loadAllData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [sum, inspRes, secRes, chkRes, tmplRes, eqRes] = await Promise.all([
        api.getPreTripSummary(selectedCompanyId),
        api.getPreTripInspections({ companyId: selectedCompanyId }),
        api.getSecurity17PointInspections({ companyId: selectedCompanyId }),
        api.getOperationalChecklists({ companyId: selectedCompanyId }),
        api.getSafetyChecklistTemplates(selectedCompanyId),
        api.getSafetyEquipment(selectedCompanyId),
      ]);

      if (sum) setSummary(sum);
      if (inspRes?.items) setInspections(inspRes.items);
      if (secRes?.items) setSecurityInspections(secRes.items);
      if (chkRes?.items) setChecklists(chkRes.items);
      if (tmplRes) setTemplates(tmplRes);
      if (eqRes) setEquipmentList(eqRes);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de inspección pre-viaje');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, setLoading, setError, setSummary, setInspections, setSecurityInspections, setChecklists, setTemplates, setEquipmentList]);

  useEffect(() => {
    loadAllData();
    setInspForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setCtpatForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setChkForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setTmplForm(prev => ({ ...prev, companyId: selectedCompanyId }));
    setEqForm(prev => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId, loadAllData, setInspForm, setCtpatForm, setChkForm, setTmplForm, setEqForm]);

  const handleRegisterInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.registerPreTripInspection({
        ...inspForm,
        companyId: selectedCompanyId,
      });
      setShowInspectionModal(false);
      await loadAllData();
    } catch (err: any) {
      setActionError(`Error al registrar inspección pre-viaje: ${err.message || 'Error desconocido'}`);
    }
  };

  const handleRegisterCtpat = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.registerSecurity17PointInspection({
        ...ctpatForm,
        companyId: selectedCompanyId,
      });
      setShowCtpatModal(false);
      await loadAllData();
    } catch (err: any) {
      setActionError(`Error al registrar inspección Seguridad: ${err.message || 'Error desconocido'}`);
    }
  };

  const handleExecuteChecklist = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.executeOperationalChecklist({
        ...chkForm,
        companyId: selectedCompanyId,
      });
      setShowChecklistModal(false);
      await loadAllData();
    } catch (err: any) {
      setActionError(`Error al ejecutar checklist: ${err.message || 'Error desconocido'}`);
    }
  };

  const handleCreateTemplate = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.createSafetyChecklistTemplate({
        ...tmplForm,
        companyId: selectedCompanyId,
      });
      setShowTemplateModal(false);
      await loadAllData();
    } catch (err: any) {
      setActionError(`Error al crear plantilla: ${err.message || 'Error desconocido'}`);
    }
  };

  const handleCreateEquipment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.createSafetyEquipment({
        ...eqForm,
        companyId: selectedCompanyId,
      });
      setShowEquipmentModal(false);
      await loadAllData();
    } catch (err: any) {
      setActionError(`Error al registrar accesorio: ${err.message || 'Error desconocido'}`);
    }
  };

  return {
    loadAllData,
    handleRegisterInspection,
    handleRegisterCtpat,
    handleExecuteChecklist,
    handleCreateTemplate,
    handleCreateEquipment,
  };
}
