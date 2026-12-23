import { useState } from 'react';
import { api } from '../../api/client';
import {
  EquipmentChecklistExecutionDto,
  EquipmentActionPlanDto,
  WorkshopToolItemDto
} from './equipmentChecklistTypes';
import { useEquipmentChecklistForms } from './useEquipmentChecklistForms';

export function useEquipmentChecklistOperations(selectedCompanyId: number, loadData: () => Promise<void>) {
  const forms = useEquipmentChecklistForms();

  // Modals state
  const [showNewExecutionModal, setShowNewExecutionModal] = useState<boolean>(false);
  const [showApproveModal, setShowApproveModal] = useState<boolean>(false);
  const [selectedExecution, setSelectedExecution] = useState<EquipmentChecklistExecutionDto | null>(null);
  const [showNewTemplateModal, setShowNewTemplateModal] = useState<boolean>(false);
  const [showNewActionPlanModal, setShowNewActionPlanModal] = useState<boolean>(false);
  const [showResolvePlanModal, setShowResolvePlanModal] = useState<boolean>(false);
  const [selectedActionPlan, setSelectedActionPlan] = useState<EquipmentActionPlanDto | null>(null);
  const [showNewTaskModal, setShowNewTaskModal] = useState<boolean>(false);
  const [showScheduleTaskModal, setShowScheduleTaskModal] = useState<boolean>(false);
  const [showNewToolModal, setShowNewToolModal] = useState<boolean>(false);
  const [showAssignToolModal, setShowAssignToolModal] = useState<boolean>(false);
  const [selectedTool, setSelectedTool] = useState<WorkshopToolItemDto | null>(null);
  const [showReturnToolModal, setShowReturnToolModal] = useState<boolean>(false);
  const [showNewContainerModal, setShowNewContainerModal] = useState<boolean>(false);
  const [showNewServiceRequestModal, setShowNewServiceRequestModal] = useState<boolean>(false);
  const [showNewAssemblyBundleModal, setShowNewAssemblyBundleModal] = useState<boolean>(false);
  const [actionError, setActionError] = useState<string | null>(null);

  // Operation handlers
  const handleCreateExecution = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createExecution(forms.executionForm, selectedCompanyId);
      setShowNewExecutionModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al registrar checklist: ${err?.message || 'Verifique los campos'}`);
    }
  };

  const handleApproveExecution = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedExecution) return;
    setActionError(null);
    try {
      await api.equipmentChecklists.approveExecution({
        id: selectedExecution.id,
        approvedBy: forms.approveForm.approvedBy,
        supervisorDigitalSignature: forms.approveForm.supervisorDigitalSignature,
        notes: forms.approveForm.notes
      }, selectedCompanyId);
      setShowApproveModal(false);
      setSelectedExecution(null);
      loadData();
    } catch (err: any) {
      setActionError(`Error al aprobar checklist: ${err?.message || 'Firma de supervisor requerida'}`);
    }
  };

  const handleCreateTemplate = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createTemplate(forms.templateForm, selectedCompanyId);
      setShowNewTemplateModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al crear plantilla: ${err?.message || 'Verifique los campos'}`);
    }
  };

  const handleCreateActionPlan = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createActionPlan(forms.actionPlanForm, selectedCompanyId);
      setShowNewActionPlanModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al generar plan de acción: ${err?.message || 'Verifique los campos'}`);
    }
  };

  const handleResolveActionPlan = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedActionPlan) return;
    setActionError(null);
    try {
      await api.equipmentChecklists.resolveActionPlan({
        id: selectedActionPlan.id,
        resolutionNotes: forms.resolvePlanForm.resolutionNotes,
        technicianName: forms.resolvePlanForm.technicianName
      }, selectedCompanyId);
      setShowResolvePlanModal(false);
      setSelectedActionPlan(null);
      loadData();
    } catch (err: any) {
      setActionError(`Error al resolver plan de acción: ${err?.message || 'Verifique los datos'}`);
    }
  };

  const handleCreateTask = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createTaskMaster(forms.taskMasterForm, selectedCompanyId);
      setShowNewTaskModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al crear tarea de taller: ${err?.message || 'Verifique el código'}`);
    }
  };

  const handleScheduleTask = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createScheduledTask(forms.scheduleTaskForm, selectedCompanyId);
      setShowScheduleTaskModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al programar tarea: ${err?.message || 'Verifique los campos'}`);
    }
  };

  const handleCreateTool = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createTool(forms.toolForm, selectedCompanyId);
      setShowNewToolModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al registrar herramienta: ${err?.message || 'Verifique los datos'}`);
    }
  };

  const handleAssignTool = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTool) return;
    setActionError(null);
    try {
      await api.equipmentChecklists.assignTool({
        toolId: selectedTool.id,
        assignedToTechnician: forms.assignToolForm.assignedToTechnician,
        expectedReturnDateUtc: forms.assignToolForm.expectedReturnDateUtc,
        handoverCondition: forms.assignToolForm.handoverCondition,
        supervisedBy: forms.assignToolForm.supervisedBy
      }, selectedCompanyId);
      setShowAssignToolModal(false);
      setSelectedTool(null);
      loadData();
    } catch (err: any) {
      setActionError(`Error al asignar herramienta: ${err?.message || 'Verifique si está disponible o requiere calibración'}`);
    }
  };

  const handleReturnTool = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTool) return;
    setActionError(null);
    try {
      await api.equipmentChecklists.returnTool({
        assignmentId: forms.returnToolForm.assignmentId,
        returnCondition: forms.returnToolForm.returnCondition,
        supervisedBy: forms.returnToolForm.supervisedBy
      }, selectedCompanyId);
      setShowReturnToolModal(false);
      setSelectedTool(null);
      loadData();
    } catch (err: any) {
      setActionError(`Error al devolver herramienta: ${err?.message || 'Verifique los datos'}`);
    }
  };

  const handleCreateContainer = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createContainer(forms.containerForm, selectedCompanyId);
      setShowNewContainerModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al registrar contenedor: ${err?.message || 'Verifique los datos'}`);
    }
  };

  const handleCreateServiceRequest = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createServiceRequest(forms.serviceRequestForm, selectedCompanyId);
      setShowNewServiceRequestModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al enviar solicitud de servicio: ${err?.message || 'Verifique los campos'}`);
    }
  };

  const handleCreateAssemblyBundle = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.equipmentChecklists.createAssemblyBundle(forms.assemblyBundleForm, selectedCompanyId);
      setShowNewAssemblyBundleModal(false);
      loadData();
    } catch (err: any) {
      setActionError(`Error al registrar paquete de armado: ${err?.message || 'Verifique los datos'}`);
    }
  };

  return {
    ...forms,

    showNewExecutionModal,
    setShowNewExecutionModal,
    showApproveModal,
    setShowApproveModal,
    selectedExecution,
    setSelectedExecution,
    showNewTemplateModal,
    setShowNewTemplateModal,
    showNewActionPlanModal,
    setShowNewActionPlanModal,
    showResolvePlanModal,
    setShowResolvePlanModal,
    selectedActionPlan,
    setSelectedActionPlan,
    showNewTaskModal,
    setShowNewTaskModal,
    showScheduleTaskModal,
    setShowScheduleTaskModal,
    showNewToolModal,
    setShowNewToolModal,
    showAssignToolModal,
    setShowAssignToolModal,
    selectedTool,
    setSelectedTool,
    showReturnToolModal,
    setShowReturnToolModal,
    showNewContainerModal,
    setShowNewContainerModal,
    showNewServiceRequestModal,
    setShowNewServiceRequestModal,
    showNewAssemblyBundleModal,
    setShowNewAssemblyBundleModal,
    actionError,
    setActionError,

    handleCreateExecution,
    handleApproveExecution,
    handleCreateTemplate,
    handleCreateActionPlan,
    handleResolveActionPlan,
    handleCreateTask,
    handleScheduleTask,
    handleCreateTool,
    handleAssignTool,
    handleReturnTool,
    handleCreateContainer,
    handleCreateServiceRequest,
    handleCreateAssemblyBundle
  };
}
