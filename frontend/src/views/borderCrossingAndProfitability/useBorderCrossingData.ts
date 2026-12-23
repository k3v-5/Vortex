import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  BorderCrossingTransferItem,
  ProfitabilityExecutiveSummary,
  BorderCrossingStatusMessage
} from './types';

export const useBorderCrossingData = (selectedCompanyId: number) => {
  const [loading, setLoading] = useState(false);
  const [transfers, setTransfers] = useState<BorderCrossingTransferItem[]>([]);
  const [profitabilitySummary, setProfitabilitySummary] = useState<ProfitabilityExecutiveSummary | null>(null);
  const [statusFilter, setStatusFilter] = useState<string>('ALL');
  const [statusMessage, setStatusMessage] = useState<BorderCrossingStatusMessage | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [transfersData, summaryData] = await Promise.all([
        api.getBorderCrossingTransfers({
          companyId: selectedCompanyId,
          status: statusFilter === 'ALL' ? undefined : statusFilter
        }),
        api.getProfitabilityExecutiveSummary(selectedCompanyId)
      ]);

      setTransfers(transfersData);
      setProfitabilitySummary(summaryData);
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al sincronizar cruces transfer y rentabilidad.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, statusFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const dryRunTransfers = transfers.filter(t => t.isDryRun);

  return {
    loading,
    setLoading,
    transfers,
    profitabilitySummary,
    statusFilter,
    setStatusFilter,
    statusMessage,
    setStatusMessage,
    loadData,
    dryRunTransfers,
  };
};
