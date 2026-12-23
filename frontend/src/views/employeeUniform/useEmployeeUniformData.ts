import { useState, useCallback, useEffect } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import type {
  UniformPpeItemDto,
  EmployeeUniformProfileDto,
  UniformIssuanceOrderDto,
  UniformReturnRecordDto,
  UniformInventoryItemDto,
  UniformPayrollChargeReportDto,
  UniformMetricsSummaryDto,
} from './employeeUniformTypes';

export function useEmployeeUniformData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [notification, setNotification] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [metrics, setMetrics] = useState<UniformMetricsSummaryDto | null>(null);
  const [items, setItems] = useState<UniformPpeItemDto[]>([]);
  const [profiles, setProfiles] = useState<EmployeeUniformProfileDto[]>([]);
  const [orders, setOrders] = useState<UniformIssuanceOrderDto[]>([]);
  const [returns, setReturns] = useState<UniformReturnRecordDto[]>([]);
  const [inventory, setInventory] = useState<UniformInventoryItemDto[]>([]);
  const [payrollCharges, setPayrollCharges] = useState<UniformPayrollChargeReportDto[]>([]);

  const showNotification = useCallback((message: string, type: 'success' | 'error') => {
    setNotification({ message, type });
    setTimeout(() => setNotification(null), 4000);
  }, []);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [
        metricsRes,
        itemsRes,
        profilesRes,
        ordersRes,
        returnsRes,
        inventoryRes,
        payrollRes,
      ] = await Promise.all([
        api.getUniformMetrics(selectedCompanyId),
        api.getUniformPpeItems(selectedCompanyId),
        api.getEmployeeUniformProfiles(selectedCompanyId),
        api.getUniformIssuanceOrders(selectedCompanyId),
        api.getUniformReturnRecords(selectedCompanyId),
        api.getUniformInventory(selectedCompanyId),
        api.getUniformPayrollCharges(selectedCompanyId),
      ]);

      setMetrics(metricsRes);
      setItems(itemsRes || []);
      setProfiles(profilesRes || []);
      setOrders(ordersRes || []);
      setReturns(returnsRes || []);
      setInventory(inventoryRes || []);
      setPayrollCharges(payrollRes || []);
    } catch (err) {
      showNotification('Error al cargar información de uniformes y EPP', 'error');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, showNotification]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  return {
    loading,
    notification,
    showNotification,
    metrics,
    items,
    setItems,
    profiles,
    orders,
    returns,
    inventory,
    payrollCharges,
    loadData,
  };
}
