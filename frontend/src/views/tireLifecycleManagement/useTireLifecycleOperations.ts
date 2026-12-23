import React from 'react';
import { api } from '../../api/client';
import { useTireLifecycleState } from './useTireLifecycleState';

export function useTireLifecycleOperations(
  state: ReturnType<typeof useTireLifecycleState>
) {
  const {
    setLoading,
    setFeedbackMessage,
    setDashboard,
    setSpecifications,
    setAxlePositions,
    setModelDesigns,
    setDamageDiagnoses,
    setRoadsideServices,
    setRetreadBatches,
    setShowSpecModal,
    setShowMountModal,
    setShowDismountModal,
    setShowDamageModal,
    setShowRoadsideModal,
    setShowRetreadModal,
    specForm,
    setSpecForm,
    mountForm,
    dismountForm,
    damageForm,
    roadsideForm,
    retreadForm,
  } = state;

  const loadAllData = async () => {
    setLoading(true);
    try {
      const [dash, specs, pos, models, diag, roadside, batches] = await Promise.all([
        api.tireLifecycleTelemetry.getDashboardSummary(),
        api.tireLifecycleTelemetry.getSpecifications(),
        api.tireLifecycleTelemetry.getAxlePositions(),
        api.tireLifecycleTelemetry.getModelDesigns(),
        api.tireLifecycleTelemetry.getDamageDiagnoses(),
        api.tireLifecycleTelemetry.getRoadsideServices(),
        api.tireLifecycleTelemetry.getRetreadBatches(),
      ]);

      if (dash) setDashboard(dash);
      setSpecifications(specs || []);
      setAxlePositions(pos || []);
      setModelDesigns(models || []);
      setDamageDiagnoses(diag || []);
      setRoadsideServices(roadside || []);
      setRetreadBatches(batches || []);
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error desconocido al cargar datos';
      setFeedbackMessage({ type: 'error', text: `Error al cargar telemetría de neumáticos: ${errorMsg}` });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSpecification = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const created = await api.tireLifecycleTelemetry.createSpecification(specForm);
      setFeedbackMessage({
        type: 'success',
        text: `Ficha técnica de neumático '${created.tireCode}' registrada exitosamente.`,
      });
      setShowSpecModal(false);
      setSpecForm({
        tireCode: '',
        serialNumber: '',
        dotCode: '',
        modelDesignId: 0,
        brand: '',
        model: '',
        size: '',
        rimType: '',
        purchaseCost: 0,
        conditionStatus: '',
        initialTreadDepthMm: 0,
      });
      await loadAllData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error de validación';
      setFeedbackMessage({ type: 'error', text: `No se pudo registrar la ficha técnica: ${errorMsg}` });
    } finally {
      setLoading(false);
    }
  };

  const handleMountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const updated = await api.tireLifecycleTelemetry.mountTire(mountForm);
      setFeedbackMessage({
        type: 'success',
        text: `Neumático '${updated.tireCode}' montado exitosamente en unidad ${mountForm.unitPlate} (${mountForm.positionCode}).`,
      });
      setShowMountModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Fallo en validación de montaje';
      setFeedbackMessage({ type: 'error', text: `Validación de política de enllantamiento rechazada: ${errorMsg}` });
    } finally {
      setLoading(false);
    }
  };

  const handleDismountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const updated = await api.tireLifecycleTelemetry.dismountTire(dismountForm);
      setFeedbackMessage({
        type: 'success',
        text: `Neumático '${updated.tireCode}' desmontado exitosamente. CPK calculado: $${updated.costPerKm.toFixed(4)}/km.`,
      });
      setShowDismountModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Fallo al desmontar';
      setFeedbackMessage({ type: 'error', text: `No se pudo desmontar el neumático: ${errorMsg}` });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateDamageDiagnosis = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const created = await api.tireLifecycleTelemetry.createDamageDiagnosis(damageForm);
      setFeedbackMessage({
        type: 'success',
        text: `Dictamen de daño ${created.diagnosisFolio} emitido. Veredicto: ${created.technicalVerdict}.`,
      });
      setShowDamageModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error en dictamen';
      setFeedbackMessage({ type: 'error', text: `Error al emitir dictamen técnico: ${errorMsg}` });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateRoadsideService = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const created = await api.tireLifecycleTelemetry.createRoadsideService(roadsideForm);
      setFeedbackMessage({
        type: 'success',
        text: `Servicio de talacha en carretera ${created.serviceFolio} registrado correctamente ($${created.serviceCost} MXN).`,
      });
      setShowRoadsideModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error en talacha';
      setFeedbackMessage({ type: 'error', text: `Error al registrar auxilio vial: ${errorMsg}` });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateRetreadBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const created = await api.tireLifecycleTelemetry.createRetreadBatch(retreadForm);
      setFeedbackMessage({
        type: 'success',
        text: `Lote de renovado ${created.batchFolio} generado para el neumático ${created.tireCode}.`,
      });
      setShowRetreadModal(false);
      await loadAllData();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error en renovado';
      setFeedbackMessage({ type: 'error', text: `Error al registrar casco para renovado: ${errorMsg}` });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadAllData,
    handleCreateSpecification,
    handleMountTire,
    handleDismountTire,
    handleCreateDamageDiagnosis,
    handleCreateRoadsideService,
    handleCreateRetreadBatch,
  };
}
