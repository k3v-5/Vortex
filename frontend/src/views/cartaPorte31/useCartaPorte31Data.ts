import { useState, useEffect } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CartaPorte31ComprobanteDto,
  CartaPorteCancellationLogDto,
  CartaPorteSummaryDto,
  CartaPorteActiveTab,
  CartaPorteMessage,
} from './cartaPorte31Types';

export function useCartaPorte31Data(initialCompanyId?: number) {
  const { user } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );
  const activeCompanyId = selectedCompanyId;

  const [activeTab, setActiveTab] = useState<CartaPorteActiveTab>('comprobantes');
  const [loading, setLoading] = useState<boolean>(false);
  const [message, setMessage] = useState<CartaPorteMessage | null>(null);

  const [summary, setSummary] = useState<CartaPorteSummaryDto | null>(null);
  const [comprobantes, setComprobantes] = useState<CartaPorte31ComprobanteDto[]>([]);
  const [selectedComprobante, setSelectedComprobante] = useState<CartaPorte31ComprobanteDto | null>(null);
  const [cancellationLogs, setCancellationLogs] = useState<CartaPorteCancellationLogDto[]>([]);

  const [filterText, setFilterText] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('Todos');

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

  const loadData = async () => {
    setLoading(true);
    try {
      const [sum, comps, logs] = await Promise.all([
        api.getCartaPorte31Summary(activeCompanyId),
        api.getCartaPorte31Comprobantes(activeCompanyId, filterText, statusFilter),
        api.getCartaPorte31CancellationLogs(activeCompanyId),
      ]);
      setSummary(sum);
      setComprobantes(comps);
      setCancellationLogs(logs);

      if (selectedComprobante) {
        const refreshed = comps.find((c) => c.id === selectedComprobante.id);
        if (refreshed) setSelectedComprobante(refreshed);
      } else if (comps.length > 0) {
        setSelectedComprobante(comps[0]);
      }
    } catch (err: any) {
      setMessage({ text: `Error al cargar datos: ${err.message || err}`, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [activeCompanyId, statusFilter]);

  const handleSearch = (e?: React.FormEvent) => {
    e?.preventDefault?.();
    loadData();
  };

  return {
    activeCompanyId,
    selectedCompanyId,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    message,
    setMessage,
    summary,
    comprobantes,
    selectedComprobante,
    setSelectedComprobante,
    cancellationLogs,
    filterText,
    setFilterText,
    statusFilter,
    setStatusFilter,
    loadData,
    handleSearch,
  };
}
