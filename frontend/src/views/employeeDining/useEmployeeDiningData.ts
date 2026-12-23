import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  IndustrialDiningFacilityResponseDto,
  EmployeeMealVoucherResponseDto,
  MealConsumptionRecordResponseDto,
  CateringVendorSettlementResponseDto,
  DiningDashboardSummaryDto
} from './employeeDiningTypes';

export function useEmployeeDiningData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [notification, setNotification] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [dashboard, setDashboard] = useState<DiningDashboardSummaryDto | null>(null);
  const [facilities, setFacilities] = useState<IndustrialDiningFacilityResponseDto[]>([]);
  const [vouchers, setVouchers] = useState<EmployeeMealVoucherResponseDto[]>([]);
  const [consumptions, setConsumptions] = useState<MealConsumptionRecordResponseDto[]>([]);
  const [fraudAlerts, setFraudAlerts] = useState<MealConsumptionRecordResponseDto[]>([]);
  const [settlements, setSettlements] = useState<CateringVendorSettlementResponseDto[]>([]);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [dashRes, facRes, vouchRes, consRes, fraudRes, settRes] = await Promise.all([
        api.getDiningDashboard(selectedCompanyId),
        api.getDiningFacilities(selectedCompanyId),
        api.getActiveDiningVouchers(selectedCompanyId),
        api.getMealConsumptionsPaged({ companyId: selectedCompanyId, page: 1, pageSize: 50 }),
        api.getDiningFraudAlerts(selectedCompanyId),
        api.getCateringSettlements(selectedCompanyId)
      ]);

      if (dashRes) setDashboard(dashRes);
      if (facRes) setFacilities(facRes);
      if (vouchRes) setVouchers(vouchRes);
      if (consRes?.items) setConsumptions(consRes.items);
      if (fraudRes) setFraudAlerts(fraudRes);
      if (settRes) setSettlements(settRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setNotification({ message: `Error al cargar datos: ${msg}`, type: 'error' });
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
    notification,
    setNotification,
    dashboard,
    facilities,
    vouchers,
    consumptions,
    fraudAlerts,
    settlements,
    loadData
  };
}
