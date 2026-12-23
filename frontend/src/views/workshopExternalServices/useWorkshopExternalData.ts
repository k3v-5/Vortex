import { useState, useEffect, useMemo, useCallback } from 'react';
import { useAuth } from '../../contexts/AuthContext';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  WorkshopExternalDashboardSummaryDto,
  ExternalRepairWorkOrderDto,
  ShopBayAppointmentCalendarDto,
  PreventativeMaintenanceScheduleDto,
  MaintenanceTaskStandardDto,
  MaintenanceTaskRequiredSupplyDto,
} from '../../types/modular-engine';

export const useWorkshopExternalData = (initialCompanyId?: number) => {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId() || 1);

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
      { value: selectedCompanyId, label: `Empresa ${selectedCompanyId}` }
    ];
  }, [availableCompanies, selectedCompanyId]);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [dashboard, setDashboard] = useState<WorkshopExternalDashboardSummaryDto | null>(null);
  const [externalOrders, setExternalOrders] = useState<ExternalRepairWorkOrderDto[]>([]);
  const [appointments, setAppointments] = useState<ShopBayAppointmentCalendarDto[]>([]);
  const [preventativeSchedules, setPreventativeSchedules] = useState<PreventativeMaintenanceScheduleDto[]>([]);
  const [maintenanceTasks, setMaintenanceTasks] = useState<MaintenanceTaskStandardDto[]>([]);
  const [taskSupplies, setTaskSupplies] = useState<MaintenanceTaskRequiredSupplyDto[]>([]);
  const [selectedTaskIdForSupplies, setSelectedTaskIdForSupplies] = useState<number>(0);

  const [statusFilter, setStatusFilter] = useState<string>('');
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [systemCodeFilter, setSystemCodeFilter] = useState<string>('');

  const showNotification = useCallback((type: 'success' | 'error', text: string) => {
    setFeedbackMessage({ type, text });
    setTimeout(() => setFeedbackMessage(null), 6000);
  }, []);

  const loadAllData = useCallback(async () => {
    setLoading(true);
    try {
      const [dash, orders, appts, schedules, tasks] = await Promise.all([
        api.workshopExternalServices.getDashboardSummary(),
        api.workshopExternalServices.getExternalOrders(statusFilter || undefined),
        api.workshopExternalServices.getAppointments(),
        api.workshopExternalServices.getPreventativeSchedules(),
        api.workshopExternalServices.getMaintenanceTasks(systemCodeFilter || undefined),
      ]);
      setDashboard(dash);
      setExternalOrders(orders);
      setAppointments(appts);
      setPreventativeSchedules(schedules);
      setMaintenanceTasks(tasks);

      if (tasks.length > 0 && selectedTaskIdForSupplies === 0) {
        setSelectedTaskIdForSupplies(tasks[0].id);
        const supplies = await api.workshopExternalServices.getTaskSupplies(tasks[0].id);
        setTaskSupplies(supplies);
      }
    } catch (err: any) {
      showNotification('error', `Error al cargar datos operativos: ${err.message || err}`);
    } finally {
      setLoading(false);
    }
  }, [statusFilter, systemCodeFilter, selectedTaskIdForSupplies, showNotification]);

  const handleSelectTaskForSupplies = useCallback(async (taskId: number) => {
    setSelectedTaskIdForSupplies(taskId);
    try {
      const supplies = await api.workshopExternalServices.getTaskSupplies(taskId);
      setTaskSupplies(supplies);
    } catch (err: any) {
      showNotification('error', `Error al cargar insumos de la tarea: ${err.message || err}`);
    }
  }, [showNotification]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadAllData();
  }, [selectedCompanyId, loadAllData]);

  const filteredOrders = useMemo(() => {
    return externalOrders.filter((o) =>
      searchTerm
        ? o.workOrderFolio.toLowerCase().includes(searchTerm.toLowerCase()) ||
          o.tractorPlate.toLowerCase().includes(searchTerm.toLowerCase()) ||
          o.vendorName.toLowerCase().includes(searchTerm.toLowerCase())
        : true
    );
  }, [externalOrders, searchTerm]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    isPlatformOwner,
    companyOptions,
    loading,
    feedbackMessage,
    setFeedbackMessage,
    showNotification,
    dashboard,
    externalOrders,
    filteredOrders,
    appointments,
    preventativeSchedules,
    maintenanceTasks,
    taskSupplies,
    setTaskSupplies,
    selectedTaskIdForSupplies,
    setSelectedTaskIdForSupplies,
    statusFilter,
    setStatusFilter,
    searchTerm,
    setSearchTerm,
    systemCodeFilter,
    setSystemCodeFilter,
    loadAllData,
    handleSelectTaskForSupplies,
  };
};
