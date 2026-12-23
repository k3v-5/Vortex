import React from 'react';
import { api } from '../../api/client';
import { useDriverSettlementState } from './useDriverSettlementState';

interface UserInfo {
  fullName?: string;
  username?: string;
}

export const useDriverSettlementOperations = (
  state: ReturnType<typeof useDriverSettlementState>,
  user: UserInfo | null
) => {
  const {
    selectedCompanyId,
    setLoading,
    setError,
    setSuccessMessage,
    setSummary,
    setSettlements,
    selectedSettlement,
    setSelectedSettlement,
    setIsCreateModalOpen,
    setIsAddLegModalOpen,
    setIsAddPerceptionModalOpen,
    setIsAddDeductionModalOpen,
    setIsFuelModalOpen,
    setIsDisburseModalOpen,
    newSettlement,
    newRouteLeg,
    newPerception,
    newDeduction,
    fuelEval,
    bankReference,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setError(null);
    try {
      const [sumRes, settlementsRes] = await Promise.all([
        api.getDriverSettlementDashboardSummary(selectedCompanyId),
        api.getDriverTripSettlements(selectedCompanyId, 1, 50)
      ]);
      setSummary(sumRes);
      setSettlements(settlementsRes.items);
      if (settlementsRes.items.length > 0) {
        setSelectedSettlement(settlementsRes.items[0]);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al cargar datos del módulo de liquidaciones');
    } finally {
      setLoading(false);
    }
  };

  const handleSelectSettlement = async (id: number) => {
    try {
      const full = await api.getDriverTripSettlementById(id, selectedCompanyId);
      setSelectedSettlement(full);
    } catch (err: any) {
      setError(err?.message || 'Error al obtener detalle de liquidación');
    }
  };

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.createDriverTripSettlement(newSettlement, selectedCompanyId);
      setSuccessMessage(`Liquidación creada exitosamente con Folio: ${res.settlementFolio}`);
      setIsCreateModalOpen(false);
      await loadData();
      setSelectedSettlement(res);
    } catch (err: any) {
      setError(err?.message || 'Error al registrar liquidación');
    }
  };

  const handleAddRouteLeg = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    try {
      await api.addDriverRouteLegPayment(selectedSettlement.id, {
        ...newRouteLeg,
        driverTripSettlementId: selectedSettlement.id
      }, selectedCompanyId);
      setSuccessMessage('Tramo de ruta y destajo agregado correctamente.');
      setIsAddLegModalOpen(false);
      await handleSelectSettlement(selectedSettlement.id);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al agregar tramo');
    }
  };

  const handleAddPerception = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    try {
      await api.addDriverSettlementPerception(selectedSettlement.id, {
        ...newPerception,
        driverTripSettlementId: selectedSettlement.id
      }, selectedCompanyId);
      setSuccessMessage('Percepción agregada a la liquidación.');
      setIsAddPerceptionModalOpen(false);
      await handleSelectSettlement(selectedSettlement.id);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar percepción');
    }
  };

  const handleAddDeduction = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    try {
      await api.addDriverSettlementDeduction(selectedSettlement.id, {
        ...newDeduction,
        driverTripSettlementId: selectedSettlement.id
      }, selectedCompanyId);
      setSuccessMessage('Deducción registrada en la liquidación.');
      setIsAddDeductionModalOpen(false);
      await handleSelectSettlement(selectedSettlement.id);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar deducción');
    }
  };

  const handleCalculateFuel = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    try {
      const res = await api.calculateDriverFuelEconomy(selectedSettlement.id, {
        ...fuelEval,
        driverTripSettlementId: selectedSettlement.id
      }, selectedCompanyId);
      setSuccessMessage(`Rendimiento evaluado: ${res.averageFuelEconomyKmPerLiter.toFixed(2)} km/L. Bono/Penalización: $${res.fuelBonusOrPenaltyAmount.toFixed(2)} MXN.`);
      setIsFuelModalOpen(false);
      await handleSelectSettlement(selectedSettlement.id);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al evaluar rendimiento diésel');
    }
  };

  const handleAuthorize = async () => {
    if (!selectedSettlement) return;
    try {
      const res = await api.authorizeDriverTripSettlement(selectedSettlement.id, {
        isApproved: true,
        authorizedBy: user?.fullName || user?.username || ''
      }, selectedCompanyId);
      setSuccessMessage(`Liquidación ${res.settlementFolio} autorizada con éxito.`);
      await handleSelectSettlement(selectedSettlement.id);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al autorizar liquidación');
    }
  };

  const handleStampCfdi = async () => {
    if (!selectedSettlement) return;
    try {
      const res = await api.stampDriverSettlementFiscalCfdi(selectedSettlement.id, selectedCompanyId);
      setSuccessMessage(`CFDI Nómina 1.2 timbrado exitosamente. UUID: ${res.uuid}`);
      await handleSelectSettlement(selectedSettlement.id);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al timbrar comprobante fiscal');
    }
  };

  const handleDisburse = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedSettlement) return;
    try {
      const res = await api.disburseDriverTripSettlement(selectedSettlement.id, bankReference, selectedCompanyId);
      setSuccessMessage(`Dispersión bancaria registrada con referencia ${res.bankReference}.`);
      setIsDisburseModalOpen(false);
      await handleSelectSettlement(selectedSettlement.id);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al dispersar liquidación');
    }
  };

  return {
    loadData,
    handleSelectSettlement,
    handleCreateSettlement,
    handleAddRouteLeg,
    handleAddPerception,
    handleAddDeduction,
    handleCalculateFuel,
    handleAuthorize,
    handleStampCfdi,
    handleDisburse,
  };
};
