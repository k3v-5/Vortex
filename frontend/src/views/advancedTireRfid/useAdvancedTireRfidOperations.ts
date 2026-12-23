import React, { useCallback } from 'react';
import { api } from '../../api/client';
import type { useAdvancedTireRfidState } from './useAdvancedTireRfidState';

export function useAdvancedTireRfidOperations(
  state: ReturnType<typeof useAdvancedTireRfidState>
) {
  const {
    companyId,
    setLoading,
    setError,
    setSuccessMessage,
    setSummary,
    setRfidPairings,
    setDismounts,
    setAxleWearList,
    setCasingEvals,
    setConditions,
    setSizes,
    setDamageTypes,
    setBrands,
    pairingForm,
    setShowPairingModal,
    scanForm,
    setShowScanModal,
    dismountForm,
    setShowDismountModal,
    axleWearForm,
    setShowAxleWearModal,
    casingForm,
    setShowCasingModal
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [
        summaryRes,
        rfidRes,
        dismountsRes,
        axleRes,
        casingRes,
        condRes,
        sizesRes,
        damagesRes,
        brandsRes,
      ] = await Promise.all([
        api.getAdvancedTiresDashboardSummary(companyId),
        api.getAdvancedTireRfidPairings(companyId),
        api.getTireDismountRecords(companyId),
        api.getTireAxleWearAnalyses(companyId),
        api.getTireCasingEvaluations(companyId),
        api.getTireConditionsCatalog(companyId),
        api.getTireSizesCatalog(companyId),
        api.getTireDamageTypesCatalog(companyId),
        api.getTireBrandsCatalog(companyId),
      ]);

      setSummary(summaryRes);
      setRfidPairings(rfidRes);
      setDismounts(dismountsRes);
      setAxleWearList(axleRes);
      setCasingEvals(casingRes);
      setConditions(condRes);
      setSizes(sizesRes);
      setDamageTypes(damagesRes);
      setBrands(brandsRes);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos del módulo de Neumáticos RFID & Ejes');
    } finally {
      setLoading(false);
    }
  }, [
    companyId,
    setLoading,
    setError,
    setSummary,
    setRfidPairings,
    setDismounts,
    setAxleWearList,
    setCasingEvals,
    setConditions,
    setSizes,
    setDamageTypes,
    setBrands
  ]);

  const handlePairRfid = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.pairTireRfidTag(pairingForm, companyId);
      setSuccessMessage('Microchip RFID emparejado exitosamente al neumático.');
      setShowPairingModal(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar emparejamiento RFID');
    }
  };

  const handleRecordScan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.recordTireRfidGateScan(scanForm, companyId);
      setSuccessMessage('Lectura de arco RFID registrada en tiempo real.');
      setShowScanModal(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar lectura de arco RFID');
    }
  };

  const handleRegisterDismount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerTireDismountRecord(dismountForm, companyId);
      setSuccessMessage('Desmontaje y dictamen de destino procesados exitosamente.');
      setShowDismountModal(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar desmontaje');
    }
  };

  const handlePerformAxleWear = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.performTireAxleWearAnalysis(axleWearForm, companyId);
      setSuccessMessage(`Análisis de eje completado. Diagnóstico: ${res.mechanicalDiagnostic}`);
      setShowAxleWearModal(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al realizar análisis de eje');
    }
  };

  const handleEvaluateCasing = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.evaluateTireCasing(casingForm, companyId);
      setSuccessMessage(`Evaluación técnica de casco concluida: ${res.evaluationVerdict}`);
      setShowCasingModal(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al evaluar casco');
    }
  };

  return {
    loadData,
    handlePairRfid,
    handleRecordScan,
    handleRegisterDismount,
    handlePerformAxleWear,
    handleEvaluateCasing
  };
}
