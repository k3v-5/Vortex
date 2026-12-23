import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  WorkshopDashboardSummaryDto,
  MaintenanceRoutinePlanDto,
  WorkshopStandardTaskDto,
  WorkshopAppointmentDto,
  ExternalWorkshopOrderDto,
  WorkshopMechanicTimeLogDto,
} from './workshopManagementTypes';

export function useWorkshopManagementData(
  companyId: number,
  onError: (msg: string) => void
) {
  const [kpis, setKpis] = useState<WorkshopDashboardSummaryDto | null>(null);
  const [routines, setRoutines] = useState<MaintenanceRoutinePlanDto[]>([]);
  const [tasks, setTasks] = useState<WorkshopStandardTaskDto[]>([]);
  const [appointments, setAppointments] = useState<WorkshopAppointmentDto[]>([]);
  const [externalOrders, setExternalOrders] = useState<ExternalWorkshopOrderDto[]>([]);
  const [activeTimeLogs, setActiveTimeLogs] = useState<WorkshopMechanicTimeLogDto[]>([]);
  const [loading, setLoading] = useState<boolean>(true);

  const loadAllData = useCallback(async () => {
    try {
      setLoading(true);
      const [kpiData, routData, tskData, appData, extData, logData] = await Promise.all([
        api.getWorkshopDashboardSummary(companyId),
        api.getWorkshopRoutines(companyId),
        api.getWorkshopTasks(companyId),
        api.getWorkshopAppointments(companyId),
        api.getWorkshopExternalOrders(companyId),
        api.getActiveWorkshopTimeLogs(companyId)
      ]);

      if (kpiData) setKpis(kpiData);
      setRoutines(routData || []);
      setTasks(tskData || []);
      setAppointments(appData || []);
      setExternalOrders(extData || []);
      setActiveTimeLogs(logData || []);
    } catch (err: any) {
      onError(`Error al cargar datos de taller: ${err.message}`);
    } finally {
      setLoading(false);
    }
  }, [companyId, onError]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  return {
    kpis,
    routines,
    tasks,
    appointments,
    externalOrders,
    activeTimeLogs,
    loading,
    loadAllData
  };
}
