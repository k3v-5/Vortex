import React, { useState, useEffect, useMemo } from 'react';
import {
  ClipboardCheck,
  FileText,
  AlertTriangle,
  Wrench,
  Package,
  Layers,
  RefreshCw,
  Plus,
  Calendar,
  Building
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexSelect,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexErrorState, useVortexI18n
} from '../../components/vortex';
import { EquipmentChecklistsViewProps } from './equipmentChecklistTypes';
import { useEquipmentChecklistData } from './useEquipmentChecklistData';
import { useEquipmentChecklistOperations } from './useEquipmentChecklistOperations';
import {
  getExecutionsColumns,
  getActionPlansColumns,
  taskMastersColumns,
  scheduledTasksColumns,
  getToolsColumns,
  containersColumns,
  serviceRequestsColumns
} from './equipmentChecklistColumns';
import { EquipmentChecklistSummaryCards } from './EquipmentChecklistSummaryCards';
import { EquipmentChecklistTabs } from './EquipmentChecklistTabs';
import { EquipmentChecklistExecutionModals } from './EquipmentChecklistExecutionModals';
import { EquipmentChecklistTemplateModals } from './EquipmentChecklistTemplateModals';
import { EquipmentChecklistActionPlanModals } from './EquipmentChecklistActionPlanModals';
import { EquipmentChecklistTaskModals } from './EquipmentChecklistTaskModals';
import { EquipmentChecklistToolModals } from './EquipmentChecklistToolModals';
import { EquipmentChecklistYardModals } from './EquipmentChecklistYardModals';

