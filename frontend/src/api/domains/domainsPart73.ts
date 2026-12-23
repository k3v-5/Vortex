// Vortex ERP - API domainsPart73
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart73 = {
equipmentChecklists: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').EquipmentChecklistKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentChecklistKpisDto>(`/equipment-checklists/kpis${q}`);
    },
    getTemplates: async (companyId?: number): Promise<import('../../types/modular-engine').EquipmentChecklistTemplateDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentChecklistTemplateDto[]>(`/equipment-checklists/templates${q}`);
    },
    createTemplate: async (payload: import('../../types/modular-engine').CreateEquipmentChecklistTemplateRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentChecklistTemplateDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentChecklistTemplateDto>(`/equipment-checklists/templates${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getExecutions: async (companyId?: number): Promise<import('../../types/modular-engine').EquipmentChecklistExecutionDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentChecklistExecutionDto[]>(`/equipment-checklists/executions${q}`);
    },
    createExecution: async (payload: import('../../types/modular-engine').CreateEquipmentChecklistExecutionRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentChecklistExecutionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentChecklistExecutionDto>(`/equipment-checklists/executions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    approveExecution: async (payload: import('../../types/modular-engine').ApproveEquipmentChecklistRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentChecklistExecutionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentChecklistExecutionDto>(`/equipment-checklists/executions/approve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getActionPlans: async (companyId?: number): Promise<import('../../types/modular-engine').EquipmentActionPlanDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentActionPlanDto[]>(`/equipment-checklists/action-plans${q}`);
    },
    createActionPlan: async (payload: import('../../types/modular-engine').CreateEquipmentActionPlanRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentActionPlanDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentActionPlanDto>(`/equipment-checklists/action-plans${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    resolveActionPlan: async (payload: import('../../types/modular-engine').ResolveEquipmentActionPlanRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentActionPlanDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentActionPlanDto>(`/equipment-checklists/action-plans/resolve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTaskMasters: async (companyId?: number): Promise<import('../../types/modular-engine').WorkshopTaskMasterDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopTaskMasterDto[]>(`/equipment-checklists/task-masters${q}`);
    },
    createTaskMaster: async (payload: import('../../types/modular-engine').CreateWorkshopTaskMasterRequest, companyId?: number): Promise<import('../../types/modular-engine').WorkshopTaskMasterDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopTaskMasterDto>(`/equipment-checklists/task-masters${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTaskClassifications: async (companyId?: number): Promise<import('../../types/modular-engine').TaskClassificationDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TaskClassificationDto[]>(`/equipment-checklists/task-classifications${q}`);
    },
    getPreventativeClassifications: async (companyId?: number): Promise<import('../../types/modular-engine').PreventativeClassificationDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PreventativeClassificationDto[]>(`/equipment-checklists/preventative-classifications${q}`);
    },
    getScheduledTasks: async (companyId?: number): Promise<import('../../types/modular-engine').ScheduledTaskAssignmentDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ScheduledTaskAssignmentDto[]>(`/equipment-checklists/scheduled-tasks${q}`);
    },
    createScheduledTask: async (payload: import('../../types/modular-engine').CreateScheduledTaskAssignmentRequest, companyId?: number): Promise<import('../../types/modular-engine').ScheduledTaskAssignmentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ScheduledTaskAssignmentDto>(`/equipment-checklists/scheduled-tasks${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTools: async (companyId?: number): Promise<import('../../types/modular-engine').WorkshopToolItemDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopToolItemDto[]>(`/equipment-checklists/tools${q}`);
    },
    createTool: async (payload: import('../../types/modular-engine').CreateWorkshopToolItemRequest, companyId?: number): Promise<import('../../types/modular-engine').WorkshopToolItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopToolItemDto>(`/equipment-checklists/tools${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    assignTool: async (payload: import('../../types/modular-engine').AssignToolRequest, companyId?: number): Promise<import('../../types/modular-engine').ToolAssignmentRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ToolAssignmentRecordDto>(`/equipment-checklists/tools/assign${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    returnTool: async (payload: import('../../types/modular-engine').ReturnToolRequest, companyId?: number): Promise<import('../../types/modular-engine').ToolAssignmentRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ToolAssignmentRecordDto>(`/equipment-checklists/tools/return${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getContainers: async (companyId?: number): Promise<import('../../types/modular-engine').YardContainerInventoryDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').YardContainerInventoryDto[]>(`/equipment-checklists/containers${q}`);
    },
    createContainer: async (payload: import('../../types/modular-engine').CreateYardContainerInventoryRequest, companyId?: number): Promise<import('../../types/modular-engine').YardContainerInventoryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').YardContainerInventoryDto>(`/equipment-checklists/containers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getServiceRequests: async (companyId?: number): Promise<import('../../types/modular-engine').ServiceRequestTicketDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ServiceRequestTicketDto[]>(`/equipment-checklists/service-requests${q}`);
    },
    createServiceRequest: async (payload: import('../../types/modular-engine').CreateServiceRequestTicketRequest, companyId?: number): Promise<import('../../types/modular-engine').ServiceRequestTicketDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ServiceRequestTicketDto>(`/equipment-checklists/service-requests${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAssemblyBundles: async (companyId?: number): Promise<import('../../types/modular-engine').AssemblyPreparationBundleDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AssemblyPreparationBundleDto[]>(`/equipment-checklists/assembly-bundles${q}`);
    },
    createAssemblyBundle: async (payload: import('../../types/modular-engine').CreateAssemblyPreparationBundleRequest, companyId?: number): Promise<import('../../types/modular-engine').AssemblyPreparationBundleDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AssemblyPreparationBundleDto>(`/equipment-checklists/assembly-bundles${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
