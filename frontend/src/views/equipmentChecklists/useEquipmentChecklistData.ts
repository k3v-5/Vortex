import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  EquipmentChecklistKpisDto,
  EquipmentChecklistTemplateDto,
  EquipmentChecklistExecutionDto,
  EquipmentActionPlanDto,
  WorkshopTaskMasterDto,
  TaskClassificationDto,
  PreventativeClassificationDto,
  ScheduledTaskAssignmentDto,
  WorkshopToolItemDto,
  YardContainerInventoryDto,
  ServiceRequestTicketDto,
  AssemblyPreparationBundleDto
} from './equipmentChecklistTypes';

export function useEquipmentChecklistData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<EquipmentChecklistKpisDto | null>(null);
  const [templates, setTemplates] = useState<EquipmentChecklistTemplateDto[]>([]);
  const [executions, setExecutions] = useState<EquipmentChecklistExecutionDto[]>([]);
  const [actionPlans, setActionPlans] = useState<EquipmentActionPlanDto[]>([]);
  const [taskMasters, setTaskMasters] = useState<WorkshopTaskMasterDto[]>([]);
  const [taskClassifications, setTaskClassifications] = useState<TaskClassificationDto[]>([]);
  const [preventativeClassifications, setPreventativeClassifications] = useState<PreventativeClassificationDto[]>([]);
  const [scheduledTasks, setScheduledTasks] = useState<ScheduledTaskAssignmentDto[]>([]);
  const [tools, setTools] = useState<WorkshopToolItemDto[]>([]);
  const [containers, setContainers] = useState<YardContainerInventoryDto[]>([]);
  const [serviceRequests, setServiceRequests] = useState<ServiceRequestTicketDto[]>([]);
  const [assemblyBundles, setAssemblyBundles] = useState<AssemblyPreparationBundleDto[]>([]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [
        kpisRes,
        templatesRes,
        executionsRes,
        actionPlansRes,
        tasksRes,
        taskClassRes,
        prevClassRes,
        schedRes,
        toolsRes,
        containersRes,
        servicesRes,
        bundlesRes
      ] = await Promise.all([
        api.equipmentChecklists.getKpis(selectedCompanyId),
        api.equipmentChecklists.getTemplates(selectedCompanyId),
        api.equipmentChecklists.getExecutions(selectedCompanyId),
        api.equipmentChecklists.getActionPlans(selectedCompanyId),
        api.equipmentChecklists.getTaskMasters(selectedCompanyId),
        api.equipmentChecklists.getTaskClassifications(selectedCompanyId),
        api.equipmentChecklists.getPreventativeClassifications(selectedCompanyId),
        api.equipmentChecklists.getScheduledTasks(selectedCompanyId),
        api.equipmentChecklists.getTools(selectedCompanyId),
        api.equipmentChecklists.getContainers(selectedCompanyId),
        api.equipmentChecklists.getServiceRequests(selectedCompanyId),
        api.equipmentChecklists.getAssemblyBundles(selectedCompanyId)
      ]);

      setKpis(kpisRes);
      setTemplates(templatesRes);
      setExecutions(executionsRes);
      setActionPlans(actionPlansRes);
      setTaskMasters(tasksRes);
      setTaskClassifications(taskClassRes);
      setPreventativeClassifications(prevClassRes);
      setScheduledTasks(schedRes);
      setTools(toolsRes);
      setContainers(containersRes);
      setServiceRequests(servicesRes);
      setAssemblyBundles(bundlesRes);
    } catch (err: any) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de checklists y taller.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    error,
    setError,
    kpis,
    templates,
    executions,
    actionPlans,
    taskMasters,
    taskClassifications,
    preventativeClassifications,
    scheduledTasks,
    tools,
    containers,
    serviceRequests,
    assemblyBundles,
    loadData
  };
}
