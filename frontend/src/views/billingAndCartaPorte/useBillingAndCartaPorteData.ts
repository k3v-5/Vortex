import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type { InvoiceSummary } from '../../types/modular-engine';
import type { BillingStatusFilter } from './types';

export const useBillingAndCartaPorteData = (propCompanyId?: number) => {
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [invoices, setInvoices] = useState<InvoiceSummary[]>([]);
  const [loading, setLoading] = useState(false);
  const [statusFilter, setStatusFilter] = useState<BillingStatusFilter>('TODAS');
  const [searchTerm, setSearchTerm] = useState('');
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const loadInvoices = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const filter = statusFilter === 'TODAS' ? undefined : statusFilter === 'CON_CP' ? undefined : statusFilter;
      const res = await api.getInvoices({
        status: filter,
        search: searchTerm || undefined,
        pageSize: 50,
      });
      let items = res.items || [];
      if (statusFilter === 'CON_CP') {
        items = items.filter((i) => i.hasCartaPorte);
      }
      setInvoices(items);
    } catch (err: unknown) {
      setErrorMsg((err as Error)?.message || 'Error al cargar comprobantes fiscales.');
    } finally {
      setLoading(false);
    }
  }, [statusFilter, searchTerm]);

  useEffect(() => {
    loadInvoices();
  }, [selectedCompanyId, statusFilter, loadInvoices]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    isPlatformOwner,
    companyOptions,
    invoices,
    loading,
    statusFilter,
    setStatusFilter,
    searchTerm,
    setSearchTerm,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    loadInvoices,
  };
};
