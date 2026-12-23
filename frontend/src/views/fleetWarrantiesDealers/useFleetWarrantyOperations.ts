import React, { useCallback } from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import {
  type FleetWarrantyState,
  initialPolicyForm,
  initialClaimForm,
  initialDealerForm,
  initialAgreementForm,
  initialRecoveredPartForm,
  initialVinForm,
} from './useFleetWarrantyState';

export const useFleetWarrantyOperations = (state: FleetWarrantyState, companyId?: number) => {
  const activeCompanyId = companyId ?? getActiveCompanyId();

  const loadData = useCallback(async () => {
    try {
      state.setError(null);
      state.setLoading(true);
      const [kpiRes, polRes, clmRes, dlrRes, agrRes, recRes, vinRes] = await Promise.all([
        api.fleetWarranties.getKpis(activeCompanyId),
        api.fleetWarranties.getPolicies(activeCompanyId, state.policyFilter),
        api.fleetWarranties.getClaims(activeCompanyId, state.claimFilter),
        api.fleetWarranties.getDealers(activeCompanyId, state.dealerFilter),
        api.fleetWarranties.getAgreements(activeCompanyId, state.agreementFilter),
        api.fleetWarranties.getRecoveredParts(activeCompanyId, state.recoveredPartFilter),
        api.fleetWarranties.getVinAssignments(activeCompanyId, state.vinFilter),
      ]);
      state.setKpis(kpiRes);
      state.setPolicies(polRes);
      state.setClaims(clmRes);
      state.setDealers(dlrRes);
      state.setAgreements(agrRes);
      state.setRecoveredParts(recRes);
      state.setVinAssignments(vinRes);
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error cargando garantías');
    } finally {
      state.setLoading(false);
    }
  }, [
    activeCompanyId,
    state.policyFilter,
    state.claimFilter,
    state.dealerFilter,
    state.agreementFilter,
    state.recoveredPartFilter,
    state.vinFilter,
  ]);

  const handleCreatePolicy = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.createPolicy({ ...state.policyForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowPolicyModal(false);
      state.setPolicyForm({ ...initialPolicyForm, companyId: activeCompanyId });
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error creando póliza');
    }
  };

  const handleCreateClaim = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.createClaim({ ...state.claimForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowClaimModal(false);
      state.setClaimForm({ ...initialClaimForm, companyId: activeCompanyId });
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error creando reclamo');
    }
  };

  const handleSettleClaim = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.settleClaim({ ...state.settleForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowSettleModal(false);
      state.setSelectedClaimForSettle(null);
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error dictaminando reclamo');
    }
  };

  const handleCreateDealer = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.createDealer({ ...state.dealerForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowDealerModal(false);
      state.setDealerForm({ ...initialDealerForm, companyId: activeCompanyId });
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error registrando distribuidor');
    }
  };

  const handleCreateAgreement = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.createAgreement({ ...state.agreementForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowAgreementModal(false);
      state.setAgreementForm({ ...initialAgreementForm, companyId: activeCompanyId });
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error creando acuerdo SLA');
    }
  };

  const handleCreateRecoveredPart = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.createRecoveredPart({ ...state.recoveredPartForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowRecoveredPartModal(false);
      state.setRecoveredPartForm({ ...initialRecoveredPartForm, companyId: activeCompanyId });
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error registrando refacción recuperada');
    }
  };

  const handleInspectPart = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.inspectRecoveredPart({ ...state.inspectForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowInspectModal(false);
      state.setSelectedPartForInspect(null);
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error dictaminando inspección');
    }
  };

  const handleCreateVinAssignment = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setError(null);
    try {
      await api.fleetWarranties.createVinAssignment({ ...state.vinForm, companyId: activeCompanyId }, activeCompanyId);
      state.setShowVinModal(false);
      state.setVinForm({ ...initialVinForm, companyId: activeCompanyId });
      await loadData();
    } catch (err) {
      state.setError(err instanceof Error ? err.message : 'Error asignando VIN');
    }
  };

  return {
    activeCompanyId,
    loadData,
    handleCreatePolicy,
    handleCreateClaim,
    handleSettleClaim,
    handleCreateDealer,
    handleCreateAgreement,
    handleCreateRecoveredPart,
    handleInspectPart,
    handleCreateVinAssignment,
  };
};

export type FleetWarrantyOperations = ReturnType<typeof useFleetWarrantyOperations>;
