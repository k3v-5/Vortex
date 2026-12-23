import { useCallback } from 'react';
import { api } from '../../api/client';
import { useFixedAssetAndTireState } from './useFixedAssetAndTireState';

type StateType = ReturnType<typeof useFixedAssetAndTireState>;

export function useFixedAssetAndTireOperations(companyId: number, state: StateType) {
  const {
    assetTypeFilter,
    conditionFilter,
    setSummary,
    setAssets,
    setTires,
    setInsurancePolicies,
    setLoading,
    setErrorMsg,
    setSuccessMsg,
    newAsset,
    setIsCreateAssetModalOpen,
    selectedAssetForDepreciation,
    depreciationData,
    setIsDepreciateModalOpen,
    newTire,
    setIsCreateTireModalOpen,
    selectedTireForInspection,
    inspectionData,
    setIsInspectModalOpen,
    selectedTireForMount,
    mountData,
    setIsMountModalOpen,
    selectedTireForRetread,
    retreadData,
    setIsRetreadModalOpen,
    newPolicy,
    setIsCreatePolicyModalOpen,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [sumRes, assetsRes, tiresRes, insRes] = await Promise.all([
        api.getFixedAssetAndTireDashboardSummary(companyId),
        api.getFixedAssets(companyId, assetTypeFilter === 'TODOS' ? undefined : assetTypeFilter),
        api.getTireAssets(companyId, conditionFilter === 'TODOS' ? undefined : conditionFilter),
        api.getVehicleInsurancePolicies(companyId),
      ]);

      setSummary(sumRes);
      setAssets(assetsRes);
      setTires(tiresRes);
      setInsurancePolicies(insRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar los datos del módulo.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  }, [
    companyId,
    assetTypeFilter,
    conditionFilter,
    setSummary,
    setAssets,
    setTires,
    setInsurancePolicies,
    setLoading,
    setErrorMsg,
  ]);

  const handleCreateAsset = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.createFixedAsset({ ...newAsset, companyId });
      setSuccessMsg('Activo fijo registrado exitosamente con tasa LISR Art. 34 configurada.');
      setIsCreateAssetModalOpen(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear el activo fijo.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleExecuteDepreciation = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAssetForDepreciation) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.depreciateFixedAsset(selectedAssetForDepreciation.id, {
        ...depreciationData,
        fixedAssetId: selectedAssetForDepreciation.id,
      });
      setSuccessMsg(`Depreciación del periodo ${depreciationData.fiscalPeriodMonth}/${depreciationData.fiscalYear} calculada y contabilizada exitosamente.`);
      setIsDepreciateModalOpen(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al generar la depreciación.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTire = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.createTireAsset({ ...newTire, companyId });
      setSuccessMsg('Neumático dado de alta en inventario de almacén.');
      setIsCreateTireModalOpen(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar neumático.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleInspectTire = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTireForInspection) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.inspectTireAsset(selectedTireForInspection.id, {
        ...inspectionData,
        tireAssetId: selectedTireForInspection.id,
      });
      setSuccessMsg('Inspección milimétrica registrada y condición de seguridad actualizada.');
      setIsInspectModalOpen(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar inspección.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleMountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTireForMount) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.mountTireAsset(selectedTireForMount.id, {
        ...mountData,
        tireAssetId: selectedTireForMount.id,
      });
      setSuccessMsg('Neumático montado / rotado en unidad conforme a políticas de seguridad.');
      setIsMountModalOpen(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al montar neumático.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleRetreadTire = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTireForRetread) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.retreadTireAsset(selectedTireForRetread.id, {
        ...retreadData,
        tireAssetId: selectedTireForRetread.id,
      });
      setSuccessMsg('Ciclo de renovado registrado con éxito. Neumático listo en almacén.');
      setIsRetreadModalOpen(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al procesar renovado.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleCreatePolicy = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.createVehicleInsurancePolicy({ ...newPolicy, companyId });
      setSuccessMsg('Póliza de seguro vehicular registrada con éxito.');
      setIsCreatePolicyModalOpen(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar póliza de seguro.';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateAsset,
    handleExecuteDepreciation,
    handleCreateTire,
    handleInspectTire,
    handleMountTire,
    handleRetreadTire,
    handleCreatePolicy,
  };
}
