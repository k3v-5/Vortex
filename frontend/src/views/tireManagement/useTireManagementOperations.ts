import React from 'react';
import { api } from '../../api/client';
import { TireManagementState } from './useTireManagementState';

export const useTireManagementOperations = (state: TireManagementState) => {
  const {
    setLoading,
    setErrorMsg,
    setSuccessMsg,
    setSummary,
    setTires,
    setInspections,
    setRetreadOrders,
    setTpmsTelemetry,
    statusFilter,
    axleFilter,
    setShowCreateTireModal,
    setShowDismountModal,
    setSelectedTire,
    setShowInspectionModal,
    setShowCreateRetreadModal,
    setShowReceiveRetreadModal,
    setSelectedRetreadOrder,
    newTireForm,
    mountForm,
    dismountForm,
    selectedTire,
    inspectionForm,
    retreadForm,
    receiveForm,
    selectedRetreadOrder,
    tpmsSimForm,
  } = state;

  const showNotification = (msg: string, isError = false) => {
    if (isError) {
      setErrorMsg(msg);
      setSuccessMsg(null);
    } else {
      setSuccessMsg(msg);
      setErrorMsg(null);
      setTimeout(() => setSuccessMsg(null), 4000);
    }
  };

  const loadAllData = async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [sumRes, tiresRes, inspRes, retreadsRes, tpmsRes] = await Promise.all([
        api.getTireManagementSummary(),
        api.getTires(statusFilter || undefined, axleFilter || undefined),
        api.getTireInspections(),
        api.getTireRetreadOrders(),
        api.getTpmsTelemetry(),
      ]);

      if (sumRes) setSummary(sumRes);
      setTires(tiresRes);
      setInspections(inspRes);
      setRetreadOrders(retreadsRes);
      setTpmsTelemetry(tpmsRes);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar datos del módulo de llantas.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTire(newTireForm);
      showNotification(`Neumático ${newTireForm.tireCode} registrado exitosamente en inventario.`);
      setShowCreateTireModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification(err.message || 'Error al registrar neumático.', true);
    }
  };

  const handleMountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.mountTire(mountForm);
      showNotification(`Neumático montado exitosamente en unidad ${mountForm.unitEconomicNumber} posición ${mountForm.positionCode}.`);
      loadAllData();
    } catch (err: any) {
      showNotification(err.message || 'Error al montar neumático (verifique políticas de empresa).', true);
    }
  };

  const handleDismountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTire) return;
    try {
      await api.dismountTire(selectedTire.id, dismountForm);
      showNotification(`Neumático ${selectedTire.tireCode} desmontado y enviado a almacén/evaluación.`);
      setShowDismountModal(false);
      setSelectedTire(null);
      loadAllData();
    } catch (err: any) {
      showNotification(err.message || 'Error al desmontar neumático.', true);
    }
  };

  const handleRecordInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.recordTireInspection(inspectionForm);
      showNotification(`Inspección de milimetraje registrada correctamente.`);
      setShowInspectionModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification(err.message || 'Error al registrar inspección.', true);
    }
  };

  const handleCreateRetread = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTireRetreadOrder(retreadForm);
      showNotification(`Orden de renovado generada y casco enviado a planta.`);
      setShowCreateRetreadModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification(err.message || 'Error al crear orden de renovado.', true);
    }
  };

  const handleReceiveRetread = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRetreadOrder) return;
    try {
      await api.receiveTireRetreadOrder(selectedRetreadOrder.id, receiveForm);
      showNotification(`Recepción de orden ${selectedRetreadOrder.retreadFolio} procesada exitosamente.`);
      setShowReceiveRetreadModal(false);
      setSelectedRetreadOrder(null);
      loadAllData();
    } catch (err: any) {
      showNotification(err.message || 'Error al procesar recepción de renovado.', true);
    }
  };

  const handleSimulateTpms = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.ingestTpmsTelemetry(tpmsSimForm);
      if (res.requiresDispatchLockout) {
        showNotification(`⚠️ ALERTA CRÍTICA TPMS: Sensor ${res.sensorMacAddress} reportó ${res.alertStatus}. Se activó BLOQUEO DE DESPACHO para la unidad.`, true);
      } else {
        showNotification(`Lectura de sensor ${res.sensorMacAddress} recibida. Estado: ${res.alertStatus}.`);
      }
      loadAllData();
    } catch (err: any) {
      showNotification(err.message || 'Error al procesar telemetría TPMS.', true);
    }
  };

  return {
    showNotification,
    loadAllData,
    handleCreateTire,
    handleMountTire,
    handleDismountTire,
    handleRecordInspection,
    handleCreateRetread,
    handleReceiveRetread,
    handleSimulateTpms,
  };
};
