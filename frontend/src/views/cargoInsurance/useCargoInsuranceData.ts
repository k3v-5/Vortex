import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  VehicleCargoInsurancePolicyDto,
  AccidentSiniestroRecordDto,
  CargoDamageClaimRecordDto,
  InsuranceIndemnificationRecoveryDto,
  CargoInsuranceDashboardSummaryDto,
} from '../../types/modular-engine';

export const useCargoInsuranceData = (selectedCompanyId: number) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [dashboardSummary, setDashboardSummary] = useState<CargoInsuranceDashboardSummaryDto | null>(null);
  const [policies, setPolicies] = useState<VehicleCargoInsurancePolicyDto[]>([]);
  const [siniestros, setSiniestros] = useState<AccidentSiniestroRecordDto[]>([]);
  const [claims, setClaims] = useState<CargoDamageClaimRecordDto[]>([]);
  const [indemnifications, setIndemnifications] = useState<InsuranceIndemnificationRecoveryDto[]>([]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);

      const [dashRes, policiesRes, siniestrosRes, claimsRes, recoveriesRes] = await Promise.all([
        api.getCargoInsuranceDashboard(selectedCompanyId),
        api.getCargoInsurancePolicies({ companyId: selectedCompanyId, page: 1, pageSize: 50 }),
        api.getAccidentSiniestroRecords({ companyId: selectedCompanyId, page: 1, pageSize: 50 }),
        api.getCargoDamageClaims({ companyId: selectedCompanyId, page: 1, pageSize: 50 }),
        api.getInsuranceIndemnifications({ companyId: selectedCompanyId, page: 1, pageSize: 50 }),
      ]);

      if (dashRes) setDashboardSummary(dashRes);
      setPolicies(policiesRes?.items || []);
      setSiniestros(siniestrosRes?.items || []);
      setClaims(claimsRes?.items || []);
      setIndemnifications(recoveriesRes?.items || []);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar los registros de seguros y siniestros.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  return {
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    dashboardSummary,
    policies,
    siniestros,
    claims,
    indemnifications,
    loadData,
  };
};
