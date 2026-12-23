import { useState, useEffect, useMemo, useCallback } from 'react';
import { api } from '../../api/client';
import {
  EdiTransactionBatchDto,
  EdiTransactionErrorDto,
  FreightOrderPlanHeaderDto,
  FreightOrderAdditionalChargeRequestDto,
  FreightOrderDispatchAuditItemDto,
  AdvancedFreightOrdersKpiDto,
  CustomerFreightOrderDto
} from '../../types/modular-engine';

export function useAdvancedFreightOrderData() {
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);

  const [kpis, setKpis] = useState<AdvancedFreightOrdersKpiDto | null>(null);
  const [ediBatches, setEdiBatches] = useState<EdiTransactionBatchDto[]>([]);
  const [selectedBatchId, setSelectedBatchId] = useState<number | null>(null);
  const [ediErrors, setEdiErrors] = useState<EdiTransactionErrorDto[]>([]);
  const [loadPlans, setLoadPlans] = useState<FreightOrderPlanHeaderDto[]>([]);
  const [extraCharges, setExtraCharges] = useState<FreightOrderAdditionalChargeRequestDto[]>([]);
  const [auditItems, setAuditItems] = useState<FreightOrderDispatchAuditItemDto[]>([]);
  const [pendingDispatch, setPendingDispatch] = useState<CustomerFreightOrderDto[]>([]);

  const [searchQuery, setSearchQuery] = useState('');
  const [ediFilterType, setEdiFilterType] = useState<number | undefined>(undefined);
  const [chargeFilterStatus, setChargeFilterStatus] = useState<number | undefined>(undefined);

  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [kpisRes, batchesRes, plansRes, chargesRes, auditsRes, pendingRes] = await Promise.all([
        api.advancedFreightOrders.getKpis(),
        api.advancedFreightOrders.getEdiBatches(ediFilterType),
        api.advancedFreightOrders.getPlans(),
        api.advancedFreightOrders.getAdditionalCharges(chargeFilterStatus),
        api.advancedFreightOrders.getDispatchAudit(),
        api.getPendingDispatchFreightOrders()
      ]);

      setKpis(kpisRes);
      setEdiBatches(batchesRes);
      setLoadPlans(plansRes);
      setExtraCharges(chargesRes);
      setAuditItems(auditsRes);
      setPendingDispatch(pendingRes || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error cargando datos de pedidos de carga avanzados';
      setError(msg);
    } finally {
      setLoading(false);
      setRefreshing(false);
    }
  }, [ediFilterType, chargeFilterStatus]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleSelectBatch = useCallback(async (batchId: number) => {
    setSelectedBatchId(batchId);
    try {
      const errors = await api.advancedFreightOrders.getEdiErrors(batchId);
      setEdiErrors(errors);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar errores EDI';
      setError(msg);
    }
  }, []);

  const filteredEdiBatches = useMemo(() => {
    if (!searchQuery) return ediBatches;
    const q = searchQuery.toLowerCase();
    return ediBatches.filter(
      b =>
        b.batchFolio.toLowerCase().includes(q) ||
        b.tradingPartnerCode.toLowerCase().includes(q) ||
        b.tradingPartnerName.toLowerCase().includes(q) ||
        b.originalFileName.toLowerCase().includes(q)
    );
  }, [ediBatches, searchQuery]);

  const filteredLoadPlans = useMemo(() => {
    if (!searchQuery) return loadPlans;
    const q = searchQuery.toLowerCase();
    return loadPlans.filter(
      p =>
        p.planFolio.toLowerCase().includes(q) ||
        p.planName.toLowerCase().includes(q) ||
        p.commercialAccountName.toLowerCase().includes(q) ||
        p.originHubName.toLowerCase().includes(q) ||
        p.destinationHubName.toLowerCase().includes(q)
    );
  }, [loadPlans, searchQuery]);

  const filteredExtraCharges = useMemo(() => {
    if (!searchQuery) return extraCharges;
    const q = searchQuery.toLowerCase();
    return extraCharges.filter(
      c =>
        c.folio.toLowerCase().includes(q) ||
        c.freightOrderFolio.toLowerCase().includes(q) ||
        c.commercialAccountName.toLowerCase().includes(q) ||
        c.chargeConceptName.toLowerCase().includes(q)
    );
  }, [extraCharges, searchQuery]);

  const filteredAuditItems = useMemo(() => {
    if (!searchQuery) return auditItems;
    const q = searchQuery.toLowerCase();
    return auditItems.filter(
      a =>
        a.freightOrderFolio.toLowerCase().includes(q) ||
        a.commercialAccountName.toLowerCase().includes(q) ||
        a.dispatchTractorUnitNumber.toLowerCase().includes(q) ||
        a.operatorFullName.toLowerCase().includes(q)
    );
  }, [auditItems, searchQuery]);

  return {
    loading,
    refreshing,
    setRefreshing,
    kpis,
    ediBatches,
    selectedBatchId,
    ediErrors,
    loadPlans,
    extraCharges,
    auditItems,
    pendingDispatch,
    searchQuery,
    setSearchQuery,
    ediFilterType,
    setEdiFilterType,
    chargeFilterStatus,
    setChargeFilterStatus,
    filteredEdiBatches,
    filteredLoadPlans,
    filteredExtraCharges,
    filteredAuditItems,
    error,
    setError,
    loadData,
    handleSelectBatch
  };
}
