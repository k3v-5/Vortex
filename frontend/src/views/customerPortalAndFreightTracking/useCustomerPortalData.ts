import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  CustomerPortalKpisDto,
  FreightShipmentTrackingDto,
  DeliveryProofEvidenceDto,
  SuatSecurityAlertDto,
  CustomerPortalAccountDto,
  GpsAssetPositionDto,
} from '../../types/modular-engine';
import { CustomerPortalDataState } from './customerPortalTypes';

export function useCustomerPortalData(initialCompanyId: number = getActiveCompanyId() || 1): CustomerPortalDataState {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [activeTab, setActiveTab] = useState<string>('monitoreo_embarques');

  const [kpis, setKpis] = useState<CustomerPortalKpisDto>({
    totalActivePortalUsers: 0,
    activeShipmentsInTransit: 0,
    deliveredOnTimeCount: 0,
    verifiedPodEvidencesCount: 0,
    activeSuatSecurityAlerts: 0,
    onTimeDeliveryPercentage: 0,
  });

  const [shipments, setShipments] = useState<FreightShipmentTrackingDto[]>([]);
  const [recentPositions, setRecentPositions] = useState<GpsAssetPositionDto[]>([]);
  const [evidences, setEvidences] = useState<DeliveryProofEvidenceDto[]>([]);
  const [alerts, setAlerts] = useState<SuatSecurityAlertDto[]>([]);
  const [portalAccounts, setPortalAccounts] = useState<CustomerPortalAccountDto[]>([]);
  const [error, setError] = useState<string | null>(null);

  const handleCompanyChange = useCallback((newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  }, []);

  const fetchKpis = useCallback(async () => {
    try {
      const data = await api.customerPortalTracking.getKpis();
      if (data) setKpis(data);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al consultar KPIs de portal.');
    }
  }, []);

  const loadData = useCallback(async () => {
    try {
      setError(null);
      const [shp, pos, evi, alt, acc] = await Promise.all([
        api.customerPortalTracking.getShipments({ pageSize: 15 }),
        api.customerPortalTracking.getRecentPositions(),
        api.customerPortalTracking.getEvidences(),
        api.customerPortalTracking.getActiveAlerts(),
        api.customerPortalTracking.getPortalAccounts(),
      ]);

      if (shp?.items) setShipments(shp.items);
      if (pos) setRecentPositions(pos);
      if (evi) setEvidences(evi);
      if (alt) setAlerts(alt);
      if (acc?.items) setPortalAccounts(acc.items);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de seguimiento de fletes.');
    }
  }, []);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    fetchKpis();
    loadData();
  }, [selectedCompanyId, fetchKpis, loadData]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    kpis,
    shipments,
    recentPositions,
    evidences,
    alerts,
    portalAccounts,
    error,
    setError,
    fetchKpis,
    loadData,
  };
}
