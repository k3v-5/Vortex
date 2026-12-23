import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  FleetLiveSummary,
  VehiclePositionFixItem,
  GeofenceItem,
  TelemetryAlertEventItem,
  StatusMessage,
} from './types';

export const useTelemetryData = (selectedCompanyId: number) => {
  const [loading, setLoading] = useState(false);
  const [liveSummary, setLiveSummary] = useState<FleetLiveSummary | null>(null);
  const [geofences, setGeofences] = useState<GeofenceItem[]>([]);
  const [alerts, setAlerts] = useState<TelemetryAlertEventItem[]>([]);
  const [selectedUnit, setSelectedUnit] = useState<VehiclePositionFixItem | null>(null);
  const [statusMessage, setStatusMessage] = useState<StatusMessage | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [summaryData, geofencesData, alertsData] = await Promise.all([
        api.getFleetLiveSummary(selectedCompanyId),
        api.getGeofences(selectedCompanyId),
        api.getTelemetryAlerts({ companyId: selectedCompanyId }),
      ]);

      setLiveSummary(summaryData);
      setGeofences(geofencesData);
      setAlerts(alertsData);

      if (summaryData.units.length > 0 && !selectedUnit) {
        setSelectedUnit(summaryData.units[0]);
      } else if (selectedUnit) {
        const updated = summaryData.units.find(u => u.unitId === selectedUnit.unitId);
        if (updated) setSelectedUnit(updated);
      }
    } catch (err: unknown) {
      setStatusMessage({
        text: err instanceof Error ? err.message : 'Error al cargar datos de telemetría y geocercas.',
        type: 'error',
      });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, selectedUnit]);

  useEffect(() => {
    loadData();
    const interval = setInterval(() => {
      loadData();
    }, 15000);
    return () => clearInterval(interval);
  }, [loadData]);

  return {
    loading,
    setLoading,
    liveSummary,
    geofences,
    alerts,
    selectedUnit,
    setSelectedUnit,
    statusMessage,
    setStatusMessage,
    loadData,
  };
};
