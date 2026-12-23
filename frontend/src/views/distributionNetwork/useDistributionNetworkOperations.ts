import React from 'react';
import { api as apiClient } from '../../api/client';
import {
  DistributionNetworkState,
  initialCenterForm,
} from './useDistributionNetworkState';

export function useDistributionNetworkOperations(state: DistributionNetworkState) {
  const {
    setLoading,
    setError,
    setSummary,
    setCenters,
    selectedCenterId,
    setSelectedCenterId,
    setCenterDetail,
    setLoadingDetail,
    setShowDetailModal,
    centerForm,
    setCenterForm,
    setShowCenterModal,
    addressForm,
    setShowAddressModal,
    scheduleForm,
    setShowScheduleModal,
    clientForm,
    setShowClientModal,
    slaForm,
    setShowSlaModal,
    userForm,
    setShowUserModal,
    proximityRequest,
    setProximityResult,
    setValidatingProximity,
  } = state;

  const loadData = async () => {
    try {
      setError(null);
      setLoading(true);
      const [sumRes, centersRes] = await Promise.all([
        apiClient.distributionNetwork.getSummary(),
        apiClient.distributionNetwork.getCenters(),
      ]);
      setSummary(sumRes);
      setCenters(centersRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando red de distribución');
    } finally {
      setLoading(false);
    }
  };

  const handleOpenDetail = async (centerId: number) => {
    try {
      setError(null);
      setSelectedCenterId(centerId);
      setLoadingDetail(true);
      setShowDetailModal(true);
      const detail = await apiClient.distributionNetwork.getCenterDetail(centerId);
      setCenterDetail(detail);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando detalle del centro');
    } finally {
      setLoadingDetail(false);
    }
  };

  const handleSaveCenter = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      if (selectedCenterId && selectedCenterId > 0) {
        await apiClient.distributionNetwork.updateCenter(selectedCenterId, centerForm);
      } else {
        await apiClient.distributionNetwork.createCenter(centerForm);
      }
      setShowCenterModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error guardando centro');
    }
  };

  const handleSaveAddress = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCenterId) return;
    try {
      setError(null);
      await apiClient.distributionNetwork.configureAddress(selectedCenterId, addressForm);
      setShowAddressModal(false);
      await handleOpenDetail(selectedCenterId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error configurando dirección');
    }
  };

  const handleSaveSchedule = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCenterId) return;
    try {
      setError(null);
      await apiClient.distributionNetwork.configureOperatingSchedule(selectedCenterId, scheduleForm);
      setShowScheduleModal(false);
      await handleOpenDetail(selectedCenterId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error guardando horario');
    }
  };

  const handleSaveClient = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCenterId) return;
    try {
      setError(null);
      await apiClient.distributionNetwork.assignClient(selectedCenterId, clientForm);
      setShowClientModal(false);
      await handleOpenDetail(selectedCenterId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error asignando cliente');
    }
  };

  const handleSaveSla = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCenterId) return;
    try {
      setError(null);
      await apiClient.distributionNetwork.configureSla(selectedCenterId, slaForm);
      setShowSlaModal(false);
      await handleOpenDetail(selectedCenterId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error configurando acuerdo SLA');
    }
  };

  const handleSaveUser = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedCenterId) return;
    try {
      setError(null);
      await apiClient.distributionNetwork.registerPortalUser(selectedCenterId, userForm);
      setShowUserModal(false);
      await handleOpenDetail(selectedCenterId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error registrando usuario de portal');
    }
  };

  const handleValidateProximity = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      setValidatingProximity(true);
      const res = await apiClient.distributionNetwork.validateProximity(proximityRequest);
      setProximityResult(res);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error validando proximidad');
    } finally {
      setValidatingProximity(false);
    }
  };

  const handleOpenNewCenterModal = () => {
    setSelectedCenterId(null);
    setCenterForm(initialCenterForm);
    setShowCenterModal(true);
  };

  return {
    loadData,
    handleOpenDetail,
    handleSaveCenter,
    handleSaveAddress,
    handleSaveSchedule,
    handleSaveClient,
    handleSaveSla,
    handleSaveUser,
    handleValidateProximity,
    handleOpenNewCenterModal,
  };
}
