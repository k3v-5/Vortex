import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  BankAccountSummary,
  ProcurementPurchaseOrderDto,
  ProcurementVendorInvoiceDto,
  ProcurementPurchasePaymentDto,
  ProcurementVendorPriceListDto,
  ProcurementWarrantyProviderDto,
  ProcurementKpiSummaryDto,
  LookupItem,
} from '../../types/modular-engine';

export const useProcurementWorkflowData = (propCompanyId?: number) => {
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

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [bankAccounts, setBankAccounts] = useState<BankAccountSummary[]>([]);
  const [kpis, setKpis] = useState<ProcurementKpiSummaryDto>({
    totalPurchaseOrdersAmount: 0,
    pendingApprovalOrdersCount: 0,
    registeredInvoicesCount: 0,
    scheduledPaymentsTotalAmount: 0,
    activeWarrantyProvidersCount: 0,
    activePriceListsCount: 0,
  });

  const [orders, setOrders] = useState<ProcurementPurchaseOrderDto[]>([]);
  const [invoices, setInvoices] = useState<ProcurementVendorInvoiceDto[]>([]);
  const [payments, setPayments] = useState<ProcurementPurchasePaymentDto[]>([]);
  const [priceLists, setPriceLists] = useState<ProcurementVendorPriceListDto[]>([]);
  const [warrantyProviders, setWarrantyProviders] = useState<ProcurementWarrantyProviderDto[]>([]);
  const [searchTerm, setSearchTerm] = useState('');

  const [selectedBrowserKey, setSelectedBrowserKey] = useState('brw-autoriza-orden-compra');
  const [selectedLookupKey, setSelectedLookupKey] = useState('pick-fechas-orden-compra');
  const [pickedLookupItem, setPickedLookupItem] = useState<LookupItem | null>(null);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpiRes, ordersRes, invoicesRes, paymentsRes, priceListsRes, warrantyRes, bankAccountsRes] = await Promise.all([
        api.procurementWorkflow.getKpiSummary(selectedCompanyId),
        api.procurementWorkflow.getPurchaseOrders(undefined, undefined, selectedCompanyId),
        api.procurementWorkflow.getVendorInvoices(undefined, undefined, selectedCompanyId),
        api.procurementWorkflow.getPurchasePayments(undefined, selectedCompanyId),
        api.procurementWorkflow.getVendorPriceLists(undefined, selectedCompanyId),
        api.procurementWorkflow.getWarrantyProviders(selectedCompanyId),
        api.getBankAccounts(selectedCompanyId),
      ]);

      setKpis(kpiRes);
      setOrders(ordersRes);
      setInvoices(invoicesRes);
      setPayments(paymentsRes);
      setPriceLists(priceListsRes);
      setWarrantyProviders(warrantyRes);
      setBankAccounts(bankAccountsRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de compras.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredOrders = useMemo(() => {
    if (!searchTerm) return orders;
    const term = searchTerm.toLowerCase();
    return orders.filter(
      (o) =>
        o.orderFolio.toLowerCase().includes(term) ||
        o.vendorName.toLowerCase().includes(term) ||
        o.destinationName.toLowerCase().includes(term)
    );
  }, [orders, searchTerm]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    companyOptions,
    isPlatformOwner,
    loading,
    error,
    setError,
    kpis,
    orders,
    filteredOrders,
    invoices,
    payments,
    priceLists,
    warrantyProviders,
    bankAccounts,
    searchTerm,
    setSearchTerm,
    selectedBrowserKey,
    setSelectedBrowserKey,
    selectedLookupKey,
    setSelectedLookupKey,
    pickedLookupItem,
    setPickedLookupItem,
    loadData,
  };
};
