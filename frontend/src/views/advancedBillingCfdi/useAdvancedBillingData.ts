import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  BillingInvoiceMasterDto,
  BillingOrderLinkDto,
  BillingConceptGroupDto,
  BillingClientFrequencyConfigDto,
  BillingCancellationRecordDto,
  BillingVaultDocumentDto,
  AdvancedBillingSummaryKpisDto,
} from '../../types/modular-engine';
import type { AdvancedBillingCfdiTabId } from './types';

export const useAdvancedBillingData = (initialCompanyId?: number) => {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: c.id,
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: selectedCompanyId, label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [kpis, setKpis] = useState<AdvancedBillingSummaryKpisDto | null>(null);
  const [invoices, setInvoices] = useState<BillingInvoiceMasterDto[]>([]);
  const [pendingOrders, setPendingOrders] = useState<BillingOrderLinkDto[]>([]);
  const [vaultDocs, setVaultDocs] = useState<BillingVaultDocumentDto[]>([]);
  const [cancellations, setCancellations] = useState<BillingCancellationRecordDto[]>([]);
  const [conceptGroups, setConceptGroups] = useState<BillingConceptGroupDto[]>([]);
  const [clientFrequencies, setClientFrequencies] = useState<BillingClientFrequencyConfigDto[]>([]);

  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [activeTab, setActiveTab] = useState<AdvancedBillingCfdiTabId>('invoices');
  const [searchFilter, setSearchFilter] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');

  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const [kpisRes, invRes, ordersRes, vaultRes, cancelRes, groupsRes, freqRes] = await Promise.all([
        api.advancedBilling.getKpis(),
        api.advancedBilling.getInvoices(),
        api.advancedBilling.getPendingOrders(),
        api.advancedBilling.getVaultDocuments(),
        api.advancedBilling.getCancellations(),
        api.advancedBilling.getConceptGroups(),
        api.advancedBilling.getClientFrequencies(),
      ]);

      if (kpisRes) setKpis(kpisRes);
      setInvoices(invRes || []);
      setPendingOrders(ordersRes || []);
      setVaultDocs(vaultRes || []);
      setCancellations(cancelRes || []);
      setConceptGroups(groupsRes || []);
      setClientFrequencies(freqRes || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar módulo de Facturación CFDI 4.0';
      setError(msg);
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData, selectedCompanyId]);

  const filteredInvoices = useMemo(() => {
    return invoices.filter((inv) => {
      const matchesSearch =
        searchFilter === '' ||
        inv.folio.toLowerCase().includes(searchFilter.toLowerCase()) ||
        inv.clientBusinessName.toLowerCase().includes(searchFilter.toLowerCase()) ||
        inv.clientRfc.toLowerCase().includes(searchFilter.toLowerCase()) ||
        inv.fiscalUuid.toLowerCase().includes(searchFilter.toLowerCase());

      const matchesStatus =
        statusFilter === 'TODOS' || inv.status.toUpperCase() === statusFilter.toUpperCase();

      return matchesSearch && matchesStatus;
    });
  }, [invoices, searchFilter, statusFilter]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    handleCompanyChange,
    isPlatformOwner,
    companyOptions,
    kpis,
    invoices,
    pendingOrders,
    vaultDocs,
    cancellations,
    conceptGroups,
    clientFrequencies,
    isLoading,
    activeTab,
    setActiveTab,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    filteredInvoices,
    error,
    setError,
    loadData,
  };
};
