import React from 'react';
import { api } from '../../api/client';
import { TripSettlementAndFuelState } from './useTripSettlementAndFuelState';

export const useTripSettlementAndFuelOperations = (
  companyId: number,
  state: TripSettlementAndFuelState
) => {
  const {
    setLoading,
    setErrorMsg,
    setSuccessMsg,
    setSettlements,
    setFuelLoads,
    setSelectedSettlement,
    setShowDetailModal,
    newSettlement,
    setShowCreateSettlementModal,
    activeSettlementId,
    newExpense,
    setShowAddExpenseModal,
    selectedSettlement,
    newAdvance,
    setShowAddAdvanceModal,
    authPayload,
    setShowAuthorizeModal,
    payBankRef,
    setShowPayModal,
    auditFuelPrice,
    setAuditResult,
    setShowAuditModal,
    newFuelLoad,
    setShowCreateFuelModal,
    setSelectedFuelDetail,
    setShowFuelDetailModal,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [sData, fData] = await Promise.all([
        api.getTripSettlements({ companyId }),
        api.getFuelLoads({ companyId }),
      ]);
      setSettlements(sData);
      setFuelLoads(fData);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to load trip settlements';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleViewDetail = async (id: number) => {
    try {
      setLoading(true);
      const detail = await api.getTripSettlementById(id);
      setSelectedSettlement(detail);
      setShowDetailModal(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to retrieve settlement details';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      const created = await api.createTripSettlement({ ...newSettlement, companyId });
      setSuccessMsg(`Settlement ${created.folio} created successfully.`);
      setShowCreateSettlementModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to create trip settlement';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAddExpense = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!activeSettlementId) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      const updated = await api.addSettlementExpense(activeSettlementId, newExpense);
      setSuccessMsg(`Route expense registered (${newExpense.expenseType}: $${newExpense.amount}).`);
      setShowAddExpenseModal(false);
      if (selectedSettlement?.id === activeSettlementId) setSelectedSettlement(updated);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to register expense';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAddAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!activeSettlementId) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      const updated = await api.addSettlementAdvance(activeSettlementId, newAdvance);
      setSuccessMsg(`Advance of $${newAdvance.amount} successfully authorized.`);
      setShowAddAdvanceModal(false);
      if (selectedSettlement?.id === activeSettlementId) setSelectedSettlement(updated);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to register advance (verify policy limit)';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorize = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!activeSettlementId) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      const updated = await api.authorizeSettlement(activeSettlementId, authPayload);
      setSuccessMsg(`Settlement ${updated.folio} authorized for payment.`);
      setShowAuthorizeModal(false);
      if (selectedSettlement?.id === activeSettlementId) setSelectedSettlement(updated);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to authorize settlement';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handlePay = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!activeSettlementId) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      const updated = await api.paySettlement(activeSettlementId, payBankRef);
      setSuccessMsg(`Settlement ${updated.folio} paid successfully. Reference: ${payBankRef}.`);
      setShowPayModal(false);
      if (selectedSettlement?.id === activeSettlementId) setSelectedSettlement(updated);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to disburse payment';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleRunFuelAudit = async (id: number) => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const audit = await api.auditSettlementFuel(id, auditFuelPrice);
      setAuditResult(audit);
      setShowAuditModal(true);
      await loadData();
      if (selectedSettlement?.id === id) {
        const refreshed = await api.getTripSettlementById(id);
        setSelectedSettlement(refreshed);
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to execute fuel efficiency audit';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateFuelLoad = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setErrorMsg(null);
    try {
      const created = await api.createFuelLoad({ ...newFuelLoad, companyId });
      setSuccessMsg(`Diesel fuel load ${created.folio} recorded (${created.liters} L at ${created.stationName}).`);
      setShowCreateFuelModal(false);
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to record fuel load';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleViewFuelDetail = async (id: number) => {
    try {
      setLoading(true);
      const detail = await api.getFuelLoadById(id);
      setSelectedFuelDetail(detail);
      setShowFuelDetailModal(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to load fuel record';
      setErrorMsg(msg);
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleViewDetail,
    handleCreateSettlement,
    handleAddExpense,
    handleAddAdvance,
    handleAuthorize,
    handlePay,
    handleRunFuelAudit,
    handleCreateFuelLoad,
    handleViewFuelDetail,
  };
};
