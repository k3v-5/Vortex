import React, { useMemo, useCallback } from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import type { FleetTeamCrewState } from './useFleetTeamCrewState';

export const useFleetTeamCrewOperations = (state: FleetTeamCrewState, companyId?: number) => {
  const activeCompanyId = companyId ?? getActiveCompanyId();

  const loadData = useCallback(async () => {
    state.setLoading(true);
    try {
      const [sumRes, teamsRes, statRes, transRes, grpRes, catRes, forRes, shfRes] = await Promise.all([
        api.fleetTeams.getSummary(activeCompanyId),
        api.fleetTeams.getTeams(activeCompanyId),
        api.fleetTeams.getStatuses(activeCompanyId),
        api.fleetTeams.getTransitions(undefined, activeCompanyId),
        api.fleetTeams.getGroups(activeCompanyId),
        api.fleetTeams.getCategories(activeCompanyId),
        api.fleetTeams.getForeignUnits(activeCompanyId),
        api.fleetTeams.getShifts(undefined, activeCompanyId),
      ]);

      if (sumRes) state.setSummary(sumRes);
      if (teamsRes) state.setTeams(teamsRes);
      if (statRes) state.setStatuses(statRes);
      if (transRes) state.setTransitions(transRes);
      if (grpRes) state.setGroups(grpRes);
      if (catRes) state.setCategories(catRes);
      if (forRes) state.setForeignUnits(forRes);
      if (shfRes) state.setShifts(shfRes);
    } catch (err: any) {
      state.setError(err?.message || 'Error cargando información de tripulaciones y unidades');
    } finally {
      state.setLoading(false);
    }
  }, [activeCompanyId, state]);

  const handleSaveTeam = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setActionLoading(true);
    try {
      const res = await api.fleetTeams.saveTeam(state.teamForm, activeCompanyId);
      if (res?.id) {
        state.setIsTeamModalOpen(false);
        await loadData();
      } else {
        state.setActionError('Error al guardar la tripulación Team');
      }
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al procesar la solicitud.');
    } finally {
      state.setActionLoading(false);
    }
  };

  const handleDeactivateTeam = async (id: number) => {
    if (!(await vortexConfirm('¿Confirma que desea desactivar esta tripulación Team?', { tone: 'danger' }))) return;
    state.setActionLoading(true);
    try {
      const res = await api.fleetTeams.deactivateTeam(id, 'Baja operativa solicitada');
      if (res?.success) {
        await loadData();
      } else {
        state.setActionError('Error al desactivar la tripulación');
      }
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al desactivar.');
    } finally {
      state.setActionLoading(false);
    }
  };

  const handleSaveShift = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setActionLoading(true);
    try {
      const res = await api.fleetTeams.registerShift(state.shiftForm, activeCompanyId);
      if (res?.id) {
        state.setIsShiftModalOpen(false);
        await loadData();
      } else {
        state.setActionError('Error al registrar el relevo de turno');
      }
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al procesar el relevo.');
    } finally {
      state.setActionLoading(false);
    }
  };

  const handleSaveReassign = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setActionLoading(true);
    try {
      const res = await api.fleetTeams.reassignUnitOrOperator(state.reassignForm, activeCompanyId);
      if (res?.success) {
        await loadData();
      } else {
        state.setActionError('Error al reasignar unidad u operador');
      }
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al procesar la reasignación.');
    } finally {
      state.setActionLoading(false);
    }
  };

  const handleSaveStatus = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setActionLoading(true);
    try {
      const res = await api.fleetTeams.saveStatus(state.statusForm, activeCompanyId);
      if (res?.id) {
        state.setIsStatusModalOpen(false);
        await loadData();
      } else {
        state.setActionError('Error al guardar estatus');
      }
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al guardar estatus.');
    } finally {
      state.setActionLoading(false);
    }
  };

  const handleSaveForeign = async (e: React.FormEvent) => {
    e.preventDefault();
    state.setActionLoading(true);
    try {
      const res = await api.fleetTeams.saveForeignUnit(state.foreignForm, activeCompanyId);
      if (res?.id) {
        state.setIsForeignModalOpen(false);
        await loadData();
      } else {
        state.setActionError('Error al guardar unidad extranjera');
      }
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al guardar unidad.');
    } finally {
      state.setActionLoading(false);
    }
  };

  const filteredTeams = useMemo(() => {
    return state.teams.filter((t) => {
      const matchStatus = state.teamStatusFilter === 'ALL' || t.status === state.teamStatusFilter;
      const term = state.teamSearch.toLowerCase().trim();
      const matchSearch =
        !term ||
        t.teamCode.toLowerCase().includes(term) ||
        t.name.toLowerCase().includes(term) ||
        t.tractorUnitEconomicNumber.toLowerCase().includes(term) ||
        t.primaryOperatorName.toLowerCase().includes(term) ||
        (t.secondaryOperatorName && t.secondaryOperatorName.toLowerCase().includes(term));
      return matchStatus && matchSearch;
    });
  }, [state.teams, state.teamStatusFilter, state.teamSearch]);

  return {
    activeCompanyId,
    loadData,
    handleSaveTeam,
    handleDeactivateTeam,
    handleSaveShift,
    handleSaveReassign,
    handleSaveStatus,
    handleSaveForeign,
    filteredTeams,
  };
};

export type FleetTeamCrewOperations = ReturnType<typeof useFleetTeamCrewOperations>;
