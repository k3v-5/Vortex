import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import {
  AccidentClaimRecordItem,
  SecurityEscortMissionItem,
  RemoteEngineCutProtocolItem,
  SecurityRiskDashboardSummary,
} from '../../types/modular-engine';

export function useSecurityRiskData(selectedCompanyId: number) {
  const [loading, setLoading] = useState(false);
  const [dashboardSummary, setDashboardSummary] = useState<SecurityRiskDashboardSummary | null>(null);
  const [claims, setClaims] = useState<AccidentClaimRecordItem[]>([]);
  const [escorts, setEscorts] = useState<SecurityEscortMissionItem[]>([]);
  const [engineCuts, setEngineCuts] = useState<RemoteEngineCutProtocolItem[]>([]);
  const [statusFilter, setStatusFilter] = useState<string>('ALL');
  const [statusMessage, setStatusMessage] = useState<{ text: string; type: 'success' | 'error' } | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [summaryData, claimsData, escortsData, cutsData] = await Promise.all([
        api.getSecurityDashboardSummary(selectedCompanyId),
        api.getAccidentClaims({ companyId: selectedCompanyId, status: statusFilter === 'ALL' ? undefined : statusFilter }),
        api.getSecurityEscorts({ companyId: selectedCompanyId, status: statusFilter === 'ALL' ? undefined : statusFilter }),
        api.getEngineCutProtocols(selectedCompanyId),
      ]);

      setDashboardSummary(summaryData);
      setClaims(claimsData);
      setEscorts(escortsData);
      setEngineCuts(cutsData);
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al sincronizar datos de seguridad patrimonial y siniestros.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, statusFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    setLoading,
    dashboardSummary,
    claims,
    escorts,
    engineCuts,
    statusFilter,
    setStatusFilter,
    statusMessage,
    setStatusMessage,
    loadData,
  };
}
