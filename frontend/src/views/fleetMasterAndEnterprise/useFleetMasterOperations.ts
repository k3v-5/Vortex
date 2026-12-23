import React, { useCallback } from 'react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  FleetMasterState,
  createDefaultUnitPayload,
  createDefaultCompanyPayload,
} from './useFleetMasterState';

export function useFleetMasterOperations(
  state: FleetMasterState,
  selectedCompanyId: number
) {
  const { user, permissions } = useAuth();
  const canViewCompanies = Boolean(
    user?.isSuperAdmin ||
      permissions['Master.CompanyBrowser']?.canView ||
      permissions['Master.CompanyCatalog']?.canView
  );

  const loadData = useCallback(async () => {
    state.setLoading(true);
    state.setErrorMsg(null);
    try {
      const [unitsRes, alertsRes, companiesRes] = await Promise.allSettled([
        api.getFleetUnits({ companyId: selectedCompanyId }),
        api.getInsuranceAlerts(selectedCompanyId),
        canViewCompanies ? api.getEnterpriseCompanies() : Promise.resolve([]),
      ]);

      const errors: string[] = [];
      if (unitsRes.status === 'fulfilled') {
        state.setUnits(Array.isArray(unitsRes.value) ? unitsRes.value : []);
      } else {
        errors.push(unitsRes.reason instanceof Error ? unitsRes.reason.message : 'Error al cargar unidades.');
      }

      if (alertsRes.status === 'fulfilled') {
        state.setInsuranceAlerts(Array.isArray(alertsRes.value) ? alertsRes.value : []);
      } else {
        errors.push(alertsRes.reason instanceof Error ? alertsRes.reason.message : 'Error al cargar pólizas.');
      }

      if (companiesRes.status === 'fulfilled') {
        state.setCompanies(Array.isArray(companiesRes.value) ? companiesRes.value : []);
      } else if (canViewCompanies) {
        errors.push(companiesRes.reason instanceof Error ? companiesRes.reason.message : 'Error al cargar empresas.');
      } else {
        state.setCompanies([]);
      }

      if (errors.length > 0) {
        state.setErrorMsg(errors.join(' · '));
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar catálogos maestros de flota.';
      state.setErrorMsg(msg);
    } finally {
      state.setLoading(false);
    }
  }, [selectedCompanyId, canViewCompanies, state]);

  const handleViewUnitDetails = async (unitId: number) => {
    try {
      const details = await api.getFleetUnitById(unitId);
      state.setSelectedUnitDetails(details);
      state.setShowUnitDetailModal(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al obtener detalle de la unidad';
      state.setErrorMsg(msg);
    }
  };

  const handleValidateReadiness = async (unitId: number) => {
    try {
      const readiness = await api.validateUnitTripReadiness(unitId);
      state.setReadinessResult(readiness);
      state.setShowReadinessModal(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al validar aptitud de viaje';
      state.setErrorMsg(msg);
    }
  };

  const handleViewCompanyDetails = async (compId: number) => {
    try {
      const details = await api.getEnterpriseCompanyById(compId);
      state.setSelectedCompanyDetails(details);
      state.setShowCompanyDetailModal(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al obtener expediente de la empresa';
      state.setErrorMsg(msg);
    }
  };

  const handleValidateCompliance = async (compId: number) => {
    try {
      const compliance = await api.validateCompanyCompliance(compId);
      state.setComplianceResult(compliance);
      state.setShowComplianceModal(true);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al evaluar cumplimiento fiscal';
      state.setErrorMsg(msg);
    }
  };

  const handleCreateUnit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createFleetUnit({ ...state.newUnit, companyId: selectedCompanyId });
      state.setSuccessMsg(`Unidad ${state.newUnit.economicNumber} registrada exitosamente.`);
      state.setShowCreateUnitModal(false);
      state.setNewUnit(createDefaultUnitPayload(selectedCompanyId));
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar unidad';
      state.setErrorMsg(msg);
    }
  };

  const handleCreateCompany = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createEnterpriseCompany(state.newCompany);
      state.setSuccessMsg(`Empresa ${state.newCompany.businessName} registrada exitosamente.`);
      state.setShowCreateCompanyModal(false);
      state.setNewCompany(createDefaultCompanyPayload());
      await loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar empresa';
      state.setErrorMsg(msg);
    }
  };

  return {
    canViewCompanies,
    loadData,
    handleViewUnitDetails,
    handleValidateReadiness,
    handleViewCompanyDetails,
    handleValidateCompliance,
    handleCreateUnit,
    handleCreateCompany,
  };
}

export type FleetMasterOperations = ReturnType<typeof useFleetMasterOperations>;