export const EquipmentChecklistsView: React.FC<EquipmentChecklistsViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<string>('checklists_ejecucion');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const data = useEquipmentChecklistData(selectedCompanyId);
  const ops = useEquipmentChecklistOperations(selectedCompanyId, data.loadData);

  const executionsColumns = useMemo(
    () => getExecutionsColumns(ops.setSelectedExecution, ops.setShowApproveModal),
    [ops.setSelectedExecution, ops.setShowApproveModal]
  );

  const actionPlansColumns = useMemo(
    () => getActionPlansColumns(ops.setSelectedActionPlan, ops.setShowResolvePlanModal),
    [ops.setSelectedActionPlan, ops.setShowResolvePlanModal]
  );

  const toolsColumns = useMemo(
    () => getToolsColumns(ops.setSelectedTool, ops.setShowAssignToolModal, ops.setShowReturnToolModal),
    [ops.setSelectedTool, ops.setShowAssignToolModal, ops.setShowReturnToolModal]
  );

  const tabs = [
    { id: 'checklists_ejecucion', label: 'Checklists Ejecutados', icon: ClipboardCheck },
    { id: 'diseñador_plantillas', label: 'Diseñador de Plantillas', icon: FileText },
    { id: 'planes_accion', label: 'Planes de Acción', icon: AlertTriangle },
    { id: 'tareas_taller', label: 'Tareas de Taller & Mantenimiento', icon: Wrench },
    { id: 'herramientas_resguardo', label: 'Inventario de Herramientas', icon: Package },
    { id: 'contenedores_servicios', label: 'Contenedores & Auxilio Técnico', icon: Layers }
  ];

  return (
    <PermissionGuard screenKey="Fleet.EquipmentChecklistsManagement">
      <VortexBlockShell
        blockId="blk-equipmentchecklists"
        code="FLT-32"
        title={t('Inspecciones Técnicas, Checklists y Tareas de Taller')}
        subtitle={t('Gestión de inspecciones físico-mecánicas, plantillas de verificación y control operativo de taller')}
        businessRulesKey="Fleet.EquipmentChecklistsManagement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton variant="secondary" onClick={data.loadData}>
              <RefreshCw className="w-4 h-4 mr-2" />  {t('Actualizar')}
            </VortexButton>
            {activeTab === 'checklists_ejecucion' && (
              <VortexButton variant="primary" onClick={() => ops.setShowNewExecutionModal(true)}>
                <Plus className="w-4 h-4 mr-2" /> Nuevo Checklist
              </VortexButton>
            )}
            {activeTab === 'diseñador_plantillas' && (
              <VortexButton variant="primary" onClick={() => ops.setShowNewTemplateModal(true)}>
                <Plus className="w-4 h-4 mr-2" /> Nueva Plantilla
              </VortexButton>
            )}
            {activeTab === 'planes_accion' && (
              <VortexButton variant="primary" onClick={() => ops.setShowNewActionPlanModal(true)}>
                <Plus className="w-4 h-4 mr-2" /> Nuevo Plan de Acción
              </VortexButton>
            )}
            {activeTab === 'tareas_taller' && (
              <div className="flex gap-2">
                <VortexButton variant="secondary" onClick={() => ops.setShowScheduleTaskModal(true)}>
                  <Calendar className="w-4 h-4 mr-2" /> Programar Tarea
                </VortexButton>
                <VortexButton variant="primary" onClick={() => ops.setShowNewTaskModal(true)}>
                  <Plus className="w-4 h-4 mr-2" /> Nueva Tarea Maestra
                </VortexButton>
              </div>
            )}
            {activeTab === 'herramientas_resguardo' && (
              <VortexButton variant="primary" onClick={() => ops.setShowNewToolModal(true)}>
                <Plus className="w-4 h-4 mr-2" /> Registrar Herramienta
              </VortexButton>
            )}
            {activeTab === 'contenedores_servicios' && (
              <div className="flex gap-2">
                <VortexButton variant="secondary" onClick={() => ops.setShowNewServiceRequestModal(true)}>
                  <Plus className="w-4 h-4 mr-2" /> Solicitud de Servicio
                </VortexButton>
                <VortexButton variant="primary" onClick={() => ops.setShowNewContainerModal(true)}>
                  <Plus className="w-4 h-4 mr-2" /> Registrar Contenedor
                </VortexButton>
              </div>
            )}
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(data.error || ops.actionError) && (
            <VortexErrorState
              title={t('Error en Checklists de Equipo y Taller')}
              message={data.error || ops.actionError || ''}
              onRetry={data.loadData}
            />
          )}

          <EquipmentChecklistSummaryCards kpis={data.kpis} />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={setActiveTab}
          />

          {data.loading ? (
            <div className="py-20 flex justify-center items-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <EquipmentChecklistTabs
              activeTab={activeTab}
              executions={data.executions}
              executionsColumns={executionsColumns}
              setShowNewExecutionModal={ops.setShowNewExecutionModal}
              templates={data.templates}
              setShowNewTemplateModal={ops.setShowNewTemplateModal}
              actionPlans={data.actionPlans}
              actionPlansColumns={actionPlansColumns}
              taskMasters={data.taskMasters}
              taskMastersColumns={taskMastersColumns}
              setShowNewTaskModal={ops.setShowNewTaskModal}
              scheduledTasks={data.scheduledTasks}
              scheduledTasksColumns={scheduledTasksColumns}
              setShowScheduleTaskModal={ops.setShowScheduleTaskModal}
              tools={data.tools}
              toolsColumns={toolsColumns}
              setShowNewToolModal={ops.setShowNewToolModal}
              containers={data.containers}
              containersColumns={containersColumns}
              setShowNewContainerModal={ops.setShowNewContainerModal}
              serviceRequests={data.serviceRequests}
              serviceRequestsColumns={serviceRequestsColumns}
              setShowNewServiceRequestModal={ops.setShowNewServiceRequestModal}
              assemblyBundles={data.assemblyBundles}
              setShowNewAssemblyBundleModal={ops.setShowNewAssemblyBundleModal}
            />
          )}

          <EquipmentChecklistExecutionModals
            showNewExecutionModal={ops.showNewExecutionModal}
            onCloseNewExecutionModal={() => ops.setShowNewExecutionModal(false)}
            handleCreateExecution={ops.handleCreateExecution}
            executionForm={ops.executionForm}
            setExecutionForm={ops.setExecutionForm}
            templates={data.templates}
            showApproveModal={ops.showApproveModal}
            onCloseApproveModal={() => ops.setShowApproveModal(false)}
            handleApproveExecution={ops.handleApproveExecution}
            approveForm={ops.approveForm}
            setApproveForm={ops.setApproveForm}
            selectedExecution={ops.selectedExecution}
          />

          <EquipmentChecklistTemplateModals
            showNewTemplateModal={ops.showNewTemplateModal}
            onCloseNewTemplateModal={() => ops.setShowNewTemplateModal(false)}
            handleCreateTemplate={ops.handleCreateTemplate}
            templateForm={ops.templateForm}
            setTemplateForm={ops.setTemplateForm}
          />

          <EquipmentChecklistActionPlanModals
            showNewActionPlanModal={ops.showNewActionPlanModal}
            onCloseNewActionPlanModal={() => ops.setShowNewActionPlanModal(false)}
            handleCreateActionPlan={ops.handleCreateActionPlan}
            actionPlanForm={ops.actionPlanForm}
            setActionPlanForm={ops.setActionPlanForm}
            showResolvePlanModal={ops.showResolvePlanModal}
            onCloseResolvePlanModal={() => ops.setShowResolvePlanModal(false)}
            handleResolveActionPlan={ops.handleResolveActionPlan}
            resolvePlanForm={ops.resolvePlanForm}
            setResolvePlanForm={ops.setResolvePlanForm}
            selectedActionPlan={ops.selectedActionPlan}
          />

          <EquipmentChecklistTaskModals
            showNewTaskModal={ops.showNewTaskModal}
            onCloseNewTaskModal={() => ops.setShowNewTaskModal(false)}
            handleCreateTask={ops.handleCreateTask}
            taskMasterForm={ops.taskMasterForm}
            setTaskMasterForm={ops.setTaskMasterForm}
            taskClassifications={data.taskClassifications}
            preventativeClassifications={data.preventativeClassifications}
            showScheduleTaskModal={ops.showScheduleTaskModal}
            onCloseScheduleTaskModal={() => ops.setShowScheduleTaskModal(false)}
            handleScheduleTask={ops.handleScheduleTask}
            scheduleTaskForm={ops.scheduleTaskForm}
            setScheduleTaskForm={ops.setScheduleTaskForm}
            taskMasters={data.taskMasters}
          />

          <EquipmentChecklistToolModals
            showNewToolModal={ops.showNewToolModal}
            onCloseNewToolModal={() => ops.setShowNewToolModal(false)}
            handleCreateTool={ops.handleCreateTool}
            toolForm={ops.toolForm}
            setToolForm={ops.setToolForm}
            showAssignToolModal={ops.showAssignToolModal}
            onCloseAssignToolModal={() => ops.setShowAssignToolModal(false)}
            handleAssignTool={ops.handleAssignTool}
            assignToolForm={ops.assignToolForm}
            setAssignToolForm={ops.setAssignToolForm}
            selectedTool={ops.selectedTool}
            showReturnToolModal={ops.showReturnToolModal}
            onCloseReturnToolModal={() => ops.setShowReturnToolModal(false)}
            handleReturnTool={ops.handleReturnTool}
            returnToolForm={ops.returnToolForm}
            setReturnToolForm={ops.setReturnToolForm}
          />

          <EquipmentChecklistYardModals
            showNewContainerModal={ops.showNewContainerModal}
            onCloseNewContainerModal={() => ops.setShowNewContainerModal(false)}
            handleCreateContainer={ops.handleCreateContainer}
            containerForm={ops.containerForm}
            setContainerForm={ops.setContainerForm}
            showNewServiceRequestModal={ops.showNewServiceRequestModal}
            onCloseNewServiceRequestModal={() => ops.setShowNewServiceRequestModal(false)}
            handleCreateServiceRequest={ops.handleCreateServiceRequest}
            serviceRequestForm={ops.serviceRequestForm}
            setServiceRequestForm={ops.setServiceRequestForm}
            showNewAssemblyBundleModal={ops.showNewAssemblyBundleModal}
            onCloseNewAssemblyBundleModal={() => ops.setShowNewAssemblyBundleModal(false)}
            handleCreateAssemblyBundle={ops.handleCreateAssemblyBundle}
            assemblyBundleForm={ops.assemblyBundleForm}
            setAssemblyBundleForm={ops.setAssemblyBundleForm}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
