import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CommercialAgreementDto,
  RouteRateItemDto,
  CommercialPricingDashboardSummaryDto,
} from '../../types/modular-engine';

export function useCommercialAgreementsData(initialCompanyId?: number) {
  const { user } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<CommercialPricingDashboardSummaryDto | null>(null);
  const [agreements, setAgreements] = useState<CommercialAgreementDto[]>([]);
  const [routes, setRoutes] = useState<RouteRateItemDto[]>([]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setErrorMsg(null);

      const [agreementsData, routesData, summaryData] = await Promise.all([
        api.getCommercialAgreements(selectedCompanyId),
        api.getRouteRates({ companyId: selectedCompanyId }),
        api.getCommercialPricingDashboardSummary(selectedCompanyId),
      ]);

      setAgreements(agreementsData || []);
      setRoutes(routesData || []);
      setSummary(summaryData || null);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar datos del tarifario comercial.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    summary,
    agreements,
    routes,
    loadData,
  };
}
